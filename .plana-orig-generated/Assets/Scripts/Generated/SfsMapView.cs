using UnityEngine;

/// <summary>
/// The puzzle map: four garden locations, three stages each, and what it costs to open the
/// next one.
///
/// A node is a KEY only when it can really be played. A stage waiting on the one before it,
/// or on a star count the garden has not reached, is a drained plate with no handler at all
/// - a state read-out rather than a control that answers nothing when it is pressed. The
/// requirement is written on it, so a locked node says what to do about it.
/// </summary>
public sealed class SfsMapView : MonoBehaviour
{
    private static float BandHeight { get; } = 445f;

    private static float NodeSize { get; } = 200f;

    private static float NodeStep { get; } = 300f;

    private void OnEnable()
    {
        this.BuildShell();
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
        SfsWidgets.SheetHead(frame, SfsConfig.PuzzleMap, () => this.OnMenu());
        for (int garden = 0; garden < SfsStages.GardenCount; garden++)
        {
            this.BuildBand(frame, garden);
        }

        SfsWidgets.TabRail(frame, 0, () => this.OnMap(), () => this.OnRecipes(),
                           () => this.OnGarden(), () => this.OnRules());
    }

    private void BuildBand(RectTransform frame, int garden)
    {
        float top = SfsConfig.SheetContentTop + garden * BandHeight;
        bool open = SfsStore.GardenOpen(garden);
        SfsWidgets.Note(frame, "Band" + garden.ToString(), SfsConfig.CanvasHalf, top + 46f, 1000f,
                        SfsStages.GardenName(garden), SfsConfig.HeadSize, SfsPalette.GrapeText);
        if (!open)
        {
            this.BuildLockedBand(frame, garden, top);
            return;
        }

        int cleared = 0;
        for (int i = 0; i < 3; i++)
        {
            int stage = SfsStages.FirstStageOf(garden) + i;
            if (SfsStore.StarsOf(stage) > 0)
            {
                cleared = cleared + 1;
            }

            this.BuildNode(frame, stage, SfsConfig.CanvasHalf + (i - 1) * NodeStep, top + 210f);
        }

        if (cleared > 0)
        {
            return;
        }

        SfsWidgets.Note(frame, "BandEmpty" + garden.ToString(), SfsConfig.CanvasHalf, top + 372f,
                        1000f, SfsConfig.MapEmpty, SfsConfig.CaptionSize, SfsPalette.Slate);
    }

    private void BuildLockedBand(RectTransform frame, int garden, float top)
    {
        RectTransform plate = SfsUi.At(frame, "Locked" + garden.ToString(), SfsConfig.CanvasHalf,
                                       top + 210f, 940f, 220f);
        SfsUi.Plate(plate, Slice(), SfsPalette.Locked, SfsConfig.SheetRadius);
        SfsUi.Caption(plate, Font(),
                      SfsText.Lines("NEEDS " + SfsStages.GardenStars(garden).ToString() + " STARS",
                                    SfsText.OutOf(SfsStore.TotalStars(), SfsStages.GardenStars(garden)) + " SO FAR"),
                      SfsConfig.BodySize, SfsPalette.Slate, 880f, 180f);
    }

    /// <summary>One stage node. The number is the stage, the row of stars under it is the
    /// best result so far, and the plate is only a key when the stage can be opened.</summary>
    private void BuildNode(RectTransform frame, int stage, float centreX, float centreY)
    {
        int stars = SfsStore.StarsOf(stage);
        bool open = SfsStore.StageOpen(stage);
        if (!open)
        {
            RectTransform dead = SfsWidgets.DeadKey(frame, "Node" + stage.ToString(), centreX, centreY,
                                                    NodeSize, NodeSize, "");
            SfsWidgets.LocalNote(dead, "NodeLock" + stage.ToString(), 0f, 0f, NodeSize - 30f,
                                 SfsText.Lines(stage.ToString(), "LOCKED"),
                                 SfsConfig.BodySize, SfsPalette.Slate);
            return;
        }

        Color face = SfsPalette.Sugar;
        if (stars > 0)
        {
            face = SfsPalette.Tint;
        }

        int captured = stage;
        SfsUi.Shadow(frame, "NodeShadow" + stage.ToString(), centreX, centreY, NodeSize, NodeSize,
                     Slice(), SfsConfig.SheetRadius);
        RectTransform rect = SfsUi.At(frame, "Node" + stage.ToString(), centreX, centreY, NodeSize, NodeSize);
        RectTransform body = SfsUi.Surface(rect, Slice(), face, SfsConfig.SheetRadius,
                                           SfsPalette.Edge, SfsConfig.RimWidth);
        SfsUi.TopGloss(body, SfsPalette.WithAlpha(Color.white, 0.6f), 12f);
        SfsWidgets.LocalNote(body, "NodeNumber" + stage.ToString(), 0f, -26f, NodeSize - 40f,
                             stage.ToString(), SfsConfig.ValueSize, SfsPalette.Plum);
        SfsWidgets.LocalStarRow(body, "NodeStar" + stage.ToString(), 0f, 50f, 36f, 48f, stars);
        UnityEngine.UI.Button button = SfsUi.Press(rect);
        button.onClick.AddListener(() => this.OnStage(captured));
        SfsPointerRouter router = SfsPointerRouter.Instance;
        if (router != null)
        {
            router.Register(rect, button, SfsWidgets.LayerScreen);
        }
    }

    private static Sprite Slice()
    {
        SfsArt art = SfsArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Slice;
    }

    private static TMPro.TMP_FontAsset Font()
    {
        SfsArt art = SfsArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Font;
    }

    private void OnStage(int stage)
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenGame(stage);
        }
    }

    private void OnMenu()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
    }

    private void OnMap()
    {
    }

    private void OnRecipes()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenRecipes();
        }
    }

    private void OnGarden()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenGarden();
        }
    }

    private void OnRules()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenRules();
        }
    }
}
