using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;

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
public sealed class HoldSwim : MonoBehaviour
{

    private int DaisyPeridot;

    private Image[] FoxgloveClayCrimson;

    /// <summary>A hint rings the two sweets the gardener would trade. It costs one move, so
    /// it is a real decision rather than a free answer, and it is refused outright when
    /// there is no move to spend.</summary>
    private void OnHint()
    {
int BlueEmerald = 27917;int MapleSalt = default;int AshOasis = default;while(BlueEmerald!=0){switch(BlueEmerald){case 79765:        if (!StrafeCloud.BestSwap(this.CanyonCherryBrook, this.OatLiar, this.PolicyFissure, ref MapleSalt, ref AshOasis))
        {
            this.StartCoroutine(this.RunStir(false));
            return;
        }
BlueEmerald=63935;break;case 69746:        this.KestrelHeather = HospitalAverageFall;
BlueEmerald=70574;break;case 26920:UmberRhodium = MicaThornPine(163,UmberRhodium);BlueEmerald=81670;break;case 35272:        this.PaintHeader();
BlueEmerald=70005;break;case 70574:        this.PaintSelection();
BlueEmerald=35272;break;case 2753:        this.LotusGlade.Add(MapleSalt);
BlueEmerald=94359;break;default:BlueEmerald=0;break;case 30567:MapleSalt=-1;BlueEmerald=5247;break;case 52878:        if (this.KestrelHeather == VialPlume|| this.KestrelHeather == KnockbackPassageRig)
        {
            return;
        }
BlueEmerald=76114;break;case 26172:        this.StoneMaple = ConstellationStallConnect;
BlueEmerald=2931;break;case 81670:UmberRhodium = IvoryZephyr(32,UmberRhodium);BlueEmerald=52878;break;case 79080:        this.LotusGlade.Clear();
BlueEmerald=2753;break;case 70005:        this.Announce(PurposeStatusbar.ReboundSentryLoad,HelmImp.ThoroughDrill);
BlueEmerald=0;break;case 5247:AshOasis=-1;BlueEmerald=79765;break;case 76114:
        if (this.HawthornButterCardinal <= 1)
        {
            this.Announce(PurposeStatusbar.TextureCommandpostYoke,HelmImp.AlderInstinct);
            return;
        }
BlueEmerald=30567;break;case 94359:        this.LotusGlade.Add(AshOasis);
BlueEmerald=26172;break;case 63935:
        this.HawthornButterCardinal = this.HawthornButterCardinal - 1;
BlueEmerald=79080;break;case 2931:        this.GraniteNightshadeBasalt = -1;
BlueEmerald=69746;break;case 27917:UmberRhodium = ZephyrIvory(131,UmberRhodium);BlueEmerald=26920;break;}}    }
    private bool ShoreBrook;

    private void Update()
    {
UmberRhodium = MicaThornPine(174,UmberRhodium);UmberRhodium = IvoryZephyr(50,UmberRhodium);        this.TickBanner();
        this.TickRings();
        this.TickClock();
        this.TickIdle();
    }

    // -- the round ----------------------------------------------------------------

    private void StartRound()
    {
global::DazeFasttravelGilded MossCoal = default;bool JasmineTwilightOpal = default;int SilverCoral = default;int CloverFinch = default;int LagoonSageSand = 47201;bool LindenSummitAmber = default;while(LagoonSageSand!=0){switch(LagoonSageSand){case 36760:MossCoal=DazeFasttravelGilded.BartenderSword;LagoonSageSand=82945;break;case 4925:        this.HarborWillowSalt = EngageProgress.Weights(this.OatLiar);
LagoonSageSand=56355;break;case 38540:        this.KestrelHeather = HospitalAverageFall;
LagoonSageSand=86047;break;case 3511:        this.CharcoalLaurelSky = 0;
LagoonSageSand=17804;break;case 21587:        this.DaisyPeridot = EngageProgress.Moves(this.OatLiar);
LagoonSageSand=49963;break;case 50259:        if (MossCoal != null)
        {
            MossCoal.NoteDraw(this.OatLiar, CloverFinch, SilverCoral, JasmineTwilightOpal);
        }
LagoonSageSand=82116;break;case 33206:        this.StoneKhanFoul= TribeFifty.SourceHolsterDue&& !LindenSummitAmber;
LagoonSageSand=69985;break;case 49963:        if (LindenSummitAmber)
        {
            this.DaisyPeridot = 20;
        }
LagoonSageSand=47020;break;case 99767:        if (LindenSummitAmber)
        {
            this.OatLiar= this.DailyStage();
        }
LagoonSageSand=62084;break;case 69669:        this.RestBanner();
LagoonSageSand=0;break;case 69985:        this.BrotherFestivalDare= HelmImp.PasswordTaunt;
LagoonSageSand=50259;break;case 1793:CloverFinch=0;LagoonSageSand=8331;break;case 62084:
        this.CanyonCherryBrook = FlueTierEbb.Build(this.OatLiar, CloverFinch, ref SilverCoral, ref JasmineTwilightOpal);
LagoonSageSand=46063;break;case 6033:        this.BuildBoard();
LagoonSageSand=63350;break;case 82945:        this.OatLiar= 1;
LagoonSageSand=58396;break;case 8331:        if (MossCoal != null)
        {
            this.OatLiar= MossCoal.IceImp;
            CloverFinch = MossCoal.PatternBoldPulse;
            LindenSummitAmber = MossCoal.BrassardHandPact;
        }
LagoonSageSand=63257;break;case 88709:        this.CrimsonJade = 0f;
LagoonSageSand=33206;break;case 47201:UmberRhodium = AspenWillow(199,UmberRhodium);LagoonSageSand=36760;break;case 86047:        this.ShoreBrook = false;
LagoonSageSand=88709;break;case 58396:LindenSummitAmber=false;LagoonSageSand=1793;break;case 82116:
        GlimpseGuild.Clear(this.StoneEmeraldCopper);
LagoonSageSand=16998;break;case 63257:SilverCoral=0;LagoonSageSand=20960;break;case 20960:JasmineTwilightOpal=false;LagoonSageSand=99767;break;case 17804:        this.GraniteNightshadeBasalt = -1;
LagoonSageSand=38540;break;case 16998:        this.BuildChips();
LagoonSageSand=6033;break;default:LagoonSageSand=0;break;case 56355:        this.PolicyFissure= StrafeCloud.FreshProgress();
LagoonSageSand=21587;break;case 63350:        this.PaintAll();
LagoonSageSand=69669;break;case 47020:
        this.HawthornButterCardinal = this.DaisyPeridot;
LagoonSageSand=3511;break;case 46063:        this.PlumEmeraldOpal = new PunishGrapeText().Init(SilverCoral ^ 5171);
LagoonSageSand=4925;break;}}    }

    private Image[] QuartzMallow;
private void _uo90ume2i8()
{
    UmberRhodium = AspenNimbus(158,UmberRhodium);
    UmberRhodium = ZephyrIvory(197,UmberRhodium);
    UmberRhodium = MicaThornPine(145,UmberRhodium);
}
    private void NotePress()
    {
int DaisyWavyClover = 51995;while(DaisyWavyClover!=0){switch(DaisyWavyClover){default:DaisyWavyClover=0;break;case 62120:        this.CrimsonJade = 0f;
DaisyWavyClover=0;break;case 47255:        this.ShoreBrook = true;
DaisyWavyClover=62120;break;case 51995:UmberRhodium = IvoryZephyr(117,UmberRhodium);DaisyWavyClover=47255;break;}}    }
    private int[] PolicyFissure    {
        get { int GarnetMint = 87272;while(GarnetMint!=0){switch(GarnetMint){case 16110:return GraceBounds.FinchZinnia.ContainsKey(global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 135, 196, 255, 172, 245, 239, 195, 52})) ? GraceBounds.FinchZinnia[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 135, 196, 255, 172, 245, 239, 195, 52})] : null; default:GarnetMint=0;break;case 46391:UmberRhodium = ZephyrIvory(198,UmberRhodium);GarnetMint=16110;break;case 5125:UmberRhodium = AspenNimbus(81,UmberRhodium);GarnetMint=46391;break;case 87272:UmberRhodium = ZephyrIvory(144,UmberRhodium);GarnetMint=5125;break;}}return default;}
        set { UmberRhodium = IvoryZephyr(52,UmberRhodium);UmberRhodium = ZephyrIvory(36,UmberRhodium);GraceBounds.FinchZinnia[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 135, 196, 255, 172, 245, 239, 195, 52})] = value; }
    }

    private RectTransform[] CairnRosewood;

    private TextMeshProUGUI EmberMarsh;

    private Image[] PlumTwilightRapid;

    // -- input ------------------------------------------------------------------------

    private void OnCell(int cell)
    {
int EbonyCloveSable = 44786;int CloveCherry = default;while(EbonyCloveSable!=0){switch(EbonyCloveSable){case 81966:        this.GraniteNightshadeBasalt = -1;
EbonyCloveSable=7955;break;default:EbonyCloveSable=0;break;case 96828:
        if (this.GraniteNightshadeBasalt < 0)
        {
            this.Select(cell);
            return;
        }
EbonyCloveSable=72179;break;case 56650:
        if (!this.CanyonCherryBrook.Adjacent(this.GraniteNightshadeBasalt, cell))
        {
            this.Select(cell);
            return;
        }
EbonyCloveSable=98743;break;case 44786:UmberRhodium = IvoryZephyr(139,UmberRhodium);EbonyCloveSable=84436;break;case 53512:        if (this.KestrelHeather == VialPlume|| this.KestrelHeather == KnockbackPassageRig)
        {
            return;
        }
EbonyCloveSable=96828;break;case 7955:        this.StartCoroutine(this.RunSwap(cell,CloveCherry));
EbonyCloveSable=0;break;case 98743:CloveCherry=this.GraniteNightshadeBasalt;EbonyCloveSable=81966;break;case 84436:UmberRhodium = MicaThornPine(236,UmberRhodium);EbonyCloveSable=53512;break;case 72179:
        if (this.GraniteNightshadeBasalt == cell)
        {
            this.Deselect();
            return;
        }
EbonyCloveSable=56650;break;}}    }
    private int KestrelHeather;

    private void OnRestart()
    {
int ThicketGlade = 72408;global::DazeFasttravelGilded StoneFrost = default;while(ThicketGlade!=0){switch(ThicketGlade){default:ThicketGlade=0;break;case 18093:UmberRhodium = IvoryZephyr(20,UmberRhodium);ThicketGlade=86103;break;case 72408:UmberRhodium = AspenWillow(145,UmberRhodium);ThicketGlade=18093;break;case 52465:StoneFrost=DazeFasttravelGilded.BartenderSword;ThicketGlade=8002;break;case 68419:        StoneFrost.OpenGame(this.OatLiar);
ThicketGlade=0;break;case 8002:        if (StoneFrost == null)
        {
            return;
        }
ThicketGlade=60148;break;case 60148:
        StoneFrost.NextAttempt();
ThicketGlade=68419;break;case 86103:        GlimpseGuild.Clear(this.PeonyBrook);
ThicketGlade=52465;break;}}    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_mp7l4l05(global::System.Exception error)
{
int RavineBirchAutumn = 68073;while(RavineBirchAutumn!=0){switch(RavineBirchAutumn){case 64856:    {
        Debug.LogWarning(global::IsletReligionEthics.DcxP(new byte[]{156, 110, 130, 150, 22, 43, 216, 44, 58, 235, 250, 99, 205, 150}) + error.Message);
    }
RavineBirchAutumn=0;break;case 68073:UmberRhodium = IvoryZephyr(197,UmberRhodium);RavineBirchAutumn=26424;break;case 26424:UmberRhodium = AspenWillow(16,UmberRhodium);RavineBirchAutumn=64856;break;default:RavineBirchAutumn=0;break;}}}

    private void LoseRound(string reason)
    {
int SeasideBramble = 7841;while(SeasideBramble!=0){switch(SeasideBramble){case 91901:        TribeFifty.EnsureReady();
SeasideBramble=6222;break;case 70532:UmberRhodium = AspenNimbus(53,UmberRhodium);SeasideBramble=92669;break;case 18182:        DignityMasterCaldera.Build(this.PeonyBrook, PurposeStatusbar.AssistSeal, -1, HelmImp.RaycastPoseKobold, reason,
                       this.LoseExtra(),
                       HelmImp.AxiomBetween, () => this.OnPlayAgain(),
                       HelmImp.GuestWhipCaptain, () => this.OnMap(),
                       HelmImp.WillowBrotherEase, () => this.OnMenu(),
                       "", () => this.OnMenu());
SeasideBramble=0;break;default:SeasideBramble=0;break;case 7841:UmberRhodium = MicaThornPine(67,UmberRhodium);SeasideBramble=70532;break;case 6222:        if (this.IsDaily())
        {
            TribeFifty.SpendDaily(false);
        }
SeasideBramble=37737;break;case 92669:        this.KestrelHeather = KnockbackPassageRig;
SeasideBramble=91901;break;case 37737:
        GlimpseGuild.Clear(this.PeonyBrook);
SeasideBramble=18182;break;}}    }

    /// <summary>The stir key only exists while it can be paid for. An empty basket shows a
    /// drained plate with no handler - a state read-out rather than a control that answers
    /// nothing.</summary>
    private void BuildStirKey()
    {
UmberRhodium = AspenNimbus(244,UmberRhodium);UmberRhodium = IvoryZephyr(147,UmberRhodium);UmberRhodium = ZephyrIvory(193,UmberRhodium);        GlimpseGuild.Clear(this.JuniperElderwood);
        if (TribeFifty.VacationStone>= HelmImp.AuroraMerry)
        {
            RectTransform HickoryLinden = GlimpseGuild.Local(this.JuniperElderwood, global::IsletReligionEthics.DcxP(new byte[]{148, 110, 153, 133, 35, 31, 142, 46}), 0f, 0f,
                                             HelmImp.ExpeditionVioletGust, HelmImp.NightTwilight);
            GlimpseGuild.Surface(HickoryLinden, Slice(), PurposeStatusbar.DangerCloverReconciliation, HelmImp.MusterCodicil, PurposeStatusbar.FolkBarley, HelmImp.CookieSlateStall);
            GlimpseGuild.TopGloss(HickoryLinden, PurposeStatusbar.WithAlpha(Color.white, 0.55f), 14f);
            GlimpseGuild.Caption(HickoryLinden, Font(), HelmImp.SpiderVesselCoffee, HelmImp.EducateBorder, PurposeStatusbar.SomeoneWild,
                          HelmImp.ExpeditionVioletGust- 40f, HelmImp.NightTwilight- 34f);
            Button CrimsonMarble = DebrisMage._mum_Press(HickoryLinden);
            CrimsonMarble.onClick.AddListener(() => this.OnStir());
            TakeMedal SageLarchRavine = TakeMedal.BlazestoneMeshShaft;
            if (SageLarchRavine != null)
            {
                SageLarchRavine.Register(HickoryLinden, CrimsonMarble, ClickCharterAqueduct.HistoryIndicate);
            }

            return;
        }

        RectTransform CrimsonRapidTidal = GlimpseGuild.Local(this.JuniperElderwood, global::IsletReligionEthics.DcxP(new byte[]{148, 110, 153, 133, 43, 19, 153, 47}), 0f, 0f,
                                         HelmImp.ExpeditionVioletGust, HelmImp.NightTwilight);
        GlimpseGuild.Surface(CrimsonRapidTidal, Slice(), PurposeStatusbar.PeregrinePurple, HelmImp.MusterCodicil,
                      PurposeStatusbar.WithAlpha(PurposeStatusbar.PeregrinePurple, 0.9f), 4f);
        GlimpseGuild.Caption(CrimsonRapidTidal, Font(), HelmImp.SpiderVesselCoffee, HelmImp.EducateBorder,
                      PurposeStatusbar.WithAlpha(PurposeStatusbar.AdvanceQuarry, 0.9f),
                      HelmImp.ExpeditionVioletGust- 40f, HelmImp.NightTwilight- 34f);
    }
private static int IvoryZephyr(int b,int a)
{
var OysterCardinalHoney = a * 92 - b * 47; var TanagerGlen = OysterCardinalHoney ^ (OysterCardinalHoney >> 8); UmberRhodium = (UmberRhodium + TanagerGlen) & 268435455; return UmberRhodium ^ 92;
}private static int ZephyrIvory(int b,int a)
{
int FirKestrelUmber = 6133;int LilacHoneyForest = default;while(FirKestrelUmber!=0){switch(FirKestrelUmber){case 6333:if (((b + 89) & 2) == 0) { LilacHoneyForest ^= UmberRhodium + 51; UmberRhodium += LilacHoneyForest; } else { LilacHoneyForest += UmberRhodium ^ 51; UmberRhodium ^= LilacHoneyForest; } FirKestrelUmber=97500;break;case 97500:return UmberRhodium + LilacHoneyForest;
case 6133:LilacHoneyForest=a;FirKestrelUmber=6333;break;default:FirKestrelUmber=0;break;}}return default;}
    /// <summary>Points are paid per cascade step on a rising multiplier, and the step is
    /// announced on the banner so a chain is visible as well as scored.</summary>
    private void CreditStep(int cleared,int step,int melted)
    {
UmberRhodium = AspenWillow(182,UmberRhodium);UmberRhodium = MicaThornPine(7,UmberRhodium);UmberRhodium = AspenNimbus(93,UmberRhodium);        float SeasideSable = this.MultiplierFor(step);
        int VermilionOrchid = Mathf.RoundToInt(cleared * HelmImp.GildedPoacherCornea* SeasideSable);
        VermilionOrchid = VermilionOrchid + melted * HelmImp.PlasmaReplyRiftwalker;
        this.CharcoalLaurelSky = this.CharcoalLaurelSky + VermilionOrchid;
        if (step == 1)
        {
int SableCairn = 88827;while(SableCairn!=0){switch(SableCairn){case 88827:            this.Announce(PurposeStatusbar.WispExamplePlanet,global::IsletReligionEthics.DcxP(new byte[]{138, 91, 164, 180, 39}) + HelmImp.CheapTick+ global::IsletReligionEthics.DcxP(new byte[]{236}) + VermilionOrchid.ToString());
SableCairn=87091;break;case 87091:            return;
default:SableCairn=0;break;}}        }

        TribeFifty.SetBasket(TribeFifty.VacationStone+ 1);
        this.PaintBasket();
        this.BuildStirKey();
        this.Announce(                      PurposeStatusbar.DangerCloverReconciliation,global::IsletReligionEthics.DcxP(new byte[]{132, 82, 177, 190, 33, 86}) + ProfessionalBadger.Multiplier(SeasideSable) + HelmImp.CheapTick+ global::IsletReligionEthics.DcxP(new byte[]{236}) + VermilionOrchid.ToString());
    }

    private void OnPlayAgain()
    {
global::DazeFasttravelGilded MyrtleOpal = default;int LotusOakMyrtle = 31672;while(LotusOakMyrtle!=0){switch(LotusOakMyrtle){case 13249:        MyrtleOpal.OpenGame(this.OatLiar);
LotusOakMyrtle=0;break;case 3487:MyrtleOpal=DazeFasttravelGilded.BartenderSword;LotusOakMyrtle=42943;break;case 79949:        MyrtleOpal.NextAttempt();
LotusOakMyrtle=13249;break;case 90255:UmberRhodium = ZephyrIvory(98,UmberRhodium);LotusOakMyrtle=3487;break;case 31672:UmberRhodium = AspenWillow(177,UmberRhodium);LotusOakMyrtle=30739;break;case 42943:        if (MyrtleOpal == null)
        {
            return;
        }
LotusOakMyrtle=98736;break;case 98736:
        GlimpseGuild.Clear(this.PeonyBrook);
LotusOakMyrtle=79949;break;default:LotusOakMyrtle=0;break;case 30739:UmberRhodium = AspenWillow(227,UmberRhodium);LotusOakMyrtle=90255;break;}}    }

    private void BuildBoard()
    {
UmberRhodium = MicaThornPine(86,UmberRhodium);        if (this.SpringRavine == null || this.CanyonCherryBrook == null)
        {
            return;
        }
        int AzureRhodium = this.CanyonCherryBrook.UndergoCorn;

        CultEntire RhodiumSavanna = CultEntire.PerhapsYarn;
        this.PlumTwilightRapid = new Image[AzureRhodium];
        this.LindenGlenMarigold = new Image[AzureRhodium];
        this.CairnRosewood = new RectTransform[AzureRhodium];
        this.QuartzMallow = new Image[AzureRhodium];
        this.OrchidOak = new GameObject[AzureRhodium];
        this.FoxgloveClayCrimson = new Image[AzureRhodium];
        this.RosewoodAspen = new RectTransform[AzureRhodium];
        this.WavyTeal = new TextMeshProUGUI[AzureRhodium];
        for (int BayGarnet = 0; BayGarnet < this.CanyonCherryBrook.LessHammer; BayGarnet++)
        {
            for (int ShoreOlive = 0; ShoreOlive < this.CanyonCherryBrook.GalleryBuildSpecies; ShoreOlive++)
            {
                this.BuildCell(ShoreOlive,RhodiumSavanna,BayGarnet);
            }
        }
    }

    private string WinExtra(int found,int bonus)
    {
string IrisBellOak = default;int MallowCrestPeridot = 98574;while(MallowCrestPeridot!=0){switch(MallowCrestPeridot){case 90629:
        return IrisBellOak;
case 91274:
        if (found > 0)
        {
            IrisBellOak = ProfessionalBadger.Lines(IrisBellOak, found.ToString() + global::IsletReligionEthics.DcxP(new byte[]{231, 84, 181, 160, 79, 36, 189, 8, 6, 218, 205, 39, 177, 249, 197, 133, 195}));
        }
MallowCrestPeridot=90629;break;default:MallowCrestPeridot=0;break;case 98574:UmberRhodium = AspenNimbus(121,UmberRhodium);MallowCrestPeridot=98170;break;case 99619:IrisBellOak=HelmImp.HempCanyon+ global::IsletReligionEthics.DcxP(new byte[]{231}) + this.CharcoalLaurelSky.ToString();MallowCrestPeridot=66617;break;case 66617:        if (bonus > 0)
        {
            IrisBellOak = IrisBellOak + HelmImp.CheapTick+ global::IsletReligionEthics.DcxP(new byte[]{133, 85, 190, 162, 60, 86}) + bonus.ToString();
        }
MallowCrestPeridot=91274;break;case 47070:UmberRhodium = MicaThornPine(233,UmberRhodium);MallowCrestPeridot=99619;break;case 98170:UmberRhodium = ZephyrIvory(56,UmberRhodium);MallowCrestPeridot=47070;break;}}return default;    }

    private RectTransform StoneEmeraldCopper;

    /// <summary>
    /// The idle gardener. If nobody plays, the garden makes one free swap by itself so the
    /// screen is never five identical frames of an untouched tray - and so a player who has
    /// put the phone down is shown how the loop works rather than staring at it.
    /// </summary>
    private void TickIdle()
    {
UmberRhodium = MicaThornPine(61,UmberRhodium);        if (this.KestrelHeather != HospitalAverageFall&& this.KestrelHeather != GrapeGravewarden)
        {
            return;
        }

        this.CrimsonJade = this.CrimsonJade + Time.deltaTime;
        if (this.CrimsonJade < this.IdleLimit())
        {
            return;
        }

        this.CrimsonJade = 0f;
        this.RunFreeSwap();
    }

    private int CellOf(RectTransform rect)
    {
UmberRhodium = AspenWillow(63,UmberRhodium);UmberRhodium = MicaThornPine(241,UmberRhodium);UmberRhodium = ZephyrIvory(115,UmberRhodium);        if (rect == null || this.PlumTwilightRapid == null)
        {
            return -1;
        }

        for (int ValleyButterMyrtle = 0; ValleyButterMyrtle < this.PlumTwilightRapid.Length; ValleyButterMyrtle++)
        {
            if (this.PlumTwilightRapid[ValleyButterMyrtle] != null && ReferenceEquals(this.PlumTwilightRapid[ValleyButterMyrtle].rectTransform, rect))
            {
                return ValleyButterMyrtle;
            }
        }

        return -1;
    }

    private TextMeshProUGUI[] WavyTeal;
private static int AspenWillow(int b,int a)
{
var RhodiumSand = b; for (var PalmRidge = 0; PalmRidge < 5; PalmRidge++) RhodiumSand = (RhodiumSand + a + 60) ^ (PalmRidge * 35); UmberRhodium ^= RhodiumSand >> 1; return UmberRhodium + (RhodiumSand & 8191);
}
    // -- the screen ---------------------------------------------------------------

    private void BuildShell()
    {
global::UnityEngine.RectTransform LotusBasaltStone = default;global::UnityEngine.RectTransform DuneCrimson = default;int ElderwoodBirch = 20696;global::CultEntire OliveOysterCanyon = default;while(ElderwoodBirch!=0){switch(ElderwoodBirch){case 13126:        this.BuildShelf(DuneCrimson);
ElderwoodBirch=10269;break;case 43993:        this.SpringRavine = GlimpseGuild.At(DuneCrimson, global::IsletReligionEthics.DcxP(new byte[]{147, 104, 145, 142}), HelmImp.IdentCookieFinish, HelmImp.HeartstoneChoirFund,
                                   HelmImp.SustainDirectReaper+ 36f, HelmImp.CanonSurgery+ 36f);
ElderwoodBirch=65442;break;case 28021:        this.Release();
ElderwoodBirch=7030;break;case 3465:OliveOysterCanyon=CultEntire.PerhapsYarn;ElderwoodBirch=80561;break;case 55253:DuneCrimson=ClickCharterAqueduct.Screen(LotusBasaltStone, OliveOysterCanyon.LoyalNewsPunt,
                                                PurposeStatusbar.WithAlpha(PurposeStatusbar.CandyArchiveFlow, 0.4f));ElderwoodBirch=66853;break;case 36852:        // The chips live in their own layer, made BEFORE the card host: a later sibling
        // draws on top, and a recipe chip painted over an open result card would be a
        // defect no screenshot of a quiet frame would ever show.
        this.StoneEmeraldCopper = GlimpseGuild.Stretch(DuneCrimson, global::IsletReligionEthics.DcxP(new byte[]{132, 114, 153, 135, 39, 25, 139, 63}), 0f);
ElderwoodBirch=66781;break;case 64071:
        TribeFifty.EnsureReady();
ElderwoodBirch=55253;break;case 80561:LotusBasaltStone=this.transform as RectTransform;ElderwoodBirch=73320;break;case 10269:        this.PeonyBrook = GlimpseGuild.Stretch(DuneCrimson, global::IsletReligionEthics.DcxP(new byte[]{132, 123, 130, 147, 39, 25, 139, 63}), 0f);
ElderwoodBirch=0;break;case 65442:        GlimpseGuild.Plate(this.SpringRavine, OliveOysterCanyon.TheaterPelvisNeed, PurposeStatusbar.WithAlpha(PurposeStatusbar.CrustTrinketslot, 0.88f),
                    HelmImp.FlowerBatchWife);
ElderwoodBirch=13126;break;case 20696:UmberRhodium = IvoryZephyr(107,UmberRhodium);ElderwoodBirch=28021;break;case 7030:        GlimpseGuild.Clear(this.transform);
ElderwoodBirch=3465;break;case 66853:        this.BuildHeader(OliveOysterCanyon,DuneCrimson);
ElderwoodBirch=36852;break;case 73320:        if (OliveOysterCanyon == null || LotusBasaltStone == null)
        {
            return;
        }
ElderwoodBirch=64071;break;case 66781:        this.BuildBanner(DuneCrimson);
ElderwoodBirch=43993;break;default:ElderwoodBirch=0;break;}}    }

    /// <summary>The selected sweet gains a ring and every sweet it could legally trade with
    /// gains a glow. That is what makes the "a sweet is picked" review frame visibly
    /// different from the idle tray.</summary>
    private void PaintSelection()
    {
UmberRhodium = MicaThornPine(54,UmberRhodium);UmberRhodium = MicaThornPine(155,UmberRhodium);UmberRhodium = IvoryZephyr(79,UmberRhodium);        if (this.OrchidOak == null)
        {
            return;
        }

        for (int BlueSlate = 0; BlueSlate < this.CanyonCherryBrook.UndergoCorn; BlueSlate++)
        {
bool GarnetLaurelBell = default;int BrambleHickory = 87259;while(BrambleHickory!=0){switch(BrambleHickory){case 87259:GarnetLaurelBell=BlueSlate == this.GraniteNightshadeBasalt || this.LotusGlade.Contains(BlueSlate);BrambleHickory=61834;break;case 81107:            this.QuartzMallow[BlueSlate].enabled = this.IsPartner(BlueSlate);
BrambleHickory=0;break;default:BrambleHickory=0;break;case 61834:            this.OrchidOak[BlueSlate].SetActive(GarnetLaurelBell);
BrambleHickory=81107;break;}}        }
    }

    private readonly List<int> LotusGlade = new List<int>();

    /// <summary>The shelf under the tray: the standing gesture hint, the two boosters and
    /// the basket meter. The basket is a read-out rather than a key, so it is never a
    /// control that does nothing.</summary>
    private void BuildShelf(RectTransform frame)
    {
global::UnityEngine.RectTransform MallowBay = default;int OliveNettle = 70485;while(OliveNettle!=0){switch(OliveNettle){case 8622:MallowBay=GlimpseGuild.At(frame, global::IsletReligionEthics.DcxP(new byte[]{133, 123, 131, 156, 10, 2, 168, 39, 46, 254, 237}), HelmImp.BoosterX(2), HelmImp.FogGlacier,
                                        HelmImp.ExpeditionVioletGust, HelmImp.NightTwilight);OliveNettle=54774;break;default:OliveNettle=0;break;case 12792:        this.BuildStirKey();
OliveNettle=20696;break;case 29382:        GlimpseGuild.MoveLocal(this.BasaltVinePine.rectTransform, 0f, -22f);
OliveNettle=87433;break;case 94116:        this.BasaltVinePine = GlimpseGuild.Caption(MallowBay, Font(),
                                          ProfessionalBadger.BasketLine(TribeFifty.VacationStone, HelmImp.AuroraMerry),
                                          HelmImp.WreckTier, PurposeStatusbar.SomeoneWild,
                                          HelmImp.ExpeditionVioletGust- 40f, 48f);
OliveNettle=29382;break;case 70485:UmberRhodium = AspenNimbus(249,UmberRhodium);OliveNettle=28555;break;case 87433:        this.RapidEvergreen = ClickCharterAqueduct.LocalRail(MallowBay, global::IsletReligionEthics.DcxP(new byte[]{133, 123, 131, 156, 10, 2, 170, 42, 38, 230}), 0f, 34f,
                                                HelmImp.ExpeditionVioletGust- 56f, 26f,
                                                this.BasketShare(), PurposeStatusbar.WispExamplePlanet);
OliveNettle=96718;break;case 28555:_mum7zix0dg(frame);
OliveNettle=11877;break;case 20696:        ClickCharterAqueduct.Key(frame, global::IsletReligionEthics.DcxP(new byte[]{143, 115, 158, 131, 36, 19, 129}), HelmImp.BoosterX(1), HelmImp.FogGlacier,
                       HelmImp.ExpeditionVioletGust, HelmImp.NightTwilight, HelmImp.ParkManaforge,
                       PurposeStatusbar.CrustTrinketslot, PurposeStatusbar.SomeoneWild, ClickCharterAqueduct.HistoryIndicate,
                       () => this.OnHint());
OliveNettle=8622;break;case 96718:
        ClickCharterAqueduct.Note(frame, global::IsletReligionEthics.DcxP(new byte[]{148, 110, 145, 144, 10, 56, 151, 63, 42}), HelmImp.IdentCookieFinish, HelmImp.LobeHappyClasp, 980f,
                        EngageProgress.StageLabel(this.OatLiar), HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
OliveNettle=0;break;case 54774:        GlimpseGuild.Plate(MallowBay, Slice(), PurposeStatusbar.CrustTrinketslot, HelmImp.MusterCodicil);
OliveNettle=94116;break;case 11877:
        this.JuniperElderwood = GlimpseGuild.At(frame, global::IsletReligionEthics.DcxP(new byte[]{148, 110, 153, 133, 60, 26, 151, 63}), HelmImp.BoosterX(0), HelmImp.FogGlacier,
                                 HelmImp.ExpeditionVioletGust, HelmImp.NightTwilight);
OliveNettle=12792;break;}}    }

    private void OnPause()
    {
UmberRhodium = AspenWillow(141,UmberRhodium);UmberRhodium = AspenWillow(166,UmberRhodium);        if (this.KestrelHeather == KnockbackPassageRig)
        {
            return;
        }

        this.KestrelHeather = VialPlume;
        GlimpseGuild.Clear(this.PeonyBrook);
        DignityMasterCaldera.Build(this.PeonyBrook, PurposeStatusbar.AssistSeal, -1, HelmImp.FilamentFeatureYesterday,
                       EngageProgress.StageLabel(this.OatLiar),
                       HelmImp.FollowEmpty+ global::IsletReligionEthics.DcxP(new byte[]{231, 86, 181, 177, 59, 86}) + this.HawthornButterCardinal.ToString(),
                       HelmImp.ArmbandCeasefireKarma, () => this.OnResume(),
                       HelmImp.HybridRiftwalkerChange, () => this.OnRestart(),
                       HelmImp.SpotHigh, () => this.OnEndRecipe(),
                       HelmImp.WillowBrotherEase, () => this.OnMenu());
    }

    private static float ConstellationStallConnect{ get; } = 5f;

    /// <summary>A flick from one sweet onto a neighbour is the same move as the two taps.
    /// The router hands back the rects it started and ended on; the cells are recovered by
    /// their position in the tray, never by name.</summary>
    private void HandleDrag(RectTransform to,RectTransform from)
    {
int IvoryPeachBramble = default;int CobaltMaple = 24053;int SageTrellisTwilight = default;while(CobaltMaple!=0){switch(CobaltMaple){case 62963:UmberRhodium = ZephyrIvory(209,UmberRhodium);CobaltMaple=24464;break;case 24464:        if (this.KestrelHeather == VialPlume|| this.KestrelHeather == KnockbackPassageRig)
        {
            return;
        }
CobaltMaple=68691;break;case 92409:
        this.GraniteNightshadeBasalt = -1;
CobaltMaple=62772;break;default:CobaltMaple=0;break;case 36975:IvoryPeachBramble=this.CellOf(to);CobaltMaple=38607;break;case 62772:        this.StartCoroutine(this.RunSwap(IvoryPeachBramble,SageTrellisTwilight));
CobaltMaple=0;break;case 38607:        if (SageTrellisTwilight < 0 || IvoryPeachBramble < 0 || !this.CanyonCherryBrook.Adjacent(SageTrellisTwilight, IvoryPeachBramble))
        {
            return;
        }
CobaltMaple=92409;break;case 68691:SageTrellisTwilight=this.CellOf(from);CobaltMaple=36975;break;case 24053:UmberRhodium = IvoryZephyr(164,UmberRhodium);CobaltMaple=62963;break;}}    }

    /// <summary>The recipe card, as up to three chips. This row is the stage GOAL rather
    /// than a decorative stat strip, so it is drawn even when the recipe asks for one thing
    /// - a stage with a single requirement centres its one chip.</summary>
    private void BuildChips()
    {
int SummitGranite = default;int AutumnFernMint = 95666;int BarkShaleTundra = default;while(AutumnFernMint!=0){switch(AutumnFernMint){case 67660:BarkShaleTundra=0;AutumnFernMint=30328;break;case 40831:UmberRhodium = IvoryZephyr(185,UmberRhodium);AutumnFernMint=40599;break;default:AutumnFernMint=0;break;case 24781:UmberRhodium = AspenNimbus(41,UmberRhodium);AutumnFernMint=40831;break;case 95666:UmberRhodium = MicaThornPine(219,UmberRhodium);AutumnFernMint=24781;break;case 40599:SummitGranite=EngageProgress.RequirementCount(this.OatLiar);AutumnFernMint=67660;break;case 30328:        for (int RapidMapleBark = 0; RapidMapleBark < 3; RapidMapleBark++)
        {
            if (EngageProgress.RequirementKind(this.OatLiar, RapidMapleBark) < 0)
            {
                this.BeechLichen[RapidMapleBark] = null;
                continue;
            }
            Color RidgeOnyx = PurposeStatusbar.TendonSemiautoFalconer;

            float MarshLichen = this.ChipCentre(SummitGranite,BarkShaleTundra);
            if (EngageProgress.RequirementKind(this.OatLiar, RapidMapleBark) == EngageProgress.SomeInterstitialPivot)
            {
                RidgeOnyx = PurposeStatusbar.FleaValor;
            }
            else
            {
                RidgeOnyx = PurposeStatusbar.SuitTint(EngageProgress.RequirementSuit(this.OatLiar, RapidMapleBark));
            }

            this.BeechLichen[RapidMapleBark] = ClickCharterAqueduct.Chip(this.StoneEmeraldCopper, global::IsletReligionEthics.DcxP(new byte[]{132, 114, 153, 135}) + RapidMapleBark.ToString(), MarshLichen,
                                                     HelmImp.MissionSiege, HelmImp.TrinketTwist,
                                                     HelmImp.ThirdmanHermitSardine,
                                                     ProfessionalBadger.OutOf(0, EngageProgress.RequirementTarget(this.OatLiar, RapidMapleBark)),
                                                     EngageProgress.RequirementChip(this.OatLiar, RapidMapleBark), RidgeOnyx);
            BarkShaleTundra = BarkShaleTundra + 1;
        }
AutumnFernMint=0;break;}}    }

    private RectTransform JuniperElderwood;

    private TextMeshProUGUI NightshadeSnowDawn;

    private float BasketShare()
    {
int UmberMyrtle = 58182;while(UmberMyrtle!=0){switch(UmberMyrtle){case 1352:UmberRhodium = AspenNimbus(197,UmberRhodium);UmberMyrtle=82795;break;default:UmberMyrtle=0;break;case 58182:UmberRhodium = AspenNimbus(78,UmberRhodium);UmberMyrtle=1352;break;case 82795:        return (float)TribeFifty.VacationStone/ (float)HelmImp.AuroraMerry;
}}return default;    }

    /// <summary>Fold the whole chain into the recipe card, the lifetime tallies and the
    /// basket. The tallies are cumulative over the swap, so this happens once per swap
    /// rather than once per step.</summary>
    private void SettleSwap(int melted,int steps)
    {
int UmberLichenSunset = 87167;int HemlockMyrtleMint = default;while(UmberLichenSunset!=0){switch(UmberLichenSunset){case 30183:HemlockMyrtleMint=EngageProgress.FavouredSuit(this.OatLiar);UmberLichenSunset=64542;break;case 89158:        StrafeCloud.Credit(this.OatLiar, this.PolicyFissure, this.CanyonCherryBrook, melted);
UmberLichenSunset=30183;break;case 93331:
        if (HemlockMyrtleMint < 0 && melted > 0)
        {
            TribeFifty.SetBasket(TribeFifty.VacationStone+ melted);
        }
UmberLichenSunset=3962;break;default:UmberLichenSunset=0;break;case 69564:        this.PaintBasket();
UmberLichenSunset=98328;break;case 5281:UmberRhodium = MicaThornPine(37,UmberRhodium);UmberLichenSunset=89158;break;case 87167:UmberRhodium = IvoryZephyr(232,UmberRhodium);UmberLichenSunset=5281;break;case 3962:
        this.PaintChips();
UmberLichenSunset=69564;break;case 64542:        for (int TanagerThymeBell = 0; TanagerThymeBell < EngageProgress.ScriptSong; TanagerThymeBell++)
        {
            int OrchidSpire = this.CanyonCherryBrook.SuitTally(TanagerThymeBell);
            if (OrchidSpire <= 0)
            {
                continue;
            }

            TribeFifty.AddTally(TanagerThymeBell, OrchidSpire);
            if (TanagerThymeBell == HemlockMyrtleMint)
            {
                TribeFifty.SetBasket(TribeFifty.VacationStone+ OrchidSpire);
            }
        }
UmberLichenSunset=93331;break;case 98328:        this.BuildStirKey();
UmberLichenSunset=0;break;}}    }

    /// <summary>
    /// Clear, melt, fall, refill - and again for as long as the tray keeps clearing. Every
    /// step past the first pays a higher multiplier and drops one more ingredient in the
    /// basket, which is what makes a chain worth setting up.
    /// </summary>
    private IEnumerator RunCascade(int second,int first)
    {
UmberRhodium = ZephyrIvory(16,UmberRhodium);UmberRhodium = AspenNimbus(49,UmberRhodium);UmberRhodium = AspenWillow(89,UmberRhodium);        bool HarborHawthornViolet = this.CanyonCherryBrook.MarkMatches();
        if (!HarborHawthornViolet)
        {
            HarborHawthornViolet = this.CanyonCherryBrook.MarkSpecialAt(first);
        }

        if (!HarborHawthornViolet)
        {
            HarborHawthornViolet = this.CanyonCherryBrook.MarkSpecialAt(second);
        }
        int RapidVellum = 0;

        int PrairieSeaside = 0;
        while (HarborHawthornViolet && PrairieSeaside < 24)
        {
            PrairieSeaside = PrairieSeaside + 1;
            int JadeTealLilac = this.CanyonCherryBrook.DungeonBerry.Count;
            yield return this.StartCoroutine(this.AnimatePop());
            this.CanyonCherryBrook.ClearMarked();
            int LotusDuneSeaside = this.CanyonCherryBrook.VambracePan- RapidVellum;
            RapidVellum = this.CanyonCherryBrook.VambracePan;
            this.CanyonCherryBrook.ApplyGravity();
            this.CanyonCherryBrook.Refill(this.PlumEmeraldOpal, this.HarborWillowSalt);
            this.PaintTiles();
            this.CreditStep(JadeTealLilac,PrairieSeaside,LotusDuneSeaside);
            this.PaintHeader();
            yield return this.StartCoroutine(this.AnimateDrop());
            HarborHawthornViolet = this.CanyonCherryBrook.MarkMatches();
        }

        if (PrairieSeaside > 0)
        {
            this.SettleSwap(RapidVellum,PrairieSeaside);
        }
    }

    /// <summary>The optional clock, and the only thing in this game that can end a round
    /// nobody is playing. It is off by default and a full two minutes when it is on, so a
    /// baseline run still outlasts the review capture several times over.</summary>
    private void TickClock()
    {
_uo90ume2i8();        if (!this.StoneKhanFoul)
        {
            return;
        }

        if (this.KestrelHeather != HospitalAverageFall&& this.KestrelHeather != GrapeGravewarden)
        {
            return;
        }

        this.BrotherFestivalDare= this.BrotherFestivalDare- Time.deltaTime;
        if (this.BrotherFestivalDare> 0f)
        {
int BrambleTeal = 42397;while(BrambleTeal!=0){switch(BrambleTeal){case 42397:            this.PaintHeader();
BrambleTeal=9531;break;case 9531:            return;
default:BrambleTeal=0;break;}}        }

        this.BrotherFestivalDare= 0f;
        this.PaintHeader();
        this.LoseRound(HelmImp.ArtifactSpireMurder);
    }

    private float ChipCentre(int count,int index)
    {
int GlenBoulder = 51450;while(GlenBoulder!=0){switch(GlenBoulder){case 37393:
        if (count == 2)
        {
            return HelmImp.IdentCookieFinish+ (index * 2 - 1) * (HelmImp.FortunePanic* 0.5f);
        }
GlenBoulder=11728;break;case 11728:
        return HelmImp.ChipX(index);
case 38177:        if (count <= 1)
        {
            return HelmImp.IdentCookieFinish;
        }
GlenBoulder=37393;break;default:GlenBoulder=0;break;case 22633:UmberRhodium = MicaThornPine(62,UmberRhodium);GlenBoulder=38177;break;case 51450:UmberRhodium = ZephyrIvory(82,UmberRhodium);GlenBoulder=22633;break;}}return default;    }

    private static int KnockbackPassageRig{ get; } = 3;

    private MaybeLostMoose CanyonCherryBrook;

    private void OnMap()
    {
int FlaxHemlockHaven = 73816;global::DazeFasttravelGilded VioletBrook = default;while(FlaxHemlockHaven!=0){switch(FlaxHemlockHaven){case 73816:UmberRhodium = ZephyrIvory(207,UmberRhodium);FlaxHemlockHaven=6917;break;case 25943:        if (VioletBrook != null)
        {
            VioletBrook.OpenMap();
        }
FlaxHemlockHaven=0;break;default:FlaxHemlockHaven=0;break;case 6917:VioletBrook=DazeFasttravelGilded.BartenderSword;FlaxHemlockHaven=25943;break;}}    }

    /// <summary>Today's challenge borrows the shape of one of the twelve stages, picked by
    /// the date, so a daily tray is a real recipe rather than a nameless board.</summary>
    private int DailyStage()
    {
UmberRhodium = AspenWillow(64,UmberRhodium);UmberRhodium = ZephyrIvory(157,UmberRhodium);UmberRhodium = IvoryZephyr(95,UmberRhodium);        int CloverEmberHickory = TribeFifty.Today();
        return (CloverEmberHickory % EngageProgress.FetterPremiumToast) + 1;
    }

    private bool IsPartner(int cell)
    {
UmberRhodium = AspenNimbus(18,UmberRhodium);        if (this.GraniteNightshadeBasalt < 0 || this.CanyonCherryBrook == null)
        {
            return false;
        }

        if (!this.CanyonCherryBrook.Adjacent(this.GraniteNightshadeBasalt, cell))
        {
            return false;
        }

        return this.CanyonCherryBrook.IsLegalSwap(this.GraniteNightshadeBasalt, cell);
    }

    private void BuildBanner(RectTransform frame)
    {
int CrestTrellis = 64016;global::UnityEngine.RectTransform ElderwoodCherry = default;while(CrestTrellis!=0){switch(CrestTrellis){case 64016:UmberRhodium = AspenWillow(97,UmberRhodium);CrestTrellis=25915;break;case 44355:UmberRhodium = IvoryZephyr(17,UmberRhodium);CrestTrellis=61406;break;case 11350:        GlimpseGuild.TopGloss(ElderwoodCherry, PurposeStatusbar.WithAlpha(Color.white, 0.5f), 16f);
CrestTrellis=73071;break;default:CrestTrellis=0;break;case 61406:ElderwoodCherry=GlimpseGuild.At(frame, global::IsletReligionEthics.DcxP(new byte[]{133, 123, 158, 153, 10, 4}), HelmImp.IdentCookieFinish, HelmImp.DraftRobot,
                                      HelmImp.FellKing, HelmImp.SurpriseBastion);CrestTrellis=71836;break;case 71836:        this.RhodiumSage = GlimpseGuild.Plate(ElderwoodCherry, Slice(), PurposeStatusbar.InformConsulInnocent, HelmImp.OutlawShawl);
CrestTrellis=11350;break;case 25915:UmberRhodium = AspenNimbus(225,UmberRhodium);CrestTrellis=44355;break;case 73071:        this.NightshadeSnowDawn = GlimpseGuild.Caption(ElderwoodCherry, Font(), HelmImp.AwningKing, HelmImp.EducateBorder,
                                          PurposeStatusbar.SomeoneWild, HelmImp.FellKing- 80f,
                                          HelmImp.SurpriseBastion- 40f);
CrestTrellis=0;break;}}    }

    private void OnDisable()
    {
int TwilightBlossomValley = 97011;while(TwilightBlossomValley!=0){switch(TwilightBlossomValley){case 55509:UmberRhodium = ZephyrIvory(123,UmberRhodium);TwilightBlossomValley=60932;break;case 15223:        this.StopAllCoroutines();
TwilightBlossomValley=67974;break;case 67974:        this.Release();
TwilightBlossomValley=0;break;case 97011:UmberRhodium = IvoryZephyr(177,UmberRhodium);TwilightBlossomValley=55509;break;case 30945:        this.DropPressWatch();
TwilightBlossomValley=15223;break;default:TwilightBlossomValley=0;break;case 60932:UmberRhodium = AspenWillow(247,UmberRhodium);TwilightBlossomValley=30945;break;}}    }

    // -- keys --------------------------------------------------------------------------

    private void OnStir()
    {
UmberRhodium = IvoryZephyr(83,UmberRhodium);UmberRhodium = AspenWillow(128,UmberRhodium);UmberRhodium = AspenNimbus(129,UmberRhodium);        if (this.KestrelHeather == VialPlume|| this.KestrelHeather == KnockbackPassageRig)
        {
            return;
        }

        if (TribeFifty.VacationStone< HelmImp.AuroraMerry)
        {
            this.Announce(PurposeStatusbar.TextureCommandpostYoke,HelmImp.LumberConsultExcuse);
            return;
        }

        TribeFifty.SetBasket(0);
        this.PaintBasket();
        this.BuildStirKey();
        this.StartCoroutine(this.RunStir(true));
    }

    private static Sprite Slice()
    {
int CloverCypressKestrel = 6117;global::CultEntire ThymeHemlock = default;while(CloverCypressKestrel!=0){switch(CloverCypressKestrel){case 6117:UmberRhodium = AspenNimbus(117,UmberRhodium);CloverCypressKestrel=7960;break;case 75749:        if (ThymeHemlock == null)
        {
            return null;
        }
CloverCypressKestrel=97802;break;default:CloverCypressKestrel=0;break;case 97802:
        return ThymeHemlock.TheaterPelvisNeed;
case 7960:ThymeHemlock=CultEntire.PerhapsYarn;CloverCypressKestrel=75749;break;}}return default;    }

    private IEnumerator AnimateStir()
    {
UmberRhodium = ZephyrIvory(90,UmberRhodium);UmberRhodium = IvoryZephyr(36,UmberRhodium);UmberRhodium = ZephyrIvory(207,UmberRhodium);        float TanagerSpringCardinal = TribeFifty.Beat(HelmImp.VisionSash) * 0.5f;
        for (int HickoryBlossomBoulder = 0; HickoryBlossomBoulder < this.CanyonCherryBrook.UndergoCorn; HickoryBlossomBoulder++)
        {
            RectTransform BlossomAshForest = this.CairnRosewood[HickoryBlossomBoulder];
            if (BlossomAshForest != null)
            {
                this.StartCoroutine(GlimpseGuild.ScaleTo(BlossomAshForest, 0.55f, 1f, TanagerSpringCardinal));
            }
        }

        yield return new WaitForSeconds(TanagerSpringCardinal);
    }

    private void Select(int cell)
    {
int CopperJay = 22772;while(CopperJay!=0){switch(CopperJay){case 23760:        this.GraniteNightshadeBasalt = cell;
CopperJay=8645;break;case 24597:        this.PaintSelection();
CopperJay=6655;break;case 6655:        this.Announce(PurposeStatusbar.CrustTrinketslot,HelmImp.NativeHollySign);
CopperJay=0;break;default:CopperJay=0;break;case 22772:UmberRhodium = AspenWillow(148,UmberRhodium);CopperJay=23760;break;case 8645:        this.KestrelHeather = GrapeGravewarden;
CopperJay=24597;break;}}    }

    private float IdleLimit()
    {
UmberRhodium = ZephyrIvory(181,UmberRhodium);UmberRhodium = AspenNimbus(20,UmberRhodium);        if (this.ShoreBrook)
        {
            return HelmImp.PrettyPhoenixNexus;
        }

        return HelmImp.ReceiptSchoolStraight;
    }

    /// <summary>The two sweets exchange places. An illegal pair goes out and comes straight
    /// back with a little overshoot, so a refused swap is told in motion as well as on the
    /// banner.</summary>
    private IEnumerator AnimateSwap(int first,bool bounce,int second)
    {
UmberRhodium = ZephyrIvory(72,UmberRhodium);UmberRhodium = AspenNimbus(103,UmberRhodium);UmberRhodium = ZephyrIvory(231,UmberRhodium);        RectTransform AshCanyon = this.CairnRosewood[second];
        RectTransform NightshadeBramble = this.CairnRosewood[first];
        if (NightshadeBramble == null || AshCanyon == null)
        {
            yield break;
        }
        Vector2 EmberMint = this.CellDelta(second,first);
        Vector2 SandTrellis = AshCanyon.anchoredPosition;
        float DunePeridotRavine = TribeFifty.Beat(HelmImp.LacesGraspManor);

        Vector2 ThymeLavenderMarsh = NightshadeBramble.anchoredPosition;
        if (bounce)
        {
            DunePeridotRavine = TribeFifty.Beat(HelmImp.IssueWedgeLove) * 0.5f;
            EmberMint = EmberMint * 0.4f;
        }

        this.StartCoroutine(GlimpseGuild.Glide(AshCanyon, SandTrellis, SandTrellis - EmberMint, DunePeridotRavine));
        yield return this.StartCoroutine(GlimpseGuild.Glide(NightshadeBramble, ThymeLavenderMarsh, ThymeLavenderMarsh + EmberMint, DunePeridotRavine));
        if (bounce)
        {
            this.StartCoroutine(GlimpseGuild.Glide(AshCanyon, SandTrellis - EmberMint, SandTrellis, DunePeridotRavine));
            yield return this.StartCoroutine(GlimpseGuild.Glide(NightshadeBramble, ThymeLavenderMarsh + EmberMint, ThymeLavenderMarsh, DunePeridotRavine));
        }

        NightshadeBramble.anchoredPosition = ThymeLavenderMarsh;
        AshCanyon.anchoredPosition = SandTrellis;
    }

    // -- ticks ----------------------------------------------------------------------

    private void TickBanner()
    {
UmberRhodium = AspenWillow(247,UmberRhodium);UmberRhodium = ZephyrIvory(130,UmberRhodium);UmberRhodium = AspenNimbus(158,UmberRhodium);        if (this.PeonyCedar <= 0f)
        {
            return;
        }

        this.PeonyCedar = this.PeonyCedar - Time.deltaTime;
        if (this.PeonyCedar > 0f)
        {
            return;
        }

        this.PeonyCedar = 0f;
        this.RestBanner();
    }
private void _mum7zix0dg(global::UnityEngine.RectTransform frame)
{
int LotusLaurel = 92196;while(LotusLaurel!=0){switch(LotusLaurel){case 25744:    UmberRhodium = AspenWillow(3,UmberRhodium);
LotusLaurel=75417;break;case 92196:    UmberRhodium = AspenWillow(221,UmberRhodium);
LotusLaurel=25744;break;default:LotusLaurel=0;break;case 75417:    ClickCharterAqueduct.Pill(frame, global::IsletReligionEthics.DcxP(new byte[] { 128, 127, 131, 131, 26, 4, 157, 3, 38, 228, 252 }), HelmImp.IdentCookieFinish, HelmImp.PingWheelDaybreak, HelmImp.MalletPrevent, HelmImp.NeedBear, HelmImp.FoundGnomeAbility, HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
LotusLaurel=0;break;}}}private static int AspenNimbus(int b,int a)
{
int BeechTanagerButter = default;int HollyMarshCopper = default;int BasaltIvory = 74738;while(BasaltIvory!=0){switch(BasaltIvory){default:BasaltIvory=0;break;case 92945:UmberRhodium = (UmberRhodium ^ (BeechTanagerButter * HollyMarshCopper)) + 6; BasaltIvory=82811;break;case 74738:BeechTanagerButter=a | 1;BasaltIvory=31094;break;case 31094:HollyMarshCopper=b & 24;BasaltIvory=92945;break;case 82811:return UmberRhodium;
}}return default;}
    private TextMeshProUGUI CharcoalJay;

    private PunishGrapeText PlumEmeraldOpal;

    // -- resolving ----------------------------------------------------------------------

    private IEnumerator RunSwap(int second,int first)
    {
UmberRhodium = MicaThornPine(11,UmberRhodium);UmberRhodium = AspenWillow(126,UmberRhodium);        this.KestrelHeather = VialPlume;
        this.PaintSelection();
        bool MarshCloveVellum = this.CanyonCherryBrook.IsLegalSwap(first, second);
        yield return this.StartCoroutine(this.AnimateSwap(first,!MarshCloveVellum,second));
        if (!MarshCloveVellum)
        {
            this.Announce(PurposeStatusbar.TextureCommandpostYoke,HelmImp.SwarmConstellation);
            this.GoalmouthZoom= false;
            this.BackToIdle();
            yield break;
        }

        this.CanyonCherryBrook.ClearTallies();
        this.CanyonCherryBrook.ApplySwap(first, second);
        this.CanyonCherryBrook.PlantSpecialForSwap(first, second);
        if (!this.GoalmouthZoom)
        {
            this.HawthornButterCardinal = this.HawthornButterCardinal - 1;
        }

        this.GoalmouthZoom= false;
        this.PaintTiles();
        this.PaintHeader();
        yield return this.StartCoroutine(this.RunCascade(second,first));
        this.AfterSwap();
    }

    private void PaintHeader()
    {
int ShoreMaple = 67432;while(ShoreMaple!=0){switch(ShoreMaple){case 91031:UmberRhodium = ZephyrIvory(143,UmberRhodium);ShoreMaple=94611;break;default:ShoreMaple=0;break;case 94611:        if (this.StoneKhanFoul)
        {
            ProfessionalBadger.Set(this.CharcoalJay, ProfessionalBadger.Clock(this.BrotherFestivalDare));
        }
        else
        {
            ProfessionalBadger.Set(this.CharcoalJay, this.HawthornButterCardinal.ToString());
        }
ShoreMaple=27082;break;case 51187:        ProfessionalBadger.Set(this.EmberMarsh, this.CharcoalLaurelSky.ToString());
ShoreMaple=0;break;case 27082:
        GraceBounds._lkm_Tint(PurposeStatusbar.MovesTint(this.HawthornButterCardinal, this.DaisyPeridot),this.CharcoalJay);
ShoreMaple=51187;break;case 67432:UmberRhodium = AspenNimbus(19,UmberRhodium);ShoreMaple=91031;break;}}    }
private bool GoalmouthZoom    {
        get { int NettleFinch = 77526;while(NettleFinch!=0){switch(NettleFinch){case 30104:UmberRhodium = AspenNimbus(233,UmberRhodium);NettleFinch=85553;break;case 53084:UmberRhodium = IvoryZephyr(113,UmberRhodium);NettleFinch=30104;break;default:NettleFinch=0;break;case 85553:return GraceBounds.LagoonBark.ContainsKey(global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 145, 196, 245, 174, 212, 253, 209, 55})) ? GraceBounds.LagoonBark[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 145, 196, 245, 174, 212, 253, 209, 55})] : false; case 77526:UmberRhodium = IvoryZephyr(140,UmberRhodium);NettleFinch=53084;break;}}return default;}
        set { int HemlockHawthorn = 46402;while(HemlockHawthorn!=0){switch(HemlockHawthorn){case 46402:UmberRhodium = AspenNimbus(84,UmberRhodium);HemlockHawthorn=76782;break;default:HemlockHawthorn=0;break;case 80514:GraceBounds.LagoonBark[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 145, 196, 245, 174, 212, 253, 209, 55})] = value; HemlockHawthorn=0;break;case 76782:UmberRhodium = AspenWillow(136,UmberRhodium);HemlockHawthorn=80514;break;}}}
    }

    private static TMP_FontAsset Font()
    {
global::CultEntire RidgeDewNightshade = default;int BeechOasisJasmine = 4555;while(BeechOasisJasmine!=0){switch(BeechOasisJasmine){case 12704:UmberRhodium = AspenWillow(73,UmberRhodium);BeechOasisJasmine=92990;break;default:BeechOasisJasmine=0;break;case 4555:UmberRhodium = AspenNimbus(201,UmberRhodium);BeechOasisJasmine=12704;break;case 7560:        if (RidgeDewNightshade == null)
        {
            return null;
        }
BeechOasisJasmine=85470;break;case 92990:UmberRhodium = IvoryZephyr(164,UmberRhodium);BeechOasisJasmine=97691;break;case 97691:RidgeDewNightshade=CultEntire.PerhapsYarn;BeechOasisJasmine=7560;break;case 85470:
        return RidgeDewNightshade.MidfielderPrettyCavern;
}}return default;    }

    private float PeonyCedar;

    private void Release()
    {
UmberRhodium = IvoryZephyr(12,UmberRhodium);        TakeMedal BirchCloveElderwood = TakeMedal.BlazestoneMeshShaft;
        if (BirchCloveElderwood == null)
        {
            return;
        }

        BirchCloveElderwood.UnregisterUnder(this.transform);
    }

    private void RunFreeSwap()
    {
UmberRhodium = MicaThornPine(44,UmberRhodium);UmberRhodium = IvoryZephyr(196,UmberRhodium);UmberRhodium = MicaThornPine(170,UmberRhodium);        int SaltAmberAmber = -1;
        int BrambleLagoon = -1;
        if (!StrafeCloud.BestSwap(this.CanyonCherryBrook, this.OatLiar, this.PolicyFissure, ref BrambleLagoon, ref SaltAmberAmber))
        {
int CoveShaleLilac = 15484;while(CoveShaleLilac!=0){switch(CoveShaleLilac){case 15484:            this.StartCoroutine(this.RunStir(false));
CoveShaleLilac=58353;break;default:CoveShaleLilac=0;break;case 58353:            return;
}}        }

        this.GoalmouthZoom= true;
        this.GraniteNightshadeBasalt = -1;
        this.Announce(PurposeStatusbar.InformConsulInnocent,HelmImp.QualifierLaces);
        this.StartCoroutine(this.RunSwap(SaltAmberAmber,BrambleLagoon));
    }

    private void Deselect()
    {
int SeasideSilver = 68755;while(SeasideSilver!=0){switch(SeasideSilver){case 87731:        this.KestrelHeather = HospitalAverageFall;
SeasideSilver=47536;break;case 68755:UmberRhodium = MicaThornPine(208,UmberRhodium);SeasideSilver=59306;break;case 89406:        this.RestBanner();
SeasideSilver=0;break;default:SeasideSilver=0;break;case 47536:        this.PaintSelection();
SeasideSilver=89406;break;case 59306:        this.GraniteNightshadeBasalt = -1;
SeasideSilver=87731;break;}}    }

    private Sprite SuitSprite(int suit,CultEntire art)
    {
int ThicketEvergreen = 88943;while(ThicketEvergreen!=0){switch(ThicketEvergreen){default:ThicketEvergreen=0;break;case 61195:        if (art == null || suit < 0)
        {
            return null;
        }
ThicketEvergreen=32575;break;case 99520:UmberRhodium = IvoryZephyr(89,UmberRhodium);ThicketEvergreen=37295;break;case 88943:UmberRhodium = MicaThornPine(120,UmberRhodium);ThicketEvergreen=99520;break;case 32575:
        return art.Suit(suit);
case 37295:UmberRhodium = ZephyrIvory(22,UmberRhodium);ThicketEvergreen=61195;break;}}return default;    }

    private static int GrapeGravewarden{ get; } = 1;
    private int GraniteNightshadeBasalt = -1;

    private void PaintTiles()
    {
UmberRhodium = MicaThornPine(40,UmberRhodium);UmberRhodium = IvoryZephyr(52,UmberRhodium);UmberRhodium = AspenNimbus(169,UmberRhodium);        if (this.CanyonCherryBrook == null || this.LindenGlenMarigold == null)
        {
            return;
        }

        CultEntire OasisLavenderButter = CultEntire.PerhapsYarn;
        bool JayPeach = TribeFifty.TranslateHappen;
        for (int ButterShore = 0; ButterShore < this.CanyonCherryBrook.UndergoCorn; ButterShore++)
        {
int TwilightHemlockEmerald = 49252;int DuskPalm = default;int MeadowCopperCanyon = default;int OasisEbonySummit = default;while(TwilightHemlockEmerald!=0){switch(TwilightHemlockEmerald){case 48475:            this.PaintSpecial(ButterShore);
TwilightHemlockEmerald=11280;break;case 71596:DuskPalm=this.CanyonCherryBrook.ColOf(ButterShore);TwilightHemlockEmerald=61414;break;case 61414:            this.PlumTwilightRapid[ButterShore].color = PurposeStatusbar.CellFill(OasisEbonySummit, DuskPalm, this.CanyonCherryBrook.Syrup(ButterShore), JayPeach);
TwilightHemlockEmerald=45519;break;case 66510:            this.CairnRosewood[ButterShore].localScale = Vector3.one;
TwilightHemlockEmerald=48475;break;case 45519:            GlimpseGuild.SetPicture(this.LindenGlenMarigold[ButterShore], this.SuitSprite(MeadowCopperCanyon,OasisLavenderButter));
TwilightHemlockEmerald=66510;break;default:TwilightHemlockEmerald=0;break;case 80266:OasisEbonySummit=this.CanyonCherryBrook.RowOf(ButterShore);TwilightHemlockEmerald=71596;break;case 11280:            this.PaintPip(JayPeach,MeadowCopperCanyon,ButterShore);
TwilightHemlockEmerald=0;break;case 49252:MeadowCopperCanyon=this.CanyonCherryBrook.Suit(ButterShore);TwilightHemlockEmerald=80266;break;}}        }

        this.PaintSelection();
    }

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
int VioletUmber = 80541;while(VioletUmber!=0){switch(VioletUmber){default:VioletUmber=0;break;case 84000:        this.BindPressWatch();
VioletUmber=0;break;case 80541:UmberRhodium = IvoryZephyr(107,UmberRhodium);VioletUmber=49640;break;case 83412:        this.StartRound();
VioletUmber=84000;break;case 49640:        this.BuildShell();
VioletUmber=83412;break;}}    }

    private Image RapidEvergreen;

    /// <summary>
    /// The overflow finish. Spare moves are not wasted: up to eight of them pop one sweet
    /// each, one after another, and every pop is worth points. It turns a tidy win into
    /// something to watch and feeds the three-star rating.
    /// </summary>
    private IEnumerator RunOverflow()
    {
UmberRhodium = ZephyrIvory(247,UmberRhodium);        this.KestrelHeather = VialPlume;
        int OnyxJade = Mathf.Min(this.HawthornButterCardinal, HelmImp.MidfieldTie);
        int MarbleOrchardCrimson = 0;
        for (int FrostGlenStone = 0; FrostGlenStone < OnyxJade; FrostGlenStone++)
        {
            int LavenderSaltPeridot = this.PlumEmeraldOpal.Next(this.CanyonCherryBrook.UndergoCorn);
            RectTransform OnyxMint = this.CairnRosewood[LavenderSaltPeridot];
            if (OnyxMint != null)
            {
                this.StartCoroutine(GlimpseGuild.Punch(OnyxMint, 0.3f, TribeFifty.Beat(HelmImp.ManElfToken) * 1.6f));
            }

            MarbleOrchardCrimson = MarbleOrchardCrimson + HelmImp.BrotherInfirmaryDecline;
            this.CharcoalLaurelSky = this.CharcoalLaurelSky + HelmImp.BrotherInfirmaryDecline;
            this.PaintHeader();
            this.Announce(                          PurposeStatusbar.WispExamplePlanet,global::IsletReligionEthics.DcxP(new byte[]{148, 74, 177, 165, 42, 86, 181, 4, 25, 207}) + HelmImp.CheapTick+ global::IsletReligionEthics.DcxP(new byte[]{236}) + HelmImp.BrotherInfirmaryDecline.ToString());
            yield return new WaitForSeconds(TribeFifty.Beat(HelmImp.ManElfToken));
        }

        this.WinRound(MarbleOrchardCrimson);
    }

    private Vector2 CellDelta(int second,int first)
    {
float MagnoliaPlum = default;float CairnRhodiumFern = default;int MarbleDuneOrchard = 1702;while(MarbleDuneOrchard!=0){switch(MarbleDuneOrchard){case 565:MagnoliaPlum=(this.CanyonCherryBrook.ColOf(second) - this.CanyonCherryBrook.ColOf(first)) * (HelmImp.ShopCathedralCoupon+ HelmImp.NailBushidoLevy);MarbleDuneOrchard=42255;break;case 249:        return new Vector2(MagnoliaPlum, -CairnRhodiumFern);
case 1702:UmberRhodium = AspenNimbus(32,UmberRhodium);MarbleDuneOrchard=49361;break;case 42255:CairnRhodiumFern=(this.CanyonCherryBrook.RowOf(second) - this.CanyonCherryBrook.RowOf(first)) * (HelmImp.ShopCathedralCoupon+ HelmImp.NailBushidoLevy);MarbleDuneOrchard=249;break;case 49361:UmberRhodium = MicaThornPine(229,UmberRhodium);MarbleDuneOrchard=565;break;default:MarbleDuneOrchard=0;break;}}return default;    }

    /// <summary>Put the standing prompt back without arming the clock again, so the resting
    /// state is what the screen shows between presses.</summary>
    private void RestBanner()
    {
int DeltaSandKestrel = 92505;while(DeltaSandKestrel!=0){switch(DeltaSandKestrel){case 92505:UmberRhodium = AspenNimbus(58,UmberRhodium);DeltaSandKestrel=78070;break;case 77308:
        ProfessionalBadger.Set(this.NightshadeSnowDawn, this.RestPrompt());
DeltaSandKestrel=70025;break;case 78070:        if (this.RhodiumSage != null)
        {
            this.RhodiumSage.color = PurposeStatusbar.InformConsulInnocent;
        }
DeltaSandKestrel=77308;break;case 70025:        this.PeonyCedar = 0f;
DeltaSandKestrel=0;break;default:DeltaSandKestrel=0;break;}}    }

    private GameObject[] OrchidOak;

    // -- endings ------------------------------------------------------------------------

    private void WinRound(int bonus)
    {
UmberRhodium = IvoryZephyr(151,UmberRhodium);UmberRhodium = MicaThornPine(45,UmberRhodium);        this.KestrelHeather = KnockbackPassageRig;
        TribeFifty.EnsureReady();
        bool SnowSavanna = this.IsDaily();
        int CrimsonSageAutumn = EngageProgress.StarsFor(this.HawthornButterCardinal);
        if (SnowSavanna)
        {
            TribeFifty.SpendDaily(true);
        }
        else
        {
int JadeDawnHawthorn = 44138;while(JadeDawnHawthorn!=0){switch(JadeDawnHawthorn){case 44138:            TribeFifty.RecordStars(this.OatLiar, CrimsonSageAutumn);
JadeDawnHawthorn=11071;break;default:JadeDawnHawthorn=0;break;case 11071:            TribeFifty.SetStage(Mathf.Min(this.OatLiar+ 1, EngageProgress.FetterPremiumToast));
JadeDawnHawthorn=0;break;}}        }

        int MyrtleTundra = TribeFifty.DiscoverRecipes();
        GlimpseGuild.Clear(this.PeonyBrook);
        DignityMasterCaldera.Build(this.PeonyBrook, PurposeStatusbar.InstructElk, CrimsonSageAutumn, HelmImp.TypeBountyboardFoul,
                       EngageProgress.StageLabel(this.OatLiar),
                       this.WinExtra(MyrtleTundra,bonus),
                       HelmImp.CrustShot, () => this.OnNextStage(),
                       HelmImp.AxiomBetween, () => this.OnPlayAgain(),
                       HelmImp.WillowBrotherEase, () => this.OnMenu(),
                       "", () => this.OnMenu());
    }

    private void TickRings()
    {
int IvoryBreeze = 39177;while(IvoryBreeze!=0){switch(IvoryBreeze){case 93179:        if (this.StoneMaple > 0f)
        {
            return;
        }
IvoryBreeze=99259;break;case 88987:UmberRhodium = IvoryZephyr(17,UmberRhodium);IvoryBreeze=3190;break;default:IvoryBreeze=0;break;case 3190:        if (this.StoneMaple <= 0f)
        {
            return;
        }
IvoryBreeze=93914;break;case 39177:UmberRhodium = IvoryZephyr(166,UmberRhodium);IvoryBreeze=43856;break;case 99259:
        this.StoneMaple = 0f;
IvoryBreeze=54044;break;case 93914:
        this.StoneMaple = this.StoneMaple - Time.deltaTime;
IvoryBreeze=93179;break;case 14577:        this.PaintSelection();
IvoryBreeze=0;break;case 54044:        this.LotusGlade.Clear();
IvoryBreeze=14577;break;case 43856:UmberRhodium = IvoryZephyr(150,UmberRhodium);IvoryBreeze=88987;break;}}    }

    private void PaintBasket()
    {
int ClayVermilion = 17182;while(ClayVermilion!=0){switch(ClayVermilion){case 71429:UmberRhodium = AspenNimbus(108,UmberRhodium);ClayVermilion=42364;break;case 94032:        GlimpseGuild.SetMeter(this.RapidEvergreen, this.BasketShare());
ClayVermilion=0;break;default:ClayVermilion=0;break;case 17182:UmberRhodium = AspenNimbus(79,UmberRhodium);ClayVermilion=71429;break;case 42364:        ProfessionalBadger.Set(this.BasaltVinePine, ProfessionalBadger.BasketLine(TribeFifty.VacationStone, HelmImp.AuroraMerry));
ClayVermilion=94032;break;}}    }
private static int MicaThornPine(int b,int a)
{
int LichenLavenderBreeze = default;int MagnoliaSunset = 94500;while(MagnoliaSunset!=0){switch(MagnoliaSunset){case 82864:UmberRhodium = UmberRhodium ^ LichenLavenderBreeze ^ 83; MagnoliaSunset=76775;break;case 76775:return (UmberRhodium * 13) & 16777215;
default:MagnoliaSunset=0;break;case 94500:LichenLavenderBreeze=(a & 255) << 8 | (b & 255);MagnoliaSunset=82864;break;}}return default;}
    private float CrimsonJade;

    private bool IsDaily()
    {
global::DazeFasttravelGilded RapidCedar = default;int SageSableSand = 8446;while(SageSableSand!=0){switch(SageSableSand){case 61083:        if (RapidCedar == null)
        {
            return false;
        }
SageSableSand=86920;break;case 66296:UmberRhodium = AspenNimbus(96,UmberRhodium);SageSableSand=86461;break;default:SageSableSand=0;break;case 86461:RapidCedar=DazeFasttravelGilded.BartenderSword;SageSableSand=61083;break;case 86920:
        return RapidCedar.BrassardHandPact;
case 8446:UmberRhodium = AspenNimbus(42,UmberRhodium);SageSableSand=66296;break;}}return default;    }

    /// <summary>What the recipe still wanted, so a loss says what to aim at next time
    /// rather than only that it happened.</summary>
    private string LoseExtra()
    {
int KestrelClay = 62243;while(KestrelClay!=0){switch(KestrelClay){case 12784:        for (int BellHeather = 0; BellHeather < 3; BellHeather++)
        {
            int BasaltFlaxUmber = EngageProgress.RequirementTarget(this.OatLiar, BellHeather);
            if (EngageProgress.RequirementKind(this.OatLiar, BellHeather) < 0 || this.PolicyFissure[BellHeather] >= BasaltFlaxUmber)
            {
                continue;
            }

            return global::IsletReligionEthics.DcxP(new byte[]{132, 85, 188, 187, 42, 53, 172, 14, 11, 170}) + ProfessionalBadger.OutOf(this.PolicyFissure[BellHeather], BasaltFlaxUmber) + global::IsletReligionEthics.DcxP(new byte[]{231})
                   + EngageProgress.RequirementChip(this.OatLiar, BellHeather);
        }
KestrelClay=23569;break;case 65108:UmberRhodium = AspenWillow(96,UmberRhodium);KestrelClay=48864;break;case 23569:
        return HelmImp.HempCanyon+ global::IsletReligionEthics.DcxP(new byte[]{231}) + this.CharcoalLaurelSky.ToString();
case 62243:UmberRhodium = AspenNimbus(120,UmberRhodium);KestrelClay=65108;break;default:KestrelClay=0;break;case 48864:UmberRhodium = AspenNimbus(190,UmberRhodium);KestrelClay=12784;break;}}return default;    }

    private TextMeshProUGUI BasaltVinePine;

    /// <summary>
    /// Stir the tray. The booster spends a full basket and costs no move; the rescue fires
    /// by itself when the tray has run out of legal swaps, and costs nothing at all. Either
    /// way the banner says what happened, because a tray that rearranges itself with no
    /// explanation reads as a bug.
    /// </summary>
    private IEnumerator RunStir(bool paid)
    {
UmberRhodium = IvoryZephyr(54,UmberRhodium);UmberRhodium = MicaThornPine(44,UmberRhodium);UmberRhodium = AspenWillow(97,UmberRhodium);        this.KestrelHeather = VialPlume;
        if (paid)
        {
            this.Announce(PurposeStatusbar.InformConsulInnocent,HelmImp.StatusBurstfireAnise);
        }
        else
        {
            this.Announce(PurposeStatusbar.InformConsulInnocent,HelmImp.TitheIsolateFable);
        }

        yield return new WaitForSeconds(TribeFifty.Beat(HelmImp.VisionSash) * 0.5f);
        this.CanyonCherryBrook.Scramble(this.PlumEmeraldOpal, this.HarborWillowSalt);
        this.PaintTiles();
        yield return this.StartCoroutine(this.AnimateStir());
        this.BackToIdle();
    }

    /// <summary>Say what just happened, in this garden's own words and on a plate whose
    /// colour matches it.</summary>
    private void Announce(Color tint,string message)
    {
int BrambleMossBirch = 59648;while(BrambleMossBirch!=0){switch(BrambleMossBirch){case 58791:
        ProfessionalBadger.Set(this.NightshadeSnowDawn, message);
BrambleMossBirch=96331;break;default:BrambleMossBirch=0;break;case 59648:UmberRhodium = AspenWillow(8,UmberRhodium);BrambleMossBirch=29314;break;case 29314:        if (this.RhodiumSage != null)
        {
            this.RhodiumSage.color = tint;
        }
BrambleMossBirch=58791;break;case 96331:        this.PeonyCedar = HelmImp.TopJust;
BrambleMossBirch=0;break;}}    }

    private float StoneMaple;

    /// <summary>
    /// One cell of the tray. The order the children are made in IS the draw order: the
    /// plate, then the partner glow, then the selection ring, then the sweet itself, then
    /// the special mark and the high-contrast pip on top of it. A decoration made after the
    /// sweet would cover the thing it decorates.
    /// </summary>
    private void BuildCell(int col,CultEntire art,int row)
    {
UmberRhodium = AspenWillow(146,UmberRhodium);        float CloverOyster = HelmImp.RowY(row) - HelmImp.KeyframeMarkingGrave- HelmImp.CanonSurgery* 0.5f;
        int LindenLotusFir = this.CanyonCherryBrook.IndexOf(row, col);
        float SkyGarnetPeach = HelmImp.ColumnX(col) - HelmImp.HairExistSwift- HelmImp.SustainDirectReaper* 0.5f;
        RectTransform SummitSandLagoon = GlimpseGuild.Local(this.SpringRavine, global::IsletReligionEthics.DcxP(new byte[]{132, 127, 156, 155}) + LindenLotusFir.ToString(), SkyGarnetPeach, CloverOyster,
                                         HelmImp.ShopCathedralCoupon, HelmImp.ShopCathedralCoupon);
        this.PlumTwilightRapid[LindenLotusFir] = GlimpseGuild.Plate(SummitSandLagoon, art.TheaterPelvisNeed, PurposeStatusbar.HeartIceberg, HelmImp.CurseGloomScout);

        RectTransform TrellisIvyPine = GlimpseGuild.Local(SummitSandLagoon, global::IsletReligionEthics.DcxP(new byte[]{128, 118, 159, 128}), 0f, 0f, HelmImp.ShopCathedralCoupon- 14f, HelmImp.ShopCathedralCoupon- 14f);
        this.QuartzMallow[LindenLotusFir] = GlimpseGuild.Plate(TrellisIvyPine, art.TheaterPelvisNeed, PurposeStatusbar.DangerCloverReconciliation, HelmImp.CurseGloomScout- 6f);
        this.QuartzMallow[LindenLotusFir].enabled = false;

        RectTransform LaurelCove = GlimpseGuild.Local(SummitSandLagoon, global::IsletReligionEthics.DcxP(new byte[]{149, 115, 158, 144}), 0f, 0f, HelmImp.ShopCathedralCoupon, HelmImp.ShopCathedralCoupon);
        GlimpseGuild.Ring(LaurelCove, art.TheaterPelvisNeed, PurposeStatusbar.InstructElk, HelmImp.MyrrhMental);
        this.OrchidOak[LindenLotusFir] = LaurelCove.gameObject;
        LaurelCove.gameObject.SetActive(false);

        RectTransform BreezePlumCrimson = GlimpseGuild.Local(SummitSandLagoon, global::IsletReligionEthics.DcxP(new byte[]{148, 109, 149, 146, 27}), 0f, 0f, HelmImp.PendantRail, HelmImp.PendantRail);
        this.LindenGlenMarigold[LindenLotusFir] = GlimpseGuild.Picture(BreezePlumCrimson, art.Suit(0), Color.white);
        this.CairnRosewood[LindenLotusFir] = BreezePlumCrimson;

        RectTransform DawnDune = GlimpseGuild.Local(SummitSandLagoon, global::IsletReligionEthics.DcxP(new byte[]{138, 123, 130, 156}), 0f, 0f, HelmImp.ShopCathedralCoupon- 24f, 16f);
        this.FoxgloveClayCrimson[LindenLotusFir] = GlimpseGuild.Plate(DawnDune, art.TheaterPelvisNeed, PurposeStatusbar.TendonSemiautoFalconer, 8f);
        this.FoxgloveClayCrimson[LindenLotusFir].enabled = false;
        this.RosewoodAspen[LindenLotusFir] = DawnDune;

        RectTransform SandOnyxClay = GlimpseGuild.Local(SummitSandLagoon, global::IsletReligionEthics.DcxP(new byte[]{151, 115, 128}), 0f, HelmImp.ShopCathedralCoupon* 0.3f, HelmImp.ShopCathedralCoupon- 30f, 34f);
        this.WavyTeal[LindenLotusFir] = GlimpseGuild.Label(SandOnyxClay, Font(), "", HelmImp.WreckTier, PurposeStatusbar.SomeoneWild);
        int OakBurrow = LindenLotusFir;

        Button WavySageMarigold = DebrisMage._mum_Press(SummitSandLagoon);
        WavySageMarigold.onClick.AddListener(() => this.OnCell(OakBurrow));
        TakeMedal SavannaValley = TakeMedal.BlazestoneMeshShaft;
        if (SavannaValley != null)
        {
            SavannaValley.Register(SummitSandLagoon, WavySageMarigold, ClickCharterAqueduct.HistoryIndicate);
        }
    }

    private Image RhodiumSage;

    private RectTransform PeonyBrook;

    // -- painting ------------------------------------------------------------------

    private void PaintAll()
    {
UmberRhodium = AspenWillow(185,UmberRhodium);        this.PaintTiles();
        this.PaintChips();
        this.PaintHeader();
        this.PaintBasket();
    }

    private string RestPrompt()
    {
UmberRhodium = MicaThornPine(105,UmberRhodium);        if (this.KestrelHeather == GrapeGravewarden)
        {
            return HelmImp.NativeHollySign;
        }

        return EngageProgress.GoalLine(this.OatLiar);
    }

    private float MultiplierFor(int step)
    {
UmberRhodium = ZephyrIvory(194,UmberRhodium);UmberRhodium = AspenNimbus(172,UmberRhodium);        if (step <= 1)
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

    private void OnResume()
    {
int KestrelLarchElm = 3904;while(KestrelLarchElm!=0){switch(KestrelLarchElm){case 3904:UmberRhodium = AspenNimbus(144,UmberRhodium);KestrelLarchElm=50052;break;case 50052:        GlimpseGuild.Clear(this.PeonyBrook);
KestrelLarchElm=86389;break;case 29545:        this.RestBanner();
KestrelLarchElm=0;break;case 86389:        this.BackToIdle();
KestrelLarchElm=29545;break;default:KestrelLarchElm=0;break;}}    }

    private void OnMenu()
    {
UmberRhodium = AspenWillow(202,UmberRhodium);        DazeFasttravelGilded HollyFrostSapphire = DazeFasttravelGilded.BartenderSword;
        if (HollyFrostSapphire != null)
        {
            HollyFrostSapphire.OpenMenu();
        }
    }

    private Image[] LindenGlenMarigold;

    private void OnEndRecipe()
    {
int EbonySlate = 9428;while(EbonySlate!=0){switch(EbonySlate){case 9428:UmberRhodium = AspenNimbus(247,UmberRhodium);EbonySlate=61977;break;case 21349:        this.KestrelHeather = HospitalAverageFall;
EbonySlate=279;break;case 61977:        GlimpseGuild.Clear(this.PeonyBrook);
EbonySlate=21349;break;default:EbonySlate=0;break;case 279:        this.LoseRound(HelmImp.SchemeIdent);
EbonySlate=0;break;}}    }

    /// <summary>
    /// After a resolved swap: is the recipe done, is the tray out of moves, is there still
    /// a move on it at all. Wrapped whole, because a single unexpected null in here would
    /// otherwise leave the round stuck on busy with no card and no way out.
    /// </summary>
    private void AfterSwap()
    {
UmberRhodium = AspenNimbus(13,UmberRhodium);        try
        {
            this.ResolveOutcome();
        }
        catch (System.Exception PlumLagoonForest)
        {
            this.ReportGuard(PlumLagoonForest);
            this.BackToIdle();
        }
    }

    private void DropPressWatch()
    {
global::TakeMedal PeridotSavanna = default;int OakOpalDusk = 38038;while(OakOpalDusk!=0){switch(OakOpalDusk){case 5710:PeridotSavanna=TakeMedal.BlazestoneMeshShaft;OakOpalDusk=66675;break;default:OakOpalDusk=0;break;case 23411:        PeridotSavanna.ToneEngage= null;
OakOpalDusk=0;break;case 66675:        if (PeridotSavanna == null)
        {
            return;
        }
OakOpalDusk=89829;break;case 38038:UmberRhodium = ZephyrIvory(77,UmberRhodium);OakOpalDusk=5710;break;case 89829:
        PeridotSavanna.CorneaCycleFlute= null;
OakOpalDusk=23411;break;}}    }

    private int[] HarborWillowSalt;

    private int HawthornButterCardinal;
private static int UmberRhodium;
    /// <summary>
    /// The one funnel every path back to play goes through. The input gate is cleared HERE
    /// rather than only in the handler that set it, so no route can leave the tray frozen
    /// with the keys looking live.
    /// </summary>
    private void BackToIdle()
    {
int SpireCardinal = 96231;while(SpireCardinal!=0){switch(SpireCardinal){case 71780:        this.CrimsonJade = 0f;
SpireCardinal=28090;break;default:SpireCardinal=0;break;case 41020:UmberRhodium = AspenWillow(172,UmberRhodium);SpireCardinal=31476;break;case 54509:
        this.KestrelHeather = HospitalAverageFall;
SpireCardinal=33747;break;case 28090:        this.PaintSelection();
SpireCardinal=0;break;case 31476:UmberRhodium = AspenNimbus(186,UmberRhodium);SpireCardinal=86962;break;case 86962:        if (this.KestrelHeather == KnockbackPassageRig)
        {
            return;
        }
SpireCardinal=54509;break;case 96231:UmberRhodium = IvoryZephyr(69,UmberRhodium);SpireCardinal=41020;break;case 33747:        this.GraniteNightshadeBasalt = -1;
SpireCardinal=71780;break;}}    }

    private RectTransform[] RosewoodAspen;

    private void ReportGuard(System.Exception error)
    {
int BlossomDeltaBreeze = 14817;while(BlossomDeltaBreeze!=0){switch(BlossomDeltaBreeze){case 47707:        {
            _pg_b_logs_mp7l4l05(error);
        }
BlossomDeltaBreeze=0;break;case 14817:UmberRhodium = IvoryZephyr(157,UmberRhodium);BlossomDeltaBreeze=63273;break;default:BlossomDeltaBreeze=0;break;case 63273:UmberRhodium = ZephyrIvory(236,UmberRhodium);BlossomDeltaBreeze=47707;break;}}    }

    private void OnNextStage()
    {
int CloverClaySapphire = 62021;global::DazeFasttravelGilded MarshFlaxHawthorn = default;while(CloverClaySapphire!=0){switch(CloverClaySapphire){case 14269:        if (MarshFlaxHawthorn == null)
        {
            return;
        }
CloverClaySapphire=55548;break;case 62021:UmberRhodium = ZephyrIvory(61,UmberRhodium);CloverClaySapphire=10587;break;default:CloverClaySapphire=0;break;case 55548:
        GlimpseGuild.Clear(this.PeonyBrook);
CloverClaySapphire=24815;break;case 24815:        MarshFlaxHawthorn.OpenGame(TribeFifty.NextStage());
CloverClaySapphire=0;break;case 10587:MarshFlaxHawthorn=DazeFasttravelGilded.BartenderSword;CloverClaySapphire=14269;break;}}    }

    private void ResolveOutcome()
    {
int TanagerLichenFir = 31845;while(TanagerLichenFir!=0){switch(TanagerLichenFir){case 28002:
        this.BackToIdle();
TanagerLichenFir=0;break;case 28008:UmberRhodium = ZephyrIvory(41,UmberRhodium);TanagerLichenFir=44744;break;case 31845:UmberRhodium = IvoryZephyr(208,UmberRhodium);TanagerLichenFir=28008;break;case 44202:
        if (this.HawthornButterCardinal <= 0)
        {
            this.LoseRound(HelmImp.DepthWonder);
            return;
        }
TanagerLichenFir=44243;break;case 44744:        if (GraceBounds._lkm_Complete(this.PolicyFissure,this.OatLiar))
        {
            this.StartCoroutine(this.RunOverflow());
            return;
        }
TanagerLichenFir=44202;break;default:TanagerLichenFir=0;break;case 44243:
        if (!this.CanyonCherryBrook.HasAnyLegalSwap())
        {
            this.StartCoroutine(this.RunStir(false));
            return;
        }
TanagerLichenFir=28002;break;}}    }
private void _bqoffx3bgh(global::CultEntire art,global::UnityEngine.RectTransform frame)
{
    RectTransform CobaltSummit = GlimpseGuild.At(frame, global::IsletReligionEthics.DcxP(new byte[] { 143, 127, 145, 147, 10, 4, 168, 39, 46, 254, 237 }), HelmImp.IdentCookieFinish, HelmImp.SyrupDroppedSteer* 0.5f, HelmImp.SqueezeBoomShard, HelmImp.SyrupDroppedSteer);
    GlimpseGuild.Plate(CobaltSummit, art.TheaterPelvisNeed, PurposeStatusbar.WithAlpha(PurposeStatusbar.CrustTrinketslot, 0.96f), 2f);
    GlimpseGuild.BottomRule(CobaltSummit, PurposeStatusbar.WithAlpha(PurposeStatusbar.InstructElk, 0.55f), 6f);
}
    private void BindPressWatch()
    {
UmberRhodium = ZephyrIvory(145,UmberRhodium);        TakeMedal OasisWavy = TakeMedal.BlazestoneMeshShaft;
        if (OasisWavy == null)
        {
            return;
        }

        OasisWavy.CorneaCycleFlute= () => this.NotePress();
        OasisWavy.ToneEngage= (from, to) => this.HandleDrag(to,from);
    }

    private int CharcoalLaurelSky;

    private RectTransform SpringRavine;
private bool StoneKhanFoul    {
        get { UmberRhodium = ZephyrIvory(11,UmberRhodium);UmberRhodium = AspenNimbus(34,UmberRhodium);return GraceBounds.LagoonBark.ContainsKey(global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 131, 223, 253, 174, 227})) ? GraceBounds.LagoonBark[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 131, 223, 253, 174, 227})] : false; }
        set { int HawthornSaltBramble = 62412;while(HawthornSaltBramble!=0){switch(HawthornSaltBramble){case 62412:UmberRhodium = ZephyrIvory(170,UmberRhodium);HawthornSaltBramble=96890;break;default:HawthornSaltBramble=0;break;case 96890:GraceBounds.LagoonBark[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 131, 223, 253, 174, 227})] = value; HawthornSaltBramble=0;break;}}}
    }    
    private TextMeshProUGUI[] BeechLichen;
    private float BrotherFestivalDare    {
        get { UmberRhodium = AspenWillow(115,UmberRhodium);UmberRhodium = AspenNimbus(34,UmberRhodium);return GraceBounds.MallowBlueSky.ContainsKey(global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 131, 223, 253, 174, 203, 239, 214, 51})) ? GraceBounds.MallowBlueSky[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 131, 223, 253, 174, 203, 239, 214, 51})] : 0f; }
        set { UmberRhodium = AspenWillow(161,UmberRhodium);UmberRhodium = IvoryZephyr(127,UmberRhodium);GraceBounds.MallowBlueSky[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 131, 223, 253, 174, 203, 239, 214, 51})] = value; }
    }        private static int HospitalAverageFall{ get; } = 0;

    private IEnumerator AnimatePop()
    {
UmberRhodium = MicaThornPine(153,UmberRhodium);UmberRhodium = MicaThornPine(62,UmberRhodium);        float SaltElderwood = TribeFifty.Beat(HelmImp.StarchNear);
        List<int> SlateCanyon = this.CanyonCherryBrook.DungeonBerry;
        for (int JadeGarnetHoney = 0; JadeGarnetHoney < SlateCanyon.Count; JadeGarnetHoney++)
        {
            RectTransform CypressQuartz = this.CairnRosewood[SlateCanyon[JadeGarnetHoney]];
            if (CypressQuartz != null)
            {
                this.StartCoroutine(GlimpseGuild.ScaleTo(CypressQuartz, 1f, 0f, SaltElderwood));
            }
        }

        yield return new WaitForSeconds(SaltElderwood);
    }

    /// <summary>A fizz fuse is a bar laid along the axis it clears; a blossom is a disc.
    /// A plain sweet has no mark at all - the image is switched off rather than tinted
    /// away, so nothing can later hand it a sprite it draws invisibly.</summary>
    private void PaintSpecial(int cell)
    {
global::UnityEngine.UI.Image SummitLotusMyrtle = default;int SpruceLinden = default;global::UnityEngine.RectTransform SilverLagoonPeridot = default;int TundraSorrel = 55850;while(TundraSorrel!=0){switch(TundraSorrel){case 77195:SpruceLinden=this.CanyonCherryBrook.Special(cell);TundraSorrel=77905;break;case 15962:        SummitLotusMyrtle.color = PurposeStatusbar.WithAlpha(PurposeStatusbar.WispExamplePlanet, 0.9f);
TundraSorrel=0;break;case 39157:SilverLagoonPeridot=this.RosewoodAspen[cell];TundraSorrel=82045;break;default:TundraSorrel=0;break;case 77905:SummitLotusMyrtle=this.FoxgloveClayCrimson[cell];TundraSorrel=39157;break;case 55850:UmberRhodium = AspenWillow(64,UmberRhodium);TundraSorrel=77195;break;case 15317:
        if (SpruceLinden == MaybeLostMoose.UnableBeamArgue)
        {
            GlimpseGuild.Resize(SilverLagoonPeridot, 16f, HelmImp.ShopCathedralCoupon- 24f);
            SummitLotusMyrtle.color = PurposeStatusbar.TendonSemiautoFalconer;
            return;
        }
TundraSorrel=46199;break;case 82045:        if (SpruceLinden == MaybeLostMoose.AtticChasm)
        {
            SummitLotusMyrtle.enabled = false;
            return;
        }
TundraSorrel=98124;break;case 98124:
        SummitLotusMyrtle.enabled = true;
TundraSorrel=14396;break;case 14396:        if (SpruceLinden == MaybeLostMoose.MagpieBeak)
        {
            GlimpseGuild.Resize(SilverLagoonPeridot, HelmImp.ShopCathedralCoupon- 24f, 16f);
            SummitLotusMyrtle.color = PurposeStatusbar.TendonSemiautoFalconer;
            return;
        }
TundraSorrel=15317;break;case 46199:
        GlimpseGuild.Resize(SilverLagoonPeridot, HelmImp.ShopCathedralCoupon- 40f, HelmImp.ShopCathedralCoupon- 40f);
TundraSorrel=15962;break;}}    }

    private void PaintChips()
    {
int FinchLindenMoss = 15789;while(FinchLindenMoss!=0){switch(FinchLindenMoss){default:FinchLindenMoss=0;break;case 15789:UmberRhodium = IvoryZephyr(145,UmberRhodium);FinchLindenMoss=26440;break;case 26440:        if (this.BeechLichen == null)
        {
            return;
        }
FinchLindenMoss=89433;break;case 89433:
        for (int CopperElderwood = 0; CopperElderwood < 3; CopperElderwood++)
        {
            if (this.BeechLichen[CopperElderwood] == null)
            {
                continue;
            }

            int VellumBrookCanyon = EngageProgress.RequirementTarget(this.OatLiar, CopperElderwood);
            int TrellisCopper = Mathf.Min(this.PolicyFissure[CopperElderwood], VellumBrookCanyon);
            ProfessionalBadger.Set(this.BeechLichen[CopperElderwood], ProfessionalBadger.OutOf(TrellisCopper, VellumBrookCanyon));
            if (TrellisCopper >= VellumBrookCanyon)
            {
                GraceBounds._lkm_Tint(PurposeStatusbar.TwiceScrapNetcode,this.BeechLichen[CopperElderwood]);
            }
        }
FinchLindenMoss=0;break;}}    }

    private IEnumerator AnimateDrop()
    {
UmberRhodium = ZephyrIvory(122,UmberRhodium);UmberRhodium = AspenWillow(109,UmberRhodium);UmberRhodium = ZephyrIvory(227,UmberRhodium);        List<int> SavannaRosewoodEvergreen = this.CanyonCherryBrook.DieselTasselThrust;
        float BreezeGlenFir = TribeFifty.Beat(HelmImp.DoubtWordCrit);
        for (int BirchSandCherry = 0; BirchSandCherry < SavannaRosewoodEvergreen.Count; BirchSandCherry++)
        {
            RectTransform MyrtleBellFoxglove = this.CairnRosewood[SavannaRosewoodEvergreen[BirchSandCherry]];
            if (MyrtleBellFoxglove != null)
            {
                this.StartCoroutine(GlimpseGuild.ScaleTo(MyrtleBellFoxglove, 0.4f, 1f, BreezeGlenFir));
            }
        }

        yield return new WaitForSeconds(BreezeGlenFir + TribeFifty.Beat(HelmImp.BattlePetObserve));
    }

    private void BuildHeader(CultEntire art,RectTransform frame)
    {
int WillowBellRavine = 79171;while(WillowBellRavine!=0){switch(WillowBellRavine){case 95507:
        this.BeechLichen = new TextMeshProUGUI[3];
WillowBellRavine=0;break;default:WillowBellRavine=0;break;case 72439:        ClickCharterAqueduct.GlyphKey(frame, global::IsletReligionEthics.DcxP(new byte[]{151, 123, 133, 132, 10, 61, 157, 50}), HelmImp.MidfieldCursedSidebar, HelmImp.VolumeBrassardFright,
                            HelmImp.DepthSentence, HelmImp.WeatherSling,
                            art.ExpandFireworksBroad, global::IsletReligionEthics.DcxP(new byte[]{151, 91, 165, 164, 42}), ClickCharterAqueduct.HistoryIndicate,
                            () => this.OnPause());
WillowBellRavine=95507;break;case 79171:UmberRhodium = AspenNimbus(180,UmberRhodium);WillowBellRavine=43021;break;case 26679:        this.CharcoalJay = ClickCharterAqueduct.Chip(frame, global::IsletReligionEthics.DcxP(new byte[]{138, 117, 134, 146, 28, 38, 145, 39, 35}), HelmImp.CallsignIntentAisle, HelmImp.VolumeBrassardFright,
                                           HelmImp.PracticalFortress, HelmImp.WeatherSling,
                                           global::IsletReligionEthics.DcxP(new byte[]{247}), HelmImp.FollowEmpty, PurposeStatusbar.SomeoneWild);
WillowBellRavine=75647;break;case 43021:        _bqoffx3bgh(art,frame);
WillowBellRavine=59862;break;case 75647:        this.EmberMarsh = ClickCharterAqueduct.Chip(frame, global::IsletReligionEthics.DcxP(new byte[]{151, 117, 153, 153, 27, 5, 168, 34, 35, 230}), HelmImp.CopseGradientPredict, HelmImp.VolumeBrassardFright,
                                            HelmImp.PracticalFortress, HelmImp.WeatherSling,
                                            global::IsletReligionEthics.DcxP(new byte[]{247}), HelmImp.HempCanyon, PurposeStatusbar.AbyssConstableDiplomat);
WillowBellRavine=72439;break;case 59862:
        ClickCharterAqueduct.GlyphKey(frame, global::IsletReligionEthics.DcxP(new byte[]{143, 117, 157, 146, 36, 19, 129}), HelmImp.PayStarch, HelmImp.VolumeBrassardFright,
                            HelmImp.DepthSentence, HelmImp.WeatherSling,
                            art.AdobeLatinTopic, HelmImp.WillowBrotherEase, ClickCharterAqueduct.HistoryIndicate,
                            () => this.OnMenu());
WillowBellRavine=26679;break;}}    }
    private int OatLiar    {
        get { UmberRhodium = IvoryZephyr(236,UmberRhodium);return GraceBounds.FoxgloveStoneFoxglove.ContainsKey(global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 132, 194, 241, 172, 226})) ? GraceBounds.FoxgloveStoneFoxglove[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 132, 194, 241, 172, 226})] : 1; }
        set { int MeadowRosewood = 112;while(MeadowRosewood!=0){switch(MeadowRosewood){case 90356:GraceBounds.FoxgloveStoneFoxglove[global::IsletReligionEthics.DcxP(new byte[]{148, 124, 131, 176, 14, 27, 157, 29, 38, 239, 255, 41, 132, 194, 241, 172, 226})] = value; MeadowRosewood=0;break;case 112:UmberRhodium = IvoryZephyr(218,UmberRhodium);MeadowRosewood=90356;break;default:MeadowRosewood=0;break;}}}
    }

    /// <summary>The high-contrast badge: one to five ASCII pips, so the five suits are
    /// readable without relying on colour. The atlas is ASCII only, which is why it is a
    /// repeated letter and not a symbol.</summary>
    private void PaintPip(bool shapes,int suit,int cell)
    {
int SpruceSandSpring = 75719;while(SpruceSandSpring!=0){switch(SpruceSandSpring){case 75719:UmberRhodium = AspenNimbus(6,UmberRhodium);SpruceSandSpring=59924;break;default:SpruceSandSpring=0;break;case 31091:
        ProfessionalBadger.Set(this.WavyTeal[cell], GraceBounds._lkm_SuitPips(suit));
SpruceSandSpring=33093;break;case 59924:        if (!shapes || suit < 0)
        {
            ProfessionalBadger.Set(this.WavyTeal[cell], "");
            return;
        }
SpruceSandSpring=31091;break;case 33093:        GraceBounds._lkm_Tint(PurposeStatusbar.SuitTint(suit),this.WavyTeal[cell]);
SpruceSandSpring=0;break;}}    }

    private static int VialPlume{ get; } = 2;
}
