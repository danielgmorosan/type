using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Rulesets.UI;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Typing.UI
{
    public partial class TypingPlayfield : Playfield
    {
        private const int lane_height = 100;
        private const int num_lanes = 4;
        private const float judgment_line_position = 0.15f; // 15% from left
        
        private Container laneContainer = null!;
        private Box judgmentLine = null!;

        [BackgroundDependencyLoader]
        private void load()
        {
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;
            RelativeSizeAxes = Axes.Both;
            
            AddInternal(new Container
            {
                RelativeSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Children = new Drawable[]
                {
                    // Lane backgrounds
                    laneContainer = new Container
                    {
                        RelativeSizeAxes = Axes.Both,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        Children = new Drawable[]
                        {
                            // Lane separators
                            new FillFlowContainer
                            {
                                RelativeSizeAxes = Axes.Both,
                                Direction = FillDirection.Vertical,
                                Spacing = new Vector2(0, 2),
                                Children = new Drawable[]
                                {
                                    createLane(0),
                                    createLane(1),
                                    createLane(2),
                                    createLane(3),
                                }
                            }
                        }
                    },
                    // Judgment line (where letters should be typed)
                    judgmentLine = new Box
                    {
                        RelativeSizeAxes = Axes.Y,
                        Width = 4,
                        RelativePositionAxes = Axes.X,
                        X = judgment_line_position,
                        Colour = Color4.Yellow,
                        Alpha = 0.8f,
                        Anchor = Anchor.TopLeft,
                        Origin = Anchor.Centre,
                    }
                }
            });
            
            // Hit objects will appear on the right and scroll left
            HitObjectContainer.RelativeSizeAxes = Axes.Both;
        }
        
        private Drawable createLane(int index)
        {
            return new Container
            {
                RelativeSizeAxes = Axes.X,
                Height = lane_height,
                Children = new Drawable[]
                {
                    new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = index % 2 == 0 ? new Color4(20, 20, 30, 200) : new Color4(30, 30, 40, 200),
                    },
                    new Box
                    {
                        RelativeSizeAxes = Axes.X,
                        Height = 2,
                        Colour = Color4.White,
                        Alpha = 0.2f,
                        Anchor = Anchor.BottomLeft,
                        Origin = Anchor.BottomLeft,
                    }
                }
            };
        }
        
        public static float GetLaneY(int lane)
        {
            return lane * (lane_height + 2) + lane_height / 2f;
        }
        
        public static float JudgmentLineX => judgment_line_position;
    }
}
