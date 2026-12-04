using System.Text.RegularExpressions;

namespace Forge.Core
{
    /// <summary>Turns the game's raw values into what the console shows and back.</summary>
    public static class GameText
    {
        private static readonly Regex Tag = new Regex("<[^<>]+>", RegexOptions.Compiled);

        /// <summary>Localized titles carry link tags (<a=Unit_X>Architect</a>) that IMGUI hides but logs and search keep.</summary>
        public static string Plain(string localized) => localized == null ? null : Tag.Replace(localized, string.Empty);

        /// <summary>EditorOrderDamageUnits subtracts a share of max health, so 50 means half, not 50 HP.</summary>
        public static float HealthRatio(int percent) => percent / 100f;
    }
}
