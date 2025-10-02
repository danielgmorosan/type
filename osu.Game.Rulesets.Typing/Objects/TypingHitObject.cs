using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Typing.Judgements;
using osu.Game.Rulesets.Judgements;

namespace osu.Game.Rulesets.Typing.Objects
{
    public class TypingHitObject : HitObject
    {
        public char Character { get; set; } = 'A';
        public int Lane { get; set; }
        
        public override Judgement CreateJudgement() => new TypingJudgement();
    }
}
