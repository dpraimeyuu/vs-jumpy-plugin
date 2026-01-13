using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace VSJumpyPlugin
{
    /// <summary>
    /// Finds word positions in the visible portion of the editor.
    /// </summary>
    public static class WordPositionFinder
    {
        private static readonly Regex WordBoundaryRegex = new Regex(@"(?<!\w)\w", RegexOptions.Compiled);

        /// <summary>
        /// Finds all word start positions in the visible viewport.
        /// </summary>
        /// <param name="textView">The text view to search</param>
        /// <returns>List of snapshot points at word boundaries</returns>
        public static List<SnapshotPoint> FindWordPositions(IWpfTextView textView)
        {
            if (textView == null)
            {
                throw new ArgumentNullException(nameof(textView));
            }

            var positions = new List<SnapshotPoint>();
            var snapshot = textView.TextSnapshot;
            var visibleSpan = GetVisibleSpan(textView);

            if (visibleSpan == null)
            {
                return positions;
            }

            var startLine = snapshot.GetLineNumberFromPosition(visibleSpan.Value.Start);
            var endLine = snapshot.GetLineNumberFromPosition(visibleSpan.Value.End);

            for (int lineNumber = startLine; lineNumber <= endLine; lineNumber++)
            {
                var line = snapshot.GetLineFromLineNumber(lineNumber);
                var lineText = line.GetText();

                // Find standard word boundaries
                positions.AddRange(FindStandardWordBoundaries(line, lineText));

                // Find CamelCase boundaries
                positions.AddRange(FindCamelCaseBoundaries(line, lineText));
            }

            // Remove duplicates and sort
            return positions.Distinct().OrderBy(p => p.Position).ToList();
        }

        /// <summary>
        /// Gets the visible span of text in the viewport.
        /// </summary>
        private static SnapshotSpan? GetVisibleSpan(IWpfTextView textView)
        {
            if (textView.TextViewLines == null || textView.TextViewLines.Count == 0)
            {
                return null;
            }

            var firstLine = textView.TextViewLines.FirstVisibleLine;
            var lastLine = textView.TextViewLines.LastVisibleLine;

            if (firstLine == null || lastLine == null)
            {
                return null;
            }

            var start = firstLine.Start;
            var end = lastLine.End;

            return new SnapshotSpan(start, end);
        }

        /// <summary>
        /// Finds standard word boundaries using regex.
        /// </summary>
        private static IEnumerable<SnapshotPoint> FindStandardWordBoundaries(ITextSnapshotLine line, string lineText)
        {
            var matches = WordBoundaryRegex.Matches(lineText);
            foreach (Match match in matches)
            {
                yield return line.Start + match.Index;
            }
        }

        /// <summary>
        /// Finds CamelCase word boundaries.
        /// </summary>
        private static IEnumerable<SnapshotPoint> FindCamelCaseBoundaries(ITextSnapshotLine line, string lineText)
        {
            for (int i = 1; i < lineText.Length; i++)
            {
                char current = lineText[i];
                char previous = lineText[i - 1];

                // Lowercase to uppercase transition
                if (char.IsLower(previous) && char.IsUpper(current))
                {
                    yield return line.Start + i;
                }

                // Multiple uppercase to lowercase transition (e.g., XMLParser -> XML and Parser)
                if (i < lineText.Length - 1)
                {
                    char next = lineText[i + 1];
                    if (char.IsUpper(previous) && char.IsUpper(current) && char.IsLower(next))
                    {
                        yield return line.Start + i;
                    }
                }
            }
        }

        /// <summary>
        /// Converts snapshot points to jump positions with screen coordinates and labels.
        /// </summary>
        public static List<JumpPosition> CreateJumpPositions(IWpfTextView textView, List<SnapshotPoint> points, List<string> labels)
        {
            if (textView == null)
            {
                throw new ArgumentNullException(nameof(textView));
            }

            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            if (labels == null)
            {
                throw new ArgumentNullException(nameof(labels));
            }

            var jumpPositions = new List<JumpPosition>();

            for (int i = 0; i < Math.Min(points.Count, labels.Count); i++)
            {
                var point = points[i];
                var screenPoint = GetScreenPoint(textView, point);

                if (screenPoint.HasValue)
                {
                    jumpPositions.Add(new JumpPosition(point, screenPoint.Value, labels[i]));
                }
            }

            return jumpPositions;
        }

        /// <summary>
        /// Converts a snapshot point to screen coordinates.
        /// </summary>
        private static Point? GetScreenPoint(IWpfTextView textView, SnapshotPoint point)
        {
            try
            {
                var textViewLine = textView.GetTextViewLineContainingBufferPosition(point);
                if (textViewLine == null || textViewLine.VisibilityState == VisibilityState.Unattached)
                {
                    return null;
                }

                var charBounds = textViewLine.GetCharacterBounds(point);
                return new Point(charBounds.Left, charBounds.Top);
            }
            catch
            {
                return null;
            }
        }
    }
}
