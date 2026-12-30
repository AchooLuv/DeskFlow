using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace VidFlow
{
    internal static class Theme
    {
        public static readonly Color Background = Color.FromArgb(18, 22, 25);
        public static readonly Color Sidebar = Color.FromArgb(23, 28, 32);
        public static readonly Color Card = Color.FromArgb(30, 37, 42);
        public static readonly Color CardHover = Color.FromArgb(45, 52, 56);
        public static readonly Color CardSoft = Color.FromArgb(23, 29, 33);
        public static readonly Color Border = Color.FromArgb(48, 57, 63);
        public static readonly Color BorderSoft = Color.FromArgb(41, 49, 55);
        public static readonly Color Track = Color.FromArgb(70, 85, 95);
        public static readonly Color Text = Color.FromArgb(240, 245, 246);
        public static readonly Color TextMuted = Color.FromArgb(166, 181, 190);
        public static readonly Color TextDim = Color.FromArgb(138, 155, 165);

        public static readonly Color Accent = Color.FromArgb(114, 227, 206);
        public static readonly Color AccentHover = Color.FromArgb(144, 239, 221);
        public static readonly Color AccentSoft = Blend(Card, Accent, 0.15f);
        public static readonly Color FlowBlue = Color.FromArgb(56, 166, 250);
        public static readonly Color FlowIndigo = Color.FromArgb(80, 86, 234);
        public static readonly Color OnFlow = Color.FromArgb(7, 23, 42);
        public static readonly Color Success = Color.FromArgb(114, 240, 188);
        public static readonly Color Warning = Color.FromArgb(255, 190, 100);
        public static readonly Color Danger = Color.FromArgb(255, 152, 152);
        public static readonly Color Black = Color.FromArgb(8, 12, 14);

        public static readonly string UiFamily;
        public static readonly string IconFamily;

        public static readonly Font H1;
        public static readonly Font H2;
        public static readonly Font H3;
        public static readonly Font Body;
        public static readonly Font BodyBold;
        public static readonly Font Small;
        public static readonly Font SmallBold;
        public static readonly Font Tiny;
        public static readonly Font Tiny2;
        public static readonly Font ButtonFont;
        public static readonly Font NavFont;
        public static readonly Font Icon12;
        public static readonly Font Icon16;
        public static readonly Font Icon24;

        static Theme()
        {
            UiFamily = PickFamily("Microsoft YaHei UI", "Microsoft YaHei", "Segoe UI");
            IconFamily = PickFamily("Segoe MDL2 Assets", "Segoe UI Symbol", "Segoe UI");

            H1 = new Font(UiFamily, 20f, FontStyle.Bold, GraphicsUnit.Point);
            H2 = new Font(UiFamily, 13.5f, FontStyle.Bold, GraphicsUnit.Point);
            H3 = new Font(UiFamily, 11f, FontStyle.Bold, GraphicsUnit.Point);
            Body = new Font(UiFamily, 9.5f, FontStyle.Regular, GraphicsUnit.Point);
            BodyBold = new Font(UiFamily, 9.5f, FontStyle.Bold, GraphicsUnit.Point);
            Small = new Font(UiFamily, 8.5f, FontStyle.Regular, GraphicsUnit.Point);
            SmallBold = new Font(UiFamily, 8.5f, FontStyle.Bold, GraphicsUnit.Point);
            Tiny = new Font(UiFamily, 7.8f, FontStyle.Regular, GraphicsUnit.Point);
            Tiny2 = new Font(UiFamily, 7.2f, FontStyle.Regular, GraphicsUnit.Point);
            ButtonFont = new Font(UiFamily, 9.2f, FontStyle.Regular, GraphicsUnit.Point);
            NavFont = new Font(UiFamily, 10f, FontStyle.Regular, GraphicsUnit.Point);
            Icon12 = new Font(IconFamily, 9f, FontStyle.Regular, GraphicsUnit.Point);
            Icon16 = new Font(IconFamily, 13f, FontStyle.Regular, GraphicsUnit.Point);
            Icon24 = new Font(IconFamily, 20f, FontStyle.Regular, GraphicsUnit.Point);
        }

        private static string PickFamily(params string[] names)
        {
            try
            {
                using (InstalledFontCollection fonts = new InstalledFontCollection())
                {
                    foreach (string wanted in names)
                    {
                        foreach (FontFamily family in fonts.Families)
                        {
                            if (string.Equals(family.Name, wanted, StringComparison.OrdinalIgnoreCase))
                                return family.Name;
                        }
                    }
                }
            }
            catch { }
            return "Segoe UI";
        }

        public static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = Math.Max(1f, radius * 2f);
            if (radius <= 0.1f)
            {
                path.AddRectangle(rect);
                return path;
            }
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        public static void FillRounded(Graphics g, Brush brush, RectangleF rect, float radius)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
                g.FillPath(brush, path);
        }

        public static void FillFlow(Graphics g, RectangleF rect, float radius, float strength, bool danger = false)
        {
            // Lighten the blue end of the logo gradient so dark button labels stay legible.
            Color start = danger ? Danger : Color.FromArgb(82, 255, 218);
            Color middle = danger ? Color.FromArgb(255, 106, 139) : Color.FromArgb(69, 210, 235);
            Color end = danger ? Color.FromArgb(234, 90, 146) : Blend(FlowIndigo, Color.White, 0.34f);
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, start, end, 18f))
            {
                brush.InterpolationColors = new ColorBlend
                {
                    Colors = new[] { Blend(CardSoft, start, strength), Blend(CardSoft, middle, strength), Blend(CardSoft, end, strength) },
                    Positions = new[] { 0f, 0.46f, 1f }
                };
                FillRounded(g, brush, rect, radius);
            }
        }

        public static void DrawRounded(Graphics g, Pen pen, RectangleF rect, float radius)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
                g.DrawPath(pen, path);
        }

        public static string Ellipsis(string text, Font font, int maxWidth)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (TextRenderer.MeasureText(text, font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width <= maxWidth)
                return text;

            int low = 0;
            int high = text.Length;
            while (low < high)
            {
                int mid = (low + high + 1) / 2;
                string candidate = text.Substring(0, mid).TrimEnd() + "…";
                if (TextRenderer.MeasureText(candidate, font, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.NoPadding).Width <= maxWidth)
                    low = mid;
                else
                    high = mid - 1;
            }
            if (low <= 0) return "…";
            return text.Substring(0, low).TrimEnd() + "…";
        }

        public static Color Blend(Color a, Color b, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * amount),
                (int)(a.R + (b.R - a.R) * amount),
                (int)(a.G + (b.G - a.G) * amount),
                (int)(a.B + (b.B - a.B) * amount));
        }

        public static GraphicsPath Circle(RectangleF rect)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(rect);
            return path;
        }

        public static void DrawGlowEllipse(Graphics g, RectangleF rect, Color color)
        {
            using (GraphicsPath path = Circle(rect))
            using (PathGradientBrush brush = new PathGradientBrush(path))
            {
                brush.CenterColor = Color.FromArgb(110, color);
                brush.SurroundColors = new Color[] { Color.FromArgb(0, color) };
                g.FillEllipse(brush, rect);
            }
        }
    }
}
