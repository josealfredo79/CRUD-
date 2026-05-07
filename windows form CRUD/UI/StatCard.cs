using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace windows_form_CRUD.UI
{
    public class StatCard : Panel
    {
        private Label _lblTitle;
        private Label _lblValue;
        private Label _lblIcon;
        private Color _accentColor;

        public string Title  { get => _lblTitle.Text;  set => _lblTitle.Text  = value; }
        public string Value  { get => _lblValue.Text;  set => _lblValue.Text  = value; }
        public string Icon   { get => _lblIcon.Text;   set => _lblIcon.Text   = value; }
        public Color AccentColor { get => _accentColor; set { _accentColor = value; Invalidate(); } }

        public StatCard()
        {
            _accentColor = UITheme.Primary;
            Size = new Size(190, 90);
            BackColor = UITheme.Surface;
            Padding = new Padding(12);

            _lblIcon = new Label
            {
                Font = new Font("Segoe UI Emoji", 22f),
                AutoSize = false,
                Size = new Size(50, 60),
                Location = new Point(130, 15),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            _lblValue = new Label
            {
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(110, 38),
                Location = new Point(12, 10),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                ForeColor = UITheme.TextPrimary
            };

            _lblTitle = new Label
            {
                Font = UITheme.FontSmall,
                AutoSize = false,
                Size = new Size(130, 20),
                Location = new Point(12, 52),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                ForeColor = UITheme.TextSecondary
            };

            Controls.Add(_lblIcon);
            Controls.Add(_lblValue);
            Controls.Add(_lblTitle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Sombra sutil
            using (Pen borderPen = new Pen(UITheme.Border, 1))
            {
                Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
                using (GraphicsPath path = GetRoundedPath(rect, 10))
                {
                    e.Graphics.DrawPath(borderPen, path);
                    // Barra de acento izquierda
                    using (SolidBrush accentBrush = new SolidBrush(_accentColor))
                    {
                        e.Graphics.FillRectangle(accentBrush, new Rectangle(0, 12, 4, Height - 24));
                    }
                }
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
