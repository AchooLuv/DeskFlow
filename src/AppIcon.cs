using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace VidFlow
{
    internal static class AppIcon
    {
        private static readonly Icon WindowIcon = Load();
        public static readonly Icon TrayIcon = new Icon(WindowIcon, SystemInformation.SmallIconSize);
        private static readonly Bitmap Logo = LoadLogo();

        private static Icon Load()
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                using (Stream stream = assembly.GetManifestResourceStream("VidFlow.AppIcon.ico"))
                {
                    if (stream != null) return new Icon(stream);
                }
            }
            catch { }
            return SystemIcons.Application;
        }

        private static Bitmap LoadLogo()
        {
            using (Icon large = new Icon(WindowIcon, 256, 256))
                return large.ToBitmap();
        }

        public static Icon Get()
        {
            return WindowIcon;
        }

        public static void DrawLogo(Graphics graphics, Rectangle bounds)
        {
            GraphicsState state = graphics.Save();
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.DrawImage(Logo, bounds);
            graphics.Restore(state);
        }
    }
}
