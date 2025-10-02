using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Typing.Scoring
{
    public class TypingHealthProcessor : DrainingHealthProcessor
    {
        public TypingHealthProcessor(double drainStartTime) : base(drainStartTime, 0) { }
    }
}
