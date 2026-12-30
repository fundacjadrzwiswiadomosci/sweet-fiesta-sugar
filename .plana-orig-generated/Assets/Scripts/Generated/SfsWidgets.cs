using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The parts every screen of this garden is assembled from: keys, sheets, cards, chips,
/// meters, stars, empty states and the header each sheet opens with.
///
/// Keeping them here is what makes the app read as one thing. A card in the recipe book and
/// a card in the garden are the same object with different words in it, and a change to the
/// corner radius or the clay shadow moves every screen at once.
///
/// This is a LIGHT palette, which decides one thing about every widget here: a caption
/// never sits on a saturated plate. The primary key is candy pink and carries an inner
/// sugar plate for its words; every other surface is already pale enough for ink. The whole
/// app shares one font material with one near-white outline, so a light caption anywhere
/// would be a smudge.
///
/// Registration with the pointer router happens INSIDE the key calls. A key a view forgot
/// to register would look perfect in a screenshot and do nothing at all, so there is no way
/// to build one without it.
/// </summary>
public static class SfsWidgets
{
    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public static int LayerScreen { get; } = 0;

    public static int LayerCard { get; } = 10;

    private static Sprite Slice()
    {
        SfsArt art = SfsArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Slice;
    }

    private static TMP_FontAsset Font()
    {
        SfsArt art = SfsArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Font;
    }

    private static void Wire(RectTransform rect, Button button, int layer)
    {
        SfsPointerRouter router = SfsPointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.Register(rect, button, layer);
    }

    // -- screens ---------------------------------------------------------------

    /// <summary>The backdrop plus wash every screen opens on. The wash is what makes the
    /// brand card, the hub and the tray read as three different frames even though two of
    /// them share one picture of the same garden.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
        RectTransform back = SfsUi.Stretch(parent, "Backdrop", 0f);
        SfsUi.Backdrop(back, backdrop, Color.white);
        RectTransform tint = SfsUi.Stretch(parent, "Wash", 0f);
        SfsUi.Fill(tint, wash);
        return SfsUi.Frame(parent);
    }

    /// <summary>The dim behind a modal card, with a catcher registered on the card layer so
    /// a stray tap outside the card reaches nothing underneath. It has no handler of its
    /// own: a mis-tap does nothing rather than closing the card by accident.</summary>
    public static RectTransform Scrim(Transform parent)
    {
        RectTransform rect = SfsUi.Stretch(parent, "Scrim", 0f);
        SfsUi.Fill(rect, SfsPalette.WithAlpha(SfsPalette.Dusk, 0.62f));
        Button catcher = SfsUi.Press(rect);
        catcher.onClick.AddListener(() => Ignore());
        Wire(rect, catcher, LayerCard);
        return SfsUi.Frame(parent);
    }

    private static void Ignore()
    {
    }

    /// <summary>The header board every sheet opens with. It runs the full width so it sits
    /// under the status bar, and its content starts low enough to clear it.</summary>
    public static void HeaderBoard(Transform parent, string title)
    {
        RectTransform bar = SfsUi.At(parent, "HeaderBoard", SfsConfig.CanvasHalf,
                                     SfsConfig.SheetHeadHeight * 0.5f,
                                     SfsConfig.CanvasWidth, SfsConfig.SheetHeadHeight);
        SfsUi.Plate(bar, Slice(), SfsPalette.WithAlpha(SfsPalette.Sugar, 0.96f), 2f);
        SfsUi.BottomRule(bar, SfsPalette.WithAlpha(SfsPalette.Pink, 0.55f), 6f);
        RectTransform caption = SfsUi.At(parent, "HeaderTitle", SfsConfig.SheetTitleX,
                                         SfsConfig.SheetHeadY, SfsConfig.SheetTitleWidth, 96f);
        SfsUi.Label(caption, Font(), title, SfsConfig.TitleSize, SfsPalette.Plum);
    }

    /// <summary>The sheet header plus its own way back to the hub, which every meta screen
    /// needs and none of them may be without.</summary>
    public static void SheetHead(Transform parent, string title, System.Action onBack)
    {
        HeaderBoard(parent, title);
        Key(parent, "BackKey", SfsConfig.SheetBackX, SfsConfig.SheetHeadY,
            SfsConfig.SheetBackWidth, SfsConfig.SheetBackHeight, SfsConfig.Menu,
            SfsPalette.Tint, SfsPalette.Ink, LayerScreen, onBack);
    }

    // -- keys ------------------------------------------------------------------

    /// <summary>
    /// The primary key of a screen: a puffy candy plate with the caption stamped on an
    /// inner sugar tablet.
    ///
    /// The tablet is not decoration. One shared font material means one outline for the
    /// whole app, and this palette's outline is near white, so every caption is dark - and
    /// dark ink on saturated pink measures below the contrast floor. The tablet gives the
    /// words a pale surface of their own without taking the pink off the screen.
    /// </summary>
    public static Button Slab(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string caption, string sub,
                              Color face, int layer, System.Action action)
    {
        SfsArt art = SfsArt.Instance;
        SfsUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), SfsConfig.KeyRadius);
        RectTransform rect = SfsUi.At(parent, name, centreX, centreY, width, height);
        SfsUi.Plate(rect, Slice(), face, SfsConfig.KeyRadius);
        RectTransform plate = SfsUi.Local(rect, "Face", 0f, 0f, width, height);
        SfsUi.Nine(plate, art == null ? null : art.KeyFace, SfsPalette.WithAlpha(Color.white, 0.4f));
        SfsUi.TopGloss(rect, SfsPalette.WithAlpha(Color.white, 0.5f), 18f);
        bool twoLines = sub.Length > 0;
        float tabletHeight = height * 0.46f;
        float captionDrop = 0f;
        if (twoLines)
        {
            tabletHeight = height * 0.4f;
            captionDrop = -height * 0.1f;
        }

        RectTransform tablet = SfsUi.Local(rect, "Tablet", 0f, captionDrop, width - 110f, tabletHeight);
        SfsUi.Plate(tablet, Slice(), SfsPalette.Sugar, SfsConfig.ChipRadius);
        SfsUi.Caption(tablet, Font(), caption, SfsConfig.HeroSize, SfsPalette.Plum,
                      width - 150f, tabletHeight - 22f);
        if (twoLines)
        {
            RectTransform under = SfsUi.Local(rect, "Sub", 0f, height * 0.28f, width - 150f, 64f);
            SfsUi.Plate(under, Slice(), SfsPalette.WithAlpha(SfsPalette.Sugar, 0.92f), 26f);
            SfsUi.Caption(under, Font(), sub, SfsConfig.BodySize, SfsPalette.Slate, width - 190f, 50f);
        }

        Button button = SfsUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A secondary key cut from the engine plate: the shape every route, footer
    /// and in-card control uses. Its face is already pale, so the caption sits straight on
    /// it.</summary>
    public static Button Key(Transform parent, string name, float centreX, float centreY,
                             float width, float height, string caption, Color face, Color ink,
                             int layer, System.Action action)
    {
        SfsUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), SfsConfig.KeyRadius);
        RectTransform rect = SfsUi.At(parent, name, centreX, centreY, width, height);
        SfsUi.Surface(rect, Slice(), face, SfsConfig.KeyRadius, SfsPalette.Edge, SfsConfig.RimWidth);
        SfsUi.TopGloss(rect, SfsPalette.WithAlpha(Color.white, 0.55f), 14f);
        SfsUi.Caption(rect, Font(), caption, SfsConfig.HeadSize, ink, width - 44f, height - 36f);
        Button button = SfsUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A key placed relative to the CENTRE of its parent - what a key living
    /// inside a card needs, because a card body is a stretched rect whose top-left corner
    /// is not where anything is measured from.</summary>
    public static Button LocalKey(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, string caption, Color face, Color ink,
                                  int layer, System.Action action)
    {
        SfsUi.LocalShadow(parent, name + "Shadow", offsetX, offsetDown, width, height, Slice(), SfsConfig.KeyRadius);
        RectTransform rect = SfsUi.Local(parent, name, offsetX, offsetDown, width, height);
        SfsUi.Surface(rect, Slice(), face, SfsConfig.KeyRadius, SfsPalette.Edge, 4f);
        SfsUi.TopGloss(rect, SfsPalette.WithAlpha(Color.white, 0.55f), 12f);
        SfsUi.Caption(rect, Font(), caption, SfsConfig.HeadSize, ink, width - 40f, height - 32f);
        Button button = SfsUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>A key whose cost cannot be paid: the same shape, drained, and with NO
    /// handler at all - a state read-out, not a control that does nothing. Returns the rect
    /// so the owner can keep writing a counter into it.</summary>
    public static RectTransform DeadKey(Transform parent, string name, float centreX, float centreY,
                                        float width, float height, string caption)
    {
        RectTransform rect = SfsUi.At(parent, name, centreX, centreY, width, height);
        SfsUi.Surface(rect, Slice(), SfsPalette.Locked, SfsConfig.KeyRadius,
                      SfsPalette.WithAlpha(SfsPalette.Locked, 0.8f), 4f);
        SfsUi.Caption(rect, Font(), caption, SfsConfig.HeadSize,
                      SfsPalette.WithAlpha(SfsPalette.Slate, 0.9f), width - 44f, height - 36f);
        return rect;
    }

    /// <summary>A key wearing the drawn round face with a glyph on it: the two navigation
    /// pills of the board header. The glyph IS the meaning, so a word underneath says it as
    /// well and the review walker has something to read.</summary>
    public static Button GlyphKey(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, Sprite glyph, string caption,
                                  int layer, System.Action action)
    {
        SfsArt art = SfsArt.Instance;
        SfsUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), SfsConfig.KeyRadius);
        RectTransform rect = SfsUi.At(parent, name, centreX, centreY, width, height);
        SfsUi.Surface(rect, Slice(), SfsPalette.Tint, SfsConfig.KeyRadius, SfsPalette.Edge, SfsConfig.RimWidth);
        RectTransform disc = SfsUi.Local(rect, "Disc", 0f, 0f, width - 18f, height - 18f);
        SfsUi.Picture(disc, art == null ? null : art.RoundFace, SfsPalette.WithAlpha(Color.white, 0.85f));
        RectTransform mark = SfsUi.Local(rect, "Glyph", 0f, -height * 0.1f, height * 0.44f, height * 0.44f);
        SfsUi.Picture(mark, glyph, Color.white);
        RectTransform word = SfsUi.Local(rect, "Word", 0f, height * 0.3f, width - 20f, height * 0.26f);
        SfsUi.Label(word, Font(), caption, SfsConfig.CaptionSize, SfsPalette.Slate);
        Button button = SfsUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return button;
    }

    /// <summary>
    /// A destination tile on the hub. The accent runs along the TOP of the tile rather than
    /// down its side on purpose: an indicator in the same horizontal band as a caption eats
    /// the first letters of it, and a top rule cannot.
    /// </summary>
    public static Button Tile(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string caption, string sub,
                              Color accent, bool dot, System.Action action)
    {
        SfsUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), SfsConfig.SheetRadius);
        RectTransform rect = SfsUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = SfsUi.Surface(rect, Slice(), SfsPalette.Surface, SfsConfig.SheetRadius,
                                           SfsPalette.Edge, SfsConfig.RimWidth);
        RectTransform rule = SfsUi.Local(body, "Accent", 0f, -height * 0.5f + 34f, width - 96f, 12f);
        SfsUi.Plate(rule, Slice(), accent, 6f);
        bool twoLines = sub.Length > 0;
        float captionDrop = 0f;
        if (twoLines)
        {
            captionDrop = -16f;
        }

        RectTransform words = SfsUi.Local(body, "Title", 0f, captionDrop, width - 60f, height * 0.34f);
        SfsUi.Label(words, Font(), caption, SfsConfig.HeadSize, SfsPalette.Ink);
        if (twoLines)
        {
            RectTransform note = SfsUi.Local(body, "Sub", 0f, height * 0.24f, width - 60f, height * 0.24f);
            SfsUi.Label(note, Font(), sub, SfsConfig.CaptionSize, SfsPalette.Slate);
        }

        if (dot)
        {
            RectTransform badge = SfsUi.Local(body, "Dot", width * 0.5f - 46f, -height * 0.5f + 48f, 30f, 30f);
            SfsUi.Plate(badge, Slice(), SfsPalette.Pink, 15f);
        }

        Button button = SfsUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, LayerScreen);
        return button;
    }

    // -- surfaces ---------------------------------------------------------------

    /// <summary>A sheet: the clay plate a block of content sits on. Returns the BODY.</summary>
    public static RectTransform Sheet(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, float alpha)
    {
        SfsUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), SfsConfig.SheetRadius);
        RectTransform rect = SfsUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = SfsUi.Surface(rect, Slice(), SfsPalette.WithAlpha(SfsPalette.Surface, alpha),
                                           SfsConfig.SheetRadius, SfsPalette.Edge, 4f);
        SfsUi.TopGloss(body, SfsPalette.WithAlpha(SfsPalette.Tint, 0.85f), 16f);
        return body;
    }

    /// <summary>A chip: the small plate a figure and its label sit on. Returns the value
    /// label so the owner can keep writing into it.</summary>
    public static TextMeshProUGUI Chip(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string value, string label, Color tint)
    {
        RectTransform rect = SfsUi.At(parent, name, centreX, centreY, width, height);
        SfsUi.Plate(rect, Slice(), SfsPalette.Sugar, SfsConfig.ChipRadius);
        RectTransform rule = SfsUi.Local(rect, "Accent", 0f, -height * 0.5f + 18f, width - 48f, 10f);
        SfsUi.Plate(rule, Slice(), tint, 5f);
        RectTransform valueRect = SfsUi.Local(rect, "Value", 0f, -height * 0.1f, width - 36f, height * 0.44f);
        TextMeshProUGUI figure = SfsUi.Label(valueRect, Font(), value, SfsConfig.ValueSize, tint);
        RectTransform labelRect = SfsUi.Local(rect, "Label", 0f, height * 0.3f, width - 30f, height * 0.26f);
        SfsUi.Label(labelRect, Font(), label, SfsConfig.CaptionSize, SfsPalette.Slate);
        return figure;
    }

    /// <summary>A chip laid out inside a card, measured from the card's centre.</summary>
    public static TextMeshProUGUI LocalChip(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, float height, string value, string label, Color tint)
    {
        RectTransform rect = SfsUi.Local(parent, name, offsetX, offsetDown, width, height);
        SfsUi.Plate(rect, Slice(), SfsPalette.Alt, SfsConfig.ChipRadius);
        RectTransform valueRect = SfsUi.Local(rect, "Value", 0f, -height * 0.12f, width - 24f, height * 0.46f);
        TextMeshProUGUI figure = SfsUi.Label(valueRect, Font(), value, SfsConfig.ValueSize, tint);
        RectTransform labelRect = SfsUi.Local(rect, "Label", 0f, height * 0.3f, width - 20f, height * 0.26f);
        SfsUi.Label(labelRect, Font(), label, SfsConfig.CaptionSize, SfsPalette.Slate);
        return figure;
    }

    /// <summary>A progress rail. Returns the fill so the owner can keep driving it.</summary>
    public static Image Rail(Transform parent, string name, float centreX, float centreY,
                             float width, float height, float share, Color tint)
    {
        RectTransform track = SfsUi.At(parent, name, centreX, centreY, width, height);
        Image fill = SfsUi.Meter(track, Slice(), SfsPalette.Alt, tint, height * 0.5f, 5f);
        SfsUi.SetMeter(fill, share);
        return fill;
    }

    public static Image LocalRail(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, float share, Color tint)
    {
        RectTransform track = SfsUi.Local(parent, name, offsetX, offsetDown, width, height);
        Image fill = SfsUi.Meter(track, Slice(), SfsPalette.Alt, tint, height * 0.5f, 5f);
        SfsUi.SetMeter(fill, share);
        return fill;
    }

    /// <summary>A row of up to three stars, lit for the ones earned and pale for the rest,
    /// so a card says the result at a glance and in the same shape everywhere.</summary>
    public static void StarRow(Transform parent, string name, float centreX, float centreY,
                               float size, float step, int earned)
    {
        for (int i = 0; i < 3; i++)
        {
            Color tint = SfsPalette.Locked;
            if (i < earned)
            {
                tint = SfsPalette.Amber;
            }

            SfsUi.Star(parent, name + i.ToString(), centreX + (i - 1) * step, centreY, size, Slice(), tint);
        }
    }

    public static void LocalStarRow(Transform parent, string name, float offsetX, float offsetDown,
                                    float size, float step, int earned)
    {
        for (int i = 0; i < 3; i++)
        {
            Color tint = SfsPalette.Locked;
            if (i < earned)
            {
                tint = SfsPalette.Amber;
            }

            RectTransform flat = SfsUi.Local(parent, name + i.ToString(), offsetX + (i - 1) * step, offsetDown, size, size);
            SfsUi.Plate(flat, Slice(), tint, size * 0.22f);
            RectTransform tilt = SfsUi.Local(parent, name + i.ToString() + "Tilt", offsetX + (i - 1) * step,
                                             offsetDown, size * 0.78f, size * 0.78f);
            tilt.localRotation = Quaternion.Euler(0f, 0f, 45f);
            SfsUi.Plate(tilt, Slice(), tint, size * 0.18f);
        }
    }

    /// <summary>A caption with nothing under it, centred where the content would have been.
    /// Every list in this app that can come back empty says so in its own words rather than
    /// leaving a blank sheet.</summary>
    public static void EmptyState(Transform parent, float centreY, string message)
    {
        RectTransform rect = SfsUi.At(parent, "Empty", SfsConfig.CanvasHalf, centreY, 900f, 200f);
        SfsUi.Plate(rect, Slice(), SfsPalette.WithAlpha(SfsPalette.Sugar, 0.95f), SfsConfig.CardRadius);
        SfsUi.Caption(rect, Font(), message, SfsConfig.BodySize, SfsPalette.Slate, 840f, 170f);
    }

    /// <summary>A line of quiet copy: hints, footers, the rule under a card title.</summary>
    public static TextMeshProUGUI Note(Transform parent, string name, float centreX, float centreY,
                                       float width, string text, float size, Color colour)
    {
        RectTransform rect = SfsUi.At(parent, name, centreX, centreY, width, size * 2.4f);
        return SfsUi.Label(rect, Font(), text, size, colour);
    }

    public static TextMeshProUGUI LocalNote(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, string text, float size, Color colour)
    {
        RectTransform rect = SfsUi.Local(parent, name, offsetX, offsetDown, width, size * 2.4f);
        return SfsUi.Label(rect, Font(), text, size, colour);
    }

    /// <summary>A pale pill behind a line of text, so a hint laid over a picture still
    /// reads. The caption is a LATER sibling than the plate, so it draws on top.</summary>
    public static TextMeshProUGUI Pill(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string text, float size, Color colour)
    {
        RectTransform rect = SfsUi.At(parent, name, centreX, centreY, width, height);
        SfsUi.Plate(rect, Slice(), SfsPalette.WithAlpha(SfsPalette.Sugar, 0.95f), height * 0.5f);
        return SfsUi.Caption(rect, Font(), text, size, colour, width - 44f, height - 22f);
    }

    // -- the tab rail -----------------------------------------------------------

    /// <summary>
    /// The rail along the foot of every meta sheet. Four tabs, so the map, the recipe book,
    /// the garden and the rules are each one press from each other as well as from the hub -
    /// which is what stops a review album from being the same hub frame four times. The tab
    /// for the sheet you are already on is lit and has no handler.
    /// </summary>
    public static void TabRail(Transform parent, int active, System.Action onMap,
                               System.Action onRecipes, System.Action onGarden, System.Action onRules)
    {
        RectTransform plate = SfsUi.At(parent, "RailPlate", SfsConfig.CanvasHalf, SfsConfig.RailY,
                                       SfsConfig.CanvasWidth, SfsConfig.RailTabHeight + 44f);
        SfsUi.Plate(plate, Slice(), SfsPalette.WithAlpha(SfsPalette.Sugar, 0.96f), 2f);
        Tab(parent, 0, active, SfsConfig.PuzzleMap, onMap);
        Tab(parent, 1, active, SfsConfig.RecipeBook, onRecipes);
        Tab(parent, 2, active, SfsConfig.Collection, onGarden);
        Tab(parent, 3, active, SfsConfig.HowToPlay, onRules);
    }

    private static void Tab(Transform parent, int index, int active, string caption, System.Action action)
    {
        float x = SfsConfig.RailTabX(index);
        if (index == active)
        {
            RectTransform rect = SfsUi.At(parent, "Tab" + index.ToString(), x, SfsConfig.RailY,
                                          SfsConfig.RailTabWidth, SfsConfig.RailTabHeight);
            SfsUi.Surface(rect, Slice(), SfsPalette.Tint, SfsConfig.KeyRadius, SfsPalette.Pink, 5f);
            SfsUi.Caption(rect, Font(), caption, SfsConfig.CaptionSize, SfsPalette.Berry,
                          SfsConfig.RailTabWidth - 28f, SfsConfig.RailTabHeight - 34f);
            return;
        }

        Key(parent, "Tab" + index.ToString(), x, SfsConfig.RailY,
            SfsConfig.RailTabWidth, SfsConfig.RailTabHeight, caption,
            SfsPalette.Sugar, SfsPalette.Ink, LayerScreen, action);
    }
}
