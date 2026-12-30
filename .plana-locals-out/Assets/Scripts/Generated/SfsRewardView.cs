using UnityEngine;

/// <summary>
/// The rewards sheet: the garden pieces that have been earned and not yet taken.
///
/// Claiming has to be visible, not just recorded. The row punches, the sheet is rebuilt
/// without it, the hub's pink dot clears and the piece turns up planted in the collection -
/// four changes a screenshot can show, rather than a counter nobody was watching.
///
/// Nothing here costs anything. Every reward is earned by playing and the only currencies
/// in this app are stars and garden pieces.
/// </summary>
public sealed class RollAwakeHotkey : MonoBehaviour
{

    /// <summary>Take the piece. The row punches so the press is felt, the sheet is rebuilt
    /// without it, and the piece is planted in the collection - the change is visible in
    /// three places rather than written to a file nobody can see.</summary>
    private void OnClaim(RectTransform row,int piece)
    {
SunsetBurrowSlate = BirchBirchDune(138,SunsetBurrowSlate);SunsetBurrowSlate = GableFlint(11,SunsetBurrowSlate);SunsetBurrowSlate = BirchBirchDune(200,SunsetBurrowSlate);        TribeFifty.ClaimDecor(piece);
        this.StartCoroutine(this.RunClaim(row));
    }

    private static int ShimmerArmbandExceed{ get; } = 8;

    private static float FellowIdent{ get; } = 1000f;

    private void Release()
    {
SunsetBurrowSlate = BirchBirchDune(231,SunsetBurrowSlate);SunsetBurrowSlate = BirchBirchDune(158,SunsetBurrowSlate);SunsetBurrowSlate = GableFlint(210,SunsetBurrowSlate);        TakeMedal VineButterMaple = TakeMedal.BlazestoneMeshShaft;
        if (VineButterMaple != null)
        {
            VineButterMaple.UnregisterUnder(this.transform);
        }
    }

    private void BuildShell()
    {
global::CultEntire SaltRidgeThicket = default;int JayMagnolia = default;global::UnityEngine.RectTransform GlenCanyonDelta = default;int BramblePineClay = 23950;global::UnityEngine.RectTransform HawthornGlen = default;while(BramblePineClay!=0){switch(BramblePineClay){case 69511:        this.Release();
BramblePineClay=59868;break;case 23950:SunsetBurrowSlate = BirchBirchDune(47,SunsetBurrowSlate);BramblePineClay=40358;break;case 98565:JayMagnolia=0;BramblePineClay=7655;break;case 40358:SunsetBurrowSlate = BirchBirchDune(12,SunsetBurrowSlate);BramblePineClay=69511;break;case 84816:
        ClickCharterAqueduct.Note(GlenCanyonDelta, global::IsletReligionEthics.DcxP(new byte[]{149, 127, 135, 150, 29, 18, 182, 36, 59, 239}), HelmImp.IdentCookieFinish, 1980f, 960f,
                        ProfessionalBadger.Lines(global::IsletReligionEthics.DcxP(new byte[]{149, 95, 167, 182, 61, 50, 171, 107, 14, 216, 205, 39, 179, 243, 211, 132, 213, 203, 228, 14, 121, 195}), global::IsletReligionEthics.DcxP(new byte[]{137, 85, 164, 191, 38, 56, 191, 107, 7, 207, 218, 66, 215, 255, 195, 235, 197, 197, 229, 0, 103, 210, 120, 180, 61, 26, 187, 24, 219, 34})),
                        HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
BramblePineClay=0;break;case 7655:        for (int BasaltWillow = 0; BasaltWillow < EngageProgress.GloryKioskBriar&& JayMagnolia < ShimmerArmbandExceed; BasaltWillow++)
        {
            if (!TribeFifty.DecorPending(BasaltWillow))
            {
                continue;
            }

            this.BuildRow(GlenCanyonDelta,BasaltWillow,SaltRidgeThicket,JayMagnolia);
            JayMagnolia = JayMagnolia + 1;
        }
BramblePineClay=6941;break;case 59868:        GlimpseGuild.Clear(this.transform);
BramblePineClay=22657;break;case 37263:GlenCanyonDelta=ClickCharterAqueduct.Screen(HawthornGlen, SaltRidgeThicket.JockeyDraw,
                                                PurposeStatusbar.WithAlpha(PurposeStatusbar.CandyArchiveFlow, 0.44f));BramblePineClay=30748;break;case 30748:        ClickCharterAqueduct.SheetHead(GlenCanyonDelta, HelmImp.BoonGravel, () => this.OnMenu());
BramblePineClay=98565;break;case 48448:HawthornGlen=this.transform as RectTransform;BramblePineClay=28086;break;default:BramblePineClay=0;break;case 69967:
        TribeFifty.EnsureReady();
BramblePineClay=37263;break;case 6941:
        if (JayMagnolia == 0)
        {
            ClickCharterAqueduct.EmptyState(GlenCanyonDelta, 700f, HelmImp.HotkeySoundtrack);
            ClickCharterAqueduct.Key(GlenCanyonDelta, global::IsletReligionEthics.DcxP(new byte[]{149, 127, 135, 150, 29, 18, 168, 39, 46, 243, 195, 98, 142}), HelmImp.IdentCookieFinish, 980f, 620f, 150f,
                           HelmImp.GuestWhipCaptain, PurposeStatusbar.CrustTrinketslot, PurposeStatusbar.SomeoneWild,
                           ClickCharterAqueduct.HistoryIndicate, () => this.OnMap());
        }
BramblePineClay=84816;break;case 28086:        if (SaltRidgeThicket == null || HawthornGlen == null)
        {
            return;
        }
BramblePineClay=69967;break;case 22657:SaltRidgeThicket=CultEntire.PerhapsYarn;BramblePineClay=48448;break;}}    }
private static int GableFlint(int b,int a)
{
var BellHawthorn = a + b; var ObsidianSavannaTidal = BellHawthorn ^ 65; var BrookFoxglove = ObsidianSavannaTidal * 6; SunsetBurrowSlate = (SunsetBurrowSlate ^ BrookFoxglove) - (BellHawthorn & 31); return SunsetBurrowSlate & 536870911;
}    private static float GalaxyTent{ get; } = 440f;

    private static float PadlockInterest{ get; } = 212f;
private static int BriarKelp(int b,int a)
{
var LindenNightshadeVermilion = a + 84; var MallowPlumGlade = b - 34; if (LindenNightshadeVermilion > MallowPlumGlade) SunsetBurrowSlate += LindenNightshadeVermilion - MallowPlumGlade; else SunsetBurrowSlate ^= MallowPlumGlade - LindenNightshadeVermilion; return SunsetBurrowSlate;
}
    private void OnMenu()
    {
SunsetBurrowSlate = GableFlint(204,SunsetBurrowSlate);        DazeFasttravelGilded JasmineAutumnCrimson = DazeFasttravelGilded.BartenderSword;
        if (JasmineAutumnCrimson != null)
        {
            JasmineAutumnCrimson.OpenMenu();
        }
    }

    private void BuildRow(RectTransform frame,int piece,CultEntire art,int index)
    {
int ShoreSilver = default;global::UnityEngine.RectTransform HoneyBoulderCanyon = default;float CopperCherryBurrow = default;int BayDewKestrel = 6599;float SunsetHemlock = default;global::UnityEngine.RectTransform BarkBrookShore = default;float ThymeBrookShore = default;while(BayDewKestrel!=0){switch(BayDewKestrel){default:BayDewKestrel=0;break;case 68705:ThymeBrookShore=-FellowIdent* 0.5f + 180f;BayDewKestrel=30951;break;case 80067:SunsetHemlock=GalaxyTent+ index * PadlockInterest;BayDewKestrel=44706;break;case 61652:        GlimpseGuild.Picture(BarkBrookShore, art.Suit(EngageProgress.DecorSuit(piece)), Color.white);
BayDewKestrel=68705;break;case 81315:        ClickCharterAqueduct.LocalNote(HoneyBoulderCanyon, global::IsletReligionEthics.DcxP(new byte[]{144, 114, 137}), ThymeBrookShore + CopperCherryBurrow * 0.5f, 30f, CopperCherryBurrow,
                             EngageProgress.DecorHint(piece), HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
BayDewKestrel=49071;break;case 49071:ShoreSilver=piece;BayDewKestrel=42715;break;case 42715:        ClickCharterAqueduct.LocalKey(HoneyBoulderCanyon, global::IsletReligionEthics.DcxP(new byte[]{132, 118, 145, 158, 2}) + piece.ToString(), FellowIdent* 0.5f - 150f, 0f, 240f, 132f,
                            HelmImp.RefrigeratorHydraOracle, PurposeStatusbar.ReboundSentryLoad, PurposeStatusbar.TendonSemiautoFalconer,
                            ClickCharterAqueduct.HistoryIndicate, () => this.OnClaim(HoneyBoulderCanyon,ShoreSilver));
BayDewKestrel=0;break;case 30951:CopperCherryBurrow=FellowIdent- 180f - 300f;BayDewKestrel=70111;break;case 70111:        ClickCharterAqueduct.LocalNote(HoneyBoulderCanyon, global::IsletReligionEthics.DcxP(new byte[]{137, 123, 157, 146}), ThymeBrookShore + CopperCherryBurrow * 0.5f, -26f, CopperCherryBurrow,
                             EngageProgress.DecorName(piece), HelmImp.EmergeTexture, PurposeStatusbar.TwinKeeper);
BayDewKestrel=81315;break;case 31012:BarkBrookShore=GlimpseGuild.Local(HoneyBoulderCanyon, global::IsletReligionEthics.DcxP(new byte[]{147, 114, 133, 154, 13}), -FellowIdent* 0.5f + 100f, 0f, 112f, 112f);BayDewKestrel=61652;break;case 6599:SunsetBurrowSlate = BriarKelp(23,SunsetBurrowSlate);BayDewKestrel=80067;break;case 44706:HoneyBoulderCanyon=ClickCharterAqueduct.Sheet(frame, global::IsletReligionEthics.DcxP(new byte[]{149, 127, 135, 150, 29, 18}) + piece.ToString(), HelmImp.IdentCookieFinish,
                                              SunsetHemlock, FellowIdent, HazardVerticalVia, 0.97f);BayDewKestrel=31012;break;}}    }
private static int ZephyrVineNord(int b,int a)
{
var LavenderCherry = a; LavenderCherry = (LavenderCherry << 5) - LavenderCherry + b + 33; SunsetBurrowSlate = SunsetBurrowSlate ^ (LavenderCherry * 33); return SunsetBurrowSlate + (LavenderCherry & 4095);
}private static int SunsetBurrowSlate;
    private System.Collections.IEnumerator RunClaim(RectTransform row)
    {
SunsetBurrowSlate = BirchBirchDune(114,SunsetBurrowSlate);SunsetBurrowSlate = BirchBirchDune(102,SunsetBurrowSlate);SunsetBurrowSlate = ZephyrVineNord(83,SunsetBurrowSlate);        yield return this.StartCoroutine(GlimpseGuild.Punch(row, 0.12f, TribeFifty.Beat(0.45f)));
        this.BuildShell();
    }
private static int BirchBirchDune(int b,int a)
{
int SpringPalm = default;int BurrowCloverSunset = default;int JayNettleDaisy = 44806;int AutumnClay = default;while(JayNettleDaisy!=0){switch(JayNettleDaisy){default:JayNettleDaisy=0;break;case 63382:SunsetBurrowSlate += BurrowCloverSunset >> 2; JayNettleDaisy=66351;break;case 89553:AutumnClay=b & 1023;JayNettleDaisy=79038;break;case 79038:BurrowCloverSunset=(SpringPalm * 59) ^ (AutumnClay * 32);JayNettleDaisy=63382;break;case 44806:SpringPalm=a & 1023;JayNettleDaisy=89553;break;case 66351:return SunsetBurrowSlate ^ BurrowCloverSunset;
}}return default;}
    private static float HazardVerticalVia{ get; } = 184f;

    private void OnEnable()
    {
SunsetBurrowSlate = ZephyrVineNord(95,SunsetBurrowSlate);SunsetBurrowSlate = ZephyrVineNord(99,SunsetBurrowSlate);SunsetBurrowSlate = BriarKelp(177,SunsetBurrowSlate);        this.BuildShell();
        {int JadeOnyxCanyon = 98131;while(JadeOnyxCanyon!=0){switch(JadeOnyxCanyon){case 8413:        this.StartCoroutine(GlimpseGuild.SlideIn(this.transform as RectTransform,
                                          GlimpseGuild.Group(this.gameObject), 36f, HelmImp.StockZealotInspire));
JadeOnyxCanyon=0;break;case 85987:SunsetBurrowSlate = GableFlint(170,SunsetBurrowSlate);JadeOnyxCanyon=8413;break;default:JadeOnyxCanyon=0;break;case 98131:SunsetBurrowSlate = ZephyrVineNord(241,SunsetBurrowSlate);JadeOnyxCanyon=85987;break;}}}
    }

    private void OnDisable()
    {
int BellFrost = 20837;while(BellFrost!=0){switch(BellFrost){case 61428:        this.StopAllCoroutines();
BellFrost=55046;break;default:BellFrost=0;break;case 55046:        this.Release();
BellFrost=0;break;case 20837:SunsetBurrowSlate = BriarKelp(93,SunsetBurrowSlate);BellFrost=66;break;case 66:SunsetBurrowSlate = ZephyrVineNord(218,SunsetBurrowSlate);BellFrost=61428;break;}}    }

    private void OnMap()
    {
global::DazeFasttravelGilded BasaltHawthornLaurel = default;int LichenOrchard = 58404;while(LichenOrchard!=0){switch(LichenOrchard){case 58404:SunsetBurrowSlate = BriarKelp(60,SunsetBurrowSlate);LichenOrchard=64391;break;case 9125:        if (BasaltHawthornLaurel != null)
        {
            BasaltHawthornLaurel.OpenMap();
        }
LichenOrchard=0;break;case 26608:BasaltHawthornLaurel=DazeFasttravelGilded.BartenderSword;LichenOrchard=9125;break;default:LichenOrchard=0;break;case 64391:SunsetBurrowSlate = GableFlint(107,SunsetBurrowSlate);LichenOrchard=9911;break;case 9911:SunsetBurrowSlate = BriarKelp(193,SunsetBurrowSlate);LichenOrchard=26608;break;}}    }
}
