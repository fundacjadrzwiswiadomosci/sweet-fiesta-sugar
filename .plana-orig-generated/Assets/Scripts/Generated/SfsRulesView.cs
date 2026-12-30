using UnityEngine;

/// <summary>
/// How to play: four cards that name the gesture and what it does, with a way straight
/// into a tray at the foot of the page.
///
/// The game entry lives HERE rather than only on the hub for two reasons. A player who has
/// just read the rules should not have to walk back to use them; and the review walk can
/// then go hub, recipe book, rules, tray without photographing the hub twice - a repeated
/// frame is thrown away by the capture and costs the album a screen.
///
/// Opening this page is also what counts as having seen the tutorial, so the first PLAY on
/// a fresh garden comes here once and goes straight to the tray ever after.
/// </summary>
public sealed class SfsRulesView : MonoBehaviour
{
    private static float FirstCardY { get; } = 440f;

    private static float CardStep { get; } = 360f;

    private static float CardWidth { get; } = 1000f;

    private static float CardHeight { get; } = 320f;

    private static float StartKeyY { get; } = 1980f;

    private static string[] Steps { get; } = new string[]
    {
        "TAP A SWEET, THEN TAP ONE NEXT TO IT" ,
        "THREE IN A LINE CLEARS THEM",
        "MATCH ON AN AMBER CELL TO MELT SYRUP",
        "FINISH THE RECIPE BEFORE THE MOVES RUN OUT"
    };

    private static string[] Notes { get; } = new string[]
    {
        "A FLICK FROM ONE ONTO THE OTHER DOES THE SAME",
        "FOUR MAKES A FIZZ FUSE, FIVE A BLOSSOM",
        "TWO LAYERS OF SYRUP NEED TWO CLEARS",
        "SPARE MOVES BECOME BONUS POINTS AND STARS"
    };

    private void OnEnable()
    {
        this.BuildShell();
        this.MarkSeen();
        this.PlayEntry();
    }

    private void OnDisable()
    {
        this.StopAllCoroutines();
        this.Release();
    }

    private void Release()
    {
        SfsPointerRouter router = SfsPointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }
    }

    private void MarkSeen()
    {
        SfsStore.SetTutorialSeen(true);
    }

    private void PlayEntry()
    {
        this.StartCoroutine(SfsUi.SlideIn(this.transform as RectTransform,
                                          SfsUi.Group(this.gameObject), 36f, SfsConfig.FadeSeconds));
    }

    private void BuildShell()
    {
        this.Release();
        SfsUi.Clear(this.transform);
        SfsArt art = SfsArt.Instance;
        RectTransform root = this.transform as RectTransform;
        if (art == null || root == null)
        {
            return;
        }

        SfsStore.EnsureReady();
        RectTransform frame = SfsWidgets.Screen(root, art.BgMain,
                                                SfsPalette.WithAlpha(SfsPalette.Cream, 0.44f));
        SfsWidgets.SheetHead(frame, SfsConfig.HowToPlay, () => this.OnMenu());
        for (int step = 0; step < Steps.Length; step++)
        {
            this.BuildCard(frame, art, step);
        }

        SfsWidgets.Slab(frame, "StartKey", SfsConfig.CanvasHalf, StartKeyY, 700f, 170f,
                        SfsConfig.StartPlaying, "", SfsPalette.Pink,
                        SfsWidgets.LayerScreen, () => this.OnStart());
    }

    /// <summary>
    /// One rule. The number sits in its own gutter on the left and the words start to the
    /// right of it with a clear gap: a caption whose left edge slides under an indicator
    /// loses its first letters on the device, and the alignment inside its own box does
    /// nothing about that.
    /// </summary>
    private void BuildCard(RectTransform frame, SfsArt art, int step)
    {
        float y = FirstCardY + step * CardStep;
        RectTransform body = SfsWidgets.Sheet(frame, "Rule" + step.ToString(), SfsConfig.CanvasHalf,
                                              y, CardWidth, CardHeight, 0.97f);
        RectTransform badge = SfsUi.Local(body, "Badge", -CardWidth * 0.5f + 104f, -60f, 120f, 120f);
        SfsUi.Plate(badge, art.Slice, SfsPalette.Tint, 60f);
        SfsWidgets.LocalNote(badge, "Number", 0f, 0f, 100f, (step + 1).ToString(),
                             SfsConfig.ValueSize, SfsPalette.Berry);

        float textLeft = -CardWidth * 0.5f + 190f;
        float textWidth = CardWidth - 190f - 60f;
        SfsWidgets.LocalNote(body, "Step", textLeft + textWidth * 0.5f, -78f, textWidth,
                             Steps[step], SfsConfig.BodySize, SfsPalette.Plum);
        SfsWidgets.LocalNote(body, "Note", textLeft + textWidth * 0.5f, -14f, textWidth,
                             Notes[step], SfsConfig.CaptionSize, SfsPalette.Slate);
        this.BuildDiagram(body, art, step);
    }

    /// <summary>A three-sweet strip under each rule, so the page shows the thing it
    /// describes instead of only naming it.</summary>
    private void BuildDiagram(RectTransform body, SfsArt art, int step)
    {
        for (int i = 0; i < 3; i++)
        {
            int suit = (step + i) % SfsStages.SuitCount;
            if (step == 1)
            {
                suit = step % SfsStages.SuitCount;
            }

            float x = (i - 1) * 130f;
            RectTransform cell = SfsUi.Local(body, "Cell" + i.ToString(), x, CardHeight * 0.5f - 86f, 118f, 118f);
            SfsUi.Plate(cell, art.Slice, this.CellTint(step, i), SfsConfig.CellRadius);
            RectTransform piece = SfsUi.Local(cell, "Piece", 0f, 0f, 92f, 92f);
            SfsUi.Picture(piece, art.Suit(suit), Color.white);
        }
    }

    private Color CellTint(int step, int index)
    {
        if (step == 2)
        {
            return SfsPalette.Amber;
        }

        if (index % 2 == 0)
        {
            return SfsPalette.Surface;
        }

        return SfsPalette.Alt;
    }

    private void OnStart()
    {
        SfsApp app = SfsApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenGame(SfsStore.NextStage());
    }

    private void OnMenu()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
    }
}
