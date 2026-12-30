using UnityEngine;

/// <summary>
/// Settings: three options that change how the garden plays, and one that starts it over.
///
/// Every option here does something the player can see on the very next screen, and every
/// one of them is remembered across a force-stop. There is deliberately NO sound or music
/// control: this game ships without audio, so a speaker icon or a volume slider would be a
/// control that cannot change anything - a dead button dressed as a feature.
///
/// Resetting is the one destructive action in the app, so it asks first, on a card, and
/// says in words what it will and will not take.
/// </summary>
public sealed class SfsOptionsView : MonoBehaviour
{
    private static float FirstRowY { get; } = 430f;

    private static float RowStep { get; } = 220f;

    private static float RowWidth { get; } = 1000f;

    private static float RowHeight { get; } = 190f;

    private static float SwitchWidth { get; } = 230f;

    private static float SwitchHeight { get; } = 100f;

    private RectTransform _cardHost;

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
        SfsWidgets.SheetHead(frame, SfsConfig.Settings, () => this.OnMenu());
        this.BuildRow(frame, 0, "CLEAR SHAPES", "A PIP BADGE ON EVERY SWEET",
                      SfsStore.ClearShapes, () => this.ToggleShapes());
        this.BuildRow(frame, 1, "CALM MOTION", "SHORTER POPS, NO IDLE LOOPS",
                      SfsStore.CalmMotion, () => this.ToggleCalm());
        this.BuildRow(frame, 2, "TIMED RECIPES", "A TWO MINUTE CLOCK ON EVERY TRAY",
                      SfsStore.TimedRecipes, () => this.ToggleTimed());
        this.BuildReset(frame);
        this.BuildAbout(frame);
        this._cardHost = SfsUi.Stretch(frame, "CardHost", 0f);
    }

    /// <summary>One option: what it is, what it does, and a pill whose word and colour both
    /// say which way it is set.</summary>
    private void BuildRow(RectTransform frame, int index, string title, string blurb,
                          bool on, System.Action action)
    {
        float y = FirstRowY + index * RowStep;
        RectTransform body = SfsWidgets.Sheet(frame, "Option" + index.ToString(), SfsConfig.CanvasHalf,
                                              y, RowWidth, RowHeight, 0.97f);

        // Two columns that never share x-space: the words on the left, the switch in its
        // own gutter on the right.
        float textWidth = RowWidth - SwitchWidth - 150f;
        float textCentre = -RowWidth * 0.5f + 50f + textWidth * 0.5f;
        SfsWidgets.LocalNote(body, "Title", textCentre, -28f, textWidth, title,
                             SfsConfig.BodySize, SfsPalette.Plum);
        SfsWidgets.LocalNote(body, "Blurb", textCentre, 32f, textWidth, blurb,
                             SfsConfig.CaptionSize, SfsPalette.Slate);
        SfsUi.MoveLocal(this.PlaceSwitch(body, index, on, action), RowWidth * 0.5f - 140f, 0f);
    }

    /// <summary>The switch is built at the parent's centre and then moved into its gutter,
    /// so the one place its geometry is decided is the row builder above.</summary>
    private RectTransform PlaceSwitch(RectTransform body, int index, bool on, System.Action action)
    {
        RectTransform rect = SfsUi.Local(body, "SwitchSlot" + index.ToString(), 0f, 0f,
                                         SwitchWidth, SwitchHeight);
        Color face = SfsPalette.Locked;
        if (on)
        {
            face = SfsPalette.Mint;
        }

        SfsUi.Surface(rect, Slice(), face, SwitchHeight * 0.5f, SfsPalette.Edge, 4f);
        RectTransform knob = SfsUi.Local(rect, "Knob", (SwitchWidth * 0.5f - SwitchHeight * 0.5f) * Side(on),
                                         0f, SwitchHeight - 24f, SwitchHeight - 24f);
        SfsUi.Plate(knob, Slice(), SfsPalette.Sugar, (SwitchHeight - 24f) * 0.5f);
        RectTransform word = SfsUi.Local(rect, "State", -SwitchHeight * 0.42f * Side(on), 0f,
                                         SwitchWidth - SwitchHeight - 10f, SwitchHeight - 28f);
        SfsUi.Label(word, Font(), SfsText.Switch(on), SfsConfig.CaptionSize, SfsPalette.Ink);
        UnityEngine.UI.Button button = SfsUi.Press(rect);
        button.onClick.AddListener(() => action());
        SfsPointerRouter router = SfsPointerRouter.Instance;
        if (router != null)
        {
            router.Register(rect, button, SfsWidgets.LayerScreen);
        }

        return rect;
    }

    private float Side(bool on)
    {
        if (on)
        {
            return 1f;
        }

        return -1f;
    }

    private void BuildReset(RectTransform frame)
    {
        SfsWidgets.Key(frame, "ResetKey", SfsConfig.CanvasHalf, 1180f, 760f, 160f,
                       SfsConfig.ResetGarden, SfsPalette.Blush, SfsPalette.Plum,
                       SfsWidgets.LayerScreen, () => this.OnReset());
        SfsWidgets.Note(frame, "ResetNote", SfsConfig.CanvasHalf, 1310f, 960f,
                        "STARS, RECIPES AND GARDEN PIECES GO BACK TO THE START",
                        SfsConfig.CaptionSize, SfsPalette.Slate);
    }

    private void BuildAbout(RectTransform frame)
    {
        RectTransform body = SfsWidgets.Sheet(frame, "About", SfsConfig.CanvasHalf, 1680f,
                                              1000f, 420f, 0.96f);
        SfsWidgets.LocalNote(body, "AboutTitle", 0f, -140f, 920f, "ABOUT THIS GARDEN",
                             SfsConfig.HeadSize, SfsPalette.Plum);
        SfsWidgets.LocalNote(body, "AboutOne", 0f, -56f, 920f,
                             "EVERYTHING IS SAVED ON THIS DEVICE", SfsConfig.CaptionSize, SfsPalette.Slate);
        SfsWidgets.LocalNote(body, "AboutTwo", 0f, 10f, 920f,
                             "NO ACCOUNT, NO NETWORK, NO ADVERTS", SfsConfig.CaptionSize, SfsPalette.Slate);
        SfsWidgets.LocalNote(body, "AboutThree", 0f, 76f, 920f,
                             "STARS AND DECOR ONLY - NOTHING TO BUY", SfsConfig.CaptionSize, SfsPalette.Slate);
        SfsWidgets.LocalNote(body, "AboutFour", 0f, 142f, 920f,
                             "AGE 3 AND UP", SfsConfig.CaptionSize, SfsPalette.Slate);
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

    // -- the options themselves -------------------------------------------------

    private void ToggleShapes()
    {
        SfsStore.SetClearShapes(!SfsStore.ClearShapes);
        this.BuildShell();
    }

    private void ToggleCalm()
    {
        SfsStore.SetCalmMotion(!SfsStore.CalmMotion);
        this.BuildShell();
    }

    private void ToggleTimed()
    {
        SfsStore.SetTimedRecipes(!SfsStore.TimedRecipes);
        this.BuildShell();
    }

    private void OnReset()
    {
        SfsUi.Clear(this._cardHost);
        SfsModal.Build(this._cardHost, SfsPalette.Grape, -1, "START THE GARDEN OVER",
                       SfsText.Lines("STARS, RECIPES, GARDEN PIECES AND",
                                     "THE BASKET GO BACK TO THE START"),
                       "YOUR THREE OPTIONS ARE KEPT",
                       SfsConfig.Confirm, () => this.OnConfirmReset(),
                       SfsConfig.Cancel, () => this.OnCancelReset(),
                       "", () => this.OnCancelReset(),
                       "", () => this.OnCancelReset());
    }

    private void OnConfirmReset()
    {
        SfsStore.ResetGarden();
        this.BuildShell();
    }

    private void OnCancelReset()
    {
        SfsUi.Clear(this._cardHost);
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
