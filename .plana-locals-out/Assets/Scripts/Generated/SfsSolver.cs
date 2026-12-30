/// <summary>
/// The player this garden keeps in a drawer: a greedy gardener that plays a tray through
/// by always taking the swap with the best immediate yield toward the recipe.
///
/// It earns its keep twice. The generator will not show a tray this gardener cannot finish
/// inside the move budget, which is the whole of rule C.11's "verify it is passable, THEN
/// show it" - a tray that happens to come out unwinnable is never seen. And the HINT
/// booster is the same search with one move taken off, so a hint is always a move the
/// gardener itself would play.
///
/// Engine free, like the board it reads, so a harness can play thousands of trays through
/// it outside Unity and measure what no pipeline gate can see: how often a stage needs the
/// fallback, how much of the budget a finish really costs, and whether a tray can dead-end.
///
/// SCORING IS ONE STEP DEEP ON PURPOSE. Ranking candidate swaps by a full cascade
/// simulation would be more accurate and about forty times slower, and this runs inside the
/// generator loop on the device while a panel is opening. The chosen move IS resolved in
/// full; only the ranking is shallow.
/// </summary>
public static class StrafeCloud
{
private static int SableLagoonAmber(int b,int a)
{
var UmberCoalOpal = b == 0 ? a + 65 : a % b; ThymeSaltGrove ^= UmberCoalOpal + 7; return ThymeSaltGrove + UmberCoalOpal;
}private static int AspenHollow(int b,int a)
{
var CrimsonBurrow = (a + b + 38) & 4095; var AspenZinnia = (CrimsonBurrow << 4) ^ 59; ThymeSaltGrove ^= AspenZinnia + CrimsonBurrow; return (ThymeSaltGrove + AspenZinnia) & 16777215;
}
    /// <summary>Anything cleared is worth a little, so the gardener still plays sensibly on
    /// a step where nothing advances the recipe.</summary>
    private static int RouletteMeadowTreaty{ get; } = 3;
private static int TealOak(int b,int a)
{
int MossIvoryHoney = 66514;int BayOyster = default;while(MossIvoryHoney!=0){switch(MossIvoryHoney){case 67995:ThymeSaltGrove = BayOyster; MossIvoryHoney=41069;break;case 66514:BayOyster=a ^ b ^ 12;MossIvoryHoney=47712;break;default:MossIvoryHoney=0;break;case 47712:for (var VellumDawnLaurel = 1; VellumDawnLaurel <= 3; VellumDawnLaurel++) BayOyster += (BayOyster % (VellumDawnLaurel + 41)) ^ ThymeSaltGrove; MossIvoryHoney=67995;break;case 41069:return BayOyster;
}}return default;}    /// <summary>A requirement the gardener still owes counts for this much per sweet; a
    /// requirement already met counts for nothing, so it stops chasing it.</summary>
    private static int RoomFightVenture{ get; } = 40;

    private static bool Owes(int suit,int[] progress,int stage,int kind)
    {
ThymeSaltGrove = OpalFerric(127,ThymeSaltGrove);        for (int SorrelBreezeFir = 0; SorrelBreezeFir < 3; SorrelBreezeFir++)
        {
            if (EngageProgress.RequirementKind(stage, SorrelBreezeFir) != kind)
            {
                continue;
            }

            if (kind == EngageProgress.PotTip&& EngageProgress.RequirementSuit(stage, SorrelBreezeFir) != suit)
            {
                continue;
            }

            if (progress[SorrelBreezeFir] < EngageProgress.RequirementTarget(stage, SorrelBreezeFir))
            {
                return true;
            }
        }

        return false;
    }
private static int OpalFerric(int b,int a)
{
var EbonyHeather = a; EbonyHeather = (EbonyHeather << 5) - EbonyHeather + b + 51; ThymeSaltGrove = ThymeSaltGrove ^ (EbonyHeather * 40); return ThymeSaltGrove + (EbonyHeather & 4095);
}
    /// <summary>
    /// Resolve one swap completely: clear, melt, fall, refill, and keep going for as long
    /// as the tray keeps clearing. Returns how many cascade steps it took, which is also the
    /// multiplier ladder the score is paid on. The tallies left on the board are everything
    /// the whole chain cleared.
    /// </summary>
    public static int ResolveSwap(MaybeLostMoose board, PunishGrapeText rng, int[] weights, int first, int second)
    {
ThymeSaltGrove = AspenHollow(5,ThymeSaltGrove);ThymeSaltGrove = WillowMica(129,ThymeSaltGrove);_i42xhnlgw1(board,second,first);
        int OrchardEbonyValley = 0;
        if (!board.MarkMatches())
        {
            if (!board.MarkSpecialAt(first) && !board.MarkSpecialAt(second))
            {
int CoalPeachDelta = 59809;while(CoalPeachDelta!=0){switch(CoalPeachDelta){default:CoalPeachDelta=0;break;case 92495:                return 0;
case 59809:                board.ApplySwap(first, second);
CoalPeachDelta=92495;break;}}return default;            }
        }

        while (true)
        {
            OrchardEbonyValley = OrchardEbonyValley + 1;
            board.ClearMarked();
            board.ApplyGravity();
            board.Refill(rng, weights);
            if (OrchardEbonyValley >= 24)
            {
                break;
            }

            if (!board.MarkMatches())
            {
                break;
            }
        }

        return OrchardEbonyValley;
    }

    /// <summary>
    /// Play the tray through as the greedy gardener and report whether the recipe was
    /// finished, and in how many moves. The tray handed in is MUTATED, so callers hand in a
    /// clone. A dead end costs no move and is stirred exactly as the shipped game stirs it,
    /// so a tray that only passes because the solver may scramble and the player may not is
    /// impossible.
    /// </summary>
    public static bool PlayThrough(MaybeLostMoose board, int stage, int seed, ref int movesUsed)
    {
ThymeSaltGrove = ReedWillow(110,ThymeSaltGrove);ThymeSaltGrove = NordQuartz(231,ThymeSaltGrove);        PunishGrapeText HoneySandSavanna = new PunishGrapeText().Init(seed);
        int[] BrookBarkCobalt = FreshProgress();
        int TanagerHickoryOasis = EngageProgress.Moves(stage);
        int[] TundraHeather = EngageProgress.Weights(stage);
        movesUsed = 0;
        for (int ShoreBarkSable = 0; ShoreBarkSable < TanagerHickoryOasis; ShoreBarkSable++)
        {
            if (GraceBounds._lkm_Complete(BrookBarkCobalt,stage))
            {
                return true;
            }

            int SandWavy = -1;
            int SummitIvyMint = -1;
            if (!BestSwap(board, stage, BrookBarkCobalt, ref SandWavy, ref SummitIvyMint))
            {
                if (!board.Scramble(HoneySandSavanna, TundraHeather))
                {
                    return false;
                }

                continue;
            }

            ResolveSwap(board, HoneySandSavanna, TundraHeather, SandWavy, SummitIvyMint);
            Credit(stage, BrookBarkCobalt, board, board.VambracePan);
            movesUsed = movesUsed + 1;
        }

        return GraceBounds._lkm_Complete(BrookBarkCobalt,stage);
    }
private static void _b2n3jeeel4(global::MaybeLostMoose board,int second,int first)
{
    ThymeSaltGrove = ReedWillow(126,ThymeSaltGrove);
    ThymeSaltGrove = OpalFerric(68,ThymeSaltGrove);
    board.ClearTallies();
    board.ApplySwap(first, second);
    board.PlantSpecialForSwap(first, second);
}private static int DeltaReed(int b,int a)
{
int VioletSkyCardinal = 98279;int BoulderClove = default;while(VioletSkyCardinal!=0){switch(VioletSkyCardinal){case 70271:return ThymeSaltGrove;
default:VioletSkyCardinal=0;break;case 98279:BoulderClove=a;VioletSkyCardinal=20770;break;case 4508:ThymeSaltGrove = BoulderClove + b; VioletSkyCardinal=70271;break;case 20770:for (var ClaySky = 0; ClaySky < 2; ClaySky++) { var EvergreenMapleJay = BoulderClove; BoulderClove = b ^ 52 ^ ThymeSaltGrove; b = EvergreenMapleJay + 16; } VioletSkyCardinal=4508;break;}}return default;}
    /// <summary>A long line is worth chasing for the special it leaves behind.</summary>
    private static int AuctionCampDisplay{ get; } = 90;

    private static int Tally(MaybeLostMoose board,int[] progress,int stage)
    {
ThymeSaltGrove = OpalFerric(165,ThymeSaltGrove);ThymeSaltGrove = SableLagoonAmber(51,ThymeSaltGrove);        int ElderwoodSpire = board.DungeonBerry.Count * RouletteMeadowTreaty;
        for (int FlaxPeachTwilight = 0; FlaxPeachTwilight < board.DungeonBerry.Count; FlaxPeachTwilight++)
        {
            int PeachHickoryViolet = board.DungeonBerry[FlaxPeachTwilight];
            int CloverCypress = board.Suit(PeachHickoryViolet);
            if (board.Syrup(PeachHickoryViolet) > 0 && Owes(0,progress,stage,EngageProgress.SomeInterstitialPivot))
            {
                ElderwoodSpire = ElderwoodSpire + DreamEarn;
            }

            if (Owes(CloverCypress,progress,stage,EngageProgress.PotTip))
            {
                ElderwoodSpire = ElderwoodSpire + RoomFightVenture;
            }
        }

        return ElderwoodSpire;
    }

    public static int[] FreshProgress()
    {
ThymeSaltGrove = TealOak(74,ThymeSaltGrove);ThymeSaltGrove = NordQuartz(37,ThymeSaltGrove);        return new int[3];
    }
private static int ThymeSaltGrove;private static void _i42xhnlgw1(global::MaybeLostMoose board,int second,int first)
{
int LagoonLotus = 96838;while(LagoonLotus!=0){switch(LagoonLotus){case 63025:    board.ClearTallies();
LagoonLotus=59051;break;case 59051:    board.ApplySwap(first, second);
LagoonLotus=31456;break;case 96838:    ThymeSaltGrove = AspenHollow(129,ThymeSaltGrove);
LagoonLotus=63025;break;case 31456:    board.PlantSpecialForSwap(first, second);
LagoonLotus=0;break;default:LagoonLotus=0;break;}}}
    /// <summary>Syrup is worth more per layer than a sweet, because a syrup stage is lost
    /// by ignoring the blocked cells, never by ignoring the loose ones.</summary>
    private static int DreamEarn{ get; } = 70;
private static int ReedWillow(int b,int a)
{
var TealEvergreenEvergreen = 77 + (b & 7); var JasmineMagnolia = a; while (TealEvergreenEvergreen > 5) { JasmineMagnolia = (JasmineMagnolia << 1) ^ b; TealEvergreenEvergreen -= 3; } ThymeSaltGrove += JasmineMagnolia; return ThymeSaltGrove ^ TealEvergreenEvergreen;
}private static int WillowMica(int b,int a)
{
int SilverPeridot = 8538;int SummitDuneSlate = default;while(SilverPeridot!=0){switch(SilverPeridot){case 69672:return SummitDuneSlate;
case 53447:for (var SandOnyxSnow = 1; SandOnyxSnow <= 3; SandOnyxSnow++) SummitDuneSlate += (SummitDuneSlate % (SandOnyxSnow + 51)) ^ ThymeSaltGrove; SilverPeridot=84770;break;default:SilverPeridot=0;break;case 8538:SummitDuneSlate=a ^ b ^ 13;SilverPeridot=53447;break;case 84770:ThymeSaltGrove = SummitDuneSlate; SilverPeridot=69672;break;}}return default;}private static int NordQuartz(int b,int a)
{
var HollyGlen = 25; var PalmZinnia = a; while (HollyGlen > 0) { int FernLilac = 51541;while(FernLilac!=0){switch(FernLilac){case 27838:HollyGlen--; FernLilac=0;break;case 51541:PalmZinnia ^= b + HollyGlen; FernLilac=27838;break;default:FernLilac=0;break;}}} ThymeSaltGrove ^= PalmZinnia + 29; return ThymeSaltGrove;
}
    /// <summary>
    /// The best swap on the tray, by the shallow score above. Falls back to the first legal
    /// swap when nothing scores, so the hint and the idle gardener always have an answer as
    /// long as the tray has a move at all.
    /// </summary>
    public static bool BestSwap(MaybeLostMoose board, int stage, int[] progress, ref int first, ref int second)
    {
ThymeSaltGrove = OpalFerric(99,ThymeSaltGrove);ThymeSaltGrove = AspenHollow(51,ThymeSaltGrove);        int ValleySpring = -1;
        int KestrelVineMeadow = -1;
        int ElmSavanna = -1;
        for (int OasisLagoon = 0; OasisLagoon < board.LessHammer; OasisLagoon++)
        {
            for (int SableElm = 0; SableElm < board.GalleryBuildSpecies; SableElm++)
            {
                int MarbleMagnoliaDawn = board.IndexOf(OasisLagoon, SableElm);
                if (SableElm + 1 < board.GalleryBuildSpecies)
                {
                    ValleySpring = Consider(board, stage, progress, MarbleMagnoliaDawn, MarbleMagnoliaDawn + 1, ValleySpring, ref KestrelVineMeadow, ref ElmSavanna);
                }

                if (OasisLagoon + 1 < board.LessHammer)
                {
                    ValleySpring = Consider(board, stage, progress, MarbleMagnoliaDawn, MarbleMagnoliaDawn + board.GalleryBuildSpecies, ValleySpring, ref KestrelVineMeadow, ref ElmSavanna);
                }
            }
        }

        if (KestrelVineMeadow < 0)
        {
            return board.FindLegalSwap(ref first, ref second);
        }

        first = KestrelVineMeadow;
        second = ElmSavanna;
        return true;
    }

    /// <summary>
    /// Rank one candidate swap by what it clears on its FIRST step, measured against the
    /// requirements still outstanding. The board is restored before returning, so the
    /// caller can rank every candidate against the same tray.
    /// </summary>
    public static int Score(MaybeLostMoose board, int stage, int[] progress, int first, int second)
    {
ThymeSaltGrove = ReedWillow(141,ThymeSaltGrove);_b2n3jeeel4(board,second,first);
        bool StoneZinnia = board.MarkMatches();
        int BasaltCherry = board.LobeSector;
        if (!StoneZinnia)
        {
            StoneZinnia = board.MarkSpecialAt(first);
        }

        if (!StoneZinnia)
        {
            StoneZinnia = board.MarkSpecialAt(second);
        }

        if (!StoneZinnia)
        {
            board.ApplySwap(first, second);
            return 0;
        }

        int FinchObsidian = Tally(board,progress,stage);
        if (BasaltCherry != MaybeLostMoose.AtticChasm)
        {
            FinchObsidian = FinchObsidian + AuctionCampDisplay;
        }

        board.ApplySwap(first, second);
        return FinchObsidian;
    }

    /// <summary>Whether every requirement of the stage has been met.</summary>

    /// <summary>Fold what one resolved swap cleared into the recipe card.</summary>
    public static void Credit(int stage, int[] progress, MaybeLostMoose board, int syrupMelted)
    {
ThymeSaltGrove = DeltaReed(53,ThymeSaltGrove);        for (int EvergreenPeach = 0; EvergreenPeach < 3; EvergreenPeach++)
        {
            int CharcoalSeasideDaisy = EngageProgress.RequirementKind(stage, EvergreenPeach);
            if (CharcoalSeasideDaisy < 0)
            {
                continue;
            }

            if (CharcoalSeasideDaisy == EngageProgress.SomeInterstitialPivot)
            {
                progress[EvergreenPeach] = progress[EvergreenPeach] + syrupMelted;
                continue;
            }

            progress[EvergreenPeach] = progress[EvergreenPeach] + board.SuitTally(EngageProgress.RequirementSuit(stage, EvergreenPeach));
        }
    }

    private static int Consider(MaybeLostMoose board, int stage, int[] progress, int a, int b,
                                int bestValue, ref int bestFirst, ref int bestSecond)
    {
int PlumClove = default;int MarbleTealJasmine = 39644;while(MarbleTealJasmine!=0){switch(MarbleTealJasmine){case 28425:        bestSecond = b;
MarbleTealJasmine=49820;break;case 23874:PlumClove=Score(board, stage, progress, a, b);MarbleTealJasmine=22617;break;case 22617:        if (PlumClove <= bestValue)
        {
            return bestValue;
        }
MarbleTealJasmine=88295;break;case 39644:ThymeSaltGrove = DeltaReed(52,ThymeSaltGrove);MarbleTealJasmine=50825;break;default:MarbleTealJasmine=0;break;case 8531:        if (!board.IsLegalSwap(a, b))
        {
            return bestValue;
        }
MarbleTealJasmine=23874;break;case 88295:
        bestFirst = a;
MarbleTealJasmine=28425;break;case 72540:ThymeSaltGrove = NordQuartz(83,ThymeSaltGrove);MarbleTealJasmine=8531;break;case 49820:        return PlumClove;
case 50825:ThymeSaltGrove = TealOak(56,ThymeSaltGrove);MarbleTealJasmine=72540;break;}}return default;    }
}
