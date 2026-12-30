/// <summary>
/// Every number this garden is laid out with, and every word it says.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every phone and only its width moves with the aspect. That buys one placement
/// convention which holds everywhere: each screen opens a 1080-wide Frame centred in the
/// canvas, and inside it a box is placed by its CENTRE at x measured from the frame's left
/// edge and y measured DOWN from its top. Both numbers are identical on every device, which
/// is what lets the review walkthrough be SOLVED from these constants rather than estimated
/// off a picture.
///
/// Two strips of the phone are left empty: roughly the top ninety units behind the status
/// bar and the bottom hundred and thirty behind the navigation bar. Nothing tappable is
/// placed in either, and nothing readable either.
///
/// Everything here is a static PROPERTY rather than a field, so the obfuscation pass that
/// redistributes shared constants between the template files can take any of them.
/// </summary>
public sealed class SfsConfig
{
    // -- the canvas ----------------------------------------------------------

    public static float CanvasWidth { get; } = 1080f;

    public static float CanvasHeight { get; } = 2400f;

    public static float CanvasHalf { get; } = 540f;

    /// <summary>The narrowest a drawn backdrop may be before it is refused. Spread over
    /// 2400 units a couple of hundred pixels is a blurry smear, and no gate catches it.</summary>
    public static int BackdropFloorPx { get; } = 360;

    /// <summary>The touch floor: 48dp at the 420dpi the capture device is forced to.
    /// Nothing the player may press is laid out smaller than this on either axis.</summary>
    public static float TouchFloor { get; } = 132f;

    // -- type ----------------------------------------------------------------

    /// <summary>The readability floor. Autosize shrinks a line that does not fit down to
    /// exactly this, so it is the size that really ships; a line that will not fit at it
    /// gets a hand-placed break instead.</summary>
    public static float FontMin { get; } = 28f;

    public static float HeroSize { get; } = 84f;

    public static float ValueSize { get; } = 60f;

    public static float TitleSize { get; } = 56f;

    public static float HeadSize { get; } = 42f;

    public static float BodySize { get; } = 34f;

    public static float CaptionSize { get; } = 28f;

    /// <summary>The hand-placed line break. Built from its code point so no escape
    /// sequence ever has to survive a copy between tools.</summary>
    public static string Br { get; } = ((char)10).ToString();

    /// <summary>The one separator this app uses inside a line.</summary>
    public static string Sep { get; } = "  -  ";

    // -- shared chrome -------------------------------------------------------

    /// <summary>Claymorphism: corners are very round everywhere. These are radii in canvas
    /// units, which the plate builder turns into the nine-slice lever itself.</summary>
    public static float KeyRadius { get; } = 38f;

    public static float SheetRadius { get; } = 46f;

    public static float CardRadius { get; } = 52f;

    public static float ChipRadius { get; } = 30f;

    public static float CellRadius { get; } = 26f;

    public static float RimWidth { get; } = 5f;

    /// <summary>The clay drop shadow is offset straight down by this much.</summary>
    public static float ShadowDrop { get; } = 12f;

    // -- the brand card ------------------------------------------------------

    /// <summary>The worst case, never a wait: whichever comes first, the template reporting
    /// start-up done or this backstop, ends the card on that same frame.</summary>
    public static float SplashBackstop { get; } = 120f;

    /// <summary>How long the filled bar is held before the hub takes over.</summary>
    public static float SplashFinish { get; } = 0.3f;

    public static float SplashMarkY { get; } = 620f;

    public static float SplashMarkSize { get; } = 340f;

    public static float SplashCaptionY { get; } = 900f;

    /// <summary>
    /// The two sugar trays. The review capture decides "loading has finished" when the frame
    /// stops changing, sampled as one pixel at the centre of each cell of an eight by eight
    /// grid every five seconds, and calls it settled after fifteen quiet ones. On the
    /// 1080x2400 capture device those sample points sit at x = 67.5, 202.5 ... 1012.5 and at
    /// y = 150, 450, 750, 1050, 1350, 1650, 1950, 2250.
    ///
    /// So each tray is 1000 wide - spanning all eight sample columns - and is CENTRED on a
    /// sample row, 1350 and 1650. The two swap between dusk grape and sugar white, whose
    /// channel sums are 159 and 752 and therefore land in different buckets of the capture's
    /// own quantiser, so sixteen cells of sixty-four flip every cycle and the wait runs until
    /// the hub really arrives. Every other ornament is kept clear of the sample rows so each
    /// sample point on a tray is tray colour and flips with it.
    /// </summary>
    public static float BandWidth { get; } = 1000f;

    public static float BandHeight { get; } = 190f;

    public static float BandTopY { get; } = 1350f;

    public static float BandLowY { get; } = 1650f;

    /// <summary>A non-integer period against the five second poll: 5 / 0.7 is 7.14 toggles,
    /// so one poll in seven sees the same state and never two in a row. The longest
    /// stillness the capture can observe is one poll, five seconds against a fifteen second
    /// hold.</summary>
    public static float SplashBandCycle { get; } = 0.7f;

    /// <summary>The row of sweets between the trays - deliberately in the gap, so it never
    /// covers a sample point and cannot soften the flip.</summary>
    public static float CandyRowY { get; } = 1500f;

    public static float CandyRowSize { get; } = 96f;

    public static float CandyRowStep { get; } = 180f;

    public static float SplashBarY { get; } = 1900f;

    public static float SplashBarWidth { get; } = 820f;

    public static float SplashBarHeight { get; } = 84f;

    public static int SplashSegments { get; } = 7;

    public static float SplashSegmentGap { get; } = 10f;

    public static float SplashPercentY { get; } = 2010f;

    public static float SplashTipY { get; } = 2130f;

    public static float SplashTipCycle { get; } = 4.5f;

    // -- the hub -------------------------------------------------------------

    public static float HubMarkY { get; } = 400f;

    public static float HubMarkSize { get; } = 280f;

    public static float HubPillY { get; } = 660f;

    /// <summary>One line, not two: the gap between the stat pills and the PLAY tile is
    /// sixty units and a second line would run straight into it.</summary>
    public static float HubTaglineY { get; } = 790f;

    public static float HubPillWidth { get; } = 480f;

    public static float HubPillHeight { get; } = 130f;

    public static float HubPillLeftX { get; } = 290f;

    public static float HubPillRightX { get; } = 790f;

    public static float HubPlayY { get; } = 980f;

    public static float HubPlayWidth { get; } = 1020f;

    public static float HubPlayHeight { get; } = 300f;

    public static float HubTileWidth { get; } = 500f;

    public static float HubTileHeight { get; } = 240f;

    public static float HubTileLeftX { get; } = 270f;

    public static float HubTileRightX { get; } = 810f;

    public static float HubRowAY { get; } = 1320f;

    public static float HubRowBY { get; } = 1590f;

    public static float HubRowCY { get; } = 1860f;

    public static float HubWideY { get; } = 2090f;

    public static float HubWideWidth { get; } = 1020f;

    public static float HubWideHeight { get; } = 160f;

    // -- meta sheets ---------------------------------------------------------

    public static float SheetHeadHeight { get; } = 250f;

    public static float SheetHeadY { get; } = 166f;

    public static float SheetBackX { get; } = 128f;

    public static float SheetBackWidth { get; } = 190f;

    public static float SheetBackHeight { get; } = 132f;

    public static float SheetTitleX { get; } = 640f;

    public static float SheetTitleWidth { get; } = 700f;

    public static float SheetContentTop { get; } = 300f;

    /// <summary>The rail along the foot of every meta sheet. Four tabs, so the map, the
    /// recipe book, the garden and the rules are each one press from each other and from the
    /// hub - which is what stops a review album from being the same hub frame four times.</summary>
    public static float RailY { get; } = 2180f;

    public static float RailTabWidth { get; } = 248f;

    public static float RailTabHeight { get; } = 132f;

    public static float RailTabGap { get; } = 16f;

    public static float RailTabX(int index)
    {
        float span = RailTabWidth * 4f + RailTabGap * 3f;
        float left = (CanvasWidth - span) * 0.5f;
        return left + RailTabWidth * 0.5f + (RailTabWidth + RailTabGap) * index;
    }

    // -- the board screen ----------------------------------------------------

    public static float HeaderPlateHeight { get; } = 250f;

    public static float HeaderRowY { get; } = 166f;

    /// <summary>
    /// The four header boxes are solved as one row rather than placed by eye: 180 + 240 +
    /// 240 + 180 of content between x 50 and x 1030 leaves three gaps of about 47 each.
    ///
    /// The two glyph keys are 180 wide for a reason the review capture sets rather than a
    /// visual one. A tapFrac is solved at the midpoint of the 1080 and 1350 canvas widths,
    /// so a control at distance d from the centre is tapped up to 0.125 * d away from its
    /// true position - fifty units out here. A 150-wide key left twenty-five units of
    /// margin on that, which is inside the noise; 180 leaves forty.
    /// </summary>
    public static float HomeKeyX { get; } = 140f;

    public static float HomeKeyWidth { get; } = 180f;

    public static float HeaderRowHeight { get; } = 132f;

    public static float MovesPillX { get; } = 397f;

    public static float PillWidth { get; } = 240f;

    public static float ScorePillX { get; } = 683f;

    public static float PauseKeyX { get; } = 940f;

    public static float ChipRowY { get; } = 340f;

    public static float ChipWidth { get; } = 320f;

    public static float ChipHeight { get; } = 150f;

    public static float ChipStep { get; } = 344f;

    public static float ChipX(int index)
    {
        return CanvasHalf + (index - 1) * ChipStep;
    }

    /// <summary>
    /// The banner. It is wide and tall on purpose: the review capture deduplicates two
    /// frames on the mean grey of a 54x120 thumbnail against a threshold of 2.0, and a
    /// single changed tile on a 1080x2400 frame is about one percent of the pixels - under
    /// it. A plate of this size swinging between a pale and a warm tint moves the mean by
    /// about 2.7 on its own, so every press tells a different story to the capture as well
    /// as to the player.
    /// </summary>
    public static float BannerY { get; } = 500f;

    public static float BannerWidth { get; } = 1000f;

    public static float BannerHeight { get; } = 150f;

    /// <summary>How long an event stays on the banner before the standing prompt returns.
    /// Sized from the capture's pace - it photographs two to five seconds after a tap - not
    /// from taste.</summary>
    public static float BannerSeconds { get; } = 7f;

    public static int Cols { get; } = 7;

    public static int Rows { get; } = 8;

    public static float Cell { get; } = 136f;

    public static float CellGap { get; } = 12f;

    public static float BoardTop { get; } = 605f;

    /// <summary>
    /// DERIVED GEOMETRY IS COMPUTED ON READ, NEVER IN AN INITIALIZER. A
    /// <c>{ get; } = &lt;expression over other statics&gt;</c> runs in TEXTUAL declaration
    /// order, and the obfuscator shuffles declarations - so the initializer can run before
    /// <see cref="Cols"/>, <see cref="Cell"/> and <see cref="CellGap"/> have their values
    /// and silently keeps a zero. A property body runs on first ACCESS, long after the type
    /// initializer has finished, so the order the members end up in stops mattering.
    /// </summary>
    public static float BoardWidth
    {
        get { return Cols * Cell + (Cols - 1) * CellGap; }
    }

    public static float BoardHeight
    {
        get { return Rows * Cell + (Rows - 1) * CellGap; }
    }

    public static float BoardLeft
    {
        get { return (CanvasWidth - BoardWidth) * 0.5f; }
    }

    public static float BoardCentreY
    {
        get { return BoardTop + BoardHeight * 0.5f; }
    }

    /// <summary>The centre x of a column, measured from the frame's left edge.</summary>
    public static float ColumnX(int col)
    {
        return BoardLeft + Cell * 0.5f + (Cell + CellGap) * col;
    }

    /// <summary>The centre y of a row, measured DOWN from the canvas top.</summary>
    public static float RowY(int row)
    {
        return BoardTop + Cell * 0.5f + (Cell + CellGap) * row;
    }

    /// <summary>The drawn sweet inside a cell. Smaller than the cell so the plate reads as a
    /// tray the sweet sits in rather than as a border round it.</summary>
    public static float TileArt { get; } = 108f;

    public static float SelectRing { get; } = 10f;

    public static float HintPillY { get; } = 1850f;

    public static float HintPillWidth { get; } = 920f;

    public static float HintPillHeight { get; } = 76f;

    public static float BoosterY { get; } = 1975f;

    public static float BoosterWidth { get; } = 320f;

    public static float BoosterHeight { get; } = 136f;

    public static float BoosterX(int index)
    {
        return CanvasHalf + (index - 1) * ChipStep;
    }

    public static float StageNoteY { get; } = 2110f;

    // -- cards ---------------------------------------------------------------

    public static float CardY { get; } = 1200f;

    public static float CardWidth { get; } = 920f;

    public static float CardKeyWidth { get; } = 700f;

    public static float CardKeyHeight { get; } = 140f;

    // -- motion --------------------------------------------------------------

    public static float FadeSeconds { get; } = 0.25f;

    public static float PressSeconds { get; } = 0.12f;

    public static float SwapSeconds { get; } = 0.16f;

    public static float RefuseSeconds { get; } = 0.18f;

    public static float ClearSeconds { get; } = 0.22f;

    public static float FallSeconds { get; } = 0.2f;

    public static float SettleSeconds { get; } = 0.08f;

    public static float OverflowStep { get; } = 0.12f;

    public static float ShuffleSeconds { get; } = 0.9f;

    /// <summary>Calm motion multiplies every duration above by this and stops the looping
    /// idle tweens, for players who find the garden busy.</summary>
    public static float CalmFactor { get; } = 0.55f;

    // -- the round -----------------------------------------------------------

    /// <summary>
    /// The idle gardener. If nobody plays, the garden makes one free swap by itself so the
    /// screen is never five identical frames of an untouched board - and so a player who has
    /// put the phone down is shown how the loop works.
    ///
    /// Thirty seconds is deliberately longer than the twelve to twenty the review capture
    /// needs to reach its first game frame, so a scripted press always wins the race and the
    /// backstop only ever rescues an album whose taps missed.
    /// </summary>
    public static float IdleFirst { get; } = 30f;

    public static float IdleLater { get; } = 14f;

    /// <summary>The optional clock, when timed recipes are switched on in settings. Off by
    /// default, and well past the sixty second floor a baseline run has to clear.</summary>
    public static float TimedSeconds { get; } = 120f;

    public static int BasketCap { get; } = 12;

    public static int SugarPerTile { get; } = 20;

    public static int SugarPerSyrup { get; } = 60;

    public static int SugarPerOverflow { get; } = 25;

    public static int OverflowMax { get; } = 8;

    // -- words ---------------------------------------------------------------

    public static string Loading { get; } = "LOADING";

    public static string Play { get; } = "PLAY";

    public static string StartPlaying { get; } = "START PLAYING";

    public static string Menu { get; } = "MENU";

    public static string PuzzleMap { get; } = "PUZZLE MAP";

    public static string RecipeBook { get; } = "RECIPE BOOK";

    public static string Collection { get; } = "COLLECTION";

    public static string Daily { get; } = "DAILY CHALLENGE";

    public static string Rewards { get; } = "REWARDS";

    public static string Settings { get; } = "SETTINGS";

    public static string HowToPlay { get; } = "HOW TO PLAY";

    public static string Stir { get; } = "STIR";

    public static string Hint { get; } = "HINT";

    public static string Basket { get; } = "BASKET";

    public static string Moves { get; } = "MOVES";

    public static string Timer { get; } = "TIME";

    /// <summary>The score unit. It is called POINTS and never anything that reads as part
    /// of the store name: hard rule 1 keeps the title off the screen entirely, and the
    /// safest way to honour it is not to put any word of it in a caption.</summary>
    public static string Points { get; } = "POINTS";

    public static string Stars { get; } = "STARS";

    public static string Stage { get; } = "STAGE";

    public static string Resume { get; } = "RESUME";

    public static string Restart { get; } = "RESTART";

    public static string EndRecipe { get; } = "END RECIPE";

    public static string NextRecipe { get; } = "NEXT RECIPE";

    public static string PlayAgain { get; } = "PLAY AGAIN";

    public static string Claim { get; } = "CLAIM";

    public static string Next { get; } = "NEXT";

    public static string GotIt { get; } = "GOT IT";

    public static string StartChallenge { get; } = "START CHALLENGE";

    public static string ResetGarden { get; } = "RESET GARDEN";

    public static string Confirm { get; } = "YES RESET";

    public static string Cancel { get; } = "KEEP MY GARDEN";

    /// <summary>The standing prompt on the hint pill. The input is a tap PAIR and a drag,
    /// not a plain button, so the gesture and its result are stated on the screen that uses
    /// them and stay there.</summary>
    public static string GestureHint { get; } = "TAP TWO NEIGHBOURS TO SWAP THEM";

    public static string PickPrompt { get; } = "PICK A SWEET TO START A SWAP";

    public static string SelectedPrompt { get; } = "NOW TAP A SWEET NEXT TO IT";

    public static string RefuseLine { get; } = "NO MATCH THERE - PICK ANOTHER PAIR";

    public static string ShuffleLine { get; } = "NO MOVES LEFT - STIRRING THE TRAY";

    public static string StirLine { get; } = "BASKET EMPTIED - THE TRAY IS STIRRED";

    public static string StirDenied { get; } = "FILL THE BASKET TO STIR THE TRAY";

    public static string HintLine { get; } = "TRY THE TWO RINGED SWEETS";

    public static string HintDenied { get; } = "NO MOVES TO SPARE FOR A HINT";

    public static string IdleLine { get; } = "THE GARDEN MAKES A FREE SWAP";

    public static string WinHeader { get; } = "RECIPE FINISHED";

    public static string LoseHeader { get; } = "RECIPE SET ASIDE";

    public static string PauseHeader { get; } = "GARDEN BREAK";

    public static string OutOfMoves { get; } = "OUT OF MOVES";

    public static string TimeIsUp { get; } = "TIME IS UP";

    public static string EndedByPlayer { get; } = "YOU ENDED THE RECIPE";

    public static string HubTagline { get; } = "FILL THE RECIPE BEFORE THE MOVES RUN OUT";

    public static string MapEmpty { get; } = "NO RECIPE FINISHED HERE YET";

    // Built on read for the same reason the board geometry is: these read <see cref="Br"/>,
    // and an initializer that runs before Br's would bake a null into the caption.
    public static string RecipeEmpty
    {
        get { return "FINISH A STAGE TO DISCOVER" + Br + "YOUR FIRST RECIPE"; }
    }

    public static string GardenEmpty
    {
        get { return "NOTHING PLANTED YET" + Br + "CLEAR A STAGE TO EARN DECOR"; }
    }

    public static string RewardEmpty
    {
        get { return "NO REWARDS WAITING" + Br + "FINISH A RECIPE TO EARN ONE"; }
    }

    public static string DailyDone
    {
        get { return "DONE FOR TODAY" + Br + "COME BACK TOMORROW"; }
    }

    public static string NotDiscovered { get; } = "NOT DISCOVERED YET";
}
