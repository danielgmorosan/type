using osu.Framework.Localisation;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Configuration;

namespace osu.Game.Rulesets.Typing.Configuration
{
    public class TypingSettingsSubsection : RulesetSettingsSubsection
    {
        protected override LocalisableString Header => "Typing";
        public TypingSettingsSubsection(Ruleset ruleset) : base(ruleset) { }
    }
}
