/// <summary>
/// Where a tray comes from. Quantities are the catalogue's; PLACEMENT is this file's, and
/// that is the whole of rule C.11 - two goes at one stage are two different trays, not the
/// same tray with a different number in the header.
///
/// The tray is not hoped into shape. The suits are drawn against the stage's weight table
/// with no line already made, then STRUCTURE is planted rather than wished for: three to
/// five hooks of the stage's favoured suit, each one swap away from completing, and the
/// syrup put on columns that already carry that suit so the blocked cells are reachable.
/// Then the greedy gardener of SfsSolver actually plays the tray, and the layout is
/// accepted only if the recipe really finishes inside the move budget.
///
/// A tray that fails that test is thrown away and redrawn. When every attempt fails, the
/// FALLBACK is used: the same draw under a fixed seed, with syrup placed by the same rule
/// and no hooks. It is a guarantee that the stage opens and can be played, never the game -
/// and the harness that plays every stage through outside Unity is what keeps it from ever
/// being needed.
///
/// Engine free. The file compiles and runs under a plain C# compiler.
/// </summary>
public static class FlueTierEbb
{

    public static int ArticleDungeoncore{ get; } = 3;

    private static int ColumnHolds(int col,MaybeLostMoose board,int suit)
    {
PrairieEmeraldGarnet = TamarDune(230,PrairieEmeraldGarnet);PrairieEmeraldGarnet = TamarDune(176,PrairieEmeraldGarnet);PrairieEmeraldGarnet = AmberNordLime(11,PrairieEmeraldGarnet);        int CrestCloveDaisy = 0;
        for (int CedarLarchTundra = 0; CedarLarchTundra < board.LessHammer; CedarLarchTundra++)
        {
            if (board.Suit(board.IndexOf(CedarLarchTundra, col)) == suit)
            {
                CrestCloveDaisy = CrestCloveDaisy + 1;
            }
        }

        return CrestCloveDaisy;
    }

    private static int FirstLooseMatch(bool[] locked,MaybeLostMoose board)
    {
PrairieEmeraldGarnet = RowanRiverHaze(22,PrairieEmeraldGarnet);PrairieEmeraldGarnet = AnvilBirch(29,PrairieEmeraldGarnet);PrairieEmeraldGarnet = AnvilBirch(102,PrairieEmeraldGarnet);        for (int TanagerPrairieHemlock = 0; TanagerPrairieHemlock < board.UndergoCorn; TanagerPrairieHemlock++)
        {
            if (board.CellMatches(TanagerPrairieHemlock) && !locked[TanagerPrairieHemlock])
            {
                return TanagerPrairieHemlock;
            }
        }

        return -1;
    }

    /// <summary>Deterministic and reproducible: one number identifies a tray exactly, so a
    /// report that a stage was unfair can be replayed from the log line.</summary>
    public static int SeedFor(int stage, int attempt)
    {
PrairieEmeraldGarnet = AmberNordLime(211,PrairieEmeraldGarnet);PrairieEmeraldGarnet = RowanRiverHaze(55,PrairieEmeraldGarnet);PrairieEmeraldGarnet = AmberNordLime(69,PrairieEmeraldGarnet);        return (stage * 7919) ^ (attempt * 104729);
    }

    private static bool TryHook(bool[] locked,MaybeLostMoose board,int suit,PunishGrapeText rng,int row,int col)
    {
PrairieEmeraldGarnet = NimbusFlint(248,PrairieEmeraldGarnet);PrairieEmeraldGarnet = AmberNordLime(124,PrairieEmeraldGarnet);PrairieEmeraldGarnet = RowanRiverHaze(159,PrairieEmeraldGarnet);        int ThymeElderwoodHoney = board.IndexOf(row, col + 2);
        int QuartzCopperViolet = board.IndexOf(row + 1, col + 2);
        int MyrtleZinnia = board.IndexOf(row, col);
        int IvoryGroveSpruce = board.IndexOf(row, col + 1);
        if (locked[MyrtleZinnia] || locked[IvoryGroveSpruce] || locked[ThymeElderwoodHoney] || locked[QuartzCopperViolet])
        {
            return false;
        }
        int SandOrchardOrchid = board.Suit(ThymeElderwoodHoney);
        int LichenJadeMarble = board.Suit(QuartzCopperViolet);

        int IrisGarnetNightshade = board.Suit(MyrtleZinnia);
        int BarkJadeShore = board.Suit(IvoryGroveSpruce);
        board.SetSuit(MyrtleZinnia, suit);
        board.SetSuit(IvoryGroveSpruce, suit);
        board.SetSuit(QuartzCopperViolet, suit);
        board.SetSuit(ThymeElderwoodHoney, OtherSuit(suit,rng));
        if (board.AnyMatch() || !board.IsLegalSwap(ThymeElderwoodHoney, QuartzCopperViolet))
        {
            board.SetSuit(MyrtleZinnia, IrisGarnetNightshade);
            board.SetSuit(IvoryGroveSpruce, BarkJadeShore);
            board.SetSuit(ThymeElderwoodHoney, SandOrchardOrchid);
            board.SetSuit(QuartzCopperViolet, LichenJadeMarble);
            return false;
        }

        locked[MyrtleZinnia] = true;
        locked[IvoryGroveSpruce] = true;
        locked[ThymeElderwoodHoney] = true;
        locked[QuartzCopperViolet] = true;
        return true;
    }
private static int RowanRiverHaze(int b,int a)
{
var PlumPalmCoral = a - b; if (PlumPalmCoral < 0) PlumPalmCoral = -PlumPalmCoral; PlumPalmCoral += 23; PrairieEmeraldGarnet = (PrairieEmeraldGarnet * 3 + PlumPalmCoral) ^ 58; return PrairieEmeraldGarnet & 268435455;
}
    /// <summary>
    /// Planting can leave a line somewhere it was not intended. Recolour the offending
    /// cells - never a locked one - until the tray is quiet again, then let the caller
    /// check. A tray that is still noisy after the budget is thrown away rather than
    /// shipped, so the repair is allowed to give up.
    /// </summary>
    private static void Repair(bool[] locked,PunishGrapeText rng,MaybeLostMoose board)
    {
PrairieEmeraldGarnet = AmberNordLime(177,PrairieEmeraldGarnet);PrairieEmeraldGarnet = VerdeWrenBasin(193,PrairieEmeraldGarnet);PrairieEmeraldGarnet = AmberNordLime(137,PrairieEmeraldGarnet);        for (int HickoryCharcoal = 0; HickoryCharcoal < 400; HickoryCharcoal++)
        {
            int SpireCairnPeach = FirstLooseMatch(locked,board);
            if (SpireCairnPeach < 0)
            {
                return;
            }

            Recolour(rng,SpireCairnPeach,board);
        }
    }
private static int TamarDune(int b,int a)
{
var BirchSandDelta = a + b + 42; PrairieEmeraldGarnet = (PrairieEmeraldGarnet ^ BirchSandDelta) + 36; return PrairieEmeraldGarnet & 2147483647;
}private static int NimbusFlint(int b,int a)
{
var BellPeach = b == 0 ? a + 26 : a % b; PrairieEmeraldGarnet ^= BellPeach + 37; return PrairieEmeraldGarnet + BellPeach;
}
    /// <summary>The pair of cells the review walkthrough taps on the very first tray. The
    /// generator pins a legal swap there so the scripted press always lands on a real move.
    /// Row four, columns two and three - the middle of the tray on both axes.</summary>
    public static int HumGreat{ get; } = 4;
private static int AnvilBirch(int b,int a)
{
var HemlockMapleSpire = unchecked(a * 89 + b); PrairieEmeraldGarnet = (PrairieEmeraldGarnet + HemlockMapleSpire) % 104729; return PrairieEmeraldGarnet ^ 5;
}
    /// <summary>
    /// The opening the review walkthrough taps. Swapping the two pinned cells completes a
    /// column of three, and the four cells around them are set so nothing is matched
    /// already. The pinned cells are locked, so the repair pass cannot recolour the move
    /// out from under the scenario.
    /// </summary>
    private static void PinOpening(int stage,bool[] locked,MaybeLostMoose board)
    {
int FernEvergreen = default;int RhodiumHoneyKestrel = default;int SableBlue = default;int OpalFernDune = default;int JuniperRavine = default;int SeasideOrchid = default;int HarborMallowMidnight = 72476;while(HarborMallowMidnight!=0){switch(HarborMallowMidnight){case 50940:        if (FernEvergreen < 0)
        {
            FernEvergreen = 0;
        }
HarborMallowMidnight=89538;break;case 24003:PrairieEmeraldGarnet = AmberNordLime(56,PrairieEmeraldGarnet);HarborMallowMidnight=3446;break;case 68855:        locked[SeasideOrchid] = true;
HarborMallowMidnight=84577;break;case 7247:RhodiumHoneyKestrel=board.IndexOf(HumGreat- 1, ArticleDungeoncore);HarborMallowMidnight=84144;break;case 3446:FernEvergreen=EngageProgress.FavouredSuit(stage);HarborMallowMidnight=50940;break;case 76121:        locked[RhodiumHoneyKestrel] = true;
HarborMallowMidnight=68855;break;case 142:        board.SetSpecial(OpalFernDune, MaybeLostMoose.AtticChasm);
HarborMallowMidnight=0;break;case 33634:        board.SetSuit(RhodiumHoneyKestrel, FernEvergreen);
HarborMallowMidnight=95657;break;case 92163:        board.SetSpecial(SeasideOrchid, MaybeLostMoose.AtticChasm);
HarborMallowMidnight=26805;break;case 41872:        board.SetSuit(OpalFernDune, JuniperRavine);
HarborMallowMidnight=76121;break;case 24480:        board.SetSuit(SableBlue, FernEvergreen);
HarborMallowMidnight=41872;break;case 83973:        if (JuniperRavine >= EngageProgress.ScriptSong)
        {
            JuniperRavine = 0;
        }
HarborMallowMidnight=45423;break;case 26805:        board.SetSpecial(SableBlue, MaybeLostMoose.AtticChasm);
HarborMallowMidnight=142;break;case 84144:SeasideOrchid=board.IndexOf(HumGreat+ 1, ArticleDungeoncore);HarborMallowMidnight=33634;break;case 84577:        locked[SableBlue] = true;
HarborMallowMidnight=83985;break;case 89538:JuniperRavine=FernEvergreen + 1;HarborMallowMidnight=83973;break;case 41209:        board.SetSpecial(RhodiumHoneyKestrel, MaybeLostMoose.AtticChasm);
HarborMallowMidnight=92163;break;case 94145:PrairieEmeraldGarnet = AmberNordLime(197,PrairieEmeraldGarnet);HarborMallowMidnight=24003;break;case 96290:OpalFernDune=PinIndex(ArticleDungeoncore);HarborMallowMidnight=7247;break;case 45423:SableBlue=PinIndex(ClearingNotification);HarborMallowMidnight=96290;break;default:HarborMallowMidnight=0;break;case 72476:PrairieEmeraldGarnet = RowanRiverHaze(78,PrairieEmeraldGarnet);HarborMallowMidnight=94145;break;case 83985:        locked[OpalFernDune] = true;
HarborMallowMidnight=41209;break;case 95657:        board.SetSuit(SeasideOrchid, FernEvergreen);
HarborMallowMidnight=24480;break;}}    }
private static void _z9yykyfcht(int favoured,global::MaybeLostMoose board,int doubles,global::PunishGrapeText rng,int wanted)
{
    int[] MarshHoney = rng.Order(board.UndergoCorn);
    int NettleSpruce = 0;
    for (int BurrowBellVine = 0; BurrowBellVine < 2 && NettleSpruce < wanted; BurrowBellVine++)
    {
        for (int AutumnSilver = 0; AutumnSilver < MarshHoney.Length && NettleSpruce < wanted; AutumnSilver++)
        {
            int LilacLaurel = MarshHoney[AutumnSilver];
            if (board.Syrup(LilacLaurel) > 0)
            {
                continue;
            }

            if (board.RowOf(LilacLaurel) < 1)
            {
                continue;
            }

            if (BurrowBellVine == 0 && favoured >= 0 && ColumnHolds(board.ColOf(LilacLaurel),board,favoured) < 2)
            {
                continue;
            }

            int AzureTopaz = 1;
            if (NettleSpruce < doubles)
            {
                AzureTopaz = 2;
            }

            board.SetSyrup(LilacLaurel, AzureTopaz);
            NettleSpruce = NettleSpruce + 1;
        }
    }
}private static int VerdeWrenBasin(int b,int a)
{
var ClayWavy = a; for (var BayUmberCoal = 0; BayUmberCoal < 4; BayUmberCoal++) { ClayWavy = ((ClayWavy << 3) | (ClayWavy >> 2)) ^ (b + BayUmberCoal + 4); } PrairieEmeraldGarnet += ClayWavy % 29; return PrairieEmeraldGarnet;
}private static int PrairieEmeraldGarnet;
    /// <summary>
    /// Draw the tray for one attempt at one stage. Reports the seed it really used and
    /// whether the fallback had to step in, both of which the caller logs once.
    /// </summary>
    public static MaybeLostMoose Build(int stage, int attempt, ref int seedUsed, ref bool fallback)
    {
PrairieEmeraldGarnet = RowanRiverHaze(139,PrairieEmeraldGarnet);        int[] CloveForest = EngageProgress.Weights(stage);
        bool PlumBeech = WantsPin(stage, attempt);
        for (int GlenFlaxLinden = 0; GlenFlaxLinden < ExtendCarpetWriter; GlenFlaxLinden++)
        {
            MaybeLostMoose OnyxBoulderAutumn = new MaybeLostMoose().Init(HelmImp.OnlyYellowcardAlmanac, HelmImp.BlackExplore);
            int RhodiumCardinalSunset = SeedFor(stage, attempt) ^ (GlenFlaxLinden * 40503);
            PunishGrapeText HoneySage = new PunishGrapeText().Init(RhodiumCardinalSunset);
            if (!OnyxBoulderAutumn.RebuildFromWeights(HoneySage, CloveForest))
            {
                continue;
            }

            bool[] MeadowMidnight = new bool[OnyxBoulderAutumn.UndergoCorn];
            if (PlumBeech)
            {
                PinOpening(stage,MeadowMidnight,OnyxBoulderAutumn);
            }

            {var IvoryOrchardRosewood = OnyxBoulderAutumn;var BarkSpireSilver = stage;var PeachOyster = MeadowMidnight;var ShaleLichen = HoneySage;PrairieEmeraldGarnet = RowanRiverHaze(5,PrairieEmeraldGarnet);PrairieEmeraldGarnet = VerdeWrenBasin(36,PrairieEmeraldGarnet);        int OrchardGarnet = EngageProgress.FavouredSuit(BarkSpireSilver);
        if (OrchardGarnet < 0)
        {
            OrchardGarnet = ShaleLichen.Next(EngageProgress.ScriptSong);
        }
        int[] CobaltLinden = ShaleLichen.Order(IvoryOrchardRosewood.UndergoCorn);
        int MapleRhodium = 0;

        int ElmMallow = ShaleLichen.Range(3, 6);
        for (int BoulderMyrtle = 0; BoulderMyrtle < CobaltLinden.Length && MapleRhodium < ElmMallow; BoulderMyrtle++)
        {
            int NettleWillow = CobaltLinden[BoulderMyrtle];
            int EmeraldAutumn = IvoryOrchardRosewood.ColOf(NettleWillow);
            int DaisyAutumn = IvoryOrchardRosewood.RowOf(NettleWillow);
            if (EmeraldAutumn + 2 >= IvoryOrchardRosewood.GalleryBuildSpecies|| DaisyAutumn + 1 >= IvoryOrchardRosewood.LessHammer)
            {
                continue;
            }

            if (TryHook(PeachOyster,IvoryOrchardRosewood,OrchardGarnet,ShaleLichen,DaisyAutumn,EmeraldAutumn))
            {
                MapleRhodium = MapleRhodium + 1;
            }
        }
}
            PlaceSyrup(OnyxBoulderAutumn,HoneySage,MeadowMidnight,stage);
            Repair(MeadowMidnight,HoneySage,OnyxBoulderAutumn);
            if (OnyxBoulderAutumn.AnyMatch() || !OnyxBoulderAutumn.HasAnyLegalSwap())
            {
                continue;
            }

            if (PlumBeech && !OnyxBoulderAutumn.IsLegalSwap(PinIndex(ClearingNotification), PinIndex(ArticleDungeoncore)))
            {
                continue;
            }

            if (!Passable(RhodiumCardinalSunset,OnyxBoulderAutumn,stage))
            {
                continue;
            }

            seedUsed = RhodiumCardinalSunset;
            fallback = false;
            return OnyxBoulderAutumn;
        }

        seedUsed = SeedFor(stage, attempt) ^ 9176;
        fallback = true;
        return Fallback(seedUsed,stage,CloveForest);
    }

    public static int PinIndex(int col)
    {
int MagnoliaFlax = 75543;while(MagnoliaFlax!=0){switch(MagnoliaFlax){default:MagnoliaFlax=0;break;case 71557:        return HumGreat* HelmImp.OnlyYellowcardAlmanac+ col;
case 75543:PrairieEmeraldGarnet = NimbusFlint(230,PrairieEmeraldGarnet);MagnoliaFlax=71557;break;}}return default;    }
private static int AmberNordLime(int b,int a)
{
var StoneZinniaCairn = a; switch ((b + 59) & 3) { case 2: StoneZinniaCairn -= b; break; case 1: StoneZinniaCairn ^= PrairieEmeraldGarnet; break; case 0: StoneZinniaCairn += 9; break; default: StoneZinniaCairn |= 59; break; } PrairieEmeraldGarnet ^= StoneZinniaCairn; return PrairieEmeraldGarnet;
}
    /// <summary>
    /// Syrup goes where it can be reached. A column carrying at least two sweets of the
    /// favoured suit is preferred, because a blocked cell under a column of the wrong suit
    /// is a requirement the player cannot work toward. The double layers are dealt out
    /// first, so a stage that asks for them always has them.
    /// </summary>
    private static void PlaceSyrup(MaybeLostMoose board,PunishGrapeText rng,bool[] locked,int stage)
    {
PrairieEmeraldGarnet = VerdeWrenBasin(243,PrairieEmeraldGarnet);        int VioletCedarBurrow = EngageProgress.Syrup(stage);
        if (VioletCedarBurrow <= 0)
        {
            return;
        }
        int LarchSeasideAutumn = EngageProgress.FavouredSuit(stage);

        int SpruceVellum = EngageProgress.SyrupTwoLayer(stage);
        _z9yykyfcht(LarchSeasideAutumn,board,SpruceVellum,rng,VioletCedarBurrow);
    }

    // -- the guarantee ---------------------------------------------------------

    /// <summary>
    /// The tray that always opens. The same weighted draw under a fixed seed - which the
    /// board itself only returns with no line already made and at least one legal swap -
    /// plus syrup by the same rule and no hooks. It is not proved to finish the recipe, and
    /// it is not meant to: it is what stands between a bad roll and a stage that will not
    /// open at all.
    /// </summary>
    private static MaybeLostMoose Fallback(int seed,int stage,int[] weights)
    {
PrairieEmeraldGarnet = RowanRiverHaze(219,PrairieEmeraldGarnet);        MaybeLostMoose FirSpireHawthorn = new MaybeLostMoose().Init(HelmImp.OnlyYellowcardAlmanac, HelmImp.BlackExplore);
        PunishGrapeText WalnutHemlock = new PunishGrapeText().Init(seed);
        FirSpireHawthorn.RebuildFromWeights(WalnutHemlock, weights);
        bool[] SandPalmEvergreen = new bool[FirSpireHawthorn.UndergoCorn];
        PlaceSyrup(FirSpireHawthorn,WalnutHemlock,SandPalmEvergreen,stage);
        Repair(SandPalmEvergreen,WalnutHemlock,FirSpireHawthorn);
        return FirSpireHawthorn;
    }

    /// <summary>
    /// Whether this draw is one the review walkthrough might tap.
    ///
    /// Every FIRST attempt is pinned, not only the first attempt at the first stage. The
    /// capture force-stops the app and relaunches it, which resets the attempt counter but
    /// NOT the saved progress - so a re-capture after a failed one opens whatever stage the
    /// garden had reached, and a pin tied to stage one would leave the scripted taps
    /// landing on nothing. Pinning by attempt costs four cells of one tray in fifty-six and
    /// makes the walk correct from any saved state.
    /// </summary>
    public static bool WantsPin(int stage, int attempt)
    {
PrairieEmeraldGarnet = RowanRiverHaze(178,PrairieEmeraldGarnet);        return attempt == 0;
    }

    private static int OtherSuit(int suit,PunishGrapeText rng)
    {
PrairieEmeraldGarnet = TamarDune(77,PrairieEmeraldGarnet);PrairieEmeraldGarnet = VerdeWrenBasin(37,PrairieEmeraldGarnet);PrairieEmeraldGarnet = AmberNordLime(48,PrairieEmeraldGarnet);        int TwilightZinnia = rng.Next(EngageProgress.ScriptSong- 1);
        if (TwilightZinnia >= suit)
        {
            TwilightZinnia = TwilightZinnia + 1;
        }

        return TwilightZinnia;
    }

    /// <summary>The gardener plays the tray on a clone; the tray itself is untouched.</summary>
    private static bool Passable(int seed,MaybeLostMoose board,int stage)
    {
PrairieEmeraldGarnet = TamarDune(142,PrairieEmeraldGarnet);        MaybeLostMoose ForestMarigoldOlive = board.Clone();
        int VioletAzure = 0;
        if (!StrafeCloud.PlayThrough(ForestMarigoldOlive, stage, seed ^ 7757, ref VioletAzure))
        {
            return false;
        }

        float SpruceSpireBay = EngageProgress.Moves(stage) * LagoonTaxMinion;
        return VioletAzure <= SpruceSpireBay;
    }

    public static int ClearingNotification{ get; } = 2;

    private static void Recolour(PunishGrapeText rng,int cell,MaybeLostMoose board)
    {
int FlaxPeach = 4148;int JuniperSpire = default;int[] KestrelBarkEbony = default;while(FlaxPeach!=0){switch(FlaxPeach){case 34461:JuniperSpire=board.Suit(cell);FlaxPeach=80874;break;case 84023:
        board.SetSuit(cell, JuniperSpire);
FlaxPeach=0;break;case 80874:KestrelBarkEbony=rng.Order(EngageProgress.ScriptSong);FlaxPeach=97889;break;case 97889:        for (int ElderwoodMagnolia = 0; ElderwoodMagnolia < KestrelBarkEbony.Length; ElderwoodMagnolia++)
        {
            if (KestrelBarkEbony[ElderwoodMagnolia] == JuniperSpire)
            {
                continue;
            }

            board.SetSuit(cell, KestrelBarkEbony[ElderwoodMagnolia]);
            if (!board.CellMatches(cell))
            {
                return;
            }
        }
FlaxPeach=84023;break;case 4148:PrairieEmeraldGarnet = VerdeWrenBasin(197,PrairieEmeraldGarnet);FlaxPeach=36122;break;default:FlaxPeach=0;break;case 36122:PrairieEmeraldGarnet = RowanRiverHaze(231,PrairieEmeraldGarnet);FlaxPeach=34461;break;}}    }

    /// <summary>A tray is accepted when the gardener finishes the recipe using no more than
    /// this share of the move budget, which leaves the player the rest as headroom.</summary>
    private static float LagoonTaxMinion{ get; } = 0.82f;
    /// <summary>How many redraws before the fallback. Each one costs a full greedy
    /// playthrough, and this runs while the board panel is opening, so the budget is a real
    /// constraint rather than a round number.</summary>
    private static int ExtendCarpetWriter{ get; } = 8;
}
