using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Input;
using osu.Framework.Input.Events;
using osu.Game.Beatmaps;
using osu.Game.Input.Handlers;
using osu.Game.Replays;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Typing.Objects;
using osu.Game.Rulesets.Typing.Objects.Drawables;
using osu.Game.Rulesets.UI;
using osuTK.Input;

namespace osu.Game.Rulesets.Typing.UI
{
    public partial class DrawableTypingRuleset : DrawableRuleset<TypingHitObject>
    {
        public DrawableTypingRuleset(TypingRuleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod>? mods = null)
            : base(ruleset, beatmap, mods) { }

        protected override Playfield CreatePlayfield() => new TypingPlayfield();
        
        public override DrawableHitObject<TypingHitObject> CreateDrawableRepresentation(TypingHitObject h) 
            => new DrawableTypingHitObject(h);
            
        protected override PassThroughInputManager CreateInputManager() => new TypingInputManager(Ruleset.RulesetInfo);

        public override bool PropagatePositionalInputSubTree => false;
        public override bool PropagateNonPositionalInputSubTree => true;

        protected override bool OnKeyDown(KeyDownEvent e)
        {
            if (e.Repeat)
                return false;

            // Check if this is a letter key
            if (e.Key >= Key.A && e.Key <= Key.Z)
            {
                // Find the closest unhit object with matching letter at judgment line
                var hitObjects = Playfield.HitObjectContainer.AliveObjects
                    .OfType<DrawableTypingHitObject>()
                    .Where(h => !h.Judged && h.HitObject.Character == e.Key.ToString().ToUpper(CultureInfo.InvariantCulture)[0])
                    .OrderBy(h => System.Math.Abs(h.HitObject.StartTime - Time.Current))
                    .ToList();

                if (hitObjects.Any())
                {
                    var closest = hitObjects.First();
                    if (closest.OnPressed(e.Key))
                        return true;
                }
            }

            return base.OnKeyDown(e);
        }
    }
}
