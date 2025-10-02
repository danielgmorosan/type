using System.Globalization;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Typing.Objects;
using osu.Game.Rulesets.Typing.UI;
using osuTK;
using osuTK.Graphics;
using osuTK.Input;

namespace osu.Game.Rulesets.Typing.Objects.Drawables
{
    public partial class DrawableTypingHitObject : DrawableHitObject<TypingHitObject>
    {
        private const float time_preempt = 1500f; // How early the letter appears (ms)
        private const float time_fadein = 400f;
        
        private readonly Circle circle;
        private readonly OsuSpriteText letterText;
        private readonly Container glowContainer;

        public DrawableTypingHitObject(TypingHitObject hitObject) : base(hitObject)
        {
            Size = new Vector2(70);
            Origin = Anchor.Centre;
            Anchor = Anchor.CentreLeft;
            
            // Position will be set based on time in Update
            RelativePositionAxes = Axes.X;
            Y = TypingPlayfield.GetLaneY(hitObject.Lane);
            
            AddInternal(glowContainer = new Container
            {
                RelativeSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Child = circle = new Circle
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = getColorForLetter(hitObject.Character),
                }
            });
            
            AddInternal(letterText = new OsuSpriteText
            {
                Text = hitObject.Character.ToString(),
                Font = new FontUsage(size: 45, weight: "Bold"),
                Colour = Color4.White,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
            });
        }

        protected override void OnApply()
        {
            base.OnApply();
            AccentColour.BindValueChanged(colour =>
            {
                circle.Colour = getColorForLetter(HitObject.Character);
            }, true);
        }

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
            if (!userTriggered)
            {
                if (timeOffset >= 0)
                {
                    // Missed
                    ApplyResult(static (r, hitObject) => r.Type = HitResult.Miss, HitObject);
                }
                return;
            }

            var result = HitResult.Great;
            
            if (timeOffset > 100)
                result = HitResult.Meh;
            else if (timeOffset > 50)
                result = HitResult.Ok;

            ApplyResult((r, resultType) => r.Type = resultType, result);
        }

        protected override void UpdateHitStateTransforms(ArmedState state)
        {
            base.UpdateHitStateTransforms(state);

            switch (state)
            {
                case ArmedState.Hit:
                    this.ScaleTo(1.3f, 100, Easing.OutQuint)
                        .Then()
                        .ScaleTo(0.8f, 100, Easing.InQuint)
                        .FadeOut(200);
                    glowContainer.FlashColour(Color4.White, 200);
                    break;

                case ArmedState.Miss:
                    this.ScaleTo(0.6f, 200, Easing.InQuint);
                    circle.FadeColour(Color4.Gray, 100);
                    letterText.FadeOut(100);
                    break;
            }
        }

        protected override void Update()
        {
            base.Update();
            
            // Calculate position based on time
            double timeUntilHit = HitObject.StartTime - Time.Current;
            
            // Move from right (X=1) to judgment line based on time
            // At StartTime, should be at judgment line (15% = 0.15)
            // At StartTime - time_preempt, should be at right edge (X=1)
            
            if (timeUntilHit > time_preempt)
            {
                X = 1.1f; // Off screen
                Alpha = 0;
            }
            else if (timeUntilHit > 0)
            {
                float progress = (float)(1 - timeUntilHit / time_preempt);
                X = 1.0f - progress * (1.0f - TypingPlayfield.JudgmentLineX);
                
                // Fade in
                if (timeUntilHit > time_preempt - time_fadein)
                {
                    Alpha = (float)(1 - (timeUntilHit - (time_preempt - time_fadein)) / time_fadein);
                }
                else
                {
                    Alpha = 1;
                }
            }
            else
            {
                // Past hit time, continue scrolling left
                float progress = (float)(1 + (-timeUntilHit / time_preempt));
                X = 1.0f - progress * (1.0f - TypingPlayfield.JudgmentLineX);
            }
        }

        public bool OnPressed(Key key)
        {
            if (Judged || Time.Current < HitObject.StartTime - 200)
                return false;

            char pressedChar = key.ToString().ToUpper(CultureInfo.InvariantCulture)[0];
            
            if (pressedChar == HitObject.Character)
            {
                UpdateResult(true);
                return true;
            }

            return false;
        }

        private Color4 getColorForLetter(char letter)
        {
            // Color based on letter for visual variety
            int index = letter - 'A';
            var colors = new[]
            {
                new Color4(100, 200, 255, 255), // Cyan
                new Color4(255, 150, 100, 255), // Orange
                new Color4(200, 100, 255, 255), // Purple
                new Color4(100, 255, 150, 255), // Green
                new Color4(255, 200, 100, 255), // Yellow
                new Color4(255, 100, 150, 255), // Pink
            };
            return colors[index % colors.Length];
        }
    }
}
