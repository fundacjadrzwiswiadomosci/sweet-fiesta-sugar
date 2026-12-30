using UnityEngine;

/// <summary>
/// Everything the garden remembers between sessions, and the only place this app writes to
/// disk.
///
/// It is PlayerPrefs and nothing else: the game is fully offline, there is no account, no
/// server and no file of its own, so a force-stop and a relaunch in airplane mode come back
/// to exactly the stage, stars, recipes, garden pieces, basket and options the player left.
///
/// The values are read once into static properties and written back on every change, so the
/// rest of the app never touches a key. Keys are plain literals, deliberately short and
/// unmistakable, and they never change: a renamed key is a player's progress silently thrown
/// away on an update.
///
/// Stars live two bits per stage inside one number and the discovered recipes and claimed
/// garden pieces one bit each, because a dozen separate keys is a dozen chances for a
/// partial write to leave the garden in a state that never existed.
/// </summary>
public static class TribeFifty
{
private static int RidgeLarchVesper(int b,int a)
{
var PrairieSlate = b + 53; var SilverRhodiumOlive = a; SilverRhodiumOlive ^= PrairieSlate >> 1; PrairieSlate += SilverRhodiumOlive & 40; CharcoalMarsh = SilverRhodiumOlive + PrairieSlate; return CharcoalMarsh;
}
    /// <summary>One bit per garden piece the player has actually claimed. A piece can be
    /// EARNED without being claimed - that is what the rewards sheet is for.</summary>
    public static int DelightTrenchStore{ get; private set; }

    /// <summary>The calendar day the daily challenge was last attempted, as yyyyMMdd.</summary>
    public static int IsleInscription{ get; private set; }

    public static void SetTimedRecipes(bool value)
    {
CharcoalMarsh = LimeGrove(98,CharcoalMarsh);        EnsureReady();
SourceHolsterDue= value;
        PlayerPrefs.SetInt(IncomeSenateBoss, BitOf(value));
        PlayerPrefs.Save();
    }
private static int GroveHollow(int b,int a)
{
var NettleLilac = a ^ b ^ 20; for (var DuneKestrelSorrel = 1; DuneKestrelSorrel <= 3; DuneKestrelSorrel++) NettleLilac += (NettleLilac % (DuneKestrelSorrel + 48)) ^ CharcoalMarsh; CharcoalMarsh = NettleLilac; return NettleLilac;
}
    /// <summary>How long a tween should really run, with calm motion folded in. Every
    /// animation in the game asks this rather than using its own constant, which is what
    /// makes the option a real setting instead of a label.</summary>
    public static float Beat(float seconds)
    {
CharcoalMarsh = GroveHollow(211,CharcoalMarsh);CharcoalMarsh = SpireSpireOpal(231,CharcoalMarsh);CharcoalMarsh = GroveHollow(12,CharcoalMarsh);        EnsureReady();
        if (PetalCoast)
        {
            return seconds * HelmImp.EnergyFrostbite;
        }

        return seconds;
    }

    private static string PlainSternTrack{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 28, 30, 153, 59, 42, 249});

    public static bool GardenOpen(int garden)
    {
CharcoalMarsh = SpireSpireOpal(240,CharcoalMarsh);CharcoalMarsh = BriarPine(147,CharcoalMarsh);        EnsureReady();
        return TotalStars() >= EngageProgress.GardenStars(garden);
    }

    public static void SetCalmMotion(bool value)
    {
CharcoalMarsh = LimeGrove(36,CharcoalMarsh);        EnsureReady();
PetalCoast= value;
        PlayerPrefs.SetInt(MuscleHealthbarShale, BitOf(value));
        PlayerPrefs.Save();
    }

    private static string MarinaFragmovie{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 27, 3, 140, 36, 61, 227, 233, 107});

    public static bool RecipeFound(int recipe)
    {
CharcoalMarsh = GroveHollow(241,CharcoalMarsh);CharcoalMarsh = GroveHollow(111,CharcoalMarsh);CharcoalMarsh = RidgeLarchVesper(46,CharcoalMarsh);        EnsureReady();
        if (recipe < 0 || recipe >= EngageProgress.FamousLady)
        {
            return false;
        }

        return (IncludeFund& (1 << recipe)) != 0;
    }

    public static int TotalStars()
    {
CharcoalMarsh = BriarPine(47,CharcoalMarsh);CharcoalMarsh = ThornDune(229,CharcoalMarsh);CharcoalMarsh = GaleGable(37,CharcoalMarsh);        EnsureReady();
        int BlossomBirchBramble = 0;
        for (int BurrowGladeFinch = 1; BurrowGladeFinch <= EngageProgress.FetterPremiumToast; BurrowGladeFinch++)
        {
            BlossomBirchBramble = BlossomBirchBramble + StarsOf(BurrowGladeFinch);
        }

        return BlossomBirchBramble;
    }
private static int LimeGrove(int b,int a)
{
var MagnoliaLagoonShale = a * 81 - b * 49; var OpalLagoonBark = MagnoliaLagoonShale ^ (MagnoliaLagoonShale >> 8); CharcoalMarsh = (CharcoalMarsh + OpalLagoonBark) & 268435455; return CharcoalMarsh ^ 81;
}private static int GaleGable(int b,int a)
{
var SpireWalnutEbony = b ^ 42; var SageClay = a ^ 31; var RavineCedar = (SageClay + SpireWalnutEbony) ^ (SageClay - SpireWalnutEbony); CharcoalMarsh ^= RavineCedar; return RavineCedar + CharcoalMarsh;
}private static int BriarPine(int b,int a)
{
var LichenJadeJay = unchecked(a * a + b * 56); var LindenCairnCoal = unchecked(LichenJadeJay ^ (LichenJadeJay >> 4) ^ 7); CharcoalMarsh = CharcoalMarsh + LindenCairnCoal; return CharcoalMarsh;
}
    /// <summary>Two bits per stage: how many stars it was finished with, zero for a stage
    /// nobody has cleared.</summary>
    public static int DailyInsist{ get; private set; }
    private static string AuctionLiverPrince{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 28, 2, 153, 44, 42});

    /// <summary>The highest stage the player may open: one past the last cleared one, held
    /// back when the garden it belongs to still wants stars.</summary>
    public static bool StageOpen(int stage)
    {
int ButterHavenGranite = default;int CopperGlade = 21019;while(CopperGlade!=0){switch(CopperGlade){case 61036:        if (TotalStars() < EngageProgress.GardenStars(EngageProgress.GardenOf(ButterHavenGranite)))
        {
            return false;
        }
CopperGlade=79066;break;case 79066:
        if (ButterHavenGranite == 1)
        {
            return true;
        }
CopperGlade=17230;break;case 42020:        EnsureReady();
CopperGlade=25725;break;case 21019:CharcoalMarsh = ThornDune(99,CharcoalMarsh);CopperGlade=42020;break;default:CopperGlade=0;break;case 25725:ButterHavenGranite=EngageProgress.Clamp(stage);CopperGlade=61036;break;case 17230:
        return StarsOf(ButterHavenGranite - 1) > 0;
}}return default;    }
private static void _dpk36ydprm()
{
    CharcoalMarsh = RidgeLarchVesper(114,CharcoalMarsh);
    CharcoalMarsh = GaleGable(137,CharcoalMarsh);
    CharcoalMarsh = AspenEmberVerde(141,CharcoalMarsh);
    EnsureReady();
}private static int ThornDune(int b,int a)
{
var ElderwoodAsh = ~ (b + 40) ^ a; var ShaleSavanna = ~ (a + 92) ^ b; CharcoalMarsh = (CharcoalMarsh + ShaleSavanna) ^ ElderwoodAsh; return CharcoalMarsh;
}
    private static string AdvantageDais{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 12, 26, 153, 34, 34, 239, 236});

    public static bool DailySpent()
    {
CharcoalMarsh = GroveHollow(182,CharcoalMarsh);CharcoalMarsh = BriarPine(245,CharcoalMarsh);CharcoalMarsh = RidgeLarchVesper(37,CharcoalMarsh);        EnsureReady();
        return IsleInscription== Today();
    }
private static int SpireSpireOpal(int b,int a)
{
var VellumLindenFir = a; switch ((b + 32) & 3) { default: VellumLindenFir |= 32; break; case 2: VellumLindenFir -= b; break; case 0: VellumLindenFir += 9; break; case 1: VellumLindenFir ^= CharcoalMarsh; break; } CharcoalMarsh ^= VellumLindenFir; return CharcoalMarsh;
}
    public static void ClaimDecor(int piece)
    {
int GarnetRhodiumValley = 38600;while(GarnetRhodiumValley!=0){switch(GarnetRhodiumValley){case 35102:        PlayerPrefs.SetInt(AdvantageDais, DelightTrenchStore);
GarnetRhodiumValley=80471;break;case 61858:        if (piece < 0 || piece >= EngageProgress.GloryKioskBriar)
        {
            return;
        }
GarnetRhodiumValley=22913;break;case 42986:CharcoalMarsh = SpireSpireOpal(106,CharcoalMarsh);GarnetRhodiumValley=67139;break;case 38600:CharcoalMarsh = GroveHollow(48,CharcoalMarsh);GarnetRhodiumValley=42986;break;default:GarnetRhodiumValley=0;break;case 22913:DelightTrenchStore= DelightTrenchStore| (1 << piece);
GarnetRhodiumValley=35102;break;case 80471:        PlayerPrefs.Save();
GarnetRhodiumValley=0;break;case 67139:        EnsureReady();
GarnetRhodiumValley=61858;break;}}    }

    private static string LikeOwner{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 29, 19, 155, 34, 63, 239, 251});

    /// <summary>
    /// Start the garden over. This wipes the progression - stage, stars, recipes, garden
    /// pieces, basket and the daily record - and deliberately KEEPS the four options, which
    /// are preferences rather than progress: a player who needs clear shapes still needs
    /// them on a fresh garden.
    /// </summary>
    public static void ResetGarden()
    {
CharcoalMarsh = AspenEmberVerde(45,CharcoalMarsh);_d0ofknv0ts();
DailyInsist= 0;
IncludeFund= 0;
DelightTrenchStore= 0;
VacationStone= 0;
IsleInscription= 0;
ZephyrYardElastico= 0;
        for (int PeonyCopperClove = 0; PeonyCopperClove < GraceBounds.VermilionAmberBreeze.Length; PeonyCopperClove++)
        {
            GraceBounds.VermilionAmberBreeze[PeonyCopperClove] = 0;
            PlayerPrefs.SetInt(RoleRunner+ PeonyCopperClove.ToString(), 0);
        }

        PlayerPrefs.SetInt(AuctionLiverPrince, AbilityPoem);
        PlayerPrefs.SetInt(ChestplateWeb, 0);
        PlayerPrefs.SetInt(LikeOwner, 0);
        PlayerPrefs.SetInt(AdvantageDais, 0);
        PlayerPrefs.SetInt(DecadeReserve, 0);
        PlayerPrefs.SetInt(SeemJailGalleon, 0);
        PlayerPrefs.SetInt(DroneLearnAnvil, 0);
        PlayerPrefs.Save();
    }

    public static void SetTutorialSeen(bool value)
    {
int FrostCobalt = 17620;while(FrostCobalt!=0){switch(FrostCobalt){case 66882:        EnsureReady();
FrostCobalt=54478;break;case 54478:MobPathVoidwalker= value;
FrostCobalt=27487;break;case 27487:        PlayerPrefs.SetInt(MarinaFragmovie, BitOf(value));
FrostCobalt=51229;break;case 17620:CharcoalMarsh = AspenEmberVerde(34,CharcoalMarsh);FrostCobalt=66882;break;default:FrostCobalt=0;break;case 51229:        PlayerPrefs.Save();
FrostCobalt=0;break;}}    }

    /// <summary>Record a finish. Stars only ever go UP - replaying a stage for a better
    /// result is encouraged, and losing the old result for trying would not be.</summary>
    public static void RecordStars(int stage, int stars)
    {
CharcoalMarsh = AspenEmberVerde(23,CharcoalMarsh);        EnsureReady();
        int PineNightshade = EngageProgress.Clamp(stage) - 1;
        int ValleyNightshade = StarsOf(stage);
        if (stars <= ValleyNightshade)
        {
            return;
        }

        _v7ri6o7fge(PineNightshade,stars);
        PlayerPrefs.Save();
    }

    // -- the daily challenge ---------------------------------------------------

    /// <summary>Today as yyyyMMdd, which is also the number the daily tray is seeded
    /// from.</summary>
    public static int Today()
    {
CharcoalMarsh = RidgeLarchVesper(105,CharcoalMarsh);CharcoalMarsh = ThornDune(98,CharcoalMarsh);        System.DateTime BayFoxglove = System.DateTime.Now;
        return BayFoxglove.Year * 10000 + BayFoxglove.Month * 100 + BayFoxglove.Day;
    }


    /// <summary>The stage the garden is standing on - the one the hub's PLAY opens.</summary>
    public static int AbilityPoem{ get; private set; } = 1;

    public static void SetBasket(int value)
    {
CharcoalMarsh = SpireSpireOpal(118,CharcoalMarsh);        EnsureReady();
VacationStone= Mathf.Clamp(value, 0, HelmImp.AuroraMerry);
        PlayerPrefs.SetInt(DecadeReserve, VacationStone);
        PlayerPrefs.Save();
    }

    /// <summary>Read once, lazily, so no load happens before the template has finished its
    /// own start-up. Every reader calls this rather than relying on an order of Start
    /// calls.</summary>
    public static void EnsureReady()
    {
CharcoalMarsh = GroveHollow(21,CharcoalMarsh);CharcoalMarsh = RidgeLarchVesper(97,CharcoalMarsh);        if (CopperSilverSorrel)
        {
            return;
        }

        CopperSilverSorrel = true;
AbilityPoem= EngageProgress.Clamp(PlayerPrefs.GetInt(AuctionLiverPrince, 1));
DailyInsist= PlayerPrefs.GetInt(ChestplateWeb, 0);
IncludeFund= PlayerPrefs.GetInt(LikeOwner, 0);
DelightTrenchStore= PlayerPrefs.GetInt(AdvantageDais, 0);
VacationStone= Mathf.Clamp(PlayerPrefs.GetInt(DecadeReserve, 0), 0, HelmImp.AuroraMerry);
IsleInscription= PlayerPrefs.GetInt(SeemJailGalleon, 0);
ZephyrYardElastico= PlayerPrefs.GetInt(DroneLearnAnvil, 0);
TranslateHappen= PlayerPrefs.GetInt(PlainSternTrack, 0) != 0;
PetalCoast= PlayerPrefs.GetInt(MuscleHealthbarShale, 0) != 0;
SourceHolsterDue= PlayerPrefs.GetInt(IncomeSenateBoss, 0) != 0;
MobPathVoidwalker= PlayerPrefs.GetInt(MarinaFragmovie, 0) != 0;
        LoadTallies();
    }

    private static string MuscleHealthbarShale{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 12, 23, 148, 38});

    public static bool DecorClaimed(int piece)
    {
CharcoalMarsh = BriarPine(86,CharcoalMarsh);        EnsureReady();
        return (DelightTrenchStore& (1 << piece)) != 0;
    }
private static void _v7ri6o7fge(int index,int stars)
{
DailyInsist= DailyInsist& ~(3 << (index * 2));
DailyInsist= DailyInsist| ((stars & 3) << (index * 2));
    PlayerPrefs.SetInt(ChestplateWeb, DailyInsist);
}
    private static string IncomeSenateBoss{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 27, 31, 149, 46, 43});

    // -- garden pieces ---------------------------------------------------------

    public static bool DecorEarned(int piece)
    {
CharcoalMarsh = BriarPine(156,CharcoalMarsh);CharcoalMarsh = ThornDune(95,CharcoalMarsh);        EnsureReady();
        return EngageProgress.DecorEarned(piece, StagesCleared(), RecipesFound(), ZephyrYardElastico);
    }
private static void _d0ofknv0ts()
{
    CharcoalMarsh = GaleGable(171,CharcoalMarsh);
    EnsureReady();
AbilityPoem= 1;
}
    // -- ingredients, recipes and the basket -----------------------------------

    public static int Tally(int suit)
    {
CharcoalMarsh = LimeGrove(138,CharcoalMarsh);CharcoalMarsh = BriarPine(74,CharcoalMarsh);CharcoalMarsh = BriarPine(34,CharcoalMarsh);        EnsureReady();
        if (suit < 0 || suit >= GraceBounds.VermilionAmberBreeze.Length)
        {
            return 0;
        }

        return GraceBounds.VermilionAmberBreeze[suit];
    }

    public static void AddTally(int suit, int count)
    {
CharcoalMarsh = RidgeLarchVesper(28,CharcoalMarsh);        EnsureReady();
        if (suit < 0 || suit >= GraceBounds.VermilionAmberBreeze.Length || count <= 0)
        {
            return;
        }

        GraceBounds.VermilionAmberBreeze[suit] = GraceBounds.VermilionAmberBreeze[suit] + count;
        PlayerPrefs.SetInt(RoleRunner+ suit.ToString(), GraceBounds.VermilionAmberBreeze[suit]);
        PlayerPrefs.Save();
    }

    /// <summary>Calm motion: every cascade, fall and pop runs shorter and the idle loops
    /// stop.</summary>
    public static bool PetalCoast{ get; private set; }

    private static int BitOf(bool value)
    {
CharcoalMarsh = GaleGable(110,CharcoalMarsh);        if (value)
        {
            return 1;
        }

        return 0;
    }

    public static bool MobPathVoidwalker{ get; private set; }

    private static string DroneLearnAnvil{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 11, 23, 145, 39, 54, 253, 225, 105, 132});
private static int CharcoalMarsh;
    public static int PendingCount()
    {
CharcoalMarsh = ThornDune(60,CharcoalMarsh);        EnsureReady();
        int SnowUmber = 0;
        for (int OrchidSorrelMidnight = 0; OrchidSorrelMidnight < EngageProgress.GloryKioskBriar; OrchidSorrelMidnight++)
        {
            if (DecorPending(OrchidSorrelMidnight))
            {
                SnowUmber = SnowUmber + 1;
            }
        }

        return SnowUmber;
    }

    /// <summary>The stage the hub offers next: the first one that is open and unfinished,
    /// or the last one once the garden is complete.</summary>
    public static int NextStage()
    {
CharcoalMarsh = RidgeLarchVesper(88,CharcoalMarsh);        EnsureReady();
        for (int EmberStone = 1; EmberStone <= EngageProgress.FetterPremiumToast; EmberStone++)
        {
            if (StageOpen(EmberStone) && StarsOf(EmberStone) == 0)
            {
                return EmberStone;
            }
        }

        for (int PalmMint = EngageProgress.FetterPremiumToast; PalmMint >= 1; PalmMint--)
        {
            if (StageOpen(PalmMint))
            {
                return PalmMint;
            }
        }

        return 1;
    }

    // -- options ---------------------------------------------------------------

    public static void SetClearShapes(bool value)
    {
CharcoalMarsh = GroveHollow(21,CharcoalMarsh);        EnsureReady();
TranslateHappen= value;
        PlayerPrefs.SetInt(PlainSternTrack, BitOf(value));
        PlayerPrefs.Save();
    }
private static int AspenEmberVerde(int b,int a)
{
var MeadowLagoon = (a + 81) ^ (b - 31); var CrimsonVineMoss = (MeadowLagoon << 2) ^ (MeadowLagoon >> 1); CharcoalMarsh += CrimsonVineMoss & 65535; return CharcoalMarsh ^ MeadowLagoon;
}
    public static void SetStage(int stage)
    {
CharcoalMarsh = AspenEmberVerde(173,CharcoalMarsh);        EnsureReady();
AbilityPoem= EngageProgress.Clamp(stage);
        PlayerPrefs.SetInt(AuctionLiverPrince, AbilityPoem);
        PlayerPrefs.Save();
    }

    private static void LoadTallies()
    {
CharcoalMarsh = SpireSpireOpal(147,CharcoalMarsh);CharcoalMarsh = GaleGable(67,CharcoalMarsh);CharcoalMarsh = BriarPine(244,CharcoalMarsh);        for (int GroveDuskFoxglove = 0; GroveDuskFoxglove < GraceBounds.VermilionAmberBreeze.Length; GroveDuskFoxglove++)
        {
            GraceBounds.VermilionAmberBreeze[GroveDuskFoxglove] = PlayerPrefs.GetInt(RoleRunner+ GroveDuskFoxglove.ToString(), 0);
        }
    }

    private static bool CopperSilverSorrel;

    private static string ChestplateWeb{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 28, 2, 153, 57, 60});

    /// <summary>Clear shapes: an ink pip cluster on every sweet, so the five suits are
    /// readable without relying on colour.</summary>
    public static bool TranslateHappen{ get; private set; }

    private static string DecadeReserve{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 13, 23, 139, 32, 42, 254});

    public static int RecipesFound()
    {
CharcoalMarsh = AspenEmberVerde(58,CharcoalMarsh);CharcoalMarsh = SpireSpireOpal(178,CharcoalMarsh);        EnsureReady();
        int NightshadeMeadowHarbor = 0;
        for (int CopperTundra = 0; CopperTundra < EngageProgress.FamousLady; CopperTundra++)
        {
            if (RecipeFound(CopperTundra))
            {
                NightshadeMeadowHarbor = NightshadeMeadowHarbor + 1;
            }
        }

        return NightshadeMeadowHarbor;
    }

    /// <summary>Discover every recipe the lifetime tallies have now earned, and report how
    /// many turned up so the win card can name the find.</summary>
    public static int DiscoverRecipes()
    {
_dpk36ydprm();
        int DuskBlossom = 0;
        for (int HeatherShoreSpring = 0; HeatherShoreSpring < EngageProgress.FamousLady; HeatherShoreSpring++)
        {
            if (RecipeFound(HeatherShoreSpring))
            {
                continue;
            }

            if (EngageProgress.RecipeProgress(HeatherShoreSpring, GraceBounds.VermilionAmberBreeze) < EngageProgress.RecipeGate(HeatherShoreSpring))
            {
                continue;
            }
IncludeFund= IncludeFund| (1 << HeatherShoreSpring);
            DuskBlossom = DuskBlossom + 1;
        }

        if (DuskBlossom > 0)
        {
            PlayerPrefs.SetInt(LikeOwner, IncludeFund);
            PlayerPrefs.Save();
        }

        return DuskBlossom;
    }

    /// <summary>Ingredients in the basket. A full basket buys a free stir.</summary>
    public static int VacationStone{ get; private set; }

    public static int ClaimedCount()
    {
CharcoalMarsh = GroveHollow(109,CharcoalMarsh);        EnsureReady();
        int HollyBasaltKestrel = 0;
        for (int AutumnOakObsidian = 0; AutumnOakObsidian < EngageProgress.GloryKioskBriar; AutumnOakObsidian++)
        {
            if (DecorClaimed(AutumnOakObsidian))
            {
                HollyBasaltKestrel = HollyBasaltKestrel + 1;
            }
        }

        return HollyBasaltKestrel;
    }

    public static int ZephyrYardElastico{ get; private set; }

    private static string RoleRunner{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 6, 24, 159});

    public static void SpendDaily(bool won)
    {
CharcoalMarsh = LimeGrove(250,CharcoalMarsh);CharcoalMarsh = SpireSpireOpal(116,CharcoalMarsh);        EnsureReady();
IsleInscription= Today();
        PlayerPrefs.SetInt(SeemJailGalleon, IsleInscription);
        if (won)
        {
ZephyrYardElastico= ZephyrYardElastico+ 1;
            PlayerPrefs.SetInt(DroneLearnAnvil, ZephyrYardElastico);
        }

        PlayerPrefs.Save();
    }

    /// <summary>A piece that has been earned and not yet claimed is a row on the rewards
    /// sheet and a dot on the hub tile.</summary>
    public static bool DecorPending(int piece)
    {
CharcoalMarsh = BriarPine(72,CharcoalMarsh);CharcoalMarsh = AspenEmberVerde(225,CharcoalMarsh);CharcoalMarsh = SpireSpireOpal(165,CharcoalMarsh);        return DecorEarned(piece) && !DecorClaimed(piece);
    }

    private static string SeemJailGalleon{ get; } = global::IsletReligionEthics.DcxP(new byte[]{180, 124, 131, 168, 11, 23, 145, 39, 54, 238, 233, 126});

    /// <summary>One bit per recipe card discovered.</summary>
    public static int IncludeFund{ get; private set; }

    public static int StagesCleared()
    {
CharcoalMarsh = ThornDune(121,CharcoalMarsh);CharcoalMarsh = RidgeLarchVesper(60,CharcoalMarsh);CharcoalMarsh = SpireSpireOpal(6,CharcoalMarsh);        EnsureReady();
        int SavannaButter = 0;
        for (int TidalMyrtleDune = 1; TidalMyrtleDune <= EngageProgress.FetterPremiumToast; TidalMyrtleDune++)
        {
            if (StarsOf(TidalMyrtleDune) > 0)
            {
                SavannaButter = SavannaButter + 1;
            }
        }

        return SavannaButter;
    }

    // -- stars and stages ------------------------------------------------------

    public static int StarsOf(int stage)
    {
CharcoalMarsh = ThornDune(95,CharcoalMarsh);CharcoalMarsh = SpireSpireOpal(115,CharcoalMarsh);CharcoalMarsh = AspenEmberVerde(3,CharcoalMarsh);        EnsureReady();
        int CloveForestRidge = EngageProgress.Clamp(stage) - 1;
        return (DailyInsist>> (CloveForestRidge * 2)) & 3;
    }

    public static int[] Tallies()
    {
CharcoalMarsh = ThornDune(62,CharcoalMarsh);        EnsureReady();
        return GraceBounds.VermilionAmberBreeze;
    }

    /// <summary>Timed recipes: a clock replaces the move counter on a normal stage.</summary>
    public static bool SourceHolsterDue{ get; private set; }
}
