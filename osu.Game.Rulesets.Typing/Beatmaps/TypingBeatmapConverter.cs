using System;
using System.Collections.Generic;
using System.Threading;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.Typing.Objects;

namespace osu.Game.Rulesets.Typing.Beatmaps
{
    public class TypingBeatmapConverter : BeatmapConverter<TypingHitObject>
    {
        private const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private readonly Random random = new Random();
        private int letterIndex = 0;

        public TypingBeatmapConverter(IBeatmap beatmap, Ruleset ruleset) : base(beatmap, ruleset) { }
        public override bool CanConvert() => true;

        protected override IEnumerable<TypingHitObject> ConvertHitObject(HitObject original, IBeatmap beatmap, CancellationToken cancellationToken)
        {
            // Generate a letter for this hit object
            char letter = letters[letterIndex % letters.Length];
            letterIndex++;

            // Determine lane based on position (if available)
            int lane = 0;
            if (original is IHasPosition hasPosition)
            {
                // Map X position (0-512) to lanes (0-3)
                lane = (int)(hasPosition.Position.X / 128) % 4;
            }
            else
            {
                // Random lane if no position available
                lane = random.Next(0, 4);
            }

            yield return new TypingHitObject
            {
                StartTime = original.StartTime,
                Character = letter,
                Lane = lane
            };
        }
    }
}
