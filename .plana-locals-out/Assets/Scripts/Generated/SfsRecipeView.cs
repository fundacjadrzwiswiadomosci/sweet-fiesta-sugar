using UnityEngine;

/// <summary>
/// The recipe book: eight cards, unlocked by how many of each sweet the garden has ever
/// collected rather than by clearing a particular stage, so every finished tray moves at
/// least one of them along.
///
/// A card nobody has unlocked still has something to say - what it wants and how close the
/// tally is - so the page is never a wall of blanks, and the summary line at the top says
/// in words what the grid says in pictures.
/// </summary>
public sealed class BasilNorth : MonoBehaviour
{

    private static float PotDiaryKiosk{ get; } = 640f;

    private static float MudYellowRestaurant{ get; } = 300f;

    private static float SacrificeStunGrape{ get; } = 340f;

    private void OnMenu()
    {
EbonyViolet = VesperSpire(88,EbonyViolet);        DazeFasttravelGilded HoneySand = DazeFasttravelGilded.BartenderSword;
        if (HoneySand != null)
        {
            HoneySand.OpenMenu();
        }
    }
private static int OnyxMoss(int b,int a)
{
var JaySeaside = b; var GraniteIrisGrove = a + 38; if (GraniteIrisGrove < 0) GraniteIrisGrove = -GraniteIrisGrove; EbonyViolet += (GraniteIrisGrove ^ JaySeaside) % (59 + 2); return EbonyViolet ^ GraniteIrisGrove;
}
    private void OnDisable()
    {
EbonyViolet = QuartzSpireAnvil(64,EbonyViolet);EbonyViolet = FlintReed(88,EbonyViolet);        this.StopAllCoroutines();
        this.Release();
    }

    private void OnGarden()
    {
global::DazeFasttravelGilded BreezeLaurel = default;int HoneyThymeSpring = 62222;while(HoneyThymeSpring!=0){switch(HoneyThymeSpring){default:HoneyThymeSpring=0;break;case 74964:        if (BreezeLaurel != null)
        {
            BreezeLaurel.OpenGarden();
        }
HoneyThymeSpring=0;break;case 48789:EbonyViolet = ThornAnvil(139,EbonyViolet);HoneyThymeSpring=55211;break;case 55211:BreezeLaurel=DazeFasttravelGilded.BartenderSword;HoneyThymeSpring=74964;break;case 62222:EbonyViolet = VesperSpire(35,EbonyViolet);HoneyThymeSpring=48789;break;}}    }

    private void Release()
    {
EbonyViolet = VesperSpire(212,EbonyViolet);EbonyViolet = VesperSpire(233,EbonyViolet);        TakeMedal WavyUmber = TakeMedal.BlazestoneMeshShaft;
        if (WavyUmber != null)
        {
            WavyUmber.UnregisterUnder(this.transform);
        }
    }
private static int FlintReed(int b,int a)
{
var CypressMidnightBrook = 67 + (b & 7); var LavenderBirch = a; while (CypressMidnightBrook > 35) { LavenderBirch = (LavenderBirch << 1) ^ b; CypressMidnightBrook -= 3; } EbonyViolet += LavenderBirch; return EbonyViolet ^ CypressMidnightBrook;
}private static int ThornAnvil(int b,int a)
{
var GladePeridotHaven = a; if ((b & 5) != 0) GladePeridotHaven = (GladePeridotHaven + 37) ^ EbonyViolet; else GladePeridotHaven = (GladePeridotHaven - 37) ^ b; EbonyViolet = GladePeridotHaven; return GladePeridotHaven + 5;
}    private static float BrassardQuickLaser{ get; } = 430f;
private static int EbonyViolet;
    private void BuildCard(int recipe,RectTransform frame,CultEntire art)
    {
EbonyViolet = ThornAnvil(243,EbonyViolet);EbonyViolet = FlintReed(225,EbonyViolet);        float SaltLichenPalm = HelmImp.WageEpisode;
        int MidnightSeasideAzure = recipe / 2;
        int AspenSeaside = recipe % 2;
        if (AspenSeaside == 1)
        {
            SaltLichenPalm = HelmImp.BellResponseFinish;
        }

        float MagnoliaJasmineSeaside = PotDiaryKiosk+ MidnightSeasideAzure * SacrificeStunGrape;
        bool QuartzMeadow = TribeFifty.RecipeFound(recipe);
        RectTransform TundraSable = ClickCharterAqueduct.Sheet(frame, global::IsletReligionEthics.DcxP(new byte[]{149, 127, 147, 158, 31, 19}) + recipe.ToString(), SaltLichenPalm, MagnoliaJasmineSeaside,
SentryLeaderboardUnusual, MudYellowRestaurant, 0.97f);
        if (QuartzMeadow)
        {
            {var DeltaBirchSeaside = recipe;var TanagerAsh = art;var VellumFlax = TundraSable;EbonyViolet = OnyxHaze(58,EbonyViolet);EbonyViolet = MossMica(109,EbonyViolet);EbonyViolet = FlintReed(74,EbonyViolet);        ClickCharterAqueduct.LocalNote(VellumFlax, global::IsletReligionEthics.DcxP(new byte[]{137, 123, 157, 146}), 0f, -MudYellowRestaurant* 0.5f + 62f, SentryLeaderboardUnusual- 50f,
                             EngageProgress.RecipeName(DeltaBirchSeaside), HelmImp.EmergeTexture, PurposeStatusbar.TwinKeeper);
        for (int NightshadeSpring = 0; NightshadeSpring < 3; NightshadeSpring++)
        {
            RectTransform BoulderCopper = GlimpseGuild.Local(VellumFlax, global::IsletReligionEthics.DcxP(new byte[]{147, 114, 133, 154, 13}) + NightshadeSpring.ToString(), (NightshadeSpring - 1) * 128f, 10f, 104f, 104f);
            GlimpseGuild.Picture(BoulderCopper, TanagerAsh.Suit(EngageProgress.RecipeSuit(DeltaBirchSeaside, NightshadeSpring)), Color.white);
        }

        ClickCharterAqueduct.LocalNote(VellumFlax, global::IsletReligionEthics.DcxP(new byte[]{147, 123, 151}), 0f, MudYellowRestaurant* 0.5f - 52f, SentryLeaderboardUnusual- 50f,
                             global::IsletReligionEthics.DcxP(new byte[]{131, 83, 163, 180, 32, 32, 189, 25, 10, 206}), HelmImp.WreckTier, PurposeStatusbar.TwiceScrapNetcode);
}
            return;
        }

        {var MarbleMidnight = recipe;var ButterCardinalWalnut = TundraSable;EbonyViolet = ThornAnvil(117,EbonyViolet);EbonyViolet = OnyxMoss(181,EbonyViolet);EbonyViolet = FlintReed(60,EbonyViolet);        ClickCharterAqueduct.LocalNote(ButterCardinalWalnut, global::IsletReligionEthics.DcxP(new byte[]{137, 123, 157, 146}), 0f, -MudYellowRestaurant* 0.5f + 66f, SentryLeaderboardUnusual- 50f,
                             HelmImp.ShrugWeaponModule, HelmImp.EmergeTexture, PurposeStatusbar.AdvanceQuarry);
        ClickCharterAqueduct.LocalNote(ButterCardinalWalnut, global::IsletReligionEthics.DcxP(new byte[]{143, 115, 158, 131}), 0f, -6f, SentryLeaderboardUnusual- 50f,
                             EngageProgress.RecipeHint(MarbleMidnight), HelmImp.WreckTier, PurposeStatusbar.SomeoneWild);
        int HeatherMarigold = EngageProgress.RecipeProgress(MarbleMidnight, TribeFifty.Tallies());
        int CoveVineSable = EngageProgress.RecipeGate(MarbleMidnight);
        ClickCharterAqueduct.LocalNote(ButterCardinalWalnut, global::IsletReligionEthics.DcxP(new byte[]{132, 117, 133, 153, 27}), 0f, 58f, SentryLeaderboardUnusual- 50f,
                             ProfessionalBadger.OutOf(Mathf.Min(HeatherMarigold, CoveVineSable), CoveVineSable), HelmImp.EmergeTexture,
                             PurposeStatusbar.TendonSemiautoFalconer);
        ClickCharterAqueduct.LocalRail(ButterCardinalWalnut, global::IsletReligionEthics.DcxP(new byte[]{149, 123, 153, 155}), 0f, MudYellowRestaurant* 0.5f - 46f, SentryLeaderboardUnusual- 90f, 24f,
                             this.Share(CoveVineSable,HeatherMarigold), PurposeStatusbar.InstructElk);
}
    }

    private float Share(int need,int have)
    {
EbonyViolet = MossMica(231,EbonyViolet);EbonyViolet = MossMica(136,EbonyViolet);        if (need <= 0)
        {
            return 0f;
        }

        return Mathf.Clamp01((float)have / (float)need);
    }
private static int OnyxHaze(int b,int a)
{
var TopazBreezeCedar = (a | 29) ^ (b & 10); var CairnZinniaCoal = (TopazBreezeCedar + EbonyViolet) ^ (TopazBreezeCedar - a); EbonyViolet = CairnZinniaCoal; return CairnZinniaCoal ^ 29;
}private static int MossMica(int b,int a)
{
var BaySilverSpire = ~ (a + 56) ^ b; var BeechPeridotCedar = ~ (b + 56) ^ a; EbonyViolet = (EbonyViolet + BaySilverSpire) ^ BeechPeridotCedar; return EbonyViolet;
}
    private void OnRules()
    {
EbonyViolet = QuartzSpireAnvil(164,EbonyViolet);        DazeFasttravelGilded BreezeRosewoodPeony = DazeFasttravelGilded.BartenderSword;
        if (BreezeRosewoodPeony != null)
        {
            BreezeRosewoodPeony.OpenRules();
        }
    }
private static int VesperSpire(int b,int a)
{
var CoveSalt = a + b; var BellTeal = CoveSalt ^ 4; var ObsidianElm = BellTeal * 8; EbonyViolet = (EbonyViolet ^ ObsidianElm) - (CoveSalt & 31); return EbonyViolet & 536870911;
}
    private void BuildShell()
    {
EbonyViolet = ThornAnvil(230,EbonyViolet);        this.Release();
        GlimpseGuild.Clear(this.transform);
        CultEntire FlaxBlossom = CultEntire.PerhapsYarn;
        RectTransform MossPeach = this.transform as RectTransform;
        if (FlaxBlossom == null || MossPeach == null)
        {
            return;
        }

        TribeFifty.EnsureReady();
        RectTransform KestrelMarigold = ClickCharterAqueduct.Screen(MossPeach, FlaxBlossom.JockeyDraw,
                                                PurposeStatusbar.WithAlpha(PurposeStatusbar.CandyArchiveFlow, 0.44f));
        ClickCharterAqueduct.SheetHead(KestrelMarigold, HelmImp.CricketDrink, () => this.OnMenu());
        {var UmberLilac = KestrelMarigold;EbonyViolet = FlintReed(83,EbonyViolet);EbonyViolet = OnyxHaze(121,EbonyViolet);        Color BasaltOysterSky = PurposeStatusbar.TendonSemiautoFalconer;
        int CrestVermilion = TribeFifty.RecipesFound();
        string SaltBeech = ProfessionalBadger.OutOf(CrestVermilion, EngageProgress.FamousLady) + global::IsletReligionEthics.DcxP(new byte[]{231, 72, 181, 180, 38, 38, 189, 24, 111, 206, 193, 84, 180, 249, 198, 142, 213, 207, 244});
        if (CrestVermilion == 0)
        {
            SaltBeech = HelmImp.SharpWorm;
            BasaltOysterSky = PurposeStatusbar.AdvanceQuarry;
        }

        ClickCharterAqueduct.Pill(UmberLilac, global::IsletReligionEthics.DcxP(new byte[]{149, 127, 147, 158, 31, 19, 171, 62, 34, 231, 233, 117, 142}), HelmImp.IdentCookieFinish, BrassardQuickLaser, 960f, 130f,
                        SaltBeech, HelmImp.EmergeTexture, BasaltOysterSky);
}
        for (int MintSummit = 0; MintSummit < EngageProgress.FamousLady; MintSummit++)
        {
            this.BuildCard(MintSummit,KestrelMarigold,FlaxBlossom);
        }

        ClickCharterAqueduct.TabRail(KestrelMarigold, 1, () => this.OnMap(), () => this.OnRecipes(),
                           () => this.OnGarden(), () => this.OnRules());
    }

    private static float SentryLeaderboardUnusual{ get; } = 490f;
private static int QuartzSpireAnvil(int b,int a)
{
var PineAutumn = 28; var FrostLichenRapid = a; while (PineAutumn > 0) { FrostLichenRapid ^= b + PineAutumn; PineAutumn--; } EbonyViolet ^= FrostLichenRapid + 14; return EbonyViolet;
}
    private void OnMap()
    {
EbonyViolet = ThornAnvil(76,EbonyViolet);EbonyViolet = MossMica(169,EbonyViolet);EbonyViolet = FlintReed(28,EbonyViolet);        DazeFasttravelGilded SpringOpal = DazeFasttravelGilded.BartenderSword;
        if (SpringOpal != null)
        {
            SpringOpal.OpenMap();
        }
    }

    private void OnRecipes()
    {
EbonyViolet = OnyxMoss(100,EbonyViolet);EbonyViolet = OnyxMoss(110,EbonyViolet);EbonyViolet = OnyxMoss(113,EbonyViolet);    }

    private void OnEnable()
    {
int SapphireCoralHickory = 85834;while(SapphireCoralHickory!=0){switch(SapphireCoralHickory){default:SapphireCoralHickory=0;break;case 48431:        {EbonyViolet = MossMica(26,EbonyViolet);EbonyViolet = OnyxHaze(186,EbonyViolet);EbonyViolet = MossMica(3,EbonyViolet);        this.StartCoroutine(GlimpseGuild.SlideIn(this.transform as RectTransform,
                                          GlimpseGuild.Group(this.gameObject), 36f, HelmImp.StockZealotInspire));
}
SapphireCoralHickory=0;break;case 16053:        this.BuildShell();
SapphireCoralHickory=48431;break;case 98364:EbonyViolet = QuartzSpireAnvil(180,EbonyViolet);SapphireCoralHickory=16053;break;case 85834:EbonyViolet = VesperSpire(208,EbonyViolet);SapphireCoralHickory=98364;break;}}    }
}
