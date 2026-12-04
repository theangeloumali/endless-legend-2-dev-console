using Forge.Core;
using Xunit;

namespace Forge.Core.Tests
{
    public class GameTextTests
    {
        [Theory]
        [InlineData("<a=Unit_KinOfSheredyn_Chosen_Builder>Architect</a>", "Architect")]
        [InlineData("<b>Dust</b> <color=#fff>Mine</color>", "Dust Mine")]
        [InlineData("Plain title", "Plain title")]
        public void Plain_DropsRichTextTags(string localized, string expected) =>
            Assert.Equal(expected, GameText.Plain(localized));

        [Fact]
        public void Plain_KeepsNull() => Assert.Null(GameText.Plain(null));

        [Theory]
        [InlineData(50, 0.5f)]
        [InlineData(100, 1f)]
        [InlineData(1, 0.01f)]
        public void HealthRatio_ReadsThePercentTheConsoleShows(int percent, float ratio) =>
            Assert.Equal(ratio, GameText.HealthRatio(percent), 4);
    }
}
