using System.Collections.Generic;
using System.Linq;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Edit.Checks.Components;

namespace osu.Game.Rulesets.Typing.Edit
{
    public class TypingBeatmapVerifier : IBeatmapVerifier
    {
        public IEnumerable<ICheck> Checks => Enumerable.Empty<ICheck>();

        public IEnumerable<Issue> Run(BeatmapVerifierContext context)
        {
            return Enumerable.Empty<Issue>();
        }
    }
}
