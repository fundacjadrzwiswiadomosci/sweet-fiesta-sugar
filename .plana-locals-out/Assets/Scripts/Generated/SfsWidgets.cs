using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// The parts every screen of this garden is assembled from: keys, sheets, cards, chips,
/// meters, stars, empty states and the header each sheet opens with.
///
/// Keeping them here is what makes the app read as one thing. A card in the recipe book and
/// a card in the garden are the same object with different words in it, and a change to the
/// corner radius or the clay shadow moves every screen at once.
///
/// This is a LIGHT palette, which decides one thing about every widget here: a caption
/// never sits on a saturated plate. The primary key is candy pink and carries an inner
/// sugar plate for its words; every other surface is already pale enough for ink. The whole
/// app shares one font material with one near-white outline, so a light caption anywhere
/// would be a smudge.
///
/// Registration with the pointer router happens INSIDE the key calls. A key a view forgot
/// to register would look perfect in a screenshot and do nothing at all, so there is no way
/// to build one without it.
/// </summary>
public static class ClickCharterAqueduct
{

    /// <summary>The header board every sheet opens with. It runs the full width so it sits
    /// under the status bar, and its content starts low enough to clear it.</summary>
    public static void HeaderBoard(Transform parent, string title)
    {
HeatherClover = MicaClover(186,HeatherClover);HeatherClover = VineRidge(34,HeatherClover);        RectTransform SorrelDelta = GlimpseGuild.At(parent, global::IsletReligionEthics.DcxP(new byte[]{143, 127, 145, 147, 10, 4, 186, 36, 46, 248, 236}), HelmImp.IdentCookieFinish,
                                     HelmImp.IronwoodFinch* 0.5f,
                                     HelmImp.SqueezeBoomShard, HelmImp.IronwoodFinch);
        GlimpseGuild.Plate(SorrelDelta, GraceBounds._lkm_Slice(), PurposeStatusbar.WithAlpha(PurposeStatusbar.CrustTrinketslot, 0.96f), 2f);
        GlimpseGuild.BottomRule(SorrelDelta, PurposeStatusbar.WithAlpha(PurposeStatusbar.InstructElk, 0.55f), 6f);
        RectTransform PineBeech = GlimpseGuild.At(parent, global::IsletReligionEthics.DcxP(new byte[]{143, 127, 145, 147, 10, 4, 172, 34, 59, 230, 237}), HelmImp.ImageWord,
                                         HelmImp.ShoreStipend, HelmImp.FlickShelterPointer, 96f);
        GlimpseGuild.Label(PineBeech, Font(), title, HelmImp.TrapCook, PurposeStatusbar.TwinKeeper);
    }

    /// <summary>A line of quiet copy: hints, footers, the rule under a card title.</summary>
    public static TextMeshProUGUI Note(Transform parent, string name, float centreX, float centreY,
                                       float width, string text, float size, Color colour)
    {
int ThicketCairn = 9456;global::UnityEngine.RectTransform UmberJade = default;while(ThicketCairn!=0){switch(ThicketCairn){case 64312:        return GlimpseGuild.Label(UmberJade, Font(), text, size, colour);
default:ThicketCairn=0;break;case 52112:UmberJade=GlimpseGuild.At(parent, name, centreX, centreY, width, size * 2.4f);ThicketCairn=64312;break;case 9456:HeatherClover = FernPine(212,HeatherClover);ThicketCairn=52112;break;}}return default;    }

    /// <summary>A chip: the small plate a figure and its label sit on. Returns the value
    /// label so the owner can keep writing into it.</summary>
    public static TextMeshProUGUI Chip(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string value, string label, Color tint)
    {
HeatherClover = WillowFerricSable(90,HeatherClover);HeatherClover = VineRidge(211,HeatherClover);HeatherClover = DeltaGlen(82,HeatherClover);        RectTransform SpringSummit = GlimpseGuild.At(parent, name, centreX, centreY, width, height);
        GlimpseGuild.Plate(SpringSummit, GraceBounds._lkm_Slice(), PurposeStatusbar.CrustTrinketslot, HelmImp.FinalIngotSku);
        RectTransform SapphireGlen = GlimpseGuild.Local(SpringSummit, global::IsletReligionEthics.DcxP(new byte[]{134, 121, 147, 146, 1, 2}), 0f, -height * 0.5f + 18f, width - 48f, 10f);
        GlimpseGuild.Plate(SapphireGlen, GraceBounds._lkm_Slice(), tint, 5f);
        RectTransform GroveTanagerQuartz = GlimpseGuild.Local(SpringSummit, global::IsletReligionEthics.DcxP(new byte[]{139, 123, 146, 146, 3}), 0f, height * 0.3f, width - 30f, height * 0.26f);
        RectTransform SageJasmine = GlimpseGuild.Local(SpringSummit, global::IsletReligionEthics.DcxP(new byte[]{145, 123, 156, 130, 10}), 0f, -height * 0.1f, width - 36f, height * 0.44f);
        TextMeshProUGUI BeechStoneWillow = GlimpseGuild.Label(SageJasmine, Font(), value, HelmImp.SeerOutlawRobin, tint);
        GlimpseGuild.Label(GroveTanagerQuartz, Font(), label, HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
        return BeechStoneWillow;
    }

    /// <summary>A key whose cost cannot be paid: the same shape, drained, and with NO
    /// handler at all - a state read-out, not a control that does nothing. Returns the rect
    /// so the owner can keep writing a counter into it.</summary>
    public static RectTransform DeadKey(Transform parent, string name, float centreX, float centreY,
                                        float width, float height, string caption)
    {
int CrimsonTundra = 42529;global::UnityEngine.RectTransform ShaleCloverUmber = default;while(CrimsonTundra!=0){switch(CrimsonTundra){case 22022:HeatherClover = SageTarnNimbus(157,HeatherClover);CrimsonTundra=19886;break;case 36602:        return ShaleCloverUmber;
case 19886:HeatherClover = VineRidge(186,HeatherClover);CrimsonTundra=29238;break;case 42529:HeatherClover = MicaClover(84,HeatherClover);CrimsonTundra=22022;break;case 45459:        GlimpseGuild.Surface(ShaleCloverUmber, GraceBounds._lkm_Slice(), PurposeStatusbar.PeregrinePurple, HelmImp.MusterCodicil,
                      PurposeStatusbar.WithAlpha(PurposeStatusbar.PeregrinePurple, 0.8f), 4f);
CrimsonTundra=70657;break;case 29238:ShaleCloverUmber=GlimpseGuild.At(parent, name, centreX, centreY, width, height);CrimsonTundra=45459;break;case 70657:        GlimpseGuild.Caption(ShaleCloverUmber, Font(), caption, HelmImp.EducateBorder,
                      PurposeStatusbar.WithAlpha(PurposeStatusbar.AdvanceQuarry, 0.9f), width - 44f, height - 36f);
CrimsonTundra=36602;break;default:CrimsonTundra=0;break;}}return default;    }
private static int FernPine(int b,int a)
{
int OnyxBarkClay = default;int HoneyVermilionCrimson = 23153;while(HoneyVermilionCrimson!=0){switch(HoneyVermilionCrimson){case 89641:return HeatherClover;
case 83617:for (var SaltCanyonJuniper = 0; SaltCanyonJuniper < 2; SaltCanyonJuniper++) { var CairnSavanna = OnyxBarkClay; OnyxBarkClay = b ^ 25 ^ HeatherClover; b = CairnSavanna + 38; } HoneyVermilionCrimson=12503;break;case 23153:OnyxBarkClay=a;HoneyVermilionCrimson=83617;break;case 12503:HeatherClover = OnyxBarkClay + b; HoneyVermilionCrimson=89641;break;default:HoneyVermilionCrimson=0;break;}}return default;}private static int HeatherClover;
    /// <summary>
    /// A destination tile on the hub. The accent runs along the TOP of the tile rather than
    /// down its side on purpose: an indicator in the same horizontal band as a caption eats
    /// the first letters of it, and a top rule cannot.
    /// </summary>
    public static Button Tile(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string caption, string sub,
                              Color accent, bool dot, System.Action action)
    {
int CopperMallow = 80073;bool ElmDawn = default;global::UnityEngine.RectTransform IvyBell = default;global::UnityEngine.UI.Button AmberBaySpring = default;float TidalJadeDaisy = default;global::UnityEngine.RectTransform SorrelHavenUmber = default;global::UnityEngine.RectTransform RosewoodUmberMoss = default;while(CopperMallow!=0){switch(CopperMallow){case 8776:        GlimpseGuild.Shadow(parent, name + global::IsletReligionEthics.DcxP(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, GraceBounds._lkm_Slice(), HelmImp.FlowerBatchWife);
CopperMallow=54664;break;case 92375:HeatherClover = MicaClover(114,HeatherClover);CopperMallow=8776;break;case 36755:ElmDawn=sub.Length > 0;CopperMallow=82549;break;case 30454:        AmberBaySpring.onClick.AddListener(() => action());
CopperMallow=45889;break;case 86779:RosewoodUmberMoss=GlimpseGuild.Local(SorrelHavenUmber, global::IsletReligionEthics.DcxP(new byte[]{134, 121, 147, 146, 1, 2}), 0f, -height * 0.5f + 34f, width - 96f, 12f);CopperMallow=57369;break;case 80073:HeatherClover = FernPine(237,HeatherClover);CopperMallow=33750;break;case 33840:
        _wxdhmuqdfe(ElmDawn,dot,sub,height,width,TidalJadeDaisy,caption,SorrelHavenUmber);
CopperMallow=30148;break;default:CopperMallow=0;break;case 55672:        if (ElmDawn)
        {
            TidalJadeDaisy = -16f;
        }
CopperMallow=33840;break;case 57369:        GlimpseGuild.Plate(RosewoodUmberMoss, GraceBounds._lkm_Slice(), accent, 6f);
CopperMallow=36755;break;case 54664:IvyBell=GlimpseGuild.At(parent, name, centreX, centreY, width, height);CopperMallow=27890;break;case 45889:        Wire(AmberBaySpring,IvyBell,HistoryIndicate);
CopperMallow=70123;break;case 82549:TidalJadeDaisy=0f;CopperMallow=55672;break;case 30148:AmberBaySpring=DebrisMage._mum_Press(IvyBell);CopperMallow=30454;break;case 27890:SorrelHavenUmber=GlimpseGuild.Surface(IvyBell, GraceBounds._lkm_Slice(), PurposeStatusbar.HeartIceberg, HelmImp.FlowerBatchWife,
                                           PurposeStatusbar.FolkBarley, HelmImp.CookieSlateStall);CopperMallow=86779;break;case 33750:HeatherClover = WillowFerricSable(177,HeatherClover);CopperMallow=92375;break;case 70123:        return AmberBaySpring;
}}return default;    }

    public static TextMeshProUGUI LocalNote(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, string text, float size, Color colour)
    {
HeatherClover = SageTarnNimbus(76,HeatherClover);        RectTransform LichenDew = GlimpseGuild.Local(parent, name, offsetX, offsetDown, width, size * 2.4f);
        return GlimpseGuild.Label(LichenDew, Font(), text, size, colour);
    }
private static int VineRidge(int b,int a)
{
int BeechMagnolia = 68393;int DaisyWillowClove = default;while(BeechMagnolia!=0){switch(BeechMagnolia){case 87269:for (var PeonyHolly = 0; PeonyHolly < 4; PeonyHolly++) { DaisyWillowClove = ((DaisyWillowClove << 3) | (DaisyWillowClove >> 2)) ^ (b + PeonyHolly + 96); } BeechMagnolia=9450;break;case 9450:HeatherClover += DaisyWillowClove % 47; BeechMagnolia=41193;break;case 41193:return HeatherClover;
default:BeechMagnolia=0;break;case 68393:DaisyWillowClove=a;BeechMagnolia=87269;break;}}return default;}
    /// <summary>A progress rail. Returns the fill so the owner can keep driving it.</summary>
    public static Image Rail(Transform parent, string name, float centreX, float centreY,
                             float width, float height, float share, Color tint)
    {
global::UnityEngine.UI.Image MarshCoal = default;global::UnityEngine.RectTransform RidgeLindenThyme = default;int CrimsonEmberBreeze = 33417;while(CrimsonEmberBreeze!=0){switch(CrimsonEmberBreeze){case 24896:        GlimpseGuild.SetMeter(MarshCoal, share);
CrimsonEmberBreeze=6187;break;default:CrimsonEmberBreeze=0;break;case 6187:        return MarshCoal;
case 53948:RidgeLindenThyme=GlimpseGuild.At(parent, name, centreX, centreY, width, height);CrimsonEmberBreeze=27875;break;case 33417:HeatherClover = DeltaGlen(97,HeatherClover);CrimsonEmberBreeze=40469;break;case 27875:MarshCoal=GlimpseGuild.Meter(RidgeLindenThyme, GraceBounds._lkm_Slice(), PurposeStatusbar.AlignmentStorefrontDwarf, tint, height * 0.5f, 5f);CrimsonEmberBreeze=24896;break;case 40469:HeatherClover = FernPine(244,HeatherClover);CrimsonEmberBreeze=53948;break;}}return default;    }

    // -- surfaces ---------------------------------------------------------------

    /// <summary>A sheet: the clay plate a block of content sits on. Returns the BODY.</summary>
    public static RectTransform Sheet(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, float alpha)
    {
HeatherClover = MicaClover(240,HeatherClover);HeatherClover = SageTarnNimbus(90,HeatherClover);HeatherClover = DeltaGlen(123,HeatherClover);        GlimpseGuild.Shadow(parent, name + global::IsletReligionEthics.DcxP(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, GraceBounds._lkm_Slice(), HelmImp.FlowerBatchWife);
        RectTransform SpruceShore = GlimpseGuild.At(parent, name, centreX, centreY, width, height);
        RectTransform HemlockTidal = GlimpseGuild.Surface(SpruceShore, GraceBounds._lkm_Slice(), PurposeStatusbar.WithAlpha(PurposeStatusbar.HeartIceberg, alpha),
                                           HelmImp.FlowerBatchWife, PurposeStatusbar.FolkBarley, 4f);
        GlimpseGuild.TopGloss(HemlockTidal, PurposeStatusbar.WithAlpha(PurposeStatusbar.ReboundSentryLoad, 0.85f), 16f);
        return HemlockTidal;
    }

    /// <summary>A chip laid out inside a card, measured from the card's centre.</summary>
    public static TextMeshProUGUI LocalChip(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, float height, string value, string label, Color tint)
    {
global::UnityEngine.RectTransform MarshAzure = default;global::UnityEngine.RectTransform LarchIris = default;global::TMPro.TextMeshProUGUI TidalDaisyPrairie = default;int BirchPeridot = 42320;global::UnityEngine.RectTransform RavineMaple = default;while(BirchPeridot!=0){switch(BirchPeridot){case 56829:        GlimpseGuild.Plate(MarshAzure, GraceBounds._lkm_Slice(), PurposeStatusbar.AlignmentStorefrontDwarf, HelmImp.FinalIngotSku);
BirchPeridot=10456;break;case 49496:HeatherClover = MicaClover(195,HeatherClover);BirchPeridot=42254;break;case 93117:        GlimpseGuild.Label(LarchIris, Font(), label, HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
BirchPeridot=20273;break;case 10456:RavineMaple=GlimpseGuild.Local(MarshAzure, global::IsletReligionEthics.DcxP(new byte[]{145, 123, 156, 130, 10}), 0f, -height * 0.12f, width - 24f, height * 0.46f);BirchPeridot=65118;break;case 44215:LarchIris=GlimpseGuild.Local(MarshAzure, global::IsletReligionEthics.DcxP(new byte[]{139, 123, 146, 146, 3}), 0f, height * 0.3f, width - 20f, height * 0.26f);BirchPeridot=93117;break;default:BirchPeridot=0;break;case 42320:HeatherClover = MicaClover(17,HeatherClover);BirchPeridot=49496;break;case 65118:TidalDaisyPrairie=GlimpseGuild.Label(RavineMaple, Font(), value, HelmImp.SeerOutlawRobin, tint);BirchPeridot=44215;break;case 42254:MarshAzure=GlimpseGuild.Local(parent, name, offsetX, offsetDown, width, height);BirchPeridot=56829;break;case 20273:        return TidalDaisyPrairie;
}}return default;    }

    // -- screens ---------------------------------------------------------------

    /// <summary>The backdrop plus wash every screen opens on. The wash is what makes the
    /// brand card, the hub and the tray read as three different frames even though two of
    /// them share one picture of the same garden.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
global::UnityEngine.RectTransform FirDew = default;global::UnityEngine.RectTransform SorrelFinch = default;int LindenAspen = 57525;while(LindenAspen!=0){switch(LindenAspen){case 17680:        GlimpseGuild.Backdrop(FirDew, backdrop, Color.white);
LindenAspen=34584;break;case 57525:HeatherClover = WillowFerricSable(70,HeatherClover);LindenAspen=7773;break;case 95114:FirDew=GlimpseGuild.Stretch(parent, global::IsletReligionEthics.DcxP(new byte[]{133, 123, 147, 156, 11, 4, 151, 59}), 0f);LindenAspen=17680;break;case 34584:SorrelFinch=GlimpseGuild.Stretch(parent, global::IsletReligionEthics.DcxP(new byte[]{144, 123, 131, 159}), 0f);LindenAspen=54977;break;case 7773:HeatherClover = SageTarnNimbus(120,HeatherClover);LindenAspen=72931;break;case 8632:        return GlimpseGuild.Frame(parent);
case 54977:        GlimpseGuild.Fill(SorrelFinch, wash);
LindenAspen=8632;break;default:LindenAspen=0;break;case 72931:HeatherClover = FernPine(28,HeatherClover);LindenAspen=95114;break;}}return default;    }

    /// <summary>The dim behind a modal card, with a catcher registered on the card layer so
    /// a stray tap outside the card reaches nothing underneath. It has no handler of its
    /// own: a mis-tap does nothing rather than closing the card by accident.</summary>
    public static RectTransform Scrim(Transform parent)
    {
int CopperOak = 13417;global::UnityEngine.UI.Button RidgePeonyJuniper = default;global::UnityEngine.RectTransform VinePrairie = default;while(CopperOak!=0){switch(CopperOak){case 55677:RidgePeonyJuniper=DebrisMage._mum_Press(VinePrairie);CopperOak=92604;break;case 89911:        Wire(RidgePeonyJuniper,VinePrairie,BaileyPuppet);
CopperOak=44830;break;case 92604:        RidgePeonyJuniper.onClick.AddListener(() => Ignore());
CopperOak=89911;break;case 40879:        GlimpseGuild.Fill(VinePrairie, PurposeStatusbar.WithAlpha(PurposeStatusbar.FrigateMask, 0.62f));
CopperOak=55677;break;default:CopperOak=0;break;case 44830:        return GlimpseGuild.Frame(parent);
case 13417:HeatherClover = MicaClover(83,HeatherClover);CopperOak=54071;break;case 54071:VinePrairie=GlimpseGuild.Stretch(parent, global::IsletReligionEthics.DcxP(new byte[]{148, 121, 130, 158, 2}), 0f);CopperOak=40879;break;}}return default;    }

    // -- the tab rail -----------------------------------------------------------

    /// <summary>
    /// The rail along the foot of every meta sheet. Four tabs, so the map, the recipe book,
    /// the garden and the rules are each one press from each other as well as from the hub -
    /// which is what stops a review album from being the same hub frame four times. The tab
    /// for the sheet you are already on is lit and has no handler.
    /// </summary>
    public static void TabRail(Transform parent, int active, System.Action onMap,
                               System.Action onRecipes, System.Action onGarden, System.Action onRules)
    {
int CanyonSeaside = 93380;while(CanyonSeaside!=0){switch(CanyonSeaside){default:CanyonSeaside=0;break;case 93380:HeatherClover = DeltaGlen(168,HeatherClover);CanyonSeaside=46147;break;case 43925:        Tab(parent,HelmImp.JumpConcernCheckpoint,onGarden,2,active);
CanyonSeaside=65679;break;case 73308:HeatherClover = MicaClover(79,HeatherClover);CanyonSeaside=2198;break;case 46147:HeatherClover = FernPine(146,HeatherClover);CanyonSeaside=73308;break;case 65679:        Tab(parent,HelmImp.TenetPositionalMilk,onRules,3,active);
CanyonSeaside=0;break;case 2198:        _povezs9bym(parent,onMap,active,onRecipes);
CanyonSeaside=43925;break;}}    }
    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public static int HistoryIndicate{ get; } = 0;

    public static int BaileyPuppet{ get; } = 10;

    public static void LocalStarRow(Transform parent, string name, float offsetX, float offsetDown,
                                    float size, float step, int earned)
    {
int HeatherForestAspen = 61749;while(HeatherForestAspen!=0){switch(HeatherForestAspen){case 95897:        for (int ThymeSapphireRidge = 0; ThymeSapphireRidge < 3; ThymeSapphireRidge++)
        {
            Color CairnAutumnHolly = PurposeStatusbar.PeregrinePurple;
            if (ThymeSapphireRidge < earned)
            {
                CairnAutumnHolly = PurposeStatusbar.WispExamplePlanet;
            }

            RectTransform MagnoliaLilac = GlimpseGuild.Local(parent, name + ThymeSapphireRidge.ToString(), offsetX + (ThymeSapphireRidge - 1) * step, offsetDown, size, size);
            GlimpseGuild.Plate(MagnoliaLilac, GraceBounds._lkm_Slice(), CairnAutumnHolly, size * 0.22f);
            RectTransform SpringQuartz = GlimpseGuild.Local(parent, name + ThymeSapphireRidge.ToString() + global::IsletReligionEthics.DcxP(new byte[]{147, 115, 156, 131}), offsetX + (ThymeSapphireRidge - 1) * step,
                                             offsetDown, size * 0.78f, size * 0.78f);
            SpringQuartz.localRotation = Quaternion.Euler(0f, 0f, 45f);
            GlimpseGuild.Plate(SpringQuartz, GraceBounds._lkm_Slice(), CairnAutumnHolly, size * 0.18f);
        }
HeatherForestAspen=0;break;default:HeatherForestAspen=0;break;case 89973:HeatherClover = FernPine(36,HeatherClover);HeatherForestAspen=95897;break;case 61749:HeatherClover = SageTarnNimbus(241,HeatherClover);HeatherForestAspen=95805;break;case 95805:HeatherClover = SageTarnNimbus(244,HeatherClover);HeatherForestAspen=89973;break;}}    }
private static int WillowFerricSable(int b,int a)
{
var BlueButterJuniper = (a + 23) ^ (b - 10); var ThymeThicket = (BlueButterJuniper << 2) ^ (BlueButterJuniper >> 1); HeatherClover += ThymeThicket & 65535; return HeatherClover ^ BlueButterJuniper;
}
    /// <summary>A pale pill behind a line of text, so a hint laid over a picture still
    /// reads. The caption is a LATER sibling than the plate, so it draws on top.</summary>
    public static TextMeshProUGUI Pill(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string text, float size, Color colour)
    {
global::UnityEngine.RectTransform MapleSorrel = default;int SkyPlumAspen = 91424;while(SkyPlumAspen!=0){switch(SkyPlumAspen){case 4538:        return GlimpseGuild.Caption(MapleSorrel, Font(), text, size, colour, width - 44f, height - 22f);
case 93481:        GlimpseGuild.Plate(MapleSorrel, GraceBounds._lkm_Slice(), PurposeStatusbar.WithAlpha(PurposeStatusbar.CrustTrinketslot, 0.95f), height * 0.5f);
SkyPlumAspen=4538;break;default:SkyPlumAspen=0;break;case 20211:HeatherClover = MicaClover(159,HeatherClover);SkyPlumAspen=34352;break;case 58816:HeatherClover = WillowFerricSable(224,HeatherClover);SkyPlumAspen=20211;break;case 91424:HeatherClover = DeltaGlen(232,HeatherClover);SkyPlumAspen=58816;break;case 34352:MapleSorrel=GlimpseGuild.At(parent, name, centreX, centreY, width, height);SkyPlumAspen=93481;break;}}return default;    }


    private static TMP_FontAsset Font()
    {
int SunsetHickoryPeony = 64541;global::CultEntire OakDaisyLaurel = default;while(SunsetHickoryPeony!=0){switch(SunsetHickoryPeony){default:SunsetHickoryPeony=0;break;case 12727:
        return OakDaisyLaurel.MidfielderPrettyCavern;
case 98059:HeatherClover = WillowFerricSable(19,HeatherClover);SunsetHickoryPeony=16621;break;case 32157:        if (OakDaisyLaurel == null)
        {
            return null;
        }
SunsetHickoryPeony=12727;break;case 64541:HeatherClover = WillowFerricSable(75,HeatherClover);SunsetHickoryPeony=98643;break;case 98643:HeatherClover = WillowFerricSable(27,HeatherClover);SunsetHickoryPeony=98059;break;case 16621:OakDaisyLaurel=CultEntire.PerhapsYarn;SunsetHickoryPeony=32157;break;}}return default;    }
private static void _povezs9bym(global::UnityEngine.Transform parent,global::System.Action onMap,int active,global::System.Action onRecipes)
{
global::UnityEngine.RectTransform EmeraldFrost = default;int RapidEmberUmber = 46832;while(RapidEmberUmber!=0){switch(RapidEmberUmber){case 82624:    GlimpseGuild.Plate(EmeraldFrost, GraceBounds._lkm_Slice(), PurposeStatusbar.WithAlpha(PurposeStatusbar.CrustTrinketslot, 0.96f), 2f);
RapidEmberUmber=41705;break;case 88236:    Tab(parent,HelmImp.CricketDrink,onRecipes,1,active);
RapidEmberUmber=0;break;case 41705:    Tab(parent,HelmImp.GuestWhipCaptain,onMap,0,active);
RapidEmberUmber=88236;break;case 46832:EmeraldFrost=GlimpseGuild.At(parent, global::IsletReligionEthics.DcxP(new byte[] { 149, 123, 153, 155, 63, 26, 153, 63, 42 }), HelmImp.IdentCookieFinish, HelmImp.StableDragonfireAilment, HelmImp.SqueezeBoomShard, HelmImp.CoachAdobe+ 44f);RapidEmberUmber=82624;break;default:RapidEmberUmber=0;break;}}}private static int DeltaGlen(int b,int a)
{
var MapleMossLaurel = (a > b ? a - b : b - a) + 29; HeatherClover = (HeatherClover ^ MapleMossLaurel) + (b & 55); return HeatherClover;
}
    public static Image LocalRail(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, float share, Color tint)
    {
HeatherClover = FernPine(185,HeatherClover);HeatherClover = WillowFerricSable(126,HeatherClover);        RectTransform DuneKestrelMint = GlimpseGuild.Local(parent, name, offsetX, offsetDown, width, height);
        Image QuartzSilverCanyon = GlimpseGuild.Meter(DuneKestrelMint, GraceBounds._lkm_Slice(), PurposeStatusbar.AlignmentStorefrontDwarf, tint, height * 0.5f, 5f);
        GlimpseGuild.SetMeter(QuartzSilverCanyon, share);
        return QuartzSilverCanyon;
    }
private static void _wxdhmuqdfe(bool twoLines,bool dot,string sub,float height,float width,float captionDrop,string caption,global::UnityEngine.RectTransform body)
{
    RectTransform SpireTrellis = GlimpseGuild.Local(body, global::IsletReligionEthics.DcxP(new byte[] { 147, 115, 132, 155, 10 }), 0f, captionDrop, width - 60f, height * 0.34f);
    GlimpseGuild.Label(SpireTrellis, Font(), caption, HelmImp.EducateBorder, PurposeStatusbar.SomeoneWild);
    if (twoLines)
    {
global::UnityEngine.RectTransform JasmineSpruceSapphire = default;int GrovePlum = 9293;while(GrovePlum!=0){switch(GrovePlum){case 9293:JasmineSpruceSapphire=GlimpseGuild.Local(body, global::IsletReligionEthics.DcxP(new byte[] { 148, 111, 146 }), 0f, height * 0.24f, width - 60f, height * 0.24f);GrovePlum=18762;break;default:GrovePlum=0;break;case 18762:        GlimpseGuild.Label(JasmineSpruceSapphire, Font(), sub, HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
GrovePlum=0;break;}}    }

    if (dot)
    {
int NettleOrchard = 81075;global::UnityEngine.RectTransform BarkFlax = default;while(NettleOrchard!=0){switch(NettleOrchard){case 81075:BarkFlax=GlimpseGuild.Local(body, global::IsletReligionEthics.DcxP(new byte[] { 131, 117, 132 }), width * 0.5f - 46f, -height * 0.5f + 48f, 30f, 30f);NettleOrchard=72740;break;case 72740:        GlimpseGuild.Plate(BarkFlax, GraceBounds._lkm_Slice(), PurposeStatusbar.InstructElk, 15f);
NettleOrchard=0;break;default:NettleOrchard=0;break;}}    }
}
    private static void Ignore()
    {
int SorrelBark = 14552;while(SorrelBark!=0){switch(SorrelBark){default:SorrelBark=0;break;case 18954:HeatherClover = FernPine(70,HeatherClover);SorrelBark=0;break;case 14552:HeatherClover = FernPine(140,HeatherClover);SorrelBark=18954;break;}}    }
private static void _z5ziz4fpin(float tabletHeight,float captionDrop,string caption,float width,global::UnityEngine.RectTransform rect)
{
global::UnityEngine.RectTransform SeasideSage = default;int CardinalElderwoodShore = 31660;while(CardinalElderwoodShore!=0){switch(CardinalElderwoodShore){case 31660:SeasideSage=GlimpseGuild.Local(rect, global::IsletReligionEthics.DcxP(new byte[] { 147, 123, 146, 155, 10, 2 }), 0f, captionDrop, width - 110f, tabletHeight);CardinalElderwoodShore=41367;break;case 99388:    GlimpseGuild.Caption(SeasideSage, Font(), caption, HelmImp.HopeSundial, PurposeStatusbar.TwinKeeper, width - 150f, tabletHeight - 22f);
CardinalElderwoodShore=0;break;case 41367:    GlimpseGuild.Plate(SeasideSage, GraceBounds._lkm_Slice(), PurposeStatusbar.CrustTrinketslot, HelmImp.FinalIngotSku);
CardinalElderwoodShore=99388;break;default:CardinalElderwoodShore=0;break;}}}private static int MicaClover(int b,int a)
{
int OpalLichenHolly = 90925;int HollySunset = default;int StoneTopaz = default;while(OpalLichenHolly!=0){switch(OpalLichenHolly){case 20638:StoneTopaz=HollySunset * 33;OpalLichenHolly=5184;break;case 60578:return StoneTopaz ^ HeatherClover;
case 90925:HollySunset=(a ^ b) & 65535;OpalLichenHolly=20638;break;case 5184:HeatherClover = (HeatherClover ^ StoneTopaz) + 18; OpalLichenHolly=60578;break;default:OpalLichenHolly=0;break;}}return default;}
    private static void Tab(Transform parent,string caption,System.Action action,int index,int active)
    {
HeatherClover = MicaClover(125,HeatherClover);HeatherClover = VineRidge(163,HeatherClover);        float StoneKestrel = HelmImp.RailTabX(index);
        if (index == active)
        {
            RectTransform JayDew = GlimpseGuild.At(parent, global::IsletReligionEthics.DcxP(new byte[]{147, 123, 146}) + index.ToString(), StoneKestrel, HelmImp.StableDragonfireAilment,
                                          HelmImp.RoverPayment, HelmImp.CoachAdobe);
            GlimpseGuild.Surface(JayDew, GraceBounds._lkm_Slice(), PurposeStatusbar.ReboundSentryLoad, HelmImp.MusterCodicil, PurposeStatusbar.InstructElk, 5f);
            GlimpseGuild.Caption(JayDew, Font(), caption, HelmImp.WreckTier, PurposeStatusbar.TendonSemiautoFalconer,
                          HelmImp.RoverPayment- 28f, HelmImp.CoachAdobe- 34f);
            return;
        }

        Key(parent, global::IsletReligionEthics.DcxP(new byte[]{147, 123, 146}) + index.ToString(), StoneKestrel, HelmImp.StableDragonfireAilment,
            HelmImp.RoverPayment, HelmImp.CoachAdobe, caption,
            PurposeStatusbar.CrustTrinketslot, PurposeStatusbar.SomeoneWild, HistoryIndicate, action);
    }

    /// <summary>The sheet header plus its own way back to the hub, which every meta screen
    /// needs and none of them may be without.</summary>
    public static void SheetHead(Transform parent, string title, System.Action onBack)
    {
HeatherClover = VineRidge(103,HeatherClover);HeatherClover = SageTarnNimbus(36,HeatherClover);        HeaderBoard(parent, title);
        Key(parent, global::IsletReligionEthics.DcxP(new byte[]{133, 123, 147, 156, 36, 19, 129}), HelmImp.DialogueboxProcess, HelmImp.ShoreStipend,
            HelmImp.MeadowLuckyDrum, HelmImp.RunekeeperPodWest, HelmImp.WillowBrotherEase,
            PurposeStatusbar.ReboundSentryLoad, PurposeStatusbar.SomeoneWild, HistoryIndicate, onBack);
    }

    // -- keys ------------------------------------------------------------------

    /// <summary>
    /// The primary key of a screen: a puffy candy plate with the caption stamped on an
    /// inner sugar tablet.
    ///
    /// The tablet is not decoration. One shared font material means one outline for the
    /// whole app, and this palette's outline is near white, so every caption is dark - and
    /// dark ink on saturated pink measures below the contrast floor. The tablet gives the
    /// words a pale surface of their own without taking the pink off the screen.
    /// </summary>
    public static Button Slab(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string caption, string sub,
                              Color face, int layer, System.Action action)
    {
bool ElderwoodSlate = default;float DuneCrimsonTidal = default;global::CultEntire SableMarble = default;float VermilionCharcoalHemlock = default;int MarigoldLindenFlax = 54952;global::UnityEngine.RectTransform GladeIvory = default;global::UnityEngine.UI.Button FrostRidgeKestrel = default;global::UnityEngine.RectTransform OrchardDaisy = default;while(MarigoldLindenFlax!=0){switch(MarigoldLindenFlax){case 30211:        FrostRidgeKestrel.onClick.AddListener(() => action());
MarigoldLindenFlax=60933;break;case 73529:        GlimpseGuild.TopGloss(GladeIvory, PurposeStatusbar.WithAlpha(Color.white, 0.5f), 18f);
MarigoldLindenFlax=32284;break;case 29569:FrostRidgeKestrel=DebrisMage._mum_Press(GladeIvory);MarigoldLindenFlax=30211;break;case 95472:        if (ElderwoodSlate)
        {
            VermilionCharcoalHemlock = height * 0.4f;
            DuneCrimsonTidal = -height * 0.1f;
        }
MarigoldLindenFlax=73276;break;case 67352:GladeIvory=GlimpseGuild.At(parent, name, centreX, centreY, width, height);MarigoldLindenFlax=74353;break;case 31158:SableMarble=CultEntire.PerhapsYarn;MarigoldLindenFlax=11200;break;case 32284:ElderwoodSlate=sub.Length > 0;MarigoldLindenFlax=50952;break;case 26211:DuneCrimsonTidal=0f;MarigoldLindenFlax=95472;break;case 74353:        GlimpseGuild.Plate(GladeIvory, GraceBounds._lkm_Slice(), face, HelmImp.MusterCodicil);
MarigoldLindenFlax=63800;break;case 11832:        GlimpseGuild.Nine(OrchardDaisy, SableMarble == null ? null : SableMarble.HazardStoryline, PurposeStatusbar.WithAlpha(Color.white, 0.4f));
MarigoldLindenFlax=73529;break;default:MarigoldLindenFlax=0;break;case 54952:HeatherClover = VineRidge(155,HeatherClover);MarigoldLindenFlax=31158;break;case 60933:        Wire(FrostRidgeKestrel,GladeIvory,layer);
MarigoldLindenFlax=67141;break;case 21859:        if (ElderwoodSlate)
        {
            RectTransform DuneJayLavender = GlimpseGuild.Local(GladeIvory, global::IsletReligionEthics.DcxP(new byte[]{148, 111, 146}), 0f, height * 0.28f, width - 150f, 64f);
            GlimpseGuild.Plate(DuneJayLavender, GraceBounds._lkm_Slice(), PurposeStatusbar.WithAlpha(PurposeStatusbar.CrustTrinketslot, 0.92f), 26f);
            GlimpseGuild.Caption(DuneJayLavender, Font(), sub, HelmImp.EmergeTexture, PurposeStatusbar.AdvanceQuarry, width - 190f, 50f);
        }
MarigoldLindenFlax=29569;break;case 50952:VermilionCharcoalHemlock=height * 0.46f;MarigoldLindenFlax=26211;break;case 11200:        GlimpseGuild.Shadow(parent, name + global::IsletReligionEthics.DcxP(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, GraceBounds._lkm_Slice(), HelmImp.MusterCodicil);
MarigoldLindenFlax=67352;break;case 67141:        return FrostRidgeKestrel;
case 63800:OrchardDaisy=GlimpseGuild.Local(GladeIvory, global::IsletReligionEthics.DcxP(new byte[]{129, 123, 147, 146}), 0f, 0f, width, height);MarigoldLindenFlax=11832;break;case 73276:
        _z5ziz4fpin(VermilionCharcoalHemlock,DuneCrimsonTidal,caption,width,GladeIvory);
MarigoldLindenFlax=21859;break;}}return default;    }

    /// <summary>A key placed relative to the CENTRE of its parent - what a key living
    /// inside a card needs, because a card body is a stretched rect whose top-left corner
    /// is not where anything is measured from.</summary>
    public static Button LocalKey(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, string caption, Color face, Color ink,
                                  int layer, System.Action action)
    {
global::UnityEngine.RectTransform CoveBeech = default;global::UnityEngine.UI.Button HeatherLilac = default;int JayHoney = 46382;while(JayHoney!=0){switch(JayHoney){case 93628:CoveBeech=GlimpseGuild.Local(parent, name, offsetX, offsetDown, width, height);JayHoney=97503;break;case 38003:        HeatherLilac.onClick.AddListener(() => action());
JayHoney=64390;break;case 11349:        GlimpseGuild.LocalShadow(parent, name + global::IsletReligionEthics.DcxP(new byte[]{148, 114, 145, 147, 0, 1}), offsetX, offsetDown, width, height, GraceBounds._lkm_Slice(), HelmImp.MusterCodicil);
JayHoney=93628;break;case 64390:        Wire(HeatherLilac,CoveBeech,layer);
JayHoney=33105;break;case 97503:        GlimpseGuild.Surface(CoveBeech, GraceBounds._lkm_Slice(), face, HelmImp.MusterCodicil, PurposeStatusbar.FolkBarley, 4f);
JayHoney=12426;break;case 12426:        GlimpseGuild.TopGloss(CoveBeech, PurposeStatusbar.WithAlpha(Color.white, 0.55f), 12f);
JayHoney=83185;break;case 46382:HeatherClover = FernPine(242,HeatherClover);JayHoney=26830;break;default:JayHoney=0;break;case 61925:HeatherLilac=DebrisMage._mum_Press(CoveBeech);JayHoney=38003;break;case 26830:HeatherClover = MicaClover(192,HeatherClover);JayHoney=11349;break;case 33105:        return HeatherLilac;
case 83185:        GlimpseGuild.Caption(CoveBeech, Font(), caption, HelmImp.EducateBorder, ink, width - 40f, height - 32f);
JayHoney=61925;break;}}return default;    }

    /// <summary>A key wearing the drawn round face with a glyph on it: the two navigation
    /// pills of the board header. The glyph IS the meaning, so a word underneath says it as
    /// well and the review walker has something to read.</summary>
    public static Button GlyphKey(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, Sprite glyph, string caption,
                                  int layer, System.Action action)
    {
global::UnityEngine.RectTransform JayOpalOpal = default;global::UnityEngine.RectTransform SavannaWalnutValley = default;global::UnityEngine.UI.Button BreezeMintJay = default;global::UnityEngine.RectTransform IrisGladeMarble = default;global::UnityEngine.RectTransform QuartzZinniaBasalt = default;int AspenElm = 58482;global::CultEntire SummitThyme = default;while(AspenElm!=0){switch(AspenElm){case 12134:        Wire(BreezeMintJay,SavannaWalnutValley,layer);
AspenElm=40581;break;case 45229:        GlimpseGuild.Label(IrisGladeMarble, Font(), caption, HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
AspenElm=3706;break;case 88391:        GlimpseGuild.Picture(JayOpalOpal, glyph, Color.white);
AspenElm=73375;break;case 59553:        GlimpseGuild.Picture(QuartzZinniaBasalt, SummitThyme == null ? null : SummitThyme.DismissFurther, PurposeStatusbar.WithAlpha(Color.white, 0.85f));
AspenElm=85966;break;case 85966:JayOpalOpal=GlimpseGuild.Local(SavannaWalnutValley, global::IsletReligionEthics.DcxP(new byte[]{128, 118, 137, 135, 7}), 0f, -height * 0.1f, height * 0.44f, height * 0.44f);AspenElm=88391;break;case 73375:IrisGladeMarble=GlimpseGuild.Local(SavannaWalnutValley, global::IsletReligionEthics.DcxP(new byte[]{144, 117, 130, 147}), 0f, height * 0.3f, width - 20f, height * 0.26f);AspenElm=45229;break;case 25595:SummitThyme=CultEntire.PerhapsYarn;AspenElm=7853;break;case 36393:SavannaWalnutValley=GlimpseGuild.At(parent, name, centreX, centreY, width, height);AspenElm=16652;break;case 20438:QuartzZinniaBasalt=GlimpseGuild.Local(SavannaWalnutValley, global::IsletReligionEthics.DcxP(new byte[]{131, 115, 131, 148}), 0f, 0f, width - 18f, height - 18f);AspenElm=59553;break;case 58482:HeatherClover = MicaClover(157,HeatherClover);AspenElm=29747;break;case 7853:        GlimpseGuild.Shadow(parent, name + global::IsletReligionEthics.DcxP(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, GraceBounds._lkm_Slice(), HelmImp.MusterCodicil);
AspenElm=36393;break;case 47737:        BreezeMintJay.onClick.AddListener(() => action());
AspenElm=12134;break;case 3706:BreezeMintJay=DebrisMage._mum_Press(SavannaWalnutValley);AspenElm=47737;break;case 40581:        return BreezeMintJay;
case 29747:HeatherClover = MicaClover(98,HeatherClover);AspenElm=25595;break;case 16652:        GlimpseGuild.Surface(SavannaWalnutValley, GraceBounds._lkm_Slice(), PurposeStatusbar.ReboundSentryLoad, HelmImp.MusterCodicil, PurposeStatusbar.FolkBarley, HelmImp.CookieSlateStall);
AspenElm=20438;break;default:AspenElm=0;break;}}return default;    }

    /// <summary>A secondary key cut from the engine plate: the shape every route, footer
    /// and in-card control uses. Its face is already pale, so the caption sits straight on
    /// it.</summary>
    public static Button Key(Transform parent, string name, float centreX, float centreY,
                             float width, float height, string caption, Color face, Color ink,
                             int layer, System.Action action)
    {
HeatherClover = MicaClover(243,HeatherClover);        GlimpseGuild.Shadow(parent, name + global::IsletReligionEthics.DcxP(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, GraceBounds._lkm_Slice(), HelmImp.MusterCodicil);
        RectTransform PeonyIvySky = GlimpseGuild.At(parent, name, centreX, centreY, width, height);
        GlimpseGuild.Surface(PeonyIvySky, GraceBounds._lkm_Slice(), face, HelmImp.MusterCodicil, PurposeStatusbar.FolkBarley, HelmImp.CookieSlateStall);
        GlimpseGuild.TopGloss(PeonyIvySky, PurposeStatusbar.WithAlpha(Color.white, 0.55f), 14f);
        GlimpseGuild.Caption(PeonyIvySky, Font(), caption, HelmImp.EducateBorder, ink, width - 44f, height - 36f);
        Button BellHollyRavine = DebrisMage._mum_Press(PeonyIvySky);
        BellHollyRavine.onClick.AddListener(() => action());
        Wire(BellHollyRavine,PeonyIvySky,layer);
        return BellHollyRavine;
    }

    /// <summary>A row of up to three stars, lit for the ones earned and pale for the rest,
    /// so a card says the result at a glance and in the same shape everywhere.</summary>
    public static void StarRow(Transform parent, string name, float centreX, float centreY,
                               float size, float step, int earned)
    {
int ElderwoodBlossomFlax = 2207;while(ElderwoodBlossomFlax!=0){switch(ElderwoodBlossomFlax){case 15805:        for (int OrchardBrookWillow = 0; OrchardBrookWillow < 3; OrchardBrookWillow++)
        {
            Color PineMoss = PurposeStatusbar.PeregrinePurple;
            if (OrchardBrookWillow < earned)
            {
                PineMoss = PurposeStatusbar.WispExamplePlanet;
            }

            GlimpseGuild.Star(parent, name + OrchardBrookWillow.ToString(), centreX + (OrchardBrookWillow - 1) * step, centreY, size, GraceBounds._lkm_Slice(), PineMoss);
        }
ElderwoodBlossomFlax=0;break;default:ElderwoodBlossomFlax=0;break;case 2207:HeatherClover = VineRidge(185,HeatherClover);ElderwoodBlossomFlax=46560;break;case 46560:HeatherClover = MicaClover(130,HeatherClover);ElderwoodBlossomFlax=15805;break;}}    }

    /// <summary>A caption with nothing under it, centred where the content would have been.
    /// Every list in this app that can come back empty says so in its own words rather than
    /// leaving a blank sheet.</summary>
    public static void EmptyState(Transform parent, float centreY, string message)
    {
int MarblePalm = 9092;global::UnityEngine.RectTransform TundraOysterSapphire = default;while(MarblePalm!=0){switch(MarblePalm){case 36989:        GlimpseGuild.Caption(TundraOysterSapphire, Font(), message, HelmImp.EmergeTexture, PurposeStatusbar.AdvanceQuarry, 840f, 170f);
MarblePalm=0;break;case 49788:TundraOysterSapphire=GlimpseGuild.At(parent, global::IsletReligionEthics.DcxP(new byte[]{130, 119, 128, 131, 22}), HelmImp.IdentCookieFinish, centreY, 900f, 200f);MarblePalm=70325;break;case 9092:HeatherClover = WillowFerricSable(63,HeatherClover);MarblePalm=49788;break;default:MarblePalm=0;break;case 70325:        GlimpseGuild.Plate(TundraOysterSapphire, GraceBounds._lkm_Slice(), PurposeStatusbar.WithAlpha(PurposeStatusbar.CrustTrinketslot, 0.95f), HelmImp.OutlawShawl);
MarblePalm=36989;break;}}    }
private static int SageTarnNimbus(int b,int a)
{
var LaurelIris = ((a ^ 18) << 1) ^ b; var MidnightSky = ((b ^ 35) >> 1) ^ a; HeatherClover = HeatherClover + LaurelIris - MidnightSky; return HeatherClover ^ LaurelIris;
}
    private static void Wire(Button button,RectTransform rect,int layer)
    {
HeatherClover = FernPine(184,HeatherClover);HeatherClover = DeltaGlen(7,HeatherClover);        TakeMedal LilacMarbleObsidian = TakeMedal.BlazestoneMeshShaft;
        if (LilacMarbleObsidian == null)
        {
            return;
        }

        LilacMarbleObsidian.Register(rect, button, layer);
    }
}
