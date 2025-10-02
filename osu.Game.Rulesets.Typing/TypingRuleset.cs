// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Localisation;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.Legacy;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects.Legacy;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Scoring.Legacy;
using osu.Game.Rulesets.Typing.Beatmaps;
using osu.Game.Rulesets.Typing.Configuration;
using osu.Game.Rulesets.Typing.Difficulty;
using osu.Game.Rulesets.Typing.Edit;
using osu.Game.Rulesets.Typing.Input;
using osu.Game.Rulesets.Typing.Mods;
using osu.Game.Rulesets.Typing.Objects;
using osu.Game.Rulesets.Typing.Scoring;
using osu.Game.Rulesets.Typing.UI;
using osu.Game.Rulesets.UI;
using osu.Game.Scoring;
using osu.Game.Screens.Ranking.Statistics;
using osu.Game.Skinning;

namespace osu.Game.Rulesets.Typing
{
    public class TypingRuleset : Ruleset
    {
        public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod>? mods = null) 
            => new DrawableTypingRuleset(this, beatmap, mods);

        public override ScoreProcessor CreateScoreProcessor() 
            => new TypingScoreProcessor(this);

        public override HealthProcessor CreateHealthProcessor(double drainStartTime) 
            => new TypingHealthProcessor(drainStartTime);

        public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap) 
            => new TypingBeatmapConverter(beatmap, this);

        public override IBeatmapProcessor CreateBeatmapProcessor(IBeatmap beatmap) 
            => new TypingBeatmapProcessor(beatmap);

        public const string SHORT_NAME = "typing";

        public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;

        public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0) => new[]
        {
            new KeyBinding(InputKey.Space, TypingAction.Confirm),
        };

        public override IEnumerable<Mod> ConvertFromLegacyMods(LegacyMods mods)
        {
            if (mods.HasFlag(LegacyMods.Easy))
                yield return new TypingModEasy();
            if (mods.HasFlag(LegacyMods.NoFail))
                yield return new TypingModNoFail();
        }

        public override LegacyMods ConvertToLegacyMods(Mod[] mods)
        {
            var value = base.ConvertToLegacyMods(mods);
            return value;
        }

        public override IEnumerable<Mod> GetModsFor(ModType type)
        {
            switch (type)
            {
                case ModType.DifficultyReduction:
                    return new Mod[]
                    {
                        new TypingModEasy(),
                        new TypingModNoFail(),
                    };
                default:
                    return Array.Empty<Mod>();
            }
        }

        public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.Keyboard };

        public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap) 
            => new TypingDifficultyCalculator(RulesetInfo, beatmap);

        public override PerformanceCalculator CreatePerformanceCalculator() 
            => new TypingPerformanceCalculator();

        public override HitObjectComposer CreateHitObjectComposer() 
            => new TypingHitObjectComposer(this);

        public override IBeatmapVerifier CreateBeatmapVerifier() 
            => new TypingBeatmapVerifier();

        public override string Description => "Rhythm Typing";

        public override string ShortName => SHORT_NAME;

        public override string PlayingVerb => "Typing letters";

        public override RulesetSettingsSubsection CreateSettings() 
            => new TypingSettingsSubsection(this);

        public override ISkin? CreateSkinTransformer(ISkin skin, IBeatmap beatmap) => null;

        protected override IEnumerable<HitResult> GetValidHitResults()
        {
            return new[]
            {
                HitResult.Great,
                HitResult.Ok,
                HitResult.Meh,
                HitResult.Miss,
            };
        }

        public override LocalisableString GetDisplayNameForHitResult(HitResult result)
        {
            switch (result)
            {
                case HitResult.Great: return "Perfect";
                case HitResult.Ok: return "Good";
                case HitResult.Meh: return "OK";
                case HitResult.Miss: return "Miss";
            }
            return base.GetDisplayNameForHitResult(result);
        }

        public override StatisticItem[] CreateStatisticsForScore(ScoreInfo score, IBeatmap playableBeatmap)
        {
            return new[]
            {
                new StatisticItem("Accuracy", () => new osu.Game.Graphics.Sprites.OsuSpriteText { Text = $"{score.Accuracy:P2}" }),
            };
        }

        public override IEnumerable<Drawable> CreateEditorSetupSections() => Array.Empty<Drawable>();

        public override bool EditorShowScrollSpeed => false;
    }
}
