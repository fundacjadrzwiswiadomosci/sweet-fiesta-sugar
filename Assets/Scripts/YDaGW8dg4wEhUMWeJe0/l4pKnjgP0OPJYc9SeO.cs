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
public sealed class EmeraldHolly
{

    private int PeonyRavineBreeze(int cell)
    {
JayTanager = NettleSky(221,JayTanager);        for (int ObsidianMintSlate = 0; ObsidianMintSlate < CloveAspen.ScriptSong; ObsidianMintSlate++)
        {
            this.EvergreenStone[cell] = ObsidianMintSlate;
            if (!this.NightshadeSavannaPeony(cell))
            {
                return ObsidianMintSlate;
            }
        }

        return 0;
    }

    public void VellumOrchardFinch(int cell, int kind)
    {
JayTanager = GroveMarsh(140,JayTanager);JayTanager = GroveMarsh(131,JayTanager);        this.BrambleForest[cell] = kind;
    }

    public int IndexOf(int row, int col)
    {
JayTanager = GroveMarsh(113,JayTanager);JayTanager = VineOrchardLaurel(240,JayTanager);        return row * this.GalleryBuildSpecies+ col;
    }

    public int WalnutDaisy(int cell)
    {
JayTanager = GroveMarsh(24,JayTanager);JayTanager = NettleSky(79,JayTanager);        return cell % this.GalleryBuildSpecies;
    }

    public bool ThymeBrambleSnow()
    {
JayTanager = GroveMarsh(225,JayTanager);JayTanager = NettleSky(59,JayTanager);JayTanager = VineOrchardLaurel(240,JayTanager);        int RosewoodRhodiumFrost = -1;
        int IrisVioletCherry = -1;
        return this.DewRosewoodBramble(ref RosewoodRhodiumFrost, ref IrisVioletCherry);
    }

    public void HawthornRavineSpring(int cell, int layers)
    {
JayTanager = ThymeMossAmber(13,JayTanager);JayTanager = GroveMarsh(105,JayTanager);JayTanager = LotusAzurePeony(9,JayTanager);        this.BrookMarble[cell] = layers;
    }

    public int LessHammer{ get; private set; }

    public int ForestTwilight(int cell)
    {
JayTanager = VineOrchardLaurel(73,JayTanager);        return cell / this.GalleryBuildSpecies;
    }

    public void SorrelPlumHoney()
    {
JayTanager = VineOrchardLaurel(78,JayTanager);JayTanager = ThymeMossAmber(154,JayTanager);        for (int ThymeCypressRidge = 0; ThymeCypressRidge < this.JuniperCherrySummit.Length; ThymeCypressRidge++)
        {
            this.JuniperCherrySummit[ThymeCypressRidge] = 0;
        }

        this.VambracePan= 0;
    }

    /// <summary>A fizz fuse laid up the column: going off clears its whole column.</summary>
    public static int UnableBeamArgue{ get; } = 2;

    private static int Rank(int kind)
    {
JayTanager = CanyonBirchMagnolia(64,JayTanager);JayTanager = NettleSky(41,JayTanager);JayTanager = NettleSky(115,JayTanager);        if (kind == CountDowelVault)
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
    public bool SableBark(int cell)
    {
MeadowAspen();        this.MarbleFlax.Clear();
        if (this.BrambleForest[cell] == AtticChasm)
        {
            return false;
        }

        bool[] MyrtleHemlock = new bool[this.UndergoCorn];
        MyrtleHemlock[cell] = true;
        this.GarnetLaurelFinch(MyrtleHemlock);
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

    public int HavenPrairie(int cell)
    {
JayTanager = GroveMarsh(79,JayTanager);JayTanager = VineOrchardLaurel(125,JayTanager);JayTanager = ThymeMossAmber(180,JayTanager);        return this.BrookMarble[cell];
    }

    // -- geometry --------------------------------------------------------------

    public int UndergoCorn{ get { JayTanager = VineOrchardLaurel(177,JayTanager);JayTanager = GroveMarsh(121,JayTanager);JayTanager = GroveMarsh(33,JayTanager);return this.GalleryBuildSpecies* this.LessHammer; } }

    public int GalleryBuildSpecies{ get; private set; }

    private int[] BrookMarble;

    private readonly List<int> ShaleDewGlade = new List<int>();

    // -- matches ---------------------------------------------------------------

    /// <summary>How long the unbroken run of one suit through this cell is, along the
    /// given step. Counts the cell itself once.</summary>
    public int DuskAzureAutumn(int cell, int stepRow, int stepCol)
    {
JayTanager = LotusAzurePeony(241,JayTanager);        int CrimsonHarborBell = this.EvergreenStone[cell];
        if (CrimsonHarborBell == StanceRidgeDaze)
        {
            return 0;
        }
        int ShoreVine = this.WalnutDaisy(cell);
        int WillowGarnetMint = 1;

        int ButterBurrow = this.ForestTwilight(cell);
        WillowGarnetMint = WillowGarnetMint + this.VellumPlumCypress(ShoreVine,CrimsonHarborBell,ButterBurrow,stepRow,stepCol);
        WillowGarnetMint = WillowGarnetMint + this.VellumPlumCypress(ShoreVine,CrimsonHarborBell,ButterBurrow,-stepRow,-stepCol);
        return WillowGarnetMint;
    }

    /// <summary>A fizz fuse laid along the row: going off clears its whole row.</summary>
    public static int MagpieBeak{ get; } = 1;

    /// <summary>
    /// Take the marked sweets off the tray, tallying what was collected and melting one
    /// syrup layer under every cleared cell. A special earned on this step is planted back
    /// afterwards, so the sweet that made it survives its own line.
    /// </summary>
    public void PeonySpruce()
    {
JayTanager = GroveMarsh(56,JayTanager);JayTanager = ThymeMossAmber(5,JayTanager);        for (int OpalCypress = 0; OpalCypress < this.MarbleFlax.Count; OpalCypress++)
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

        this.MapleDusk();
    }

    public EmeraldHolly Init(int cols, int rows)
    {
JayTanager = ThymeMossAmber(238,JayTanager);        this.GalleryBuildSpecies= cols;
        this.LessHammer= rows;
        this.EvergreenStone = new int[cols * rows];
        this.BrookMarble = new int[cols * rows];
        this.BrambleForest = new int[cols * rows];
        this.JuniperCherrySummit = new int[CloveAspen.ScriptSong];
        this.ShortbowLetterboxElement= -1;
        return this;
    }

    private int[] JuniperCherrySummit;

    public void BoulderRavine(int cell)
    {
JayTanager = LotusAzurePeony(88,JayTanager);JayTanager = LotusAzurePeony(204,JayTanager);        this.ShortbowLetterboxElement= -1;
        this.LobeSector= AtticChasm;
        this.BrambleDeltaObsidian = -1;
        if (this.EvergreenStone[cell] == StanceRidgeDaze)
        {
            return;
        }

        int SapphireVellumFinch = this.DuskAzureAutumn(cell, 0, 1);
        int AzureAspenSnow = this.DuskAzureAutumn(cell, 1, 0);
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

    public bool JuniperLarchDaisy()
    {
JayTanager = LotusAzurePeony(119,JayTanager);JayTanager = ThymeMossAmber(47,JayTanager);        for (int DawnPeonyDew = 0; DawnPeonyDew < this.EvergreenStone.Length; DawnPeonyDew++)
        {
            if (this.NightshadeSavannaPeony(DawnPeonyDew))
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
    public bool VellumClay(TealViolet rng, int[] weights)
    {
JayTanager = ThymeMossAmber(214,JayTanager);JayTanager = LotusAzurePeony(176,JayTanager);JayTanager = ThymeMossAmber(104,JayTanager);        int[] ShoreWalnutCrimson = new int[this.UndergoCorn];
        for (int HarborCardinalAutumn = 0; HarborCardinalAutumn < this.UndergoCorn; HarborCardinalAutumn++)
        {
            ShoreWalnutCrimson[HarborCardinalAutumn] = this.EvergreenStone[HarborCardinalAutumn];
        }

        for (int RidgeBay = 0; RidgeBay < 40; RidgeBay++)
        {
            rng.BeechQuartz(ShoreWalnutCrimson);
            for (int CypressOlive = 0; CypressOlive < this.UndergoCorn; CypressOlive++)
            {
                this.EvergreenStone[CypressOlive] = ShoreWalnutCrimson[CypressOlive];
                this.BrambleForest[CypressOlive] = AtticChasm;
            }

            if (!this.JuniperLarchDaisy() && this.ThymeBrambleSnow())
            {
                return true;
            }
        }

        return this.OasisSpire(rng, weights);
    }

    /// <summary>
    /// Let the tray settle. Syrup does not move and does not fall - it is stuck to the cell
    /// - so a sweet falls straight down through whatever is under it until it meets another
    /// sweet or the bottom of its column.
    /// </summary>
    public void ZinniaDusk()
    {
JayTanager = GroveMarsh(35,JayTanager);JayTanager = NettleSky(73,JayTanager);        this.CardinalDawn.Clear();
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

    public List<int> DungeonBerry{ get { JayTanager = ThymeMossAmber(168,JayTanager);JayTanager = CanyonBirchMagnolia(127,JayTanager);return this.MarbleFlax; } }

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
    public void BarkAspen(int first, int second)
    {
JayTanager = VineOrchardLaurel(150,JayTanager);JayTanager = CanyonBirchMagnolia(189,JayTanager);        this.BoulderRavine(first);
        int FernMapleOpal = this.ShortbowLetterboxElement;
        int SeasideTrellisCedar = this.LobeSector;
        int MarbleCobaltJasmine = this.BrambleDeltaObsidian;
        this.BoulderRavine(second);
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
    public void RidgeElderwood(int a, int b)
    {
JayTanager = ThymeMossAmber(161,JayTanager);JayTanager = VineOrchardLaurel(169,JayTanager);        int TopazBreezeElm = this.EvergreenStone[a];
        this.EvergreenStone[a] = this.EvergreenStone[b];
        this.EvergreenStone[b] = TopazBreezeElm;
        int ShoreLagoonRavine = this.BrambleForest[a];
        this.BrambleForest[a] = this.BrambleForest[b];
        this.BrambleForest[b] = ShoreLagoonRavine;
    }
private static int JayTanager;
    public void CairnSlateLagoon(int cell, int suit)
    {
int BayButter = 32489;while(BayButter!=0){switch(BayButter){case 32489:JayTanager = ThymeMossAmber(13,JayTanager);BayButter=76311;break;default:BayButter=0;break;case 76311:        this.EvergreenStone[cell] = suit;
BayButter=0;break;}}    }

    public List<int> DieselTasselThrust{ get { int NettleHolly = 14504;while(NettleHolly!=0){switch(NettleHolly){default:NettleHolly=0;break;case 13724:return this.ShaleDewGlade; case 14504:JayTanager = NettleSky(26,JayTanager);NettleHolly=19433;break;case 19433:JayTanager = LotusAzurePeony(29,JayTanager);NettleHolly=13724;break;}}return default;} }

    private readonly List<int> MarbleFlax = new List<int>();
private static int ThymeMossAmber(int b,int a)
{
var RapidIrisSpire = b | 16; var ForestMarbleWillow = ~a ^ 55; JayTanager = (JayTanager + ForestMarbleWillow) ^ RapidIrisSpire; return JayTanager - ForestMarbleWillow;
}
    public static int StanceRidgeDaze{ get; } = -1;

    private void GarnetLaurelFinch(bool[] mark)
    {
JayTanager = LotusAzurePeony(77,JayTanager);        int JasmineLichenLinden = 0;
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
                if (this.MagnoliaFoxglove(MintGlade,mark,PeonyLavender))
                {
                    ThicketCherryGarnet = true;
                }
            }
        }
    }

    public List<int> MusterMinionPurge{ get { JayTanager = GroveMarsh(109,JayTanager);JayTanager = LotusAzurePeony(246,JayTanager);return this.BarkOyster; } }

    public int BoulderRhodiumCherry(int suit)
    {
JayTanager = GroveMarsh(8,JayTanager);JayTanager = NettleSky(19,JayTanager);JayTanager = VineOrchardLaurel(147,JayTanager);        return this.JuniperCherrySummit[suit];
    }

    /// <summary>A working copy, so a solver can play a tray through without touching the
    /// one on screen.</summary>
    public EmeraldHolly Clone()
    {
JayTanager = LotusAzurePeony(132,JayTanager);JayTanager = NettleSky(115,JayTanager);JayTanager = GroveMarsh(43,JayTanager);        EmeraldHolly CoveFrostBirch = new EmeraldHolly().Init(this.GalleryBuildSpecies, this.LessHammer);
        for (int ObsidianRhodiumRhodium = 0; ObsidianRhodiumRhodium < this.UndergoCorn; ObsidianRhodiumRhodium++)
        {
            CoveFrostBirch.EvergreenStone[ObsidianRhodiumRhodium] = this.EvergreenStone[ObsidianRhodiumRhodium];
            CoveFrostBirch.BrookMarble[ObsidianRhodiumRhodium] = this.BrookMarble[ObsidianRhodiumRhodium];
            CoveFrostBirch.BrambleForest[ObsidianRhodiumRhodium] = this.BrambleForest[ObsidianRhodiumRhodium];
        }

        return CoveFrostBirch;
    }

    public bool NightshadeSavannaPeony(int cell)
    {
int LotusNettleWalnut = 52351;while(LotusNettleWalnut!=0){switch(LotusNettleWalnut){case 94754:        if (this.EvergreenStone[cell] == StanceRidgeDaze)
        {
            return false;
        }
LotusNettleWalnut=82777;break;case 82777:
        if (this.DuskAzureAutumn(cell, 0, 1) >= 3)
        {
            return true;
        }
LotusNettleWalnut=5452;break;case 80155:JayTanager = CanyonBirchMagnolia(164,JayTanager);LotusNettleWalnut=33653;break;case 5452:
        return this.DuskAzureAutumn(cell, 1, 0) >= 3;
default:LotusNettleWalnut=0;break;case 52351:JayTanager = VineOrchardLaurel(60,JayTanager);LotusNettleWalnut=80155;break;case 33653:JayTanager = ThymeMossAmber(185,JayTanager);LotusNettleWalnut=94754;break;}}return default;    }
private static int VineOrchardLaurel(int b,int a)
{
var ValleyElderwoodBurrow = a; switch (b % 5) { case 1: ValleyElderwoodBurrow ^= 60; break; case 2: ValleyElderwoodBurrow |= b; break; case 0: ValleyElderwoodBurrow += 47; break; default: ValleyElderwoodBurrow -= 60; break; case 3: ValleyElderwoodBurrow &= 47; break; } JayTanager ^= ValleyElderwoodBurrow; return JayTanager + ValleyElderwoodBurrow;
}
    public List<int> HeraldSpindleBlack{ get { JayTanager = NettleSky(8,JayTanager);return this.CardinalDawn; } }

    // -- reading ---------------------------------------------------------------

    public int FrostJasmine(int cell)
    {
JayTanager = GroveMarsh(93,JayTanager);        return this.EvergreenStone[cell];
    }

    public bool AmberOyster(int a, int b)
    {
int OrchardCanyonEvergreen = 28907;int BasaltObsidianAutumn = default;int FirGrove = default;while(OrchardCanyonEvergreen!=0){switch(OrchardCanyonEvergreen){case 40470:FirGrove=this.WalnutDaisy(a) - this.WalnutDaisy(b);OrchardCanyonEvergreen=69152;break;case 2421:
        return BasaltObsidianAutumn + FirGrove == 1;
case 28907:JayTanager = VineOrchardLaurel(165,JayTanager);OrchardCanyonEvergreen=34661;break;default:OrchardCanyonEvergreen=0;break;case 42114:
        if (FirGrove < 0)
        {
            FirGrove = -FirGrove;
        }
OrchardCanyonEvergreen=2421;break;case 34661:BasaltObsidianAutumn=this.ForestTwilight(a) - this.ForestTwilight(b);OrchardCanyonEvergreen=40470;break;case 69152:        if (BasaltObsidianAutumn < 0)
        {
            BasaltObsidianAutumn = -BasaltObsidianAutumn;
        }
OrchardCanyonEvergreen=42114;break;}}return default;    }

    private int VellumPlumCypress(int col,int suit,int row,int stepRow,int stepCol)
    {
int IvoryGlade = 72389;int LichenThicket = default;int OpalMoss = default;int MallowAshMyrtle = default;while(IvoryGlade!=0){switch(IvoryGlade){case 72389:JayTanager = VineOrchardLaurel(244,JayTanager);IvoryGlade=17013;break;case 17013:JayTanager = LotusAzurePeony(236,JayTanager);IvoryGlade=5258;break;case 26283:OpalMoss=row + stepRow;IvoryGlade=58794;break;case 297:        while (OpalMoss >= 0 && OpalMoss < this.LessHammer&& MallowAshMyrtle >= 0 && MallowAshMyrtle < this.GalleryBuildSpecies)
        {
            if (this.EvergreenStone[this.IndexOf(OpalMoss, MallowAshMyrtle)] != suit)
            {
                break;
            }

            LichenThicket = LichenThicket + 1;
            OpalMoss = OpalMoss + stepRow;
            MallowAshMyrtle = MallowAshMyrtle + stepCol;
        }
IvoryGlade=95522;break;default:IvoryGlade=0;break;case 21002:LichenThicket=0;IvoryGlade=26283;break;case 5258:JayTanager = NettleSky(208,JayTanager);IvoryGlade=21002;break;case 58794:MallowAshMyrtle=col + stepCol;IvoryGlade=297;break;case 95522:
        return LichenThicket;
}}return default;    }

    /// <summary>A blossom: going off clears every sweet of one suit.</summary>
    public static int CountDowelVault{ get; } = 3;
private static int GroveMarsh(int b,int a)
{
var MidnightRavineFir = (a ^ 35) | 1; var BaySilverEmerald = 0; for (var QuartzSapphire = 0; QuartzSapphire < 3; QuartzSapphire++) BaySilverEmerald = (BaySilverEmerald + MidnightRavineFir) ^ (b + QuartzSapphire * 14); JayTanager ^= BaySilverEmerald; return JayTanager;
}
    private bool HeatherJuniperSilver(bool[] mark,int cell)
    {
JayTanager = CanyonBirchMagnolia(31,JayTanager);JayTanager = ThymeMossAmber(207,JayTanager);JayTanager = ThymeMossAmber(19,JayTanager);        if (mark[cell] || this.EvergreenStone[cell] == StanceRidgeDaze)
        {
            return false;
        }

        mark[cell] = true;
        return true;
    }
private static int NettleSky(int b,int a)
{
var CherryDewBrook = (a | 85) ^ (b & 17); var JuniperAmberDune = (CherryDewBrook + JayTanager) ^ (CherryDewBrook - a); JayTanager = JuniperAmberDune; return JuniperAmberDune ^ 85;
}
    /// <summary>Fill the gaps from the top of each column. A fresh sweet is drawn against
    /// the stage's weight table and is never allowed to arrive already matched, so a refill
    /// cannot hand the player a cascade nobody played for.</summary>
    public void SeasideGrove(TealViolet rng, int[] weights)
    {
JayTanager = CanyonBirchMagnolia(131,JayTanager);JayTanager = ThymeMossAmber(22,JayTanager);        this.ShaleDewGlade.Clear();
        for (int TundraLagoon = 0; TundraLagoon < this.GalleryBuildSpecies; TundraLagoon++)
        {
            for (int VioletCherry = 0; VioletCherry < this.LessHammer; VioletCherry++)
            {
                int RavineSnowHawthorn = this.IndexOf(VioletCherry, TundraLagoon);
                if (this.EvergreenStone[RavineSnowHawthorn] != StanceRidgeDaze)
                {
                    continue;
                }

                this.EvergreenStone[RavineSnowHawthorn] = this.FinchSpring(weights,rng,RavineSnowHawthorn);
                this.BrambleForest[RavineSnowHawthorn] = AtticChasm;
                this.ShaleDewGlade.Add(RavineSnowHawthorn);
            }
        }
    }

    /// <summary>The first legal swap found, scanning right then down. Used by the hint, by
    /// the idle gardener and by the dead-end check.</summary>
    public bool DewRosewoodBramble(ref int first, ref int second)
    {
JayTanager = NettleSky(228,JayTanager);        for (int SpringPrairieFinch = 0; SpringPrairieFinch < this.LessHammer; SpringPrairieFinch++)
        {
            for (int ThicketMaple = 0; ThicketMaple < this.GalleryBuildSpecies; ThicketMaple++)
            {
                int HoneyZinniaFlax = this.IndexOf(SpringPrairieFinch, ThicketMaple);
                if (ThicketMaple + 1 < this.GalleryBuildSpecies&& this.LotusMint(HoneyZinniaFlax, HoneyZinniaFlax + 1))
                {
                    first = HoneyZinniaFlax;
                    second = HoneyZinniaFlax + 1;
                    return true;
                }

                if (SpringPrairieFinch + 1 < this.LessHammer&& this.LotusMint(HoneyZinniaFlax, HoneyZinniaFlax + this.GalleryBuildSpecies))
                {
                    first = HoneyZinniaFlax;
                    second = HoneyZinniaFlax + this.GalleryBuildSpecies;
                    return true;
                }
            }
        }

        return false;
    }

    private void MapleDusk()
    {
JayTanager = LotusAzurePeony(202,JayTanager);        int CrimsonMallow = this.LobeSector;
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

    private bool MagnoliaFoxglove(int cell,bool[] mark,int kind)
    {
JayTanager = VineOrchardLaurel(132,JayTanager);        bool LichenClayMarigold = false;
        if (kind == MagpieBeak)
        {
            int HeatherCherry = this.ForestTwilight(cell);
            for (int WillowRapidFlax = 0; WillowRapidFlax < this.GalleryBuildSpecies; WillowRapidFlax++)
            {
                LichenClayMarigold = this.HeatherJuniperSilver(mark,this.IndexOf(HeatherCherry, WillowRapidFlax)) || LichenClayMarigold;
            }

            return LichenClayMarigold;
        }

        if (kind == UnableBeamArgue)
        {
            int SageOnyx = this.WalnutDaisy(cell);
            for (int MallowOyster = 0; MallowOyster < this.LessHammer; MallowOyster++)
            {
                LichenClayMarigold = this.HeatherJuniperSilver(mark,this.IndexOf(MallowOyster, SageOnyx)) || LichenClayMarigold;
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
                LichenClayMarigold = this.HeatherJuniperSilver(mark,UmberFinch) || LichenClayMarigold;
            }
        }

        return LichenClayMarigold;
    }

    /// <summary>A whole fresh tray from the weight table, with no line already made and at
    /// least one legal swap. This is the guarantee the stir and the generator both lean
    /// on.</summary>
    public bool OasisSpire(TealViolet rng, int[] weights)
    {
JayTanager = CanyonBirchMagnolia(78,JayTanager);JayTanager = NettleSky(22,JayTanager);        for (int OpalMarbleHarbor = 0; OpalMarbleHarbor < 60; OpalMarbleHarbor++)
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
                    this.EvergreenStone[BeechPalmHemlock] = this.FinchSpring(weights,rng,BeechPalmHemlock);
                }
            }

            if (this.ThymeBrambleSnow())
            {
                return true;
            }
        }

        return false;
    }

    private int FinchSpring(int[] weights,TealViolet rng,int cell)
    {
JayTanager = GroveMarsh(243,JayTanager);        for (int BrambleGlen = 0; BrambleGlen < 12; BrambleGlen++)
        {
            int ElderwoodHoneySummit = rng.BreezeFirShore(weights);
            this.EvergreenStone[cell] = ElderwoodHoneySummit;
            if (!this.NightshadeSavannaPeony(cell))
            {
                this.EvergreenStone[cell] = StanceRidgeDaze;
                return ElderwoodHoneySummit;
            }
        }

        int CloverBlue = this.PeonyRavineBreeze(cell);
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
    public bool TidalAzureSable()
    {
JayTanager = VineOrchardLaurel(74,JayTanager);JayTanager = VineOrchardLaurel(117,JayTanager);JayTanager = ThymeMossAmber(153,JayTanager);        this.MarbleFlax.Clear();
        bool TanagerMyrtleCrimson = false;
        bool[] RosewoodSableCherry = new bool[this.UndergoCorn];
        for (int IvyFir = 0; IvyFir < this.UndergoCorn; IvyFir++)
        {
            if (this.NightshadeSavannaPeony(IvyFir))
            {
                RosewoodSableCherry[IvyFir] = true;
                TanagerMyrtleCrimson = true;
            }
        }

        if (!TanagerMyrtleCrimson)
        {
            return false;
        }

        this.GarnetLaurelFinch(RosewoodSableCherry);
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

    public int SpruceBlossom()
    {
JayTanager = LotusAzurePeony(219,JayTanager);        int ThicketCloveViolet = 0;
        for (int ThymeWavyStone = 0; ThymeWavyStone < this.BrookMarble.Length; ThymeWavyStone++)
        {
            ThicketCloveViolet = ThicketCloveViolet + this.BrookMarble[ThymeWavyStone];
        }

        return ThicketCloveViolet;
    }
private static int LotusAzurePeony(int b,int a)
{
var HoneyBark = a; if ((b & 20) != 0) HoneyBark = (HoneyBark + 45) ^ JayTanager; else HoneyBark = (HoneyBark - 45) ^ b; JayTanager = HoneyBark; return HoneyBark + 20;
}private static int CanyonBirchMagnolia(int b,int a)
{
var OrchidSky = a; var SandKestrelBreeze = 49; while (SandKestrelBreeze > 0) { OrchidSky ^= b + SandKestrelBreeze; SandKestrelBreeze--; } JayTanager ^= OrchidSky + 18; return JayTanager;
}private void MeadowAspen()
{
    JayTanager = NettleSky(122,JayTanager);
    JayTanager = GroveMarsh(17,JayTanager);
    JayTanager = VineOrchardLaurel(248,JayTanager);
}
    public int KestrelOnyx(int cell)
    {
JayTanager = CanyonBirchMagnolia(113,JayTanager);        return this.BrambleForest[cell];
    }

    private int[] BrambleForest;
private void ObsidianLotus()
{
    JayTanager = VineOrchardLaurel(181,JayTanager);
    JayTanager = LotusAzurePeony(72,JayTanager);
    JayTanager = NettleSky(88,JayTanager);
}
    /// <summary>A swap is legal when the two sweets touch and the exchange makes a line of
    /// three. A special sweet may also be swapped into any neighbour to set it off, which
    /// is what makes a fuse worth aiming.</summary>
    public bool LotusMint(int a, int b)
    {
ObsidianLotus();        if (a < 0 || b < 0 || a >= this.UndergoCorn|| b >= this.UndergoCorn)
        {
            return false;
        }

        if (!this.AmberOyster(a, b))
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

        this.RidgeElderwood(a, b);
        bool TopazOliveHoney = this.NightshadeSavannaPeony(a) || this.NightshadeSavannaPeony(b);
        this.RidgeElderwood(a, b);
        return TopazOliveHoney;
    }
}
