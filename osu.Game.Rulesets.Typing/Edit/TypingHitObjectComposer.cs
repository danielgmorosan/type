using System.Collections.Generic;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Edit.Tools;
using osu.Game.Rulesets.Typing.Objects;
using osu.Game.Screens.Edit.Compose.Components;

namespace osu.Game.Rulesets.Typing.Edit
{
    public class TypingHitObjectComposer : HitObjectComposer<TypingHitObject>
    {
        public TypingHitObjectComposer(TypingRuleset ruleset) : base(ruleset) { }

        protected override IReadOnlyList<CompositionTool> CompositionTools => System.Array.Empty<CompositionTool>();

        protected override ComposeBlueprintContainer CreateBlueprintContainer()
        {
            return new TypingBlueprintContainer(this);
        }
    }

    public partial class TypingBlueprintContainer : ComposeBlueprintContainer
    {
        public TypingBlueprintContainer(TypingHitObjectComposer composer)
            : base(composer)
        {
        }

        protected override bool TryMoveBlueprints(osu.Framework.Input.Events.DragEvent e, System.Collections.Generic.IList<(SelectionBlueprint<osu.Game.Rulesets.Objects.HitObject> blueprint, osuTK.Vector2[] originalSnapPositions)> blueprints)
        {
            return false;
        }
    }
}
