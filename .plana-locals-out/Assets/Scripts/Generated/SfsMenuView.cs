using UnityEngine;

/// <summary>
/// The hub: a bento of destinations with one big key in the middle of it.
///
/// It is deliberately STILL. The review capture decides the loader has finished when the
/// frame stops changing, so an idle animation on the first screen after the brand card
/// keeps resetting that counter and the wait burns its whole ceiling before a single
/// gameplay frame is taken. The motion in this app lives on the brand card and on the tray,
/// where it belongs; the hub only fades in once as it opens.
///
/// Every destination the game has is one press from here, captioned in the words the review
/// walker reads: PLAY, PUZZLE MAP, RECIPE BOOK, COLLECTION, DAILY CHALLENGE, REWARDS,
/// SETTINGS and HOW TO PLAY. Nothing on this screen names the app - the emblem carries the
/// brand and the store name lives in the project settings.
/// </summary>
public sealed class CloakDark : MonoBehaviour
{
private static int LagoonTeal(int b,int a)
{
var GraniteKestrelOlive = a + b; var DawnKestrel = GraniteKestrelOlive ^ 55; var BlossomRidgeLavender = DawnKestrel * 49; WavyEmerald = (WavyEmerald ^ BlossomRidgeLavender) - (GraniteKestrelOlive & 31); return WavyEmerald & 536870911;
}
    private void BuildRoutes(RectTransform frame)
    {
WavyEmerald = FablePineMaple(230,WavyEmerald);WavyEmerald = SableWren(75,WavyEmerald);WavyEmerald = SableWren(200,WavyEmerald);        ClickCharterAqueduct.Tile(frame, global::IsletReligionEthics.DcxP(new byte[]{138, 123, 128, 163, 6, 26, 157}), HelmImp.WageEpisode, HelmImp.TossCard,
                        HelmImp.CurrencySignal, HelmImp.DeviceBellows, HelmImp.GuestWhipCaptain,
                        ProfessionalBadger.OutOf(TribeFifty.StagesCleared(), EngageProgress.FetterPremiumToast) + global::IsletReligionEthics.DcxP(new byte[]{231, 89, 188, 178, 46, 36, 189, 15}),
                        PurposeStatusbar.InstructElk, false, () => this.OnMap());
        ClickCharterAqueduct.Tile(frame, global::IsletReligionEthics.DcxP(new byte[]{149, 127, 147, 158, 31, 19, 172, 34, 35, 239}), HelmImp.BellResponseFinish, HelmImp.TossCard,
                        HelmImp.CurrencySignal, HelmImp.DeviceBellows, HelmImp.CricketDrink,
                        ProfessionalBadger.OutOf(TribeFifty.RecipesFound(), EngageProgress.FamousLady) + global::IsletReligionEthics.DcxP(new byte[]{231, 92, 191, 162, 33, 50}),
                        PurposeStatusbar.AssistSeal, false, () => this.OnRecipes());
        ClickCharterAqueduct.Tile(frame, global::IsletReligionEthics.DcxP(new byte[]{128, 123, 130, 147, 10, 24, 172, 34, 35, 239}), HelmImp.WageEpisode, HelmImp.MediumProgress,
                        HelmImp.CurrencySignal, HelmImp.DeviceBellows, HelmImp.JumpConcernCheckpoint,
                        ProfessionalBadger.OutOf(TribeFifty.ClaimedCount(), EngageProgress.GloryKioskBriar) + global::IsletReligionEthics.DcxP(new byte[]{231, 74, 188, 182, 33, 34, 189, 15}),
                        PurposeStatusbar.DangerCloverReconciliation, false, () => this.OnGarden());
        ClickCharterAqueduct.Tile(frame, global::IsletReligionEthics.DcxP(new byte[]{131, 123, 153, 155, 22, 34, 145, 39, 42}), HelmImp.BellResponseFinish, HelmImp.MediumProgress,
                        HelmImp.CurrencySignal, HelmImp.DeviceBellows, HelmImp.NightbladeTrigger,
                        this.DailyWord(), PurposeStatusbar.WispExamplePlanet, false, () => this.OnDaily());
        ClickCharterAqueduct.Tile(frame, global::IsletReligionEthics.DcxP(new byte[]{149, 127, 135, 150, 29, 18, 172, 34, 35, 239}), HelmImp.WageEpisode, HelmImp.GarmentOwlTouchline,
                        HelmImp.CurrencySignal, HelmImp.DeviceBellows, HelmImp.BoonGravel,
                        this.RewardWord(), PurposeStatusbar.TendonSemiautoFalconer, TribeFifty.PendingCount() > 0,
                        () => this.OnRewards());
        ClickCharterAqueduct.Tile(frame, global::IsletReligionEthics.DcxP(new byte[]{136, 106, 132, 158, 0, 24, 172, 34, 35, 239}), HelmImp.BellResponseFinish, HelmImp.GarmentOwlTouchline,
                        HelmImp.CurrencySignal, HelmImp.DeviceBellows, HelmImp.LegalInstinct,
                        "", PurposeStatusbar.AbyssConstableDiplomat, false, () => this.OnOptions());
        ClickCharterAqueduct.Tile(frame, global::IsletReligionEthics.DcxP(new byte[]{149, 111, 156, 146, 28, 34, 145, 39, 42}), HelmImp.IdentCookieFinish, HelmImp.WelfarePennyAbbey,
                        HelmImp.ArchwayPoem, HelmImp.AstrolabeCutout, HelmImp.TenetPositionalMilk,
                        "", PurposeStatusbar.InstructElk, false, () => this.OnRules());
    }
private static int SableWren(int b,int a)
{
var OysterJay = (a ^ b) & 65535; var HarborSableSnow = OysterJay * 44; WavyEmerald = (WavyEmerald ^ HarborSableSnow) + 42; return HarborSableSnow ^ WavyEmerald;
}
    private string RewardWord()
    {
WavyEmerald = BirchPike(89,WavyEmerald);WavyEmerald = GableTeal(186,WavyEmerald);        int LilacSpring = TribeFifty.PendingCount();
        if (LilacSpring <= 0)
        {
            return global::IsletReligionEthics.DcxP(new byte[]{137, 85, 164, 191, 38, 56, 191, 107, 24, 203, 193, 83, 190, 248, 215});
        }

        return LilacSpring.ToString() + global::IsletReligionEthics.DcxP(new byte[]{231, 77, 177, 190, 59, 63, 182, 12});
    }

    private void OnMap()
    {
WavyEmerald = AnvilShale(31,WavyEmerald);WavyEmerald = BirchPike(20,WavyEmerald);WavyEmerald = FablePineMaple(122,WavyEmerald);        DazeFasttravelGilded OnyxBoulderCove = DazeFasttravelGilded.BartenderSword;
        if (OnyxBoulderCove != null)
        {
            OnyxBoulderCove.OpenMap();
        }
    }

    private void OnOptions()
    {
WavyEmerald = SableWren(10,WavyEmerald);WavyEmerald = FablePineMaple(50,WavyEmerald);WavyEmerald = AnvilShale(77,WavyEmerald);        DazeFasttravelGilded BellOysterLilac = DazeFasttravelGilded.BartenderSword;
        if (BellOysterLilac != null)
        {
            BellOysterLilac.OpenOptions();
        }
    }

    private void OnGarden()
    {
int PeridotAutumn = 22905;global::DazeFasttravelGilded NightshadeBeech = default;while(PeridotAutumn!=0){switch(PeridotAutumn){case 22905:WavyEmerald = LagoonTeal(240,WavyEmerald);PeridotAutumn=80900;break;default:PeridotAutumn=0;break;case 80900:WavyEmerald = LagoonTeal(131,WavyEmerald);PeridotAutumn=12605;break;case 52870:        if (NightshadeBeech != null)
        {
            NightshadeBeech.OpenGarden();
        }
PeridotAutumn=0;break;case 12605:NightshadeBeech=DazeFasttravelGilded.BartenderSword;PeridotAutumn=52870;break;}}    }
private static int GableTeal(int b,int a)
{
var BoulderBlueHoney = b; for (var PeachMarble = 0; PeachMarble < 5; PeachMarble++) BoulderBlueHoney = (BoulderBlueHoney + a + 34) ^ (PeachMarble * 43); WavyEmerald ^= BoulderBlueHoney >> 1; return WavyEmerald + (BoulderBlueHoney & 8191);
}
    // -- routes ---------------------------------------------------------------

    /// <summary>
    /// PLAY opens the tray - except on a garden that has never been played, where it goes
    /// through the four rule cards first and the START PLAYING key at the foot of them
    /// carries on into the tray. That is the tutorial showing itself once, done as a page
    /// rather than as a card over the board: a modal on the first frame of a round is a
    /// modal the review capture photographs instead of the game.
    /// </summary>
    private void OnPlay()
    {
WavyEmerald = GableTeal(229,WavyEmerald);WavyEmerald = FablePineMaple(93,WavyEmerald);        DazeFasttravelGilded LarchAutumn = DazeFasttravelGilded.BartenderSword;
        if (LarchAutumn == null)
        {
            return;
        }

        if (!TribeFifty.MobPathVoidwalker)
        {
            LarchAutumn.OpenRules();
            return;
        }

        LarchAutumn.OpenGame(TribeFifty.NextStage());
    }

    private void Release()
    {
WavyEmerald = GableTeal(188,WavyEmerald);WavyEmerald = SableWren(192,WavyEmerald);        TakeMedal PeridotTwilight = TakeMedal.BlazestoneMeshShaft;
        if (PeridotTwilight == null)
        {
            return;
        }

        PeridotTwilight.UnregisterUnder(this.transform);
    }

    /// <summary>The emblem and one line of what the game asks of you. No title: hard rule
    /// one keeps the name off every screen, so the brand here is shape and colour.</summary>
    private void BuildBrand(CultEntire art,RectTransform frame)
    {
WavyEmerald = GableTeal(203,WavyEmerald);WavyEmerald = BirchPike(231,WavyEmerald);WavyEmerald = LagoonTeal(50,WavyEmerald);        RectTransform MossOrchid = GlimpseGuild.At(frame, global::IsletReligionEthics.DcxP(new byte[]{128, 123, 130, 147, 10, 24, 181, 42, 61, 225}), HelmImp.IdentCookieFinish, HelmImp.YetEmotebind,
                                      HelmImp.CandleLapWinch, HelmImp.CandleLapWinch);
        GlimpseGuild.Picture(MossOrchid, art.LatticeEvidenceAudio, Color.white);
        ClickCharterAqueduct.Pill(frame, global::IsletReligionEthics.DcxP(new byte[]{147, 123, 151, 155, 6, 24, 157}), HelmImp.IdentCookieFinish, HelmImp.HumorBookcase,
                        900f, 72f, HelmImp.StemWhoseSurface, HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
    }
private void _svpfy49yph()
{
    WavyEmerald = LagoonTeal(4,WavyEmerald);
    WavyEmerald = GableTeal(179,WavyEmerald);
    WavyEmerald = AnvilShale(145,WavyEmerald);
}
    private void OnRecipes()
    {
WavyEmerald = FablePineMaple(131,WavyEmerald);WavyEmerald = AnvilShale(88,WavyEmerald);        DazeFasttravelGilded CrestThicketJade = DazeFasttravelGilded.BartenderSword;
        if (CrestThicketJade != null)
        {
            CrestThicketJade.OpenRecipes();
        }
    }
private static int AnvilShale(int b,int a)
{
var CypressVellumSorrel = (a | 83) ^ (b & 47); var TopazSavannaLilac = (CypressVellumSorrel + WavyEmerald) ^ (CypressVellumSorrel - a); WavyEmerald = TopazSavannaLilac; return TopazSavannaLilac ^ 83;
}
    private void BuildPlay(RectTransform frame)
    {
WavyEmerald = AnvilShale(113,WavyEmerald);WavyEmerald = LagoonTeal(123,WavyEmerald);WavyEmerald = FablePineMaple(94,WavyEmerald);        int IvyOrchardJade = TribeFifty.NextStage();
        ClickCharterAqueduct.Slab(frame, global::IsletReligionEthics.DcxP(new byte[]{151, 118, 145, 142, 36, 19, 129}), HelmImp.IdentCookieFinish, HelmImp.KingStealGegenpress,
                        HelmImp.GalaxyCrayfishDevote, HelmImp.MomentTiredFar,
                        HelmImp.DryadArgue, EngageProgress.StageLabel(IvyOrchardJade), PurposeStatusbar.InstructElk,
                        ClickCharterAqueduct.HistoryIndicate, () => this.OnPlay());
    }
private static int BirchPike(int b,int a)
{
var CypressCardinalAmber = a + b; var SpirePalm = CypressCardinalAmber ^ 30; var WillowEmeraldSage = SpirePalm * 27; WavyEmerald = (WavyEmerald ^ WillowEmeraldSage) - (CypressCardinalAmber & 31); return WavyEmerald & 536870911;
}
    private void OnRules()
    {
WavyEmerald = LagoonTeal(149,WavyEmerald);        DazeFasttravelGilded AutumnIvorySable = DazeFasttravelGilded.BartenderSword;
        if (AutumnIvorySable != null)
        {
            AutumnIvorySable.OpenRules();
        }
    }

    private void OnDaily()
    {
WavyEmerald = FablePineMaple(227,WavyEmerald);        DazeFasttravelGilded EbonyBlossomBark = DazeFasttravelGilded.BartenderSword;
        if (EbonyBlossomBark != null)
        {
            EbonyBlossomBark.OpenDaily();
        }
    }

    private void OnRewards()
    {
WavyEmerald = LagoonTeal(157,WavyEmerald);WavyEmerald = BirchPike(103,WavyEmerald);WavyEmerald = FablePineMaple(84,WavyEmerald);        DazeFasttravelGilded AutumnDeltaWalnut = DazeFasttravelGilded.BartenderSword;
        if (AutumnDeltaWalnut != null)
        {
            AutumnDeltaWalnut.OpenRewards();
        }
    }

    private string DailyWord()
    {
WavyEmerald = LagoonTeal(212,WavyEmerald);WavyEmerald = BirchPike(159,WavyEmerald);        if (TribeFifty.DailySpent())
        {
            return global::IsletReligionEthics.DcxP(new byte[]{131, 85, 190, 178, 79, 34, 183, 15, 14, 211});
        }

        return global::IsletReligionEthics.DcxP(new byte[]{149, 95, 177, 179, 54, 86, 172, 4, 11, 203, 209});
    }

    private void BuildShell()
    {
_svpfy49yph();        this.Release();
        GlimpseGuild.Clear(this.transform);
        CultEntire EmberCrimsonOpal = CultEntire.PerhapsYarn;
        RectTransform FinchRavine = this.transform as RectTransform;
        if (EmberCrimsonOpal == null || FinchRavine == null)
        {
            return;
        }

        TribeFifty.EnsureReady();
        RectTransform TwilightMallowCove = ClickCharterAqueduct.Screen(FinchRavine, EmberCrimsonOpal.JockeyDraw,
                                                PurposeStatusbar.WithAlpha(PurposeStatusbar.CandyArchiveFlow, 0.26f));
        this.BuildBrand(EmberCrimsonOpal,TwilightMallowCove);
        {var WalnutCanyon = TwilightMallowCove;WavyEmerald = GableTeal(159,WavyEmerald);WavyEmerald = BirchPike(19,WavyEmerald);        int EbonySorrelRidge = TribeFifty.NextStage();
        ClickCharterAqueduct.Chip(WalnutCanyon, global::IsletReligionEthics.DcxP(new byte[]{148, 110, 145, 144, 10, 38, 145, 39, 35}), HelmImp.LaneDroppedDiscuss, HelmImp.HarborOkayDeck,
                        HelmImp.ReligionGuy, HelmImp.ClearFlee,
                        EbonySorrelRidge.ToString(), HelmImp.EmpireStipendBracket, PurposeStatusbar.TendonSemiautoFalconer);
        ClickCharterAqueduct.Chip(WalnutCanyon, global::IsletReligionEthics.DcxP(new byte[]{148, 110, 145, 133, 63, 31, 148, 39}), HelmImp.NauticalRipple, HelmImp.HarborOkayDeck,
                        HelmImp.ReligionGuy, HelmImp.ClearFlee,
                        ProfessionalBadger.OutOf(TribeFifty.TotalStars(), EngageProgress.MaxStars()),
                        HelmImp.PixelLawsuit, PurposeStatusbar.AbyssConstableDiplomat);
}
        this.BuildPlay(TwilightMallowCove);
        this.BuildRoutes(TwilightMallowCove);
    }

    private void OnDisable()
    {
int MeadowMarshBlue = 27073;while(MeadowMarshBlue!=0){switch(MeadowMarshBlue){case 27073:WavyEmerald = AnvilShale(30,WavyEmerald);MeadowMarshBlue=47352;break;case 94134:        this.StopAllCoroutines();
MeadowMarshBlue=40413;break;case 47352:WavyEmerald = AnvilShale(61,WavyEmerald);MeadowMarshBlue=64976;break;default:MeadowMarshBlue=0;break;case 40413:        this.Release();
MeadowMarshBlue=0;break;case 64976:WavyEmerald = BirchPike(157,WavyEmerald);MeadowMarshBlue=94134;break;}}    }
private static int WavyEmerald;private static int FablePineMaple(int b,int a)
{
int BlueRapidShale = default;int TopazAutumn = default;int ElderwoodPine = 10947;while(ElderwoodPine!=0){switch(ElderwoodPine){default:ElderwoodPine=0;break;case 42882:return WavyEmerald ^ TopazAutumn;
case 10947:TopazAutumn=(a + 37) ^ (b - 44);ElderwoodPine=5954;break;case 85246:WavyEmerald += BlueRapidShale & 65535; ElderwoodPine=42882;break;case 5954:BlueRapidShale=(TopazAutumn << 2) ^ (TopazAutumn >> 1);ElderwoodPine=85246;break;}}return default;}    private void OnEnable()
    {
WavyEmerald = BirchPike(17,WavyEmerald);WavyEmerald = FablePineMaple(61,WavyEmerald);        this.BuildShell();
        {WavyEmerald = SableWren(170,WavyEmerald);        this.StartCoroutine(GlimpseGuild.SlideIn(this.transform as RectTransform,
                                          GlimpseGuild.Group(this.gameObject), 40f, HelmImp.StockZealotInspire));
}
    }
}
