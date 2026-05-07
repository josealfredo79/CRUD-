using System.Drawing;

namespace windows_form_CRUD.UI
{
    public static class UITheme
    {
        // Paleta de colores principal
        public static readonly Color Primary        = Color.FromArgb(37, 99, 235);   // Azul
        public static readonly Color PrimaryDark    = Color.FromArgb(29, 78, 216);
        public static readonly Color PrimaryLight   = Color.FromArgb(219, 234, 254);
        public static readonly Color Accent         = Color.FromArgb(16, 185, 129);  // Verde éxito
        public static readonly Color Danger         = Color.FromArgb(239, 68, 68);   // Rojo eliminar
        public static readonly Color DangerDark     = Color.FromArgb(185, 28, 28);
        public static readonly Color Warning        = Color.FromArgb(245, 158, 11);
        public static readonly Color Background     = Color.FromArgb(248, 250, 252);
        public static readonly Color Surface        = Color.White;
        public static readonly Color Border         = Color.FromArgb(226, 232, 240);
        public static readonly Color TextPrimary    = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSecondary  = Color.FromArgb(100, 116, 139);
        public static readonly Color RowAlternate   = Color.FromArgb(248, 250, 252);
        public static readonly Color HeaderBg       = Color.FromArgb(30, 58, 138);
        public static readonly Color SidebarBg      = Color.FromArgb(15, 23, 42);

        // Fuentes
        public static readonly Font FontTitle       = new Font("Segoe UI", 20f, FontStyle.Bold);
        public static readonly Font FontSubtitle    = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontBody        = new Font("Segoe UI", 9.5f);
        public static readonly Font FontSmall       = new Font("Segoe UI", 8.5f);
        public static readonly Font FontBold        = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontHeaderGrid  = new Font("Segoe UI", 9f, FontStyle.Bold);
    }
}
