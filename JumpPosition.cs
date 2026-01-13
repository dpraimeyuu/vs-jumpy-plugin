using Microsoft.VisualStudio.Text;
using System.Windows;

namespace VSJumpyPlugin
{
    /// <summary>
    /// Represents a position in the editor that can be jumped to.
    /// </summary>
    public class JumpPosition
    {
        /// <summary>
        /// The position in the text buffer.
        /// </summary>
        public SnapshotPoint Point { get; set; }

        /// <summary>
        /// The screen coordinates for rendering the label.
        /// </summary>
        public Point ScreenPoint { get; set; }

        /// <summary>
        /// The label assigned to this position (e.g., "aa", "ab").
        /// </summary>
        public string Label { get; set; }

        public JumpPosition(SnapshotPoint point, Point screenPoint, string label)
        {
            Point = point;
            ScreenPoint = screenPoint;
            Label = label;
        }
    }
}
