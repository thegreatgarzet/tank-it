using UnityEngine;

namespace Arena.UI
{
    /// <summary>A cor de cada jogador, igual no personagem e no placar.</summary>
    public static class PlayerColors
    {
        private static readonly Color[] Colors =
        {
            new Color32(0x4F, 0xC3, 0xF7, 0xFF),
            new Color32(0xFF, 0x8A, 0x65, 0xFF),
            new Color32(0xAE, 0xD5, 0x81, 0xFF),
            new Color32(0xBA, 0x9B, 0xF5, 0xFF),
        };

        public static Color For(int playerId) => Colors[playerId % Colors.Length];
    }
}
