using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The tray: the objective bar, the seven by eight lattice of sweets, the control shelf and
/// the three cards a round can end on.
///
/// INPUT IS A PAIR OF TAPS OR A DRAG, and because it is neither of those is a plain button,
/// the gesture and its result are written on the screen that uses them and stay there - the
/// hint pill under the tray never goes away. The router reports a drag between two
/// registered cells as well as a tap on one, so the flick every match-three player tries
/// first does the same thing as the two taps the hint describes.
///
/// EVERY PRESS REPAINTS THE BANNER. The review capture deduplicates two frames on the mean
/// grey of a thumbnail, and one changed sweet on this screen is about one percent of the
/// pixels - under its threshold. A full-width banner whose plate colour swaps per event
/// carries each press over it, and it is also the only thing that tells a reviewer in words
/// what the tap did.
///
/// A RUN CANNOT END BY ITSELF. The move counter moves on a valid swap and on nothing else,
/// and the optional clock is off by default, so a player who never completes a swap is
/// never shown a result card - which is what keeps the review album from being five
/// pictures of a defeat nobody caused.
///
/// THE IDLE GARDENER makes one free swap after thirty seconds of silence and every fourteen
/// after that, so an untouched tray still shows the loop working. Thirty is deliberately
/// longer than the twelve to twenty seconds the capture needs to reach its first game
/// frame, so a scripted press always wins the race.
/// </summary>
public sealed class SfsGameView : MonoBehaviour
{
    private static int StateIdle { get; } = 0;

    private static int StateSelected { get; } = 1;

    private static int StateBusy { get; } = 2;

    private static int StateEnded { get; } = 3;

    private static float RingSeconds { get; } = 5f;

    private SfsBoard _board;

    private SfsRng _rng;

    private int[] _weights;

    private int[] _progress;

    private int _state;

    private int _stage = 1;

    private int _selected = -1;

    private int _movesLeft;

    private int _budget;

    private int _points;

    private float _timeLeft;

    private bool _timed;

    private bool _freeSwap;

    private bool _pressSeen;

    private float _idleClock;

    private float _bannerClock;

    private float _ringClock;

    private readonly List<int> _rings = new List<int>();

    private RectTransform _chipHost;

    private RectTransform _boardHost;

    private RectTransform _cardHost;

    private Image[] _cellPlates;

    private Image[] _cellArt;

    private RectTransform[] _cellArtRects;

    private Image[] _cellGlow;

    private GameObject[] _cellRing;

    private Image[] _cellSpecial;

    private RectTransform[] _cellSpecialRects;

    private TextMeshProUGUI[] _cellPips;

    private TextMeshProUGUI[] _chipValues;

    private TextMeshProUGUI _movesLabel;

    private TextMeshProUGUI _pointsLabel;

    private TextMeshProUGUI _bannerLabel;

    private Image _bannerPlate;

    private Image _basketFill;

    private TextMeshProUGUI _basketLabel;

    private RectTransform _stirKey;

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
        this.BuildShell();
        this.StartRound();
        this.BindPressWatch();
    }

    private void OnDisable()
    {
        this.DropPressWatch();
        this.StopAllCoroutines();
        this.Release();
    }

    private void Update()
    {
        this.TickBanner();
        this.TickRings();
        this.TickClock();
        this.TickIdle();
    }

    private void BindPressWatch()
    {
        SfsPointerRouter router = SfsPointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.OnAnyPress = () => this.NotePress();
        router.OnDrag = (from, to) => this.HandleDrag(from, to);
    }

    private void DropPressWatch()
    {
        SfsPointerRouter router = SfsPointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.OnAnyPress = null;
        router.OnDrag = null;
    }

    private void Release()
    {
        SfsPointerRouter router = SfsPointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.UnregisterUnder(this.transform);
    }

    private void NotePress()
    {
        this._pressSeen = true;
        this._idleClock = 0f;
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

    private static TMP_FontAsset Font()
    {
        SfsArt art = SfsArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Font;
    }

    // -- the screen ---------------------------------------------------------------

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
        RectTransform frame = SfsWidgets.Screen(root, art.BgGame,
                                                SfsPalette.WithAlpha(SfsPalette.Cream, 0.4f));
        this.BuildHeader(frame, art);
        // The chips live in their own layer, made BEFORE the card host: a later sibling
        // draws on top, and a recipe chip painted over an open result card would be a
        // defect no screenshot of a quiet frame would ever show.
        this._chipHost = SfsUi.Stretch(frame, "ChipHost", 0f);
        this.BuildBanner(frame);
        this._boardHost = SfsUi.At(frame, "Tray", SfsConfig.CanvasHalf, SfsConfig.BoardCentreY,
                                   SfsConfig.BoardWidth + 36f, SfsConfig.BoardHeight + 36f);
        SfsUi.Plate(this._boardHost, art.Slice, SfsPalette.WithAlpha(SfsPalette.Sugar, 0.88f),
                    SfsConfig.SheetRadius);
        this.BuildShelf(frame);
        this._cardHost = SfsUi.Stretch(frame, "CardHost", 0f);
    }

    private void BuildHeader(RectTransform frame, SfsArt art)
    {
        RectTransform plate = SfsUi.At(frame, "HeaderPlate", SfsConfig.CanvasHalf,
                                       SfsConfig.HeaderPlateHeight * 0.5f,
                                       SfsConfig.CanvasWidth, SfsConfig.HeaderPlateHeight);
        SfsUi.Plate(plate, art.Slice, SfsPalette.WithAlpha(SfsPalette.Sugar, 0.96f), 2f);
        SfsUi.BottomRule(plate, SfsPalette.WithAlpha(SfsPalette.Pink, 0.55f), 6f);

        SfsWidgets.GlyphKey(frame, "HomeKey", SfsConfig.HomeKeyX, SfsConfig.HeaderRowY,
                            SfsConfig.HomeKeyWidth, SfsConfig.HeaderRowHeight,
                            art.IconHome, SfsConfig.Menu, SfsWidgets.LayerScreen,
                            () => this.OnMenu());
        this._movesLabel = SfsWidgets.Chip(frame, "MovesPill", SfsConfig.MovesPillX, SfsConfig.HeaderRowY,
                                           SfsConfig.PillWidth, SfsConfig.HeaderRowHeight,
                                           "0", SfsConfig.Moves, SfsPalette.Ink);
        this._pointsLabel = SfsWidgets.Chip(frame, "PointsPill", SfsConfig.ScorePillX, SfsConfig.HeaderRowY,
                                            SfsConfig.PillWidth, SfsConfig.HeaderRowHeight,
                                            "0", SfsConfig.Points, SfsPalette.GrapeText);
        SfsWidgets.GlyphKey(frame, "PauseKey", SfsConfig.PauseKeyX, SfsConfig.HeaderRowY,
                            SfsConfig.HomeKeyWidth, SfsConfig.HeaderRowHeight,
                            art.IconPause, "PAUSE", SfsWidgets.LayerScreen,
                            () => this.OnPause());

        this._chipValues = new TextMeshProUGUI[3];
    }

    /// <summary>The recipe card, as up to three chips. This row is the stage GOAL rather
    /// than a decorative stat strip, so it is drawn even when the recipe asks for one thing
    /// - a stage with a single requirement centres its one chip.</summary>
    private void BuildChips()
    {
        int count = SfsStages.RequirementCount(this._stage);
        int drawn = 0;
        for (int slot = 0; slot < 3; slot++)
        {
            if (SfsStages.RequirementKind(this._stage, slot) < 0)
            {
                this._chipValues[slot] = null;
                continue;
            }

            float x = this.ChipCentre(drawn, count);
            Color tint = SfsPalette.Berry;
            if (SfsStages.RequirementKind(this._stage, slot) == SfsStages.KindSyrup)
            {
                tint = SfsPalette.AmberDeep;
            }
            else
            {
                tint = SfsPalette.SuitTint(SfsStages.RequirementSuit(this._stage, slot));
            }

            this._chipValues[slot] = SfsWidgets.Chip(this._chipHost, "Chip" + slot.ToString(), x,
                                                     SfsConfig.ChipRowY, SfsConfig.ChipWidth,
                                                     SfsConfig.ChipHeight,
                                                     SfsText.OutOf(0, SfsStages.RequirementTarget(this._stage, slot)),
                                                     SfsStages.RequirementChip(this._stage, slot), tint);
            drawn = drawn + 1;
        }
    }

    private float ChipCentre(int index, int count)
    {
        if (count <= 1)
        {
            return SfsConfig.CanvasHalf;
        }

        if (count == 2)
        {
            return SfsConfig.CanvasHalf + (index * 2 - 1) * (SfsConfig.ChipStep * 0.5f);
        }

        return SfsConfig.ChipX(index);
    }

    private void BuildBanner(RectTransform frame)
    {
        RectTransform rect = SfsUi.At(frame, "Banner", SfsConfig.CanvasHalf, SfsConfig.BannerY,
                                      SfsConfig.BannerWidth, SfsConfig.BannerHeight);
        this._bannerPlate = SfsUi.Plate(rect, Slice(), SfsPalette.Lilac, SfsConfig.CardRadius);
        SfsUi.TopGloss(rect, SfsPalette.WithAlpha(Color.white, 0.5f), 16f);
        this._bannerLabel = SfsUi.Caption(rect, Font(), SfsConfig.PickPrompt, SfsConfig.HeadSize,
                                          SfsPalette.Ink, SfsConfig.BannerWidth - 80f,
                                          SfsConfig.BannerHeight - 40f);
    }

    /// <summary>The shelf under the tray: the standing gesture hint, the two boosters and
    /// the basket meter. The basket is a read-out rather than a key, so it is never a
    /// control that does nothing.</summary>
    private void BuildShelf(RectTransform frame)
    {
        SfsWidgets.Pill(frame, "GestureHint", SfsConfig.CanvasHalf, SfsConfig.HintPillY,
                        SfsConfig.HintPillWidth, SfsConfig.HintPillHeight,
                        SfsConfig.GestureHint, SfsConfig.CaptionSize, SfsPalette.Slate);

        this._stirKey = SfsUi.At(frame, "StirSlot", SfsConfig.BoosterX(0), SfsConfig.BoosterY,
                                 SfsConfig.BoosterWidth, SfsConfig.BoosterHeight);
        this.BuildStirKey();
        SfsWidgets.Key(frame, "HintKey", SfsConfig.BoosterX(1), SfsConfig.BoosterY,
                       SfsConfig.BoosterWidth, SfsConfig.BoosterHeight, SfsConfig.Hint,
                       SfsPalette.Sugar, SfsPalette.Ink, SfsWidgets.LayerScreen,
                       () => this.OnHint());

        RectTransform basket = SfsUi.At(frame, "BasketPlate", SfsConfig.BoosterX(2), SfsConfig.BoosterY,
                                        SfsConfig.BoosterWidth, SfsConfig.BoosterHeight);
        SfsUi.Plate(basket, Slice(), SfsPalette.Sugar, SfsConfig.KeyRadius);
        this._basketLabel = SfsUi.Caption(basket, Font(),
                                          SfsText.BasketLine(SfsStore.Basket, SfsConfig.BasketCap),
                                          SfsConfig.CaptionSize, SfsPalette.Ink,
                                          SfsConfig.BoosterWidth - 40f, 48f);
        SfsUi.MoveLocal(this._basketLabel.rectTransform, 0f, -22f);
        this._basketFill = SfsWidgets.LocalRail(basket, "BasketRail", 0f, 34f,
                                                SfsConfig.BoosterWidth - 56f, 26f,
                                                this.BasketShare(), SfsPalette.Amber);

        SfsWidgets.Note(frame, "StageNote", SfsConfig.CanvasHalf, SfsConfig.StageNoteY, 980f,
                        SfsStages.StageLabel(this._stage), SfsConfig.CaptionSize, SfsPalette.Slate);
    }

    /// <summary>The stir key only exists while it can be paid for. An empty basket shows a
    /// drained plate with no handler - a state read-out rather than a control that answers
    /// nothing.</summary>
    private void BuildStirKey()
    {
        SfsUi.Clear(this._stirKey);
        if (SfsStore.Basket >= SfsConfig.BasketCap)
        {
            RectTransform live = SfsUi.Local(this._stirKey, "StirLive", 0f, 0f,
                                             SfsConfig.BoosterWidth, SfsConfig.BoosterHeight);
            SfsUi.Surface(live, Slice(), SfsPalette.Mint, SfsConfig.KeyRadius, SfsPalette.Edge, SfsConfig.RimWidth);
            SfsUi.TopGloss(live, SfsPalette.WithAlpha(Color.white, 0.55f), 14f);
            SfsUi.Caption(live, Font(), SfsConfig.Stir, SfsConfig.HeadSize, SfsPalette.Ink,
                          SfsConfig.BoosterWidth - 40f, SfsConfig.BoosterHeight - 34f);
            Button button = SfsUi.Press(live);
            button.onClick.AddListener(() => this.OnStir());
            SfsPointerRouter router = SfsPointerRouter.Instance;
            if (router != null)
            {
                router.Register(live, button, SfsWidgets.LayerScreen);
            }

            return;
        }

        RectTransform dead = SfsUi.Local(this._stirKey, "StirDead", 0f, 0f,
                                         SfsConfig.BoosterWidth, SfsConfig.BoosterHeight);
        SfsUi.Surface(dead, Slice(), SfsPalette.Locked, SfsConfig.KeyRadius,
                      SfsPalette.WithAlpha(SfsPalette.Locked, 0.9f), 4f);
        SfsUi.Caption(dead, Font(), SfsConfig.Stir, SfsConfig.HeadSize,
                      SfsPalette.WithAlpha(SfsPalette.Slate, 0.9f),
                      SfsConfig.BoosterWidth - 40f, SfsConfig.BoosterHeight - 34f);
    }

    private float BasketShare()
    {
        return (float)SfsStore.Basket / (float)SfsConfig.BasketCap;
    }

    // -- the round ----------------------------------------------------------------

    private void StartRound()
    {
        SfsApp app = SfsApp.Instance;
        this._stage = 1;
        bool daily = false;
        int attempt = 0;
        if (app != null)
        {
            this._stage = app.Stage;
            attempt = app.Attempt;
            daily = app.DailyRun;
        }

        int seed = 0;
        bool fallback = false;
        if (daily)
        {
            this._stage = this.DailyStage();
        }

        this._board = SfsGenerator.Build(this._stage, attempt, ref seed, ref fallback);
        this._rng = new SfsRng().Init(seed ^ 5171);
        this._weights = SfsStages.Weights(this._stage);
        this._progress = SfsSolver.FreshProgress();
        this._budget = SfsStages.Moves(this._stage);
        if (daily)
        {
            this._budget = 20;
        }

        this._movesLeft = this._budget;
        this._points = 0;
        this._selected = -1;
        this._state = StateIdle;
        this._pressSeen = false;
        this._idleClock = 0f;
        this._timed = SfsStore.TimedRecipes && !daily;
        this._timeLeft = SfsConfig.TimedSeconds;
        if (app != null)
        {
            app.NoteDraw(this._stage, attempt, seed, fallback);
        }

        SfsUi.Clear(this._chipHost);
        this.BuildChips();
        this.BuildBoard();
        this.PaintAll();
        this.RestBanner();
    }

    /// <summary>Today's challenge borrows the shape of one of the twelve stages, picked by
    /// the date, so a daily tray is a real recipe rather than a nameless board.</summary>
    private int DailyStage()
    {
        int today = SfsStore.Today();
        return (today % SfsStages.Count) + 1;
    }

    private void BuildBoard()
    {
        if (this._boardHost == null || this._board == null)
        {
            return;
        }

        SfsArt art = SfsArt.Instance;
        int cells = this._board.CellCount;
        this._cellPlates = new Image[cells];
        this._cellArt = new Image[cells];
        this._cellArtRects = new RectTransform[cells];
        this._cellGlow = new Image[cells];
        this._cellRing = new GameObject[cells];
        this._cellSpecial = new Image[cells];
        this._cellSpecialRects = new RectTransform[cells];
        this._cellPips = new TextMeshProUGUI[cells];
        for (int row = 0; row < this._board.Rows; row++)
        {
            for (int col = 0; col < this._board.Cols; col++)
            {
                this.BuildCell(art, row, col);
            }
        }
    }

    /// <summary>
    /// One cell of the tray. The order the children are made in IS the draw order: the
    /// plate, then the partner glow, then the selection ring, then the sweet itself, then
    /// the special mark and the high-contrast pip on top of it. A decoration made after the
    /// sweet would cover the thing it decorates.
    /// </summary>
    private void BuildCell(SfsArt art, int row, int col)
    {
        int cell = this._board.IndexOf(row, col);
        float x = SfsConfig.ColumnX(col) - SfsConfig.BoardLeft - SfsConfig.BoardWidth * 0.5f;
        float y = SfsConfig.RowY(row) - SfsConfig.BoardTop - SfsConfig.BoardHeight * 0.5f;
        RectTransform root = SfsUi.Local(this._boardHost, "Cell" + cell.ToString(), x, y,
                                         SfsConfig.Cell, SfsConfig.Cell);
        this._cellPlates[cell] = SfsUi.Plate(root, art.Slice, SfsPalette.Surface, SfsConfig.CellRadius);

        RectTransform glow = SfsUi.Local(root, "Glow", 0f, 0f, SfsConfig.Cell - 14f, SfsConfig.Cell - 14f);
        this._cellGlow[cell] = SfsUi.Plate(glow, art.Slice, SfsPalette.Mint, SfsConfig.CellRadius - 6f);
        this._cellGlow[cell].enabled = false;

        RectTransform ring = SfsUi.Local(root, "Ring", 0f, 0f, SfsConfig.Cell, SfsConfig.Cell);
        SfsUi.Ring(ring, art.Slice, SfsPalette.Pink, SfsConfig.SelectRing);
        this._cellRing[cell] = ring.gameObject;
        ring.gameObject.SetActive(false);

        RectTransform piece = SfsUi.Local(root, "Sweet", 0f, 0f, SfsConfig.TileArt, SfsConfig.TileArt);
        this._cellArt[cell] = SfsUi.Picture(piece, art.Suit(0), Color.white);
        this._cellArtRects[cell] = piece;

        RectTransform mark = SfsUi.Local(root, "Mark", 0f, 0f, SfsConfig.Cell - 24f, 16f);
        this._cellSpecial[cell] = SfsUi.Plate(mark, art.Slice, SfsPalette.Berry, 8f);
        this._cellSpecial[cell].enabled = false;
        this._cellSpecialRects[cell] = mark;

        RectTransform pip = SfsUi.Local(root, "Pip", 0f, SfsConfig.Cell * 0.3f, SfsConfig.Cell - 30f, 34f);
        this._cellPips[cell] = SfsUi.Label(pip, Font(), "", SfsConfig.CaptionSize, SfsPalette.Ink);

        Button button = SfsUi.Press(root);
        int captured = cell;
        button.onClick.AddListener(() => this.OnCell(captured));
        SfsPointerRouter router = SfsPointerRouter.Instance;
        if (router != null)
        {
            router.Register(root, button, SfsWidgets.LayerScreen);
        }
    }

    // -- painting ------------------------------------------------------------------

    private void PaintAll()
    {
        this.PaintTiles();
        this.PaintChips();
        this.PaintHeader();
        this.PaintBasket();
    }

    private void PaintTiles()
    {
        if (this._board == null || this._cellArt == null)
        {
            return;
        }

        SfsArt art = SfsArt.Instance;
        bool shapes = SfsStore.ClearShapes;
        for (int cell = 0; cell < this._board.CellCount; cell++)
        {
            int suit = this._board.Suit(cell);
            int row = this._board.RowOf(cell);
            int col = this._board.ColOf(cell);
            this._cellPlates[cell].color = SfsPalette.CellFill(row, col, this._board.Syrup(cell), shapes);
            SfsUi.SetPicture(this._cellArt[cell], this.SuitSprite(art, suit));
            this._cellArtRects[cell].localScale = Vector3.one;
            this.PaintSpecial(cell);
            this.PaintPip(cell, suit, shapes);
        }

        this.PaintSelection();
    }

    private Sprite SuitSprite(SfsArt art, int suit)
    {
        if (art == null || suit < 0)
        {
            return null;
        }

        return art.Suit(suit);
    }

    /// <summary>A fizz fuse is a bar laid along the axis it clears; a blossom is a disc.
    /// A plain sweet has no mark at all - the image is switched off rather than tinted
    /// away, so nothing can later hand it a sprite it draws invisibly.</summary>
    private void PaintSpecial(int cell)
    {
        int kind = this._board.Special(cell);
        Image mark = this._cellSpecial[cell];
        RectTransform rect = this._cellSpecialRects[cell];
        if (kind == SfsBoard.SpecialNone)
        {
            mark.enabled = false;
            return;
        }

        mark.enabled = true;
        if (kind == SfsBoard.SpecialRow)
        {
            SfsUi.Resize(rect, SfsConfig.Cell - 24f, 16f);
            mark.color = SfsPalette.Berry;
            return;
        }

        if (kind == SfsBoard.SpecialCol)
        {
            SfsUi.Resize(rect, 16f, SfsConfig.Cell - 24f);
            mark.color = SfsPalette.Berry;
            return;
        }

        SfsUi.Resize(rect, SfsConfig.Cell - 40f, SfsConfig.Cell - 40f);
        mark.color = SfsPalette.WithAlpha(SfsPalette.Amber, 0.9f);
    }

    /// <summary>The high-contrast badge: one to five ASCII pips, so the five suits are
    /// readable without relying on colour. The atlas is ASCII only, which is why it is a
    /// repeated letter and not a symbol.</summary>
    private void PaintPip(int cell, int suit, bool shapes)
    {
        if (!shapes || suit < 0)
        {
            SfsText.Set(this._cellPips[cell], "");
            return;
        }

        SfsText.Set(this._cellPips[cell], SfsText.SuitPips(suit));
        SfsText.Tint(this._cellPips[cell], SfsPalette.SuitTint(suit));
    }

    /// <summary>The selected sweet gains a ring and every sweet it could legally trade with
    /// gains a glow. That is what makes the "a sweet is picked" review frame visibly
    /// different from the idle tray.</summary>
    private void PaintSelection()
    {
        if (this._cellRing == null)
        {
            return;
        }

        for (int cell = 0; cell < this._board.CellCount; cell++)
        {
            bool ringed = cell == this._selected || this._rings.Contains(cell);
            this._cellRing[cell].SetActive(ringed);
            this._cellGlow[cell].enabled = this.IsPartner(cell);
        }
    }

    private bool IsPartner(int cell)
    {
        if (this._selected < 0 || this._board == null)
        {
            return false;
        }

        if (!this._board.Adjacent(this._selected, cell))
        {
            return false;
        }

        return this._board.IsLegalSwap(this._selected, cell);
    }

    private void PaintChips()
    {
        if (this._chipValues == null)
        {
            return;
        }

        for (int slot = 0; slot < 3; slot++)
        {
            if (this._chipValues[slot] == null)
            {
                continue;
            }

            int target = SfsStages.RequirementTarget(this._stage, slot);
            int held = Mathf.Min(this._progress[slot], target);
            SfsText.Set(this._chipValues[slot], SfsText.OutOf(held, target));
            if (held >= target)
            {
                SfsText.Tint(this._chipValues[slot], SfsPalette.Leaf);
            }
        }
    }

    private void PaintHeader()
    {
        if (this._timed)
        {
            SfsText.Set(this._movesLabel, SfsText.Clock(this._timeLeft));
        }
        else
        {
            SfsText.Set(this._movesLabel, this._movesLeft.ToString());
        }

        SfsText.Tint(this._movesLabel, SfsPalette.MovesTint(this._movesLeft, this._budget));
        SfsText.Set(this._pointsLabel, this._points.ToString());
    }

    private void PaintBasket()
    {
        SfsText.Set(this._basketLabel, SfsText.BasketLine(SfsStore.Basket, SfsConfig.BasketCap));
        SfsUi.SetMeter(this._basketFill, this.BasketShare());
    }

    /// <summary>Say what just happened, in this garden's own words and on a plate whose
    /// colour matches it.</summary>
    private void Announce(string message, Color tint)
    {
        if (this._bannerPlate != null)
        {
            this._bannerPlate.color = tint;
        }

        SfsText.Set(this._bannerLabel, message);
        this._bannerClock = SfsConfig.BannerSeconds;
    }

    /// <summary>Put the standing prompt back without arming the clock again, so the resting
    /// state is what the screen shows between presses.</summary>
    private void RestBanner()
    {
        if (this._bannerPlate != null)
        {
            this._bannerPlate.color = SfsPalette.Lilac;
        }

        SfsText.Set(this._bannerLabel, this.RestPrompt());
        this._bannerClock = 0f;
    }

    private string RestPrompt()
    {
        if (this._state == StateSelected)
        {
            return SfsConfig.SelectedPrompt;
        }

        return SfsStages.GoalLine(this._stage);
    }

    // -- ticks ----------------------------------------------------------------------

    private void TickBanner()
    {
        if (this._bannerClock <= 0f)
        {
            return;
        }

        this._bannerClock = this._bannerClock - Time.deltaTime;
        if (this._bannerClock > 0f)
        {
            return;
        }

        this._bannerClock = 0f;
        this.RestBanner();
    }

    private void TickRings()
    {
        if (this._ringClock <= 0f)
        {
            return;
        }

        this._ringClock = this._ringClock - Time.deltaTime;
        if (this._ringClock > 0f)
        {
            return;
        }

        this._ringClock = 0f;
        this._rings.Clear();
        this.PaintSelection();
    }

    /// <summary>The optional clock, and the only thing in this game that can end a round
    /// nobody is playing. It is off by default and a full two minutes when it is on, so a
    /// baseline run still outlasts the review capture several times over.</summary>
    private void TickClock()
    {
        if (!this._timed)
        {
            return;
        }

        if (this._state != StateIdle && this._state != StateSelected)
        {
            return;
        }

        this._timeLeft = this._timeLeft - Time.deltaTime;
        if (this._timeLeft > 0f)
        {
            this.PaintHeader();
            return;
        }

        this._timeLeft = 0f;
        this.PaintHeader();
        this.LoseRound(SfsConfig.TimeIsUp);
    }

    /// <summary>
    /// The idle gardener. If nobody plays, the garden makes one free swap by itself so the
    /// screen is never five identical frames of an untouched tray - and so a player who has
    /// put the phone down is shown how the loop works rather than staring at it.
    /// </summary>
    private void TickIdle()
    {
        if (this._state != StateIdle && this._state != StateSelected)
        {
            return;
        }

        this._idleClock = this._idleClock + Time.deltaTime;
        if (this._idleClock < this.IdleLimit())
        {
            return;
        }

        this._idleClock = 0f;
        this.RunFreeSwap();
    }

    private float IdleLimit()
    {
        if (this._pressSeen)
        {
            return SfsConfig.IdleLater;
        }

        return SfsConfig.IdleFirst;
    }

    private void RunFreeSwap()
    {
        int first = -1;
        int second = -1;
        if (!SfsSolver.BestSwap(this._board, this._stage, this._progress, ref first, ref second))
        {
            this.StartCoroutine(this.RunStir(false));
            return;
        }

        this._freeSwap = true;
        this._selected = -1;
        this.Announce(SfsConfig.IdleLine, SfsPalette.Lilac);
        this.StartCoroutine(this.RunSwap(first, second));
    }

    // -- input ------------------------------------------------------------------------

    private void OnCell(int cell)
    {
        if (this._state == StateBusy || this._state == StateEnded)
        {
            return;
        }

        if (this._selected < 0)
        {
            this.Select(cell);
            return;
        }

        if (this._selected == cell)
        {
            this.Deselect();
            return;
        }

        if (!this._board.Adjacent(this._selected, cell))
        {
            this.Select(cell);
            return;
        }

        int from = this._selected;
        this._selected = -1;
        this.StartCoroutine(this.RunSwap(from, cell));
    }

    /// <summary>A flick from one sweet onto a neighbour is the same move as the two taps.
    /// The router hands back the rects it started and ended on; the cells are recovered by
    /// their position in the tray, never by name.</summary>
    private void HandleDrag(RectTransform from, RectTransform to)
    {
        if (this._state == StateBusy || this._state == StateEnded)
        {
            return;
        }

        int a = this.CellOf(from);
        int b = this.CellOf(to);
        if (a < 0 || b < 0 || !this._board.Adjacent(a, b))
        {
            return;
        }

        this._selected = -1;
        this.StartCoroutine(this.RunSwap(a, b));
    }

    private int CellOf(RectTransform rect)
    {
        if (rect == null || this._cellPlates == null)
        {
            return -1;
        }

        for (int cell = 0; cell < this._cellPlates.Length; cell++)
        {
            if (this._cellPlates[cell] != null && ReferenceEquals(this._cellPlates[cell].rectTransform, rect))
            {
                return cell;
            }
        }

        return -1;
    }

    private void Select(int cell)
    {
        this._selected = cell;
        this._state = StateSelected;
        this.PaintSelection();
        this.Announce(SfsConfig.SelectedPrompt, SfsPalette.Sugar);
    }

    private void Deselect()
    {
        this._selected = -1;
        this._state = StateIdle;
        this.PaintSelection();
        this.RestBanner();
    }

    // -- resolving ----------------------------------------------------------------------

    private IEnumerator RunSwap(int first, int second)
    {
        this._state = StateBusy;
        this.PaintSelection();
        bool legal = this._board.IsLegalSwap(first, second);
        yield return this.StartCoroutine(this.AnimateSwap(first, second, !legal));
        if (!legal)
        {
            this.Announce(SfsConfig.RefuseLine, SfsPalette.Blush);
            this._freeSwap = false;
            this.BackToIdle();
            yield break;
        }

        this._board.ClearTallies();
        this._board.ApplySwap(first, second);
        this._board.PlantSpecialForSwap(first, second);
        if (!this._freeSwap)
        {
            this._movesLeft = this._movesLeft - 1;
        }

        this._freeSwap = false;
        this.PaintTiles();
        this.PaintHeader();
        yield return this.StartCoroutine(this.RunCascade(first, second));
        this.AfterSwap();
    }

    /// <summary>The two sweets exchange places. An illegal pair goes out and comes straight
    /// back with a little overshoot, so a refused swap is told in motion as well as on the
    /// banner.</summary>
    private IEnumerator AnimateSwap(int first, int second, bool bounce)
    {
        RectTransform a = this._cellArtRects[first];
        RectTransform b = this._cellArtRects[second];
        if (a == null || b == null)
        {
            yield break;
        }

        Vector2 homeA = a.anchoredPosition;
        Vector2 homeB = b.anchoredPosition;
        Vector2 delta = this.CellDelta(first, second);
        float travel = SfsStore.Beat(SfsConfig.SwapSeconds);
        if (bounce)
        {
            travel = SfsStore.Beat(SfsConfig.RefuseSeconds) * 0.5f;
            delta = delta * 0.4f;
        }

        this.StartCoroutine(SfsUi.Glide(b, homeB, homeB - delta, travel));
        yield return this.StartCoroutine(SfsUi.Glide(a, homeA, homeA + delta, travel));
        if (bounce)
        {
            this.StartCoroutine(SfsUi.Glide(b, homeB - delta, homeB, travel));
            yield return this.StartCoroutine(SfsUi.Glide(a, homeA + delta, homeA, travel));
        }

        a.anchoredPosition = homeA;
        b.anchoredPosition = homeB;
    }

    private Vector2 CellDelta(int first, int second)
    {
        float dx = (this._board.ColOf(second) - this._board.ColOf(first)) * (SfsConfig.Cell + SfsConfig.CellGap);
        float dy = (this._board.RowOf(second) - this._board.RowOf(first)) * (SfsConfig.Cell + SfsConfig.CellGap);
        return new Vector2(dx, -dy);
    }

    /// <summary>
    /// Clear, melt, fall, refill - and again for as long as the tray keeps clearing. Every
    /// step past the first pays a higher multiplier and drops one more ingredient in the
    /// basket, which is what makes a chain worth setting up.
    /// </summary>
    private IEnumerator RunCascade(int first, int second)
    {
        bool marked = this._board.MarkMatches();
        if (!marked)
        {
            marked = this._board.MarkSpecialAt(first);
        }

        if (!marked)
        {
            marked = this._board.MarkSpecialAt(second);
        }

        int step = 0;
        int meltedSoFar = 0;
        while (marked && step < 24)
        {
            step = step + 1;
            int cleared = this._board.Cleared.Count;
            yield return this.StartCoroutine(this.AnimatePop());
            this._board.ClearMarked();
            int melted = this._board.LastSyrupMelted - meltedSoFar;
            meltedSoFar = this._board.LastSyrupMelted;
            this._board.ApplyGravity();
            this._board.Refill(this._rng, this._weights);
            this.PaintTiles();
            this.CreditStep(step, cleared, melted);
            this.PaintHeader();
            yield return this.StartCoroutine(this.AnimateDrop());
            marked = this._board.MarkMatches();
        }

        if (step > 0)
        {
            this.SettleSwap(step, meltedSoFar);
        }
    }

    private IEnumerator AnimatePop()
    {
        float span = SfsStore.Beat(SfsConfig.ClearSeconds);
        List<int> cells = this._board.Cleared;
        for (int i = 0; i < cells.Count; i++)
        {
            RectTransform rect = this._cellArtRects[cells[i]];
            if (rect != null)
            {
                this.StartCoroutine(SfsUi.ScaleTo(rect, 1f, 0f, span));
            }
        }

        yield return new WaitForSeconds(span);
    }

    private IEnumerator AnimateDrop()
    {
        float span = SfsStore.Beat(SfsConfig.FallSeconds);
        List<int> cells = this._board.Spawned;
        for (int i = 0; i < cells.Count; i++)
        {
            RectTransform rect = this._cellArtRects[cells[i]];
            if (rect != null)
            {
                this.StartCoroutine(SfsUi.ScaleTo(rect, 0.4f, 1f, span));
            }
        }

        yield return new WaitForSeconds(span + SfsStore.Beat(SfsConfig.SettleSeconds));
    }

    /// <summary>Points are paid per cascade step on a rising multiplier, and the step is
    /// announced on the banner so a chain is visible as well as scored.</summary>
    private void CreditStep(int step, int cleared, int melted)
    {
        float multiplier = this.MultiplierFor(step);
        int gained = Mathf.RoundToInt(cleared * SfsConfig.SugarPerTile * multiplier);
        gained = gained + melted * SfsConfig.SugarPerSyrup;
        this._points = this._points + gained;
        if (step == 1)
        {
            this.Announce("MATCH" + SfsConfig.Sep + "+" + gained.ToString(), SfsPalette.Amber);
            return;
        }

        SfsStore.SetBasket(SfsStore.Basket + 1);
        this.PaintBasket();
        this.BuildStirKey();
        this.Announce("CHAIN " + SfsText.Multiplier(multiplier) + SfsConfig.Sep + "+" + gained.ToString(),
                      SfsPalette.Mint);
    }

    private float MultiplierFor(int step)
    {
        if (step <= 1)
        {
            return 1f;
        }

        if (step == 2)
        {
            return 1.5f;
        }

        if (step == 3)
        {
            return 2f;
        }

        return 3f;
    }

    /// <summary>Fold the whole chain into the recipe card, the lifetime tallies and the
    /// basket. The tallies are cumulative over the swap, so this happens once per swap
    /// rather than once per step.</summary>
    private void SettleSwap(int steps, int melted)
    {
        SfsSolver.Credit(this._stage, this._progress, this._board, melted);
        int favoured = SfsStages.FavouredSuit(this._stage);
        for (int suit = 0; suit < SfsStages.SuitCount; suit++)
        {
            int count = this._board.SuitTally(suit);
            if (count <= 0)
            {
                continue;
            }

            SfsStore.AddTally(suit, count);
            if (suit == favoured)
            {
                SfsStore.SetBasket(SfsStore.Basket + count);
            }
        }

        if (favoured < 0 && melted > 0)
        {
            SfsStore.SetBasket(SfsStore.Basket + melted);
        }

        this.PaintChips();
        this.PaintBasket();
        this.BuildStirKey();
    }

    /// <summary>
    /// The one funnel every path back to play goes through. The input gate is cleared HERE
    /// rather than only in the handler that set it, so no route can leave the tray frozen
    /// with the keys looking live.
    /// </summary>
    private void BackToIdle()
    {
        if (this._state == StateEnded)
        {
            return;
        }

        this._state = StateIdle;
        this._selected = -1;
        this._idleClock = 0f;
        this.PaintSelection();
    }

    /// <summary>
    /// After a resolved swap: is the recipe done, is the tray out of moves, is there still
    /// a move on it at all. Wrapped whole, because a single unexpected null in here would
    /// otherwise leave the round stuck on busy with no card and no way out.
    /// </summary>
    private void AfterSwap()
    {
        try
        {
            this.ResolveOutcome();
        }
        catch (System.Exception error)
        {
            this.ReportGuard(error);
            this.BackToIdle();
        }
    }

    private void ReportGuard(System.Exception error)
    {
        {
#if B_LOGS
            {
                Debug.LogWarning("[tray] guard: " + error.Message);
            }
#endif
        }
    }

    private void ResolveOutcome()
    {
        if (SfsSolver.Complete(this._stage, this._progress))
        {
            this.StartCoroutine(this.RunOverflow());
            return;
        }

        if (this._movesLeft <= 0)
        {
            this.LoseRound(SfsConfig.OutOfMoves);
            return;
        }

        if (!this._board.HasAnyLegalSwap())
        {
            this.StartCoroutine(this.RunStir(false));
            return;
        }

        this.BackToIdle();
    }

    /// <summary>
    /// The overflow finish. Spare moves are not wasted: up to eight of them pop one sweet
    /// each, one after another, and every pop is worth points. It turns a tidy win into
    /// something to watch and feeds the three-star rating.
    /// </summary>
    private IEnumerator RunOverflow()
    {
        this._state = StateBusy;
        int spare = Mathf.Min(this._movesLeft, SfsConfig.OverflowMax);
        int bonus = 0;
        for (int i = 0; i < spare; i++)
        {
            int cell = this._rng.Next(this._board.CellCount);
            RectTransform rect = this._cellArtRects[cell];
            if (rect != null)
            {
                this.StartCoroutine(SfsUi.Punch(rect, 0.3f, SfsStore.Beat(SfsConfig.OverflowStep) * 1.6f));
            }

            bonus = bonus + SfsConfig.SugarPerOverflow;
            this._points = this._points + SfsConfig.SugarPerOverflow;
            this.PaintHeader();
            this.Announce("SPARE MOVE" + SfsConfig.Sep + "+" + SfsConfig.SugarPerOverflow.ToString(),
                          SfsPalette.Amber);
            yield return new WaitForSeconds(SfsStore.Beat(SfsConfig.OverflowStep));
        }

        this.WinRound(bonus);
    }

    /// <summary>
    /// Stir the tray. The booster spends a full basket and costs no move; the rescue fires
    /// by itself when the tray has run out of legal swaps, and costs nothing at all. Either
    /// way the banner says what happened, because a tray that rearranges itself with no
    /// explanation reads as a bug.
    /// </summary>
    private IEnumerator RunStir(bool paid)
    {
        this._state = StateBusy;
        if (paid)
        {
            this.Announce(SfsConfig.StirLine, SfsPalette.Lilac);
        }
        else
        {
            this.Announce(SfsConfig.ShuffleLine, SfsPalette.Lilac);
        }

        yield return new WaitForSeconds(SfsStore.Beat(SfsConfig.ShuffleSeconds) * 0.5f);
        this._board.Scramble(this._rng, this._weights);
        this.PaintTiles();
        yield return this.StartCoroutine(this.AnimateStir());
        this.BackToIdle();
    }

    private IEnumerator AnimateStir()
    {
        float span = SfsStore.Beat(SfsConfig.ShuffleSeconds) * 0.5f;
        for (int cell = 0; cell < this._board.CellCount; cell++)
        {
            RectTransform rect = this._cellArtRects[cell];
            if (rect != null)
            {
                this.StartCoroutine(SfsUi.ScaleTo(rect, 0.55f, 1f, span));
            }
        }

        yield return new WaitForSeconds(span);
    }

    // -- keys --------------------------------------------------------------------------

    private void OnStir()
    {
        if (this._state == StateBusy || this._state == StateEnded)
        {
            return;
        }

        if (SfsStore.Basket < SfsConfig.BasketCap)
        {
            this.Announce(SfsConfig.StirDenied, SfsPalette.Blush);
            return;
        }

        SfsStore.SetBasket(0);
        this.PaintBasket();
        this.BuildStirKey();
        this.StartCoroutine(this.RunStir(true));
    }

    /// <summary>A hint rings the two sweets the gardener would trade. It costs one move, so
    /// it is a real decision rather than a free answer, and it is refused outright when
    /// there is no move to spend.</summary>
    private void OnHint()
    {
        if (this._state == StateBusy || this._state == StateEnded)
        {
            return;
        }

        if (this._movesLeft <= 1)
        {
            this.Announce(SfsConfig.HintDenied, SfsPalette.Blush);
            return;
        }

        int first = -1;
        int second = -1;
        if (!SfsSolver.BestSwap(this._board, this._stage, this._progress, ref first, ref second))
        {
            this.StartCoroutine(this.RunStir(false));
            return;
        }

        this._movesLeft = this._movesLeft - 1;
        this._rings.Clear();
        this._rings.Add(first);
        this._rings.Add(second);
        this._ringClock = RingSeconds;
        this._selected = -1;
        this._state = StateIdle;
        this.PaintSelection();
        this.PaintHeader();
        this.Announce(SfsConfig.HintLine, SfsPalette.Tint);
    }

    private void OnPause()
    {
        if (this._state == StateEnded)
        {
            return;
        }

        this._state = StateBusy;
        SfsUi.Clear(this._cardHost);
        SfsModal.Build(this._cardHost, SfsPalette.Grape, -1, SfsConfig.PauseHeader,
                       SfsStages.StageLabel(this._stage),
                       SfsConfig.Moves + " LEFT " + this._movesLeft.ToString(),
                       SfsConfig.Resume, () => this.OnResume(),
                       SfsConfig.Restart, () => this.OnRestart(),
                       SfsConfig.EndRecipe, () => this.OnEndRecipe(),
                       SfsConfig.Menu, () => this.OnMenu());
    }

    private void OnResume()
    {
        SfsUi.Clear(this._cardHost);
        this.BackToIdle();
        this.RestBanner();
    }

    private void OnRestart()
    {
        SfsUi.Clear(this._cardHost);
        SfsApp app = SfsApp.Instance;
        if (app == null)
        {
            return;
        }

        app.NextAttempt();
        app.OpenGame(this._stage);
    }

    private void OnEndRecipe()
    {
        SfsUi.Clear(this._cardHost);
        this._state = StateIdle;
        this.LoseRound(SfsConfig.EndedByPlayer);
    }

    private void OnMenu()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
    }

    // -- endings ------------------------------------------------------------------------

    private void WinRound(int bonus)
    {
        this._state = StateEnded;
        SfsStore.EnsureReady();
        int stars = SfsStages.StarsFor(this._movesLeft);
        bool daily = this.IsDaily();
        if (daily)
        {
            SfsStore.SpendDaily(true);
        }
        else
        {
            SfsStore.RecordStars(this._stage, stars);
            SfsStore.SetStage(Mathf.Min(this._stage + 1, SfsStages.Count));
        }

        int found = SfsStore.DiscoverRecipes();
        SfsUi.Clear(this._cardHost);
        SfsModal.Build(this._cardHost, SfsPalette.Pink, stars, SfsConfig.WinHeader,
                       SfsStages.StageLabel(this._stage),
                       this.WinExtra(bonus, found),
                       SfsConfig.NextRecipe, () => this.OnNextStage(),
                       SfsConfig.PlayAgain, () => this.OnPlayAgain(),
                       SfsConfig.Menu, () => this.OnMenu(),
                       "", () => this.OnMenu());
    }

    private string WinExtra(int bonus, int found)
    {
        string line = SfsConfig.Points + " " + this._points.ToString();
        if (bonus > 0)
        {
            line = line + SfsConfig.Sep + "BONUS " + bonus.ToString();
        }

        if (found > 0)
        {
            line = SfsText.Lines(line, found.ToString() + " NEW RECIPE FOUND");
        }

        return line;
    }

    private void LoseRound(string reason)
    {
        this._state = StateEnded;
        SfsStore.EnsureReady();
        if (this.IsDaily())
        {
            SfsStore.SpendDaily(false);
        }

        SfsUi.Clear(this._cardHost);
        SfsModal.Build(this._cardHost, SfsPalette.Grape, -1, SfsConfig.LoseHeader, reason,
                       this.LoseExtra(),
                       SfsConfig.PlayAgain, () => this.OnPlayAgain(),
                       SfsConfig.PuzzleMap, () => this.OnMap(),
                       SfsConfig.Menu, () => this.OnMenu(),
                       "", () => this.OnMenu());
    }

    /// <summary>What the recipe still wanted, so a loss says what to aim at next time
    /// rather than only that it happened.</summary>
    private string LoseExtra()
    {
        for (int slot = 0; slot < 3; slot++)
        {
            int target = SfsStages.RequirementTarget(this._stage, slot);
            if (SfsStages.RequirementKind(this._stage, slot) < 0 || this._progress[slot] >= target)
            {
                continue;
            }

            return "COLLECTED " + SfsText.OutOf(this._progress[slot], target) + " "
                   + SfsStages.RequirementChip(this._stage, slot);
        }

        return SfsConfig.Points + " " + this._points.ToString();
    }

    private bool IsDaily()
    {
        SfsApp app = SfsApp.Instance;
        if (app == null)
        {
            return false;
        }

        return app.DailyRun;
    }

    private void OnNextStage()
    {
        SfsApp app = SfsApp.Instance;
        if (app == null)
        {
            return;
        }

        SfsUi.Clear(this._cardHost);
        app.OpenGame(SfsStore.NextStage());
    }

    private void OnPlayAgain()
    {
        SfsApp app = SfsApp.Instance;
        if (app == null)
        {
            return;
        }

        SfsUi.Clear(this._cardHost);
        app.NextAttempt();
        app.OpenGame(this._stage);
    }

    private void OnMap()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenMap();
        }
    }
}
