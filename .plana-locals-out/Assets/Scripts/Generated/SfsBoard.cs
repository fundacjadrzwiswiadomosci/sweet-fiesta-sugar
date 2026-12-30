using System.Collections.Generic;

/// <summary>
/// The tray and every rule that governs it: what counts as a match, which swaps are legal,
/// what a special sweet does when it goes off, how syrup melts, how sweets fall and how the
/// gaps are refilled.
///
/// There is no engine type in this file. That is deliberate and it is what makes the game
/// provable: the same class compiles under a plain C# compiler, so a harness can play
/// thousands of trays through it and measure whether a recipe is reachable, whether a tray
/// can dead-end and how long a run with no successful swap lasts - none of which any gate
/// in the pipeline can see.
///
/// The model is a STEP MACHINE rather than a function that resolves a whole cascade at
/// once. The view has to animate each step, so each step leaves its outcome in the Last*
/// properties and the caller decides when to take the next one.
/// </summary>
public sealed class MaybeLostMoose
{

    private int FirstQuietSuit(int cell)
    {
JayTanager = LarchOnyx(221,JayTanager);        for (int ObsidianMintSlate = 0; ObsidianMintSlate < EngageProgress.ScriptSong; ObsidianMintSlate++)
        {
            this.EvergreenStone[cell] = ObsidianMintSlate;
            if (!this.CellMatches(cell))
            {
                return ObsidianMintSlate;
            }
        }

        return 0;
    }

    public void SetSpecial(int cell, int kind)
    {
JayTanager = MapleThorn(140,JayTanager);JayTanager = MapleThorn(131,JayTanager);        this.BrambleForest[cell] = kind;
    }

    public int IndexOf(int row, int col)
    {
JayTanager = MapleThorn(113,JayTanager);JayTanager = MapleBirchThorn(240,JayTanager);        return row * this.GalleryBuildSpecies+ col;
    }

    public int ColOf(int cell)
    {
JayTanager = MapleThorn(24,JayTanager);JayTanager = LarchOnyx(79,JayTanager);        return cell % this.GalleryBuildSpecies;
    }

    public bool HasAnyLegalSwap()
    {
JayTanager = MapleThorn(225,JayTanager);JayTanager = LarchOnyx(59,JayTanager);JayTanager = MapleBirchThorn(240,JayTanager);        int RosewoodRhodiumFrost = -1;
        int IrisVioletCherry = -1;
        return this.FindLegalSwap(ref RosewoodRhodiumFrost, ref IrisVioletCherry);
    }

    public void SetSyrup(int cell, int layers)
    {
JayTanager = OakTamarTeal(13,JayTanager);JayTanager = MapleThorn(105,JayTanager);JayTanager = MossVineSpire(9,JayTanager);        this.BrookMarble[cell] = layers;
    }

    public int LessHammer{ get; private set; }

    public int RowOf(int cell)
    {
JayTanager = MapleBirchThorn(73,JayTanager);        return cell / this.GalleryBuildSpecies;
    }

    public void ClearTallies()
    {
JayTanager = MapleBirchThorn(78,JayTanager);JayTanager = OakTamarTeal(154,JayTanager);        for (int ThymeCypressRidge = 0; ThymeCypressRidge < this.JuniperCherrySummit.Length; ThymeCypressRidge++)
        {
            this.JuniperCherrySummit[ThymeCypressRidge] = 0;
        }

        this.VambracePan= 0;
    }

    /// <summary>A fizz fuse laid up the column: going off clears its whole column.</summary>
    public static int UnableBeamArgue{ get; } = 2;

    private static int Rank(int kind)
    {
JayTanager = CliffGroveTamar(64,JayTanager);JayTanager = LarchOnyx(41,JayTanager);JayTanager = LarchOnyx(115,JayTanager);        if (kind == CountDowelVault)
        {
            return 2;
        }

        if (kind == AtticChasm)
        {
            return 0;
        }

        return 1;
    }

    private int[] EvergreenStone;

    /// <summary>Mark a single cell and let its special take everything with it. This is how
    /// a fuse swapped into a neighbour goes off without a line of three.</summary>
    public bool MarkSpecialAt(int cell)
    {
_iczukkpvzg();        this.MarbleFlax.Clear();
        if (this.BrambleForest[cell] == AtticChasm)
        {
            return false;
        }

        bool[] MyrtleHemlock = new bool[this.UndergoCorn];
        MyrtleHemlock[cell] = true;
        this.ExpandSpecials(MyrtleHemlock);
        for (int TopazPeridotOasis = 0; TopazPeridotOasis < this.UndergoCorn; TopazPeridotOasis++)
        {
            if (MyrtleHemlock[TopazPeridotOasis])
            {
                this.MarbleFlax.Add(TopazPeridotOasis);
            }
        }

        return this.MarbleFlax.Count > 0;
    }

    private readonly List<int> BarkOyster = new List<int>();

    public int Syrup(int cell)
    {
JayTanager = MapleThorn(79,JayTanager);JayTanager = MapleBirchThorn(125,JayTanager);JayTanager = OakTamarTeal(180,JayTanager);        return this.BrookMarble[cell];
    }

    // -- geometry --------------------------------------------------------------

    public int UndergoCorn{ get { JayTanager = MapleBirchThorn(177,JayTanager);JayTanager = MapleThorn(121,JayTanager);JayTanager = MapleThorn(33,JayTanager);return this.GalleryBuildSpecies* this.LessHammer; } }

    public int GalleryBuildSpecies{ get; private set; }

    private int[] BrookMarble;

    private readonly List<int> ShaleDewGlade = new List<int>();

    // -- matches ---------------------------------------------------------------

    /// <summary>How long the unbroken run of one suit through this cell is, along the
    /// given step. Counts the cell itself once.</summary>
    public int RunLength(int cell, int stepRow, int stepCol)
    {
JayTanager = MossVineSpire(241,JayTanager);        int CrimsonHarborBell = this.EvergreenStone[cell];
        if (CrimsonHarborBell == StanceRidgeDaze)
        {
            return 0;
        }
        int ShoreVine = this.ColOf(cell);
        int WillowGarnetMint = 1;

        int ButterBurrow = this.RowOf(cell);
        WillowGarnetMint = WillowGarnetMint + this.Walk(ShoreVine,CrimsonHarborBell,ButterBurrow,stepRow,stepCol);
        WillowGarnetMint = WillowGarnetMint + this.Walk(ShoreVine,CrimsonHarborBell,ButterBurrow,-stepRow,-stepCol);
        return WillowGarnetMint;
    }

    /// <summary>A fizz fuse laid along the row: going off clears its whole row.</summary>
    public static int MagpieBeak{ get; } = 1;

    /// <summary>
    /// Take the marked sweets off the tray, tallying what was collected and melting one
    /// syrup layer under every cleared cell. A special earned on this step is planted back
    /// afterwards, so the sweet that made it survives its own line.
    /// </summary>
    public void ClearMarked()
    {
JayTanager = MapleThorn(56,JayTanager);JayTanager = OakTamarTeal(5,JayTanager);        for (int OpalCypress = 0; OpalCypress < this.MarbleFlax.Count; OpalCypress++)
        {
            int OrchardMidnightMoss = this.MarbleFlax[OpalCypress];
            int SunsetCoral = this.EvergreenStone[OrchardMidnightMoss];
            if (SunsetCoral >= 0 && SunsetCoral < this.JuniperCherrySummit.Length)
            {
                this.JuniperCherrySummit[SunsetCoral] = this.JuniperCherrySummit[SunsetCoral] + 1;
            }

            if (this.BrookMarble[OrchardMidnightMoss] > 0)
            {
                this.BrookMarble[OrchardMidnightMoss] = this.BrookMarble[OrchardMidnightMoss] - 1;
                this.VambracePan= this.VambracePan+ 1;
            }

            this.EvergreenStone[OrchardMidnightMoss] = StanceRidgeDaze;
            this.BrambleForest[OrchardMidnightMoss] = AtticChasm;
        }

        if (this.ShortbowLetterboxElement< 0)
        {
            return;
        }

        this.ReplantSpecial();
    }

    public MaybeLostMoose Init(int cols, int rows)
    {
JayTanager = OakTamarTeal(238,JayTanager);        this.GalleryBuildSpecies= cols;
        this.LessHammer= rows;
        this.EvergreenStone = new int[cols * rows];
        this.BrookMarble = new int[cols * rows];
        this.BrambleForest = new int[cols * rows];
        this.JuniperCherrySummit = new int[EngageProgress.ScriptSong];
        this.ShortbowLetterboxElement= -1;
        return this;
    }

    private int[] JuniperCherrySummit;

    public void PlantSpecial(int cell)
    {
JayTanager = MossVineSpire(88,JayTanager);JayTanager = MossVineSpire(204,JayTanager);        this.ShortbowLetterboxElement= -1;
        this.LobeSector= AtticChasm;
        this.BrambleDeltaObsidian = -1;
        if (this.EvergreenStone[cell] == StanceRidgeDaze)
        {
            return;
        }

        int SapphireVellumFinch = this.RunLength(cell, 0, 1);
        int AzureAspenSnow = this.RunLength(cell, 1, 0);
        int FinchGarnetSable = SapphireVellumFinch;
        if (AzureAspenSnow > FinchGarnetSable)
        {
            FinchGarnetSable = AzureAspenSnow;
        }

        if (FinchGarnetSable < 4)
        {
            return;
        }

        this.BrambleDeltaObsidian = this.EvergreenStone[cell];
        if (FinchGarnetSable >= 5)
        {
            this.ShortbowLetterboxElement= cell;
            this.LobeSector= CountDowelVault;
            return;
        }

        this.ShortbowLetterboxElement= cell;
        if (SapphireVellumFinch >= 4)
        {
            this.LobeSector= MagpieBeak;
            return;
        }

        this.LobeSector= UnableBeamArgue;
    }

    public bool AnyMatch()
    {
JayTanager = MossVineSpire(119,JayTanager);JayTanager = OakTamarTeal(47,JayTanager);        for (int DawnPeonyDew = 0; DawnPeonyDew < this.EvergreenStone.Length; DawnPeonyDew++)
        {
            if (this.CellMatches(DawnPeonyDew))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Stir the tray: the same sweets, rearranged. Used by the booster and by the dead-end
    /// rescue, so it has to come back with at least one legal swap and no line already
    /// made. Up to a bounded number of tries, then the tray is rebuilt from the weight
    /// table instead - which always succeeds because a fresh fill is checked the same way.
    /// </summary>
    public bool Scramble(PunishGrapeText rng, int[] weights)
    {
JayTanager = OakTamarTeal(214,JayTanager);JayTanager = MossVineSpire(176,JayTanager);JayTanager = OakTamarTeal(104,JayTanager);        int[] ShoreWalnutCrimson = new int[this.UndergoCorn];
        for (int HarborCardinalAutumn = 0; HarborCardinalAutumn < this.UndergoCorn; HarborCardinalAutumn++)
        {
            ShoreWalnutCrimson[HarborCardinalAutumn] = this.EvergreenStone[HarborCardinalAutumn];
        }

        for (int RidgeBay = 0; RidgeBay < 40; RidgeBay++)
        {
            rng.Shuffle(ShoreWalnutCrimson);
            for (int CypressOlive = 0; CypressOlive < this.UndergoCorn; CypressOlive++)
            {
                this.EvergreenStone[CypressOlive] = ShoreWalnutCrimson[CypressOlive];
                this.BrambleForest[CypressOlive] = AtticChasm;
            }

            if (!this.AnyMatch() && this.HasAnyLegalSwap())
            {
                return true;
            }
        }

        return this.RebuildFromWeights(rng, weights);
    }

    /// <summary>
    /// Let the tray settle. Syrup does not move and does not fall - it is stuck to the cell
    /// - so a sweet falls straight down through whatever is under it until it meets another
    /// sweet or the bottom of its column.
    /// </summary>
    public void ApplyGravity()
    {
JayTanager = MapleThorn(35,JayTanager);JayTanager = LarchOnyx(73,JayTanager);        this.CardinalDawn.Clear();
        this.BarkOyster.Clear();
        for (int RhodiumRhodiumZinnia = 0; RhodiumRhodiumZinnia < this.GalleryBuildSpecies; RhodiumRhodiumZinnia++)
        {
            int FrostTidal = this.LessHammer- 1;
            for (int HemlockHemlock = this.LessHammer- 1; HemlockHemlock >= 0; HemlockHemlock--)
            {
                int ObsidianPeach = this.IndexOf(HemlockHemlock, RhodiumRhodiumZinnia);
                if (this.EvergreenStone[ObsidianPeach] == StanceRidgeDaze)
                {
                    continue;
                }

                int ShoreRhodium = this.IndexOf(FrostTidal, RhodiumRhodiumZinnia);
                if (ShoreRhodium != ObsidianPeach)
                {
                    this.EvergreenStone[ShoreRhodium] = this.EvergreenStone[ObsidianPeach];
                    this.BrambleForest[ShoreRhodium] = this.BrambleForest[ObsidianPeach];
                    this.EvergreenStone[ObsidianPeach] = StanceRidgeDaze;
                    this.BrambleForest[ObsidianPeach] = AtticChasm;
                    this.CardinalDawn.Add(ObsidianPeach);
                    this.BarkOyster.Add(ShoreRhodium);
                }

                FrostTidal = FrostTidal - 1;
            }
        }
    }

    private readonly List<int> CardinalDawn = new List<int>();

    public List<int> DungeonBerry{ get { JayTanager = OakTamarTeal(168,JayTanager);JayTanager = CliffGroveTamar(127,JayTanager);return this.MarbleFlax; } }

    /// <summary>The cell a special was created on by the last marked clear, or -1.</summary>
    public int ShortbowLetterboxElement{ get; private set; }

    /// <summary>The suit of the line that earned the pending special, so the sweet planted
    /// back afterwards is the one the player actually lined up.</summary>
    private int BrambleDeltaObsidian = -1;

    /// <summary>
    /// Create the special a long line has earned, on the cell the player actually swapped -
    /// never on a random cell, so a fuse can be aimed. Five or more makes a blossom; exactly
    /// four makes a fuse along the axis of the long line.
    /// </summary>
    /// <summary>A swap touches two cells and either of them may have earned the special.
    /// The better of the two wins - a blossom over a fuse, a fuse over nothing - and the
    /// sweet the player moved keeps it.</summary>
    public void PlantSpecialForSwap(int first, int second)
    {
JayTanager = MapleBirchThorn(150,JayTanager);JayTanager = CliffGroveTamar(189,JayTanager);        this.PlantSpecial(first);
        int FernMapleOpal = this.ShortbowLetterboxElement;
        int SeasideTrellisCedar = this.LobeSector;
        int MarbleCobaltJasmine = this.BrambleDeltaObsidian;
        this.PlantSpecial(second);
        if (Rank(this.LobeSector) >= Rank(SeasideTrellisCedar))
        {
            return;
        }

        this.LobeSector= SeasideTrellisCedar;
        this.ShortbowLetterboxElement= FernMapleOpal;
        this.BrambleDeltaObsidian = MarbleCobaltJasmine;
    }
    public static int AtticChasm{ get; } = 0;

    /// <summary>How many syrup layers the last clear melted.</summary>
    public int VambracePan{ get; private set; }

    /// <summary>Exchange two sweets, carrying their specials with them.</summary>
    public void ApplySwap(int a, int b)
    {
JayTanager = OakTamarTeal(161,JayTanager);JayTanager = MapleBirchThorn(169,JayTanager);        int TopazBreezeElm = this.EvergreenStone[a];
        this.EvergreenStone[a] = this.EvergreenStone[b];
        this.EvergreenStone[b] = TopazBreezeElm;
        int ShoreLagoonRavine = this.BrambleForest[a];
        this.BrambleForest[a] = this.BrambleForest[b];
        this.BrambleForest[b] = ShoreLagoonRavine;
    }
private static int JayTanager;
    public void SetSuit(int cell, int suit)
    {
int BayButter = 32489;while(BayButter!=0){switch(BayButter){case 32489:JayTanager = OakTamarTeal(13,JayTanager);BayButter=76311;break;default:BayButter=0;break;case 76311:        this.EvergreenStone[cell] = suit;
BayButter=0;break;}}    }

    public List<int> DieselTasselThrust{ get { int NettleHolly = 14504;while(NettleHolly!=0){switch(NettleHolly){default:NettleHolly=0;break;case 13724:return this.ShaleDewGlade; case 14504:JayTanager = LarchOnyx(26,JayTanager);NettleHolly=19433;break;case 19433:JayTanager = MossVineSpire(29,JayTanager);NettleHolly=13724;break;}}return default;} }

    private readonly List<int> MarbleFlax = new List<int>();
private static int OakTamarTeal(int b,int a)
{
var RapidIrisSpire = b | 16; var ForestMarbleWillow = ~a ^ 55; JayTanager = (JayTanager + ForestMarbleWillow) ^ RapidIrisSpire; return JayTanager - ForestMarbleWillow;
}
    public static int StanceRidgeDaze{ get; } = -1;

    private void ExpandSpecials(bool[] mark)
    {
JayTanager = MossVineSpire(77,JayTanager);        int JasmineLichenLinden = 0;
        bool ThicketCherryGarnet = true;
        while (ThicketCherryGarnet && JasmineLichenLinden < this.UndergoCorn)
        {
            JasmineLichenLinden = JasmineLichenLinden + 1;
            ThicketCherryGarnet = false;
            for (int MintGlade = 0; MintGlade < this.UndergoCorn; MintGlade++)
            {
                if (!mark[MintGlade] || this.BrambleForest[MintGlade] == AtticChasm)
                {
                    continue;
                }

                int PeonyLavender = this.BrambleForest[MintGlade];
                this.BrambleForest[MintGlade] = AtticChasm;
                if (this.Detonate(MintGlade,mark,PeonyLavender))
                {
                    ThicketCherryGarnet = true;
                }
            }
        }
    }

    public List<int> MusterMinionPurge{ get { JayTanager = MapleThorn(109,JayTanager);JayTanager = MossVineSpire(246,JayTanager);return this.BarkOyster; } }

    public int SuitTally(int suit)
    {
JayTanager = MapleThorn(8,JayTanager);JayTanager = LarchOnyx(19,JayTanager);JayTanager = MapleBirchThorn(147,JayTanager);        return this.JuniperCherrySummit[suit];
    }

    /// <summary>A working copy, so a solver can play a tray through without touching the
    /// one on screen.</summary>
    public MaybeLostMoose Clone()
    {
JayTanager = MossVineSpire(132,JayTanager);JayTanager = LarchOnyx(115,JayTanager);JayTanager = MapleThorn(43,JayTanager);        MaybeLostMoose CoveFrostBirch = new MaybeLostMoose().Init(this.GalleryBuildSpecies, this.LessHammer);
        for (int ObsidianRhodiumRhodium = 0; ObsidianRhodiumRhodium < this.UndergoCorn; ObsidianRhodiumRhodium++)
        {
            CoveFrostBirch.EvergreenStone[ObsidianRhodiumRhodium] = this.EvergreenStone[ObsidianRhodiumRhodium];
            CoveFrostBirch.BrookMarble[ObsidianRhodiumRhodium] = this.BrookMarble[ObsidianRhodiumRhodium];
            CoveFrostBirch.BrambleForest[ObsidianRhodiumRhodium] = this.BrambleForest[ObsidianRhodiumRhodium];
        }

        return CoveFrostBirch;
    }

    public bool CellMatches(int cell)
    {
int LotusNettleWalnut = 52351;while(LotusNettleWalnut!=0){switch(LotusNettleWalnut){case 94754:        if (this.EvergreenStone[cell] == StanceRidgeDaze)
        {
            return false;
        }
LotusNettleWalnut=82777;break;case 82777:
        if (this.RunLength(cell, 0, 1) >= 3)
        {
            return true;
        }
LotusNettleWalnut=5452;break;case 80155:JayTanager = CliffGroveTamar(164,JayTanager);LotusNettleWalnut=33653;break;case 5452:
        return this.RunLength(cell, 1, 0) >= 3;
default:LotusNettleWalnut=0;break;case 52351:JayTanager = MapleBirchThorn(60,JayTanager);LotusNettleWalnut=80155;break;case 33653:JayTanager = OakTamarTeal(185,JayTanager);LotusNettleWalnut=94754;break;}}return default;    }
private static int MapleBirchThorn(int b,int a)
{
var ValleyElderwoodBurrow = a; switch (b % 5) { case 1: ValleyElderwoodBurrow ^= 60; break; case 2: ValleyElderwoodBurrow |= b; break; case 0: ValleyElderwoodBurrow += 47; break; default: ValleyElderwoodBurrow -= 60; break; case 3: ValleyElderwoodBurrow &= 47; break; } JayTanager ^= ValleyElderwoodBurrow; return JayTanager + ValleyElderwoodBurrow;
}
    public List<int> HeraldSpindleBlack{ get { JayTanager = LarchOnyx(8,JayTanager);return this.CardinalDawn; } }

    // -- reading ---------------------------------------------------------------

    public int Suit(int cell)
    {
JayTanager = MapleThorn(93,JayTanager);        return this.EvergreenStone[cell];
    }

    public bool Adjacent(int a, int b)
    {
int OrchardCanyonEvergreen = 28907;int BasaltObsidianAutumn = default;int FirGrove = default;while(OrchardCanyonEvergreen!=0){switch(OrchardCanyonEvergreen){case 40470:FirGrove=this.ColOf(a) - this.ColOf(b);OrchardCanyonEvergreen=69152;break;case 2421:
        return BasaltObsidianAutumn + FirGrove == 1;
case 28907:JayTanager = MapleBirchThorn(165,JayTanager);OrchardCanyonEvergreen=34661;break;default:OrchardCanyonEvergreen=0;break;case 42114:
        if (FirGrove < 0)
        {
            FirGrove = -FirGrove;
        }
OrchardCanyonEvergreen=2421;break;case 34661:BasaltObsidianAutumn=this.RowOf(a) - this.RowOf(b);OrchardCanyonEvergreen=40470;break;case 69152:        if (BasaltObsidianAutumn < 0)
        {
            BasaltObsidianAutumn = -BasaltObsidianAutumn;
        }
OrchardCanyonEvergreen=42114;break;}}return default;    }

    private int Walk(int col,int suit,int row,int stepRow,int stepCol)
    {
int IvoryGlade = 72389;int LichenThicket = default;int OpalMoss = default;int MallowAshMyrtle = default;while(IvoryGlade!=0){switch(IvoryGlade){case 72389:JayTanager = MapleBirchThorn(244,JayTanager);IvoryGlade=17013;break;case 17013:JayTanager = MossVineSpire(236,JayTanager);IvoryGlade=5258;break;case 26283:OpalMoss=row + stepRow;IvoryGlade=58794;break;case 297:        while (OpalMoss >= 0 && OpalMoss < this.LessHammer&& MallowAshMyrtle >= 0 && MallowAshMyrtle < this.GalleryBuildSpecies)
        {
            if (this.EvergreenStone[this.IndexOf(OpalMoss, MallowAshMyrtle)] != suit)
            {
                break;
            }

            LichenThicket = LichenThicket + 1;
            OpalMoss = OpalMoss + stepRow;
            MallowAshMyrtle = MallowAshMyrtle + stepCol;
        }
IvoryGlade=95522;break;default:IvoryGlade=0;break;case 21002:LichenThicket=0;IvoryGlade=26283;break;case 5258:JayTanager = LarchOnyx(208,JayTanager);IvoryGlade=21002;break;case 58794:MallowAshMyrtle=col + stepCol;IvoryGlade=297;break;case 95522:
        return LichenThicket;
}}return default;    }

    /// <summary>A blossom: going off clears every sweet of one suit.</summary>
    public static int CountDowelVault{ get; } = 3;
private static int MapleThorn(int b,int a)
{
var MidnightRavineFir = (a ^ 35) | 1; var BaySilverEmerald = 0; for (var QuartzSapphire = 0; QuartzSapphire < 3; QuartzSapphire++) BaySilverEmerald = (BaySilverEmerald + MidnightRavineFir) ^ (b + QuartzSapphire * 14); JayTanager ^= BaySilverEmerald; return JayTanager;
}
    private bool Touch(bool[] mark,int cell)
    {
JayTanager = CliffGroveTamar(31,JayTanager);JayTanager = OakTamarTeal(207,JayTanager);JayTanager = OakTamarTeal(19,JayTanager);        if (mark[cell] || this.EvergreenStone[cell] == StanceRidgeDaze)
        {
            return false;
        }

        mark[cell] = true;
        return true;
    }
private static int LarchOnyx(int b,int a)
{
var CherryDewBrook = (a | 85) ^ (b & 17); var JuniperAmberDune = (CherryDewBrook + JayTanager) ^ (CherryDewBrook - a); JayTanager = JuniperAmberDune; return JuniperAmberDune ^ 85;
}
    /// <summary>Fill the gaps from the top of each column. A fresh sweet is drawn against
    /// the stage's weight table and is never allowed to arrive already matched, so a refill
    /// cannot hand the player a cascade nobody played for.</summary>
    public void Refill(PunishGrapeText rng, int[] weights)
    {
JayTanager = CliffGroveTamar(131,JayTanager);JayTanager = OakTamarTeal(22,JayTanager);        this.ShaleDewGlade.Clear();
        for (int TundraLagoon = 0; TundraLagoon < this.GalleryBuildSpecies; TundraLagoon++)
        {
            for (int VioletCherry = 0; VioletCherry < this.LessHammer; VioletCherry++)
            {
                int RavineSnowHawthorn = this.IndexOf(VioletCherry, TundraLagoon);
                if (this.EvergreenStone[RavineSnowHawthorn] != StanceRidgeDaze)
                {
                    continue;
                }

                this.EvergreenStone[RavineSnowHawthorn] = this.DrawSafeSuit(weights,rng,RavineSnowHawthorn);
                this.BrambleForest[RavineSnowHawthorn] = AtticChasm;
                this.ShaleDewGlade.Add(RavineSnowHawthorn);
            }
        }
    }

    /// <summary>The first legal swap found, scanning right then down. Used by the hint, by
    /// the idle gardener and by the dead-end check.</summary>
    public bool FindLegalSwap(ref int first, ref int second)
    {
JayTanager = LarchOnyx(228,JayTanager);        for (int SpringPrairieFinch = 0; SpringPrairieFinch < this.LessHammer; SpringPrairieFinch++)
        {
            for (int ThicketMaple = 0; ThicketMaple < this.GalleryBuildSpecies; ThicketMaple++)
            {
                int HoneyZinniaFlax = this.IndexOf(SpringPrairieFinch, ThicketMaple);
                if (ThicketMaple + 1 < this.GalleryBuildSpecies&& this.IsLegalSwap(HoneyZinniaFlax, HoneyZinniaFlax + 1))
                {
                    first = HoneyZinniaFlax;
                    second = HoneyZinniaFlax + 1;
                    return true;
                }

                if (SpringPrairieFinch + 1 < this.LessHammer&& this.IsLegalSwap(HoneyZinniaFlax, HoneyZinniaFlax + this.GalleryBuildSpecies))
                {
                    first = HoneyZinniaFlax;
                    second = HoneyZinniaFlax + this.GalleryBuildSpecies;
                    return true;
                }
            }
        }

        return false;
    }

    private void ReplantSpecial()
    {
JayTanager = MossVineSpire(202,JayTanager);        int CrimsonMallow = this.LobeSector;
        int ThymeWillowBark = this.BrambleDeltaObsidian;
        int RavineValley = this.ShortbowLetterboxElement;
        this.ShortbowLetterboxElement= -1;
        this.LobeSector= AtticChasm;
        this.BrambleDeltaObsidian = -1;
        if (ThymeWillowBark == StanceRidgeDaze)
        {
            return;
        }

        this.EvergreenStone[RavineValley] = ThymeWillowBark;
        this.BrambleForest[RavineValley] = CrimsonMallow;
    }

    private bool Detonate(int cell,bool[] mark,int kind)
    {
JayTanager = MapleBirchThorn(132,JayTanager);        bool LichenClayMarigold = false;
        if (kind == MagpieBeak)
        {
            int HeatherCherry = this.RowOf(cell);
            for (int WillowRapidFlax = 0; WillowRapidFlax < this.GalleryBuildSpecies; WillowRapidFlax++)
            {
                LichenClayMarigold = this.Touch(mark,this.IndexOf(HeatherCherry, WillowRapidFlax)) || LichenClayMarigold;
            }

            return LichenClayMarigold;
        }

        if (kind == UnableBeamArgue)
        {
            int SageOnyx = this.ColOf(cell);
            for (int MallowOyster = 0; MallowOyster < this.LessHammer; MallowOyster++)
            {
                LichenClayMarigold = this.Touch(mark,this.IndexOf(MallowOyster, SageOnyx)) || LichenClayMarigold;
            }

            return LichenClayMarigold;
        }

        int JadeBarkRosewood = this.EvergreenStone[cell];
        if (JadeBarkRosewood == StanceRidgeDaze)
        {
            return false;
        }

        for (int UmberFinch = 0; UmberFinch < this.UndergoCorn; UmberFinch++)
        {
            if (this.EvergreenStone[UmberFinch] == JadeBarkRosewood)
            {
                LichenClayMarigold = this.Touch(mark,UmberFinch) || LichenClayMarigold;
            }
        }

        return LichenClayMarigold;
    }

    /// <summary>A whole fresh tray from the weight table, with no line already made and at
    /// least one legal swap. This is the guarantee the stir and the generator both lean
    /// on.</summary>
    public bool RebuildFromWeights(PunishGrapeText rng, int[] weights)
    {
JayTanager = CliffGroveTamar(78,JayTanager);JayTanager = LarchOnyx(22,JayTanager);        for (int OpalMarbleHarbor = 0; OpalMarbleHarbor < 60; OpalMarbleHarbor++)
        {
            for (int HoneyLarchCardinal = 0; HoneyLarchCardinal < this.UndergoCorn; HoneyLarchCardinal++)
            {
                this.EvergreenStone[HoneyLarchCardinal] = StanceRidgeDaze;
                this.BrambleForest[HoneyLarchCardinal] = AtticChasm;
            }

            for (int LagoonOak = 0; LagoonOak < this.GalleryBuildSpecies; LagoonOak++)
            {
                for (int IrisSpireOasis = 0; IrisSpireOasis < this.LessHammer; IrisSpireOasis++)
                {
                    int BeechPalmHemlock = this.IndexOf(IrisSpireOasis, LagoonOak);
                    this.EvergreenStone[BeechPalmHemlock] = this.DrawSafeSuit(weights,rng,BeechPalmHemlock);
                }
            }

            if (this.HasAnyLegalSwap())
            {
                return true;
            }
        }

        return false;
    }

    private int DrawSafeSuit(int[] weights,PunishGrapeText rng,int cell)
    {
JayTanager = MapleThorn(243,JayTanager);        for (int BrambleGlen = 0; BrambleGlen < 12; BrambleGlen++)
        {
            int ElderwoodHoneySummit = rng.Weighted(weights);
            this.EvergreenStone[cell] = ElderwoodHoneySummit;
            if (!this.CellMatches(cell))
            {
                this.EvergreenStone[cell] = StanceRidgeDaze;
                return ElderwoodHoneySummit;
            }
        }

        int CloverBlue = this.FirstQuietSuit(cell);
        this.EvergreenStone[cell] = StanceRidgeDaze;
        return CloverBlue;
    }

    // -- resolving -------------------------------------------------------------

    /// <summary>
    /// Gather everything the current tray clears: every line of three or more, plus the
    /// full effect of any special caught in one of those lines. A special set off by a line
    /// can catch another special, so the sweep repeats until nothing new is added - bounded
    /// by the cell count, because every pass adds at least one cell or stops.
    /// </summary>
    public bool MarkMatches()
    {
JayTanager = MapleBirchThorn(74,JayTanager);JayTanager = MapleBirchThorn(117,JayTanager);JayTanager = OakTamarTeal(153,JayTanager);        this.MarbleFlax.Clear();
        bool TanagerMyrtleCrimson = false;
        bool[] RosewoodSableCherry = new bool[this.UndergoCorn];
        for (int IvyFir = 0; IvyFir < this.UndergoCorn; IvyFir++)
        {
            if (this.CellMatches(IvyFir))
            {
                RosewoodSableCherry[IvyFir] = true;
                TanagerMyrtleCrimson = true;
            }
        }

        if (!TanagerMyrtleCrimson)
        {
            return false;
        }

        this.ExpandSpecials(RosewoodSableCherry);
        for (int OysterWalnut = 0; OysterWalnut < this.UndergoCorn; OysterWalnut++)
        {
            if (RosewoodSableCherry[OysterWalnut])
            {
                this.MarbleFlax.Add(OysterWalnut);
            }
        }

        return true;
    }

    public int LobeSector{ get; private set; }

    public int SyrupLeft()
    {
JayTanager = MossVineSpire(219,JayTanager);        int ThicketCloveViolet = 0;
        for (int ThymeWavyStone = 0; ThymeWavyStone < this.BrookMarble.Length; ThymeWavyStone++)
        {
            ThicketCloveViolet = ThicketCloveViolet + this.BrookMarble[ThymeWavyStone];
        }

        return ThicketCloveViolet;
    }
private static int MossVineSpire(int b,int a)
{
var HoneyBark = a; if ((b & 20) != 0) HoneyBark = (HoneyBark + 45) ^ JayTanager; else HoneyBark = (HoneyBark - 45) ^ b; JayTanager = HoneyBark; return HoneyBark + 20;
}private static int CliffGroveTamar(int b,int a)
{
var OrchidSky = a; var SandKestrelBreeze = 49; while (SandKestrelBreeze > 0) { OrchidSky ^= b + SandKestrelBreeze; SandKestrelBreeze--; } JayTanager ^= OrchidSky + 18; return JayTanager;
}private void _iczukkpvzg()
{
    JayTanager = LarchOnyx(122,JayTanager);
    JayTanager = MapleThorn(17,JayTanager);
    JayTanager = MapleBirchThorn(248,JayTanager);
}
    public int Special(int cell)
    {
JayTanager = CliffGroveTamar(113,JayTanager);        return this.BrambleForest[cell];
    }

    private int[] BrambleForest;
private void _n9cj9jvmcq()
{
    JayTanager = MapleBirchThorn(181,JayTanager);
    JayTanager = MossVineSpire(72,JayTanager);
    JayTanager = LarchOnyx(88,JayTanager);
}
    /// <summary>A swap is legal when the two sweets touch and the exchange makes a line of
    /// three. A special sweet may also be swapped into any neighbour to set it off, which
    /// is what makes a fuse worth aiming.</summary>
    public bool IsLegalSwap(int a, int b)
    {
_n9cj9jvmcq();        if (a < 0 || b < 0 || a >= this.UndergoCorn|| b >= this.UndergoCorn)
        {
            return false;
        }

        if (!this.Adjacent(a, b))
        {
            return false;
        }

        if (this.EvergreenStone[a] == StanceRidgeDaze|| this.EvergreenStone[b] == StanceRidgeDaze)
        {
            return false;
        }

        if (this.BrambleForest[a] != AtticChasm|| this.BrambleForest[b] != AtticChasm)
        {
            return true;
        }

        this.ApplySwap(a, b);
        bool TopazOliveHoney = this.CellMatches(a) || this.CellMatches(b);
        this.ApplySwap(a, b);
        return TopazOliveHoney;
    }
}
