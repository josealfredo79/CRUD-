using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace windows_form_CRUD.UI
{
    public class RoundedButton : Button
    {
        private Color _hoverColor;
        private Color _normalColor;
        private Color _pressColor;
        private bool _isHovered;
        private bool _isPressed;

        public int CornerRadius { get; set; } = 10;

        public RoundedButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = Color.Transparent;
            FlatAppearance.MouseDownBackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = UITheme.FontBold;
            ForeColor = Color.White;
            BackColor = Color.Transparent;

            _normalColor = UITheme.Primary;
            _hoverColor  = UITheme.PrimaryDark;
            _pressColor  = Color.FromArgb(30, 64, 175);
        }

        public void SetColors(Color normal, Color hover)
        {
            _normalColor = normal;
            _hoverColor  = hover;
            _pressColor  = ControlPaint.Dark(normal, 0.15f);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _isHovered = true;  Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _isHovered = false; _isPressed = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e)  { base.OnMouseDown(e);  _isPressed = true;  Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e)    { base.OnMouseUp(e);    _isPressed = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode      = SmoothingMode.AntiAlias;
            g.PixelOffsetMode    = PixelOffsetMode.HighQuality;
            g.InterpolationMode  = InterpolationMode.HighQualityBicubic;

            // Limpiar fondo con el color del padre para que las esquinas sean transparentes
            if (Parent != null)
            {
                using (SolidBrush parentBrush = new SolidBrush(Parent.BackColor))
                    g.FillRectangle(parentBrush, ClientRectangle);
            }

            Color fillColor = _isPressed ? _pressColor
                            : _isHovered ? _hoverColor
                            : _normalColor;

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);

            using (GraphicsPath path = GetRoundedPath(rect, CornerRadius))
            {
                // Sombra suave (solo si no está presionado)
                if (!_isPressed)
                {
                    Rectangle shadowRect = new Rectangle(rect.X + 1, rect.Y + 3, rect.Width, rect.Height);
                    using (GraphicsPath shadowPath = GetRoundedPath(shadowRect, CornerRadius))
                    using (PathGradientBrush shadowBrush = new PathGradientBrush(shadowPath))
                    {
                        shadowBrush.CenterColor = Color.FromArgb(60, 0, 0, 0);
                        shadowBrush.SurroundColors = new[] { Color.Transparent };
                        g.FillPath(shadowBrush, shadowPath);
                    }
                }

                // Relleno principal
                using (SolidBrush fill = new SolidBrush(fillColor))
                    g.FillPath(fill, path);

                // Brillo superior (efecto glass sutil)
                if (!_isPressed)
                {
                    Rectangle shineRect = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2);
                    using (GraphicsPath shinePath = GetRoundedPath(shineRect, CornerRadius))
                    using (LinearGradientBrush shine = new LinearGradientBrush(
                        shineRect,
                        Color.FromArgb(55, 255, 255, 255),
                        Color.FromArgb(0, 255, 255, 255),
                        LinearGradientMode.Vertical))
                    {
                        g.FillPath(shine, shinePath);
                    }
                }

                // Borde sutil
                using (Pen borderPen = new Pen(Color.FromArgb(40, 0, 0, 0), 1f))
                    g.DrawPath(borderPen, path);
            }

            // Desplazar texto ligeramente al presionar
            Rectangle textRect = _isPressed
                ? new Rectangle(rect.X, rect.Y + 1, rect.Width, rect.Height)
                : rect;

            TextRenderer.DrawText(g, Text, Font, textRect, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine);
        }

        private static GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            int d = radius * 2;
            d = Math.Min(d, Math.Min(rect.Width, rect.Height));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X,              rect.Y,               d, d, 180, 90);
            path.AddArc(rect.Right - d,      rect.Y,               d, d, 270, 90);
            path.AddArc(rect.Right - d,      rect.Bottom - d,      d, d,   0, 90);
            path.AddArc(rect.X,              rect.Bottom - d,      d, d,  90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
