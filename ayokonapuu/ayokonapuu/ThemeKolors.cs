using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace ayokonapuu
{
    internal static class ThemeKolors
    {
        // Shakey's Theme Colors
        public static Color Primary = ColorTranslator.FromHtml("#c70000"); // red
        public static Color Accent = ColorTranslator.FromHtml("#FFCC00"); // yellow
        public static Color DarkBackground = ColorTranslator.FromHtml("#000000"); // black
        public static Color LightBackground = ColorTranslator.FromHtml("#f8f5f5"); // light gray

        // Smokey transparent panel
        public static Color SmokeyPanel = Color.FromArgb(180, 50, 50, 50);

        // Text colors
        public static Color TextPrimary = Color.White;
        public static Color TextSecondary = Color.LightGray;

        public static Color BackgroundPrimary { get; internal set; }
    }
}
