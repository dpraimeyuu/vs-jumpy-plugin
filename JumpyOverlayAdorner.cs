using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace VSJumpyPlugin
{
    /// <summary>
    /// WPF Adorner that renders jump labels over the editor.
    /// </summary>
    public class JumpyOverlayAdorner : Adorner
    {
        private List<JumpPosition> _jumpPositions;
        private string _highlightedPrefix = string.Empty;

        private static readonly Brush DefaultBackgroundBrush = new SolidColorBrush(Color.FromArgb(200, 255, 255, 100));
        private static readonly Brush HighlightedBackgroundBrush = new SolidColorBrush(Color.FromArgb(220, 255, 165, 0));
        private static readonly Brush TextBrush = Brushes.Black;
        private static readonly Brush HighlightedTextBrush = Brushes.Red;
        private static readonly Brush BorderBrush = Brushes.DarkGray;
        private static readonly Pen BorderPen = new Pen(BorderBrush, 1.0);

        private static readonly Typeface LabelTypeface = new Typeface(
            new FontFamily("Consolas, Courier New, monospace"),
            FontStyles.Normal,
            FontWeights.Bold,
            FontStretches.Normal);

        private const double FontSize = 12.0;
        private const double Padding = 2.0;
        private const double CornerRadius = 3.0;

        public JumpyOverlayAdorner(UIElement adornedElement, List<JumpPosition> jumpPositions)
            : base(adornedElement)
        {
            _jumpPositions = jumpPositions ?? new List<JumpPosition>();
            IsHitTestVisible = false;
        }

        /// <summary>
        /// Updates the highlighted prefix as the user types.
        /// </summary>
        public void SetHighlightedPrefix(string prefix)
        {
            _highlightedPrefix = prefix ?? string.Empty;
            InvalidateVisual();
        }

        /// <summary>
        /// Renders the label overlays.
        /// </summary>
        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);

            if (_jumpPositions == null || _jumpPositions.Count == 0)
            {
                return;
            }

            foreach (var position in _jumpPositions)
            {
                DrawLabel(drawingContext, position);
            }
        }

        /// <summary>
        /// Draws a single label at the specified position.
        /// </summary>
        private void DrawLabel(DrawingContext drawingContext, JumpPosition position)
        {
            var label = position.Label;
            var point = position.ScreenPoint;

            // Determine if this label matches the current prefix
            bool isHighlighted = !string.IsNullOrEmpty(_highlightedPrefix) &&
                                 label.StartsWith(_highlightedPrefix, StringComparison.OrdinalIgnoreCase);

            // Choose background color
            var backgroundBrush = isHighlighted ? HighlightedBackgroundBrush : DefaultBackgroundBrush;

            // Create formatted text for measurement
            var formattedText = CreateFormattedText(label, isHighlighted);

            // Calculate label rectangle
            var labelWidth = formattedText.Width + (Padding * 2);
            var labelHeight = formattedText.Height + (Padding * 2);
            var labelRect = new Rect(point.X, point.Y, labelWidth, labelHeight);

            // Draw background with rounded corners
            var roundedRect = new RectangleGeometry(labelRect, CornerRadius, CornerRadius);
            drawingContext.DrawGeometry(backgroundBrush, BorderPen, roundedRect);

            // Draw text
            var textPoint = new Point(point.X + Padding, point.Y + Padding);
            drawingContext.DrawText(formattedText, textPoint);
        }

        /// <summary>
        /// Creates formatted text for a label with optional highlighting.
        /// </summary>
        private FormattedText CreateFormattedText(string label, bool isHighlighted)
        {
            var formattedText = new FormattedText(
                label,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                LabelTypeface,
                FontSize,
                TextBrush,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

            // Highlight the matching prefix in red if applicable
            if (isHighlighted && !string.IsNullOrEmpty(_highlightedPrefix))
            {
                int prefixLength = Math.Min(_highlightedPrefix.Length, label.Length);
                formattedText.SetForegroundBrush(HighlightedTextBrush, 0, prefixLength);
            }

            return formattedText;
        }
    }
}
