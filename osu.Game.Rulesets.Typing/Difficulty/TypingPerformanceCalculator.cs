using osu.Game.Rulesets.Difficulty;
using osu.Game.Scoring;

namespace osu.Game.Rulesets.Typing.Difficulty
{
    public class TypingPerformanceCalculator : PerformanceCalculator
    {
        public TypingPerformanceCalculator() : base(new TypingRuleset()) { }

        protected override PerformanceAttributes CreatePerformanceAttributes(ScoreInfo score, DifficultyAttributes attributes)
        {
            return new PerformanceAttributes();
        }
    }
}
