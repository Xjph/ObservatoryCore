using Eto.Drawing;
using Eto.Forms;

namespace Observatory.UI.Notification
{
    internal class NotificationBorder : Drawable
    {
        private readonly Color _color;
        private readonly int _thickness;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var half = _thickness / 2;
            var rect = new RectangleF(
                half,
                half,
                Size.Width - _thickness,
                Size.Height - _thickness
            );
            using var pen = new Pen(_color, _thickness);
            e.Graphics.DrawRectangle(pen, rect);
        }

        internal NotificationBorder(Color color, int thickness)
        {
            _color = color;
            _thickness = thickness;
        }
    }
}
