using UnityEngine;

namespace StarfallRush
{
    /// <summary>
    /// Palet warna pastel biru ceria (sky blue, periwinkle, mint-aqua, lemon lembut, & coral pastel).
    /// </summary>
    public static class Palette
    {
        public static Color Hex(string hex, float alpha = 1f)
        {
            Color c;
            if (!ColorUtility.TryParseHtmlString(hex, out c)) c = Color.white;
            c.a = alpha;
            return c;
        }

        // Latar belakang (biru langit pastel ceria)
        public static readonly Color MenuBackground = Hex("#507EA8");
        public static readonly Color Level1Background = Hex("#5888B5");
        public static readonly Color Level2Background = Hex("#5D80B4");
        public static readonly Color Level3Background = Hex("#6976AE");

        // Panel & teks
        public static readonly Color Panel = Hex("#2B4969", 0.94f);
        public static readonly Color PanelSoft = Hex("#243E5A", 0.78f);
        public static readonly Color PanelLine = Hex("#6B97C2");
        public static readonly Color Overlay = Hex("#1C3147", 0.62f);
        public static readonly Color TextMain = Hex("#F5FAFF");
        public static readonly Color TextMuted = Hex("#C6DFF6");

        // Aksen pastel ceria
        public static readonly Color Sand = Hex("#FFE382");       // lemon lembut (bintang, kombo)
        public static readonly Color Sage = Hex("#8FE3D8");       // mint-aqua pastel (shield, nova)
        public static readonly Color SageDark = Hex("#4B99AA");   // biru-aqua tombol utama
        public static readonly Color Terracotta = Hex("#FFA6B8"); // coral-pink pastel (nyawa, level 3, laser)
        public static readonly Color Clay = Hex("#DC7E94");       // rose pastel (exit, reset)
        public static readonly Color Slate = Hex("#4A749E");      // denim pastel (tombol sekunder)
        public static readonly Color Ochre = Hex("#9CC7FF");      // baby blue-periwinkle (dash, magnet, level 2)
        public static readonly Color Dim = Hex("#385A7E");        // track progress bar & tombol nonaktif
        public static readonly Color RockBurst = Hex("#A9BCE0");  // partikel meteor batu pastel
    }
}
