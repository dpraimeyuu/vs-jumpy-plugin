using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Windows.Documents;
using System.Windows.Input;

namespace VSJumpyPlugin
{
    /// <summary>
    /// Manages the jumpy mode state and handles keyboard input.
    /// </summary>
    public class JumpyModeHandler
    {
        private static JumpyModeHandler _instance;
        private static readonly object LockObject = new object();

        private IWpfTextView _activeTextView;
        private JumpyOverlayAdorner _adorner;
        private AdornerLayer _adornerLayer;
        private List<JumpPosition> _jumpPositions;
        private Dictionary<string, JumpPosition> _labelMap;
        private string _currentInput = string.Empty;
        private bool _isActive = false;

        private JumpyModeHandler()
        {
        }

        /// <summary>
        /// Gets the singleton instance.
        /// </summary>
        public static JumpyModeHandler Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (LockObject)
                    {
                        if (_instance == null)
                        {
                            _instance = new JumpyModeHandler();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Activates jumpy mode for the given text view.
        /// </summary>
        public void Activate(IWpfTextView textView)
        {
            if (textView == null)
            {
                return;
            }

            if (_isActive)
            {
                Deactivate();
                return;
            }

            try
            {
                _activeTextView = textView;
                _currentInput = string.Empty;

                // Find word positions
                var wordPositions = WordPositionFinder.FindWordPositions(textView);

                if (wordPositions.Count == 0)
                {
                    return;
                }

                // Generate labels
                var labels = LabelGenerator.GenerateLabels(wordPositions.Count);

                // Create jump positions
                _jumpPositions = WordPositionFinder.CreateJumpPositions(textView, wordPositions, labels);

                // Create label map for quick lookup
                _labelMap = _jumpPositions.ToDictionary(jp => jp.Label, jp => jp);

                // Show overlay
                ShowOverlay();

                // Install keyboard handlers
                InstallKeyboardHandlers();

                _isActive = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error activating jumpy mode: {ex}");
                Deactivate();
            }
        }

        /// <summary>
        /// Deactivates jumpy mode.
        /// </summary>
        public void Deactivate()
        {
            if (!_isActive)
            {
                return;
            }

            try
            {
                // Remove keyboard handlers
                UninstallKeyboardHandlers();

                // Hide overlay
                HideOverlay();

                // Clear state
                _jumpPositions = null;
                _labelMap = null;
                _currentInput = string.Empty;
                _activeTextView = null;
                _isActive = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deactivating jumpy mode: {ex}");
            }
        }

        /// <summary>
        /// Shows the overlay adorner.
        /// </summary>
        private void ShowOverlay()
        {
            if (_activeTextView?.VisualElement == null)
            {
                return;
            }

            _adornerLayer = AdornerLayer.GetAdornerLayer(_activeTextView.VisualElement);
            if (_adornerLayer == null)
            {
                return;
            }

            _adorner = new JumpyOverlayAdorner(_activeTextView.VisualElement, _jumpPositions);
            _adornerLayer.Add(_adorner);
        }

        /// <summary>
        /// Hides the overlay adorner.
        /// </summary>
        private void HideOverlay()
        {
            if (_adorner != null && _adornerLayer != null)
            {
                _adornerLayer.Remove(_adorner);
                _adorner = null;
                _adornerLayer = null;
            }
        }

        /// <summary>
        /// Installs keyboard event handlers.
        /// </summary>
        private void InstallKeyboardHandlers()
        {
            if (_activeTextView?.VisualElement == null)
            {
                return;
            }

            _activeTextView.VisualElement.PreviewKeyDown += OnPreviewKeyDown;
            _activeTextView.VisualElement.PreviewTextInput += OnPreviewTextInput;
        }

        /// <summary>
        /// Removes keyboard event handlers.
        /// </summary>
        private void UninstallKeyboardHandlers()
        {
            if (_activeTextView?.VisualElement == null)
            {
                return;
            }

            _activeTextView.VisualElement.PreviewKeyDown -= OnPreviewKeyDown;
            _activeTextView.VisualElement.PreviewTextInput -= OnPreviewTextInput;
        }

        /// <summary>
        /// Handles PreviewKeyDown events.
        /// </summary>
        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!_isActive)
            {
                return;
            }

            // Handle Escape key
            if (e.Key == Key.Escape)
            {
                Deactivate();
                e.Handled = true;
                return;
            }

            // Handle Backspace
            if (e.Key == Key.Back)
            {
                if (_currentInput.Length > 0)
                {
                    _currentInput = _currentInput.Substring(0, _currentInput.Length - 1);
                    _adorner?.SetHighlightedPrefix(_currentInput);
                }
                e.Handled = true;
                return;
            }

            // Cancel on Enter or Space
            if (e.Key == Key.Enter || e.Key == Key.Space)
            {
                Deactivate();
                e.Handled = true;
                return;
            }
        }

        /// <summary>
        /// Handles PreviewTextInput events.
        /// </summary>
        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!_isActive)
            {
                return;
            }

            if (string.IsNullOrEmpty(e.Text))
            {
                return;
            }

            foreach (char c in e.Text)
            {
                // Only process lowercase letters
                if (char.IsLower(c))
                {
                    HandleCharTyped(c);
                }
                else if (char.IsUpper(c))
                {
                    // Convert to lowercase
                    HandleCharTyped(char.ToLower(c));
                }
            }

            e.Handled = true;
        }

        /// <summary>
        /// Handles a character being typed.
        /// </summary>
        private void HandleCharTyped(char c)
        {
            _currentInput += c;

            // Update overlay to highlight matching labels
            _adorner?.SetHighlightedPrefix(_currentInput);

            // If we have a complete label (2 characters), try to jump
            if (_currentInput.Length >= 2)
            {
                if (_labelMap.TryGetValue(_currentInput, out var position))
                {
                    JumpToPosition(position);
                    Deactivate();
                }
                else
                {
                    // Invalid label, beep and reset
                    SystemSounds.Beep.Play();
                    Deactivate();
                }
            }
        }

        /// <summary>
        /// Jumps to the specified position.
        /// </summary>
        private void JumpToPosition(JumpPosition position)
        {
            if (_activeTextView == null || position == null)
            {
                return;
            }

            try
            {
                // Move caret to the position
                var snapshot = _activeTextView.TextSnapshot;
                var point = new SnapshotPoint(snapshot, position.Point.Position);

                _activeTextView.Caret.MoveTo(point);
                _activeTextView.ViewScroller.EnsureSpanVisible(
                    new SnapshotSpan(point, 0),
                    EnsureSpanVisibleOptions.AlwaysCenter);

                // Set focus to the text view
                _activeTextView.VisualElement.Focus();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error jumping to position: {ex}");
            }
        }

        /// <summary>
        /// Gets whether jumpy mode is currently active.
        /// </summary>
        public bool IsActive => _isActive;
    }
}
