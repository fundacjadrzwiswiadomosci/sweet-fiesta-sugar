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
public static class WavyDuskWillow
{

    /// <summary>The header board every sheet opens with. It runs the full width so it sits
    /// under the status bar, and its content starts low enough to clear it.</summary>
    public static void StoneRhodiumAzure(Transform parent, string title)
    {
HeatherClover = FinchCairnPeony(186,HeatherClover);HeatherClover = BirchPeachIvory(34,HeatherClover);        RectTransform SorrelDelta = TealMarble.LotusCrimson(parent, global::FirEbony.TwilightSorrelBay(new byte[]{143, 127, 145, 147, 10, 4, 186, 36, 46, 248, 236}), BlossomOysterMyrtle.IdentCookieFinish,
                                     BlossomOysterMyrtle.IronwoodFinch* 0.5f,
                                     BlossomOysterMyrtle.SqueezeBoomShard, BlossomOysterMyrtle.IronwoodFinch);
        TealMarble.SavannaHemlock(SorrelDelta, AzureSummit.IrisElderwood(), TwilightOliveCove.MarigoldGrove(TwilightOliveCove.CrustTrinketslot, 0.96f), 2f);
        TealMarble.OysterThymeClove(SorrelDelta, TwilightOliveCove.MarigoldGrove(TwilightOliveCove.InstructElk, 0.55f), 6f);
        RectTransform PineBeech = TealMarble.LotusCrimson(parent, global::FirEbony.TwilightSorrelBay(new byte[]{143, 127, 145, 147, 10, 4, 172, 34, 59, 230, 237}), BlossomOysterMyrtle.ImageWord,
                                         BlossomOysterMyrtle.ShoreStipend, BlossomOysterMyrtle.FlickShelterPointer, 96f);
        TealMarble.SorrelMoss(PineBeech, Font(), title, BlossomOysterMyrtle.TrapCook, TwilightOliveCove.TwinKeeper);
    }

    /// <summary>A line of quiet copy: hints, footers, the rule under a card title.</summary>
    public static TextMeshProUGUI CypressVellumClover(Transform parent, string name, float centreX, float centreY,
                                       float width, string text, float size, Color colour)
    {
int ThicketCairn = 9456;global::UnityEngine.RectTransform UmberJade = default;while(ThicketCairn!=0){switch(ThicketCairn){case 64312:        return TealMarble.SorrelMoss(UmberJade, Font(), text, size, colour);
default:ThicketCairn=0;break;case 52112:UmberJade=TealMarble.LotusCrimson(parent, name, centreX, centreY, width, size * 2.4f);ThicketCairn=64312;break;case 9456:HeatherClover = AshSage(212,HeatherClover);ThicketCairn=52112;break;}}return default;    }

    /// <summary>A chip: the small plate a figure and its label sit on. Returns the value
    /// label so the owner can keep writing into it.</summary>
    public static TextMeshProUGUI ThicketOpalAutumn(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string value, string label, Color tint)
    {
HeatherClover = VermilionTopaz(90,HeatherClover);HeatherClover = BirchPeachIvory(211,HeatherClover);HeatherClover = CoralLotusHarbor(82,HeatherClover);        RectTransform SpringSummit = TealMarble.LotusCrimson(parent, name, centreX, centreY, width, height);
        TealMarble.SavannaHemlock(SpringSummit, AzureSummit.IrisElderwood(), TwilightOliveCove.CrustTrinketslot, BlossomOysterMyrtle.FinalIngotSku);
        RectTransform SapphireGlen = TealMarble.LagoonDuskVermilion(SpringSummit, global::FirEbony.TwilightSorrelBay(new byte[]{134, 121, 147, 146, 1, 2}), 0f, -height * 0.5f + 18f, width - 48f, 10f);
        TealMarble.SavannaHemlock(SapphireGlen, AzureSummit.IrisElderwood(), tint, 5f);
        RectTransform GroveTanagerQuartz = TealMarble.LagoonDuskVermilion(SpringSummit, global::FirEbony.TwilightSorrelBay(new byte[]{139, 123, 146, 146, 3}), 0f, height * 0.3f, width - 30f, height * 0.26f);
        RectTransform SageJasmine = TealMarble.LagoonDuskVermilion(SpringSummit, global::FirEbony.TwilightSorrelBay(new byte[]{145, 123, 156, 130, 10}), 0f, -height * 0.1f, width - 36f, height * 0.44f);
        TextMeshProUGUI BeechStoneWillow = TealMarble.SorrelMoss(SageJasmine, Font(), value, BlossomOysterMyrtle.SeerOutlawRobin, tint);
        TealMarble.SorrelMoss(GroveTanagerQuartz, Font(), label, BlossomOysterMyrtle.WreckTier, TwilightOliveCove.AdvanceQuarry);
        return BeechStoneWillow;
    }

    /// <summary>A key whose cost cannot be paid: the same shape, drained, and with NO
    /// handler at all - a state read-out, not a control that does nothing. Returns the rect
    /// so the owner can keep writing a counter into it.</summary>
    public static RectTransform LichenKestrelTundra(Transform parent, string name, float centreX, float centreY,
                                        float width, float height, string caption)
    {
int CrimsonTundra = 42529;global::UnityEngine.RectTransform ShaleCloverUmber = default;while(CrimsonTundra!=0){switch(CrimsonTundra){case 22022:HeatherClover = RidgePeridotOyster(157,HeatherClover);CrimsonTundra=19886;break;case 36602:        return ShaleCloverUmber;
case 19886:HeatherClover = BirchPeachIvory(186,HeatherClover);CrimsonTundra=29238;break;case 42529:HeatherClover = FinchCairnPeony(84,HeatherClover);CrimsonTundra=22022;break;case 45459:        TealMarble.BasaltFernVine(ShaleCloverUmber, AzureSummit.IrisElderwood(), TwilightOliveCove.PeregrinePurple, BlossomOysterMyrtle.MusterCodicil,
                      TwilightOliveCove.MarigoldGrove(TwilightOliveCove.PeregrinePurple, 0.8f), 4f);
CrimsonTundra=70657;break;case 29238:ShaleCloverUmber=TealMarble.LotusCrimson(parent, name, centreX, centreY, width, height);CrimsonTundra=45459;break;case 70657:        TealMarble.BrambleHolly(ShaleCloverUmber, Font(), caption, BlossomOysterMyrtle.EducateBorder,
                      TwilightOliveCove.MarigoldGrove(TwilightOliveCove.AdvanceQuarry, 0.9f), width - 44f, height - 36f);
CrimsonTundra=36602;break;default:CrimsonTundra=0;break;}}return default;    }
private static int AshSage(int b,int a)
{
int OnyxBarkClay = default;int HoneyVermilionCrimson = 23153;while(HoneyVermilionCrimson!=0){switch(HoneyVermilionCrimson){case 89641:return HeatherClover;
case 83617:for (var SaltCanyonJuniper = 0; SaltCanyonJuniper < 2; SaltCanyonJuniper++) { var CairnSavanna = OnyxBarkClay; OnyxBarkClay = b ^ 25 ^ HeatherClover; b = CairnSavanna + 38; } HoneyVermilionCrimson=12503;break;case 23153:OnyxBarkClay=a;HoneyVermilionCrimson=83617;break;case 12503:HeatherClover = OnyxBarkClay + b; HoneyVermilionCrimson=89641;break;default:HoneyVermilionCrimson=0;break;}}return default;}private static int HeatherClover;
    /// <summary>
    /// A destination tile on the hub. The accent runs along the TOP of the tile rather than
    /// down its side on purpose: an indicator in the same horizontal band as a caption eats
    /// the first letters of it, and a top rule cannot.
    /// </summary>
    public static Button MeadowHavenRapid(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string caption, string sub,
                              Color accent, bool dot, System.Action action)
    {
int CopperMallow = 80073;bool ElmDawn = default;global::UnityEngine.RectTransform IvyBell = default;global::UnityEngine.UI.Button AmberBaySpring = default;float TidalJadeDaisy = default;global::UnityEngine.RectTransform SorrelHavenUmber = default;global::UnityEngine.RectTransform RosewoodUmberMoss = default;while(CopperMallow!=0){switch(CopperMallow){case 8776:        TealMarble.MyrtleSummitFlax(parent, name + global::FirEbony.TwilightSorrelBay(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, AzureSummit.IrisElderwood(), BlossomOysterMyrtle.FlowerBatchWife);
CopperMallow=54664;break;case 92375:HeatherClover = FinchCairnPeony(114,HeatherClover);CopperMallow=8776;break;case 36755:ElmDawn=sub.Length > 0;CopperMallow=82549;break;case 30454:        AmberBaySpring.onClick.AddListener(() => action());
CopperMallow=45889;break;case 86779:RosewoodUmberMoss=TealMarble.LagoonDuskVermilion(SorrelHavenUmber, global::FirEbony.TwilightSorrelBay(new byte[]{134, 121, 147, 146, 1, 2}), 0f, -height * 0.5f + 34f, width - 96f, 12f);CopperMallow=57369;break;case 80073:HeatherClover = AshSage(237,HeatherClover);CopperMallow=33750;break;case 33840:
        JayMeadowBlossom(ElmDawn,dot,sub,height,width,TidalJadeDaisy,caption,SorrelHavenUmber);
CopperMallow=30148;break;default:CopperMallow=0;break;case 55672:        if (ElmDawn)
        {
            TidalJadeDaisy = -16f;
        }
CopperMallow=33840;break;case 57369:        TealMarble.SavannaHemlock(RosewoodUmberMoss, AzureSummit.IrisElderwood(), accent, 6f);
CopperMallow=36755;break;case 54664:IvyBell=TealMarble.LotusCrimson(parent, name, centreX, centreY, width, height);CopperMallow=27890;break;case 45889:        ElmWillowBirch(AmberBaySpring,IvyBell,HistoryIndicate);
CopperMallow=70123;break;case 82549:TidalJadeDaisy=0f;CopperMallow=55672;break;case 30148:AmberBaySpring=MintCedar.MarshTeal(IvyBell);CopperMallow=30454;break;case 27890:SorrelHavenUmber=TealMarble.BasaltFernVine(IvyBell, AzureSummit.IrisElderwood(), TwilightOliveCove.HeartIceberg, BlossomOysterMyrtle.FlowerBatchWife,
                                           TwilightOliveCove.FolkBarley, BlossomOysterMyrtle.CookieSlateStall);CopperMallow=86779;break;case 33750:HeatherClover = VermilionTopaz(177,HeatherClover);CopperMallow=92375;break;case 70123:        return AmberBaySpring;
}}return default;    }

    public static TextMeshProUGUI RhodiumPeach(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, string text, float size, Color colour)
    {
HeatherClover = RidgePeridotOyster(76,HeatherClover);        RectTransform LichenDew = TealMarble.LagoonDuskVermilion(parent, name, offsetX, offsetDown, width, size * 2.4f);
        return TealMarble.SorrelMoss(LichenDew, Font(), text, size, colour);
    }
private static int BirchPeachIvory(int b,int a)
{
int BeechMagnolia = 68393;int DaisyWillowClove = default;while(BeechMagnolia!=0){switch(BeechMagnolia){case 87269:for (var PeonyHolly = 0; PeonyHolly < 4; PeonyHolly++) { DaisyWillowClove = ((DaisyWillowClove << 3) | (DaisyWillowClove >> 2)) ^ (b + PeonyHolly + 96); } BeechMagnolia=9450;break;case 9450:HeatherClover += DaisyWillowClove % 47; BeechMagnolia=41193;break;case 41193:return HeatherClover;
default:BeechMagnolia=0;break;case 68393:DaisyWillowClove=a;BeechMagnolia=87269;break;}}return default;}
    /// <summary>A progress rail. Returns the fill so the owner can keep driving it.</summary>
    public static Image IvySilver(Transform parent, string name, float centreX, float centreY,
                             float width, float height, float share, Color tint)
    {
global::UnityEngine.UI.Image MarshCoal = default;global::UnityEngine.RectTransform RidgeLindenThyme = default;int CrimsonEmberBreeze = 33417;while(CrimsonEmberBreeze!=0){switch(CrimsonEmberBreeze){case 24896:        TealMarble.DuneTidal(MarshCoal, share);
CrimsonEmberBreeze=6187;break;default:CrimsonEmberBreeze=0;break;case 6187:        return MarshCoal;
case 53948:RidgeLindenThyme=TealMarble.LotusCrimson(parent, name, centreX, centreY, width, height);CrimsonEmberBreeze=27875;break;case 33417:HeatherClover = CoralLotusHarbor(97,HeatherClover);CrimsonEmberBreeze=40469;break;case 27875:MarshCoal=TealMarble.BrookSeaside(RidgeLindenThyme, AzureSummit.IrisElderwood(), TwilightOliveCove.AlignmentStorefrontDwarf, tint, height * 0.5f, 5f);CrimsonEmberBreeze=24896;break;case 40469:HeatherClover = AshSage(244,HeatherClover);CrimsonEmberBreeze=53948;break;}}return default;    }

    // -- surfaces ---------------------------------------------------------------

    /// <summary>A sheet: the clay plate a block of content sits on. Returns the BODY.</summary>
    public static RectTransform CoralTwilightBasalt(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, float alpha)
    {
HeatherClover = FinchCairnPeony(240,HeatherClover);HeatherClover = RidgePeridotOyster(90,HeatherClover);HeatherClover = CoralLotusHarbor(123,HeatherClover);        TealMarble.MyrtleSummitFlax(parent, name + global::FirEbony.TwilightSorrelBay(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, AzureSummit.IrisElderwood(), BlossomOysterMyrtle.FlowerBatchWife);
        RectTransform SpruceShore = TealMarble.LotusCrimson(parent, name, centreX, centreY, width, height);
        RectTransform HemlockTidal = TealMarble.BasaltFernVine(SpruceShore, AzureSummit.IrisElderwood(), TwilightOliveCove.MarigoldGrove(TwilightOliveCove.HeartIceberg, alpha),
                                           BlossomOysterMyrtle.FlowerBatchWife, TwilightOliveCove.FolkBarley, 4f);
        TealMarble.BurrowVine(HemlockTidal, TwilightOliveCove.MarigoldGrove(TwilightOliveCove.ReboundSentryLoad, 0.85f), 16f);
        return HemlockTidal;
    }

    /// <summary>A chip laid out inside a card, measured from the card's centre.</summary>
    public static TextMeshProUGUI SpringQuartzJade(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, float height, string value, string label, Color tint)
    {
global::UnityEngine.RectTransform MarshAzure = default;global::UnityEngine.RectTransform LarchIris = default;global::TMPro.TextMeshProUGUI TidalDaisyPrairie = default;int BirchPeridot = 42320;global::UnityEngine.RectTransform RavineMaple = default;while(BirchPeridot!=0){switch(BirchPeridot){case 56829:        TealMarble.SavannaHemlock(MarshAzure, AzureSummit.IrisElderwood(), TwilightOliveCove.AlignmentStorefrontDwarf, BlossomOysterMyrtle.FinalIngotSku);
BirchPeridot=10456;break;case 49496:HeatherClover = FinchCairnPeony(195,HeatherClover);BirchPeridot=42254;break;case 93117:        TealMarble.SorrelMoss(LarchIris, Font(), label, BlossomOysterMyrtle.WreckTier, TwilightOliveCove.AdvanceQuarry);
BirchPeridot=20273;break;case 10456:RavineMaple=TealMarble.LagoonDuskVermilion(MarshAzure, global::FirEbony.TwilightSorrelBay(new byte[]{145, 123, 156, 130, 10}), 0f, -height * 0.12f, width - 24f, height * 0.46f);BirchPeridot=65118;break;case 44215:LarchIris=TealMarble.LagoonDuskVermilion(MarshAzure, global::FirEbony.TwilightSorrelBay(new byte[]{139, 123, 146, 146, 3}), 0f, height * 0.3f, width - 20f, height * 0.26f);BirchPeridot=93117;break;default:BirchPeridot=0;break;case 42320:HeatherClover = FinchCairnPeony(17,HeatherClover);BirchPeridot=49496;break;case 65118:TidalDaisyPrairie=TealMarble.SorrelMoss(RavineMaple, Font(), value, BlossomOysterMyrtle.SeerOutlawRobin, tint);BirchPeridot=44215;break;case 42254:MarshAzure=TealMarble.LagoonDuskVermilion(parent, name, offsetX, offsetDown, width, height);BirchPeridot=56829;break;case 20273:        return TidalDaisyPrairie;
}}return default;    }

    // -- screens ---------------------------------------------------------------

    /// <summary>The backdrop plus wash every screen opens on. The wash is what makes the
    /// brand card, the hub and the tray read as three different frames even though two of
    /// them share one picture of the same garden.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
global::UnityEngine.RectTransform FirDew = default;global::UnityEngine.RectTransform SorrelFinch = default;int LindenAspen = 57525;while(LindenAspen!=0){switch(LindenAspen){case 17680:        TealMarble.SavannaHolly(FirDew, backdrop, Color.white);
LindenAspen=34584;break;case 57525:HeatherClover = VermilionTopaz(70,HeatherClover);LindenAspen=7773;break;case 95114:FirDew=TealMarble.WalnutSilver(parent, global::FirEbony.TwilightSorrelBay(new byte[]{133, 123, 147, 156, 11, 4, 151, 59}), 0f);LindenAspen=17680;break;case 34584:SorrelFinch=TealMarble.WalnutSilver(parent, global::FirEbony.TwilightSorrelBay(new byte[]{144, 123, 131, 159}), 0f);LindenAspen=54977;break;case 7773:HeatherClover = RidgePeridotOyster(120,HeatherClover);LindenAspen=72931;break;case 8632:        return TealMarble.ForestRhodiumSummit(parent);
case 54977:        TealMarble.BayBreeze(SorrelFinch, wash);
LindenAspen=8632;break;default:LindenAspen=0;break;case 72931:HeatherClover = AshSage(28,HeatherClover);LindenAspen=95114;break;}}return default;    }

    /// <summary>The dim behind a modal card, with a catcher registered on the card layer so
    /// a stray tap outside the card reaches nothing underneath. It has no handler of its
    /// own: a mis-tap does nothing rather than closing the card by accident.</summary>
    public static RectTransform WillowWillowHaven(Transform parent)
    {
int CopperOak = 13417;global::UnityEngine.UI.Button RidgePeonyJuniper = default;global::UnityEngine.RectTransform VinePrairie = default;while(CopperOak!=0){switch(CopperOak){case 55677:RidgePeonyJuniper=MintCedar.MarshTeal(VinePrairie);CopperOak=92604;break;case 89911:        ElmWillowBirch(RidgePeonyJuniper,VinePrairie,BaileyPuppet);
CopperOak=44830;break;case 92604:        RidgePeonyJuniper.onClick.AddListener(() => SpireTopaz());
CopperOak=89911;break;case 40879:        TealMarble.BayBreeze(VinePrairie, TwilightOliveCove.MarigoldGrove(TwilightOliveCove.FrigateMask, 0.62f));
CopperOak=55677;break;default:CopperOak=0;break;case 44830:        return TealMarble.ForestRhodiumSummit(parent);
case 13417:HeatherClover = FinchCairnPeony(83,HeatherClover);CopperOak=54071;break;case 54071:VinePrairie=TealMarble.WalnutSilver(parent, global::FirEbony.TwilightSorrelBay(new byte[]{148, 121, 130, 158, 2}), 0f);CopperOak=40879;break;}}return default;    }

    // -- the tab rail -----------------------------------------------------------

    /// <summary>
    /// The rail along the foot of every meta sheet. Four tabs, so the map, the recipe book,
    /// the garden and the rules are each one press from each other as well as from the hub -
    /// which is what stops a review album from being the same hub frame four times. The tab
    /// for the sheet you are already on is lit and has no handler.
    /// </summary>
    public static void ShalePlumLichen(Transform parent, int active, System.Action onMap,
                               System.Action onRecipes, System.Action onGarden, System.Action onRules)
    {
int CanyonSeaside = 93380;while(CanyonSeaside!=0){switch(CanyonSeaside){default:CanyonSeaside=0;break;case 93380:HeatherClover = CoralLotusHarbor(168,HeatherClover);CanyonSeaside=46147;break;case 43925:        MossTeal(parent,BlossomOysterMyrtle.JumpConcernCheckpoint,onGarden,2,active);
CanyonSeaside=65679;break;case 73308:HeatherClover = FinchCairnPeony(79,HeatherClover);CanyonSeaside=2198;break;case 46147:HeatherClover = AshSage(146,HeatherClover);CanyonSeaside=73308;break;case 65679:        MossTeal(parent,BlossomOysterMyrtle.TenetPositionalMilk,onRules,3,active);
CanyonSeaside=0;break;case 2198:        CrimsonSnow(parent,onMap,active,onRecipes);
CanyonSeaside=43925;break;}}    }
    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public static int HistoryIndicate{ get; } = 0;

    public static int BaileyPuppet{ get; } = 10;

    public static void VellumLagoonAsh(Transform parent, string name, float offsetX, float offsetDown,
                                    float size, float step, int earned)
    {
int HeatherForestAspen = 61749;while(HeatherForestAspen!=0){switch(HeatherForestAspen){case 95897:        for (int ThymeSapphireRidge = 0; ThymeSapphireRidge < 3; ThymeSapphireRidge++)
        {
            Color CairnAutumnHolly = TwilightOliveCove.PeregrinePurple;
            if (ThymeSapphireRidge < earned)
            {
                CairnAutumnHolly = TwilightOliveCove.WispExamplePlanet;
            }

            RectTransform MagnoliaLilac = TealMarble.LagoonDuskVermilion(parent, name + ThymeSapphireRidge.ToString(), offsetX + (ThymeSapphireRidge - 1) * step, offsetDown, size, size);
            TealMarble.SavannaHemlock(MagnoliaLilac, AzureSummit.IrisElderwood(), CairnAutumnHolly, size * 0.22f);
            RectTransform SpringQuartz = TealMarble.LagoonDuskVermilion(parent, name + ThymeSapphireRidge.ToString() + global::FirEbony.TwilightSorrelBay(new byte[]{147, 115, 156, 131}), offsetX + (ThymeSapphireRidge - 1) * step,
                                             offsetDown, size * 0.78f, size * 0.78f);
            SpringQuartz.localRotation = Quaternion.Euler(0f, 0f, 45f);
            TealMarble.SavannaHemlock(SpringQuartz, AzureSummit.IrisElderwood(), CairnAutumnHolly, size * 0.18f);
        }
HeatherForestAspen=0;break;default:HeatherForestAspen=0;break;case 89973:HeatherClover = AshSage(36,HeatherClover);HeatherForestAspen=95897;break;case 61749:HeatherClover = RidgePeridotOyster(241,HeatherClover);HeatherForestAspen=95805;break;case 95805:HeatherClover = RidgePeridotOyster(244,HeatherClover);HeatherForestAspen=89973;break;}}    }
private static int VermilionTopaz(int b,int a)
{
var BlueButterJuniper = (a + 23) ^ (b - 10); var ThymeThicket = (BlueButterJuniper << 2) ^ (BlueButterJuniper >> 1); HeatherClover += ThymeThicket & 65535; return HeatherClover ^ BlueButterJuniper;
}
    /// <summary>A pale pill behind a line of text, so a hint laid over a picture still
    /// reads. The caption is a LATER sibling than the plate, so it draws on top.</summary>
    public static TextMeshProUGUI GladeLagoonElderwood(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string text, float size, Color colour)
    {
global::UnityEngine.RectTransform MapleSorrel = default;int SkyPlumAspen = 91424;while(SkyPlumAspen!=0){switch(SkyPlumAspen){case 4538:        return TealMarble.BrambleHolly(MapleSorrel, Font(), text, size, colour, width - 44f, height - 22f);
case 93481:        TealMarble.SavannaHemlock(MapleSorrel, AzureSummit.IrisElderwood(), TwilightOliveCove.MarigoldGrove(TwilightOliveCove.CrustTrinketslot, 0.95f), height * 0.5f);
SkyPlumAspen=4538;break;default:SkyPlumAspen=0;break;case 20211:HeatherClover = FinchCairnPeony(159,HeatherClover);SkyPlumAspen=34352;break;case 58816:HeatherClover = VermilionTopaz(224,HeatherClover);SkyPlumAspen=20211;break;case 91424:HeatherClover = CoralLotusHarbor(232,HeatherClover);SkyPlumAspen=58816;break;case 34352:MapleSorrel=TealMarble.LotusCrimson(parent, name, centreX, centreY, width, height);SkyPlumAspen=93481;break;}}return default;    }


    private static TMP_FontAsset Font()
    {
int SunsetHickoryPeony = 64541;global::AspenBoulder OakDaisyLaurel = default;while(SunsetHickoryPeony!=0){switch(SunsetHickoryPeony){default:SunsetHickoryPeony=0;break;case 12727:
        return OakDaisyLaurel.MidfielderPrettyCavern;
case 98059:HeatherClover = VermilionTopaz(19,HeatherClover);SunsetHickoryPeony=16621;break;case 32157:        if (OakDaisyLaurel == null)
        {
            return null;
        }
SunsetHickoryPeony=12727;break;case 64541:HeatherClover = VermilionTopaz(75,HeatherClover);SunsetHickoryPeony=98643;break;case 98643:HeatherClover = VermilionTopaz(27,HeatherClover);SunsetHickoryPeony=98059;break;case 16621:OakDaisyLaurel=AspenBoulder.PerhapsYarn;SunsetHickoryPeony=32157;break;}}return default;    }
private static void CrimsonSnow(global::UnityEngine.Transform parent,global::System.Action onMap,int active,global::System.Action onRecipes)
{
global::UnityEngine.RectTransform EmeraldFrost = default;int RapidEmberUmber = 46832;while(RapidEmberUmber!=0){switch(RapidEmberUmber){case 82624:    TealMarble.SavannaHemlock(EmeraldFrost, AzureSummit.IrisElderwood(), TwilightOliveCove.MarigoldGrove(TwilightOliveCove.CrustTrinketslot, 0.96f), 2f);
RapidEmberUmber=41705;break;case 88236:    MossTeal(parent,BlossomOysterMyrtle.CricketDrink,onRecipes,1,active);
RapidEmberUmber=0;break;case 41705:    MossTeal(parent,BlossomOysterMyrtle.GuestWhipCaptain,onMap,0,active);
RapidEmberUmber=88236;break;case 46832:EmeraldFrost=TealMarble.LotusCrimson(parent, global::FirEbony.TwilightSorrelBay(new byte[] { 149, 123, 153, 155, 63, 26, 153, 63, 42 }), BlossomOysterMyrtle.IdentCookieFinish, BlossomOysterMyrtle.StableDragonfireAilment, BlossomOysterMyrtle.SqueezeBoomShard, BlossomOysterMyrtle.CoachAdobe+ 44f);RapidEmberUmber=82624;break;default:RapidEmberUmber=0;break;}}}private static int CoralLotusHarbor(int b,int a)
{
var MapleMossLaurel = (a > b ? a - b : b - a) + 29; HeatherClover = (HeatherClover ^ MapleMossLaurel) + (b & 55); return HeatherClover;
}
    public static Image CloveRhodiumRidge(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, float share, Color tint)
    {
HeatherClover = AshSage(185,HeatherClover);HeatherClover = VermilionTopaz(126,HeatherClover);        RectTransform DuneKestrelMint = TealMarble.LagoonDuskVermilion(parent, name, offsetX, offsetDown, width, height);
        Image QuartzSilverCanyon = TealMarble.BrookSeaside(DuneKestrelMint, AzureSummit.IrisElderwood(), TwilightOliveCove.AlignmentStorefrontDwarf, tint, height * 0.5f, 5f);
        TealMarble.DuneTidal(QuartzSilverCanyon, share);
        return QuartzSilverCanyon;
    }
private static void JayMeadowBlossom(bool twoLines,bool dot,string sub,float height,float width,float captionDrop,string caption,global::UnityEngine.RectTransform body)
{
    RectTransform SpireTrellis = TealMarble.LagoonDuskVermilion(body, global::FirEbony.TwilightSorrelBay(new byte[] { 147, 115, 132, 155, 10 }), 0f, captionDrop, width - 60f, height * 0.34f);
    TealMarble.SorrelMoss(SpireTrellis, Font(), caption, BlossomOysterMyrtle.EducateBorder, TwilightOliveCove.SomeoneWild);
    if (twoLines)
    {
global::UnityEngine.RectTransform JasmineSpruceSapphire = default;int GrovePlum = 9293;while(GrovePlum!=0){switch(GrovePlum){case 9293:JasmineSpruceSapphire=TealMarble.LagoonDuskVermilion(body, global::FirEbony.TwilightSorrelBay(new byte[] { 148, 111, 146 }), 0f, height * 0.24f, width - 60f, height * 0.24f);GrovePlum=18762;break;default:GrovePlum=0;break;case 18762:        TealMarble.SorrelMoss(JasmineSpruceSapphire, Font(), sub, BlossomOysterMyrtle.WreckTier, TwilightOliveCove.AdvanceQuarry);
GrovePlum=0;break;}}    }

    if (dot)
    {
int NettleOrchard = 81075;global::UnityEngine.RectTransform BarkFlax = default;while(NettleOrchard!=0){switch(NettleOrchard){case 81075:BarkFlax=TealMarble.LagoonDuskVermilion(body, global::FirEbony.TwilightSorrelBay(new byte[] { 131, 117, 132 }), width * 0.5f - 46f, -height * 0.5f + 48f, 30f, 30f);NettleOrchard=72740;break;case 72740:        TealMarble.SavannaHemlock(BarkFlax, AzureSummit.IrisElderwood(), TwilightOliveCove.InstructElk, 15f);
NettleOrchard=0;break;default:NettleOrchard=0;break;}}    }
}
    private static void SpireTopaz()
    {
int SorrelBark = 14552;while(SorrelBark!=0){switch(SorrelBark){default:SorrelBark=0;break;case 18954:HeatherClover = AshSage(70,HeatherClover);SorrelBark=0;break;case 14552:HeatherClover = AshSage(140,HeatherClover);SorrelBark=18954;break;}}    }
private static void CrimsonGladeTeal(float tabletHeight,float captionDrop,string caption,float width,global::UnityEngine.RectTransform rect)
{
global::UnityEngine.RectTransform SeasideSage = default;int CardinalElderwoodShore = 31660;while(CardinalElderwoodShore!=0){switch(CardinalElderwoodShore){case 31660:SeasideSage=TealMarble.LagoonDuskVermilion(rect, global::FirEbony.TwilightSorrelBay(new byte[] { 147, 123, 146, 155, 10, 2 }), 0f, captionDrop, width - 110f, tabletHeight);CardinalElderwoodShore=41367;break;case 99388:    TealMarble.BrambleHolly(SeasideSage, Font(), caption, BlossomOysterMyrtle.HopeSundial, TwilightOliveCove.TwinKeeper, width - 150f, tabletHeight - 22f);
CardinalElderwoodShore=0;break;case 41367:    TealMarble.SavannaHemlock(SeasideSage, AzureSummit.IrisElderwood(), TwilightOliveCove.CrustTrinketslot, BlossomOysterMyrtle.FinalIngotSku);
CardinalElderwoodShore=99388;break;default:CardinalElderwoodShore=0;break;}}}private static int FinchCairnPeony(int b,int a)
{
int OpalLichenHolly = 90925;int HollySunset = default;int StoneTopaz = default;while(OpalLichenHolly!=0){switch(OpalLichenHolly){case 20638:StoneTopaz=HollySunset * 33;OpalLichenHolly=5184;break;case 60578:return StoneTopaz ^ HeatherClover;
case 90925:HollySunset=(a ^ b) & 65535;OpalLichenHolly=20638;break;case 5184:HeatherClover = (HeatherClover ^ StoneTopaz) + 18; OpalLichenHolly=60578;break;default:OpalLichenHolly=0;break;}}return default;}
    private static void MossTeal(Transform parent,string caption,System.Action action,int index,int active)
    {
HeatherClover = FinchCairnPeony(125,HeatherClover);HeatherClover = BirchPeachIvory(163,HeatherClover);        float StoneKestrel = BlossomOysterMyrtle.RapidWillowMeadow(index);
        if (index == active)
        {
            RectTransform JayDew = TealMarble.LotusCrimson(parent, global::FirEbony.TwilightSorrelBay(new byte[]{147, 123, 146}) + index.ToString(), StoneKestrel, BlossomOysterMyrtle.StableDragonfireAilment,
                                          BlossomOysterMyrtle.RoverPayment, BlossomOysterMyrtle.CoachAdobe);
            TealMarble.BasaltFernVine(JayDew, AzureSummit.IrisElderwood(), TwilightOliveCove.ReboundSentryLoad, BlossomOysterMyrtle.MusterCodicil, TwilightOliveCove.InstructElk, 5f);
            TealMarble.BrambleHolly(JayDew, Font(), caption, BlossomOysterMyrtle.WreckTier, TwilightOliveCove.TendonSemiautoFalconer,
                          BlossomOysterMyrtle.RoverPayment- 28f, BlossomOysterMyrtle.CoachAdobe- 34f);
            return;
        }

        CharcoalMallowCherry(parent, global::FirEbony.TwilightSorrelBay(new byte[]{147, 123, 146}) + index.ToString(), StoneKestrel, BlossomOysterMyrtle.StableDragonfireAilment,
            BlossomOysterMyrtle.RoverPayment, BlossomOysterMyrtle.CoachAdobe, caption,
            TwilightOliveCove.CrustTrinketslot, TwilightOliveCove.SomeoneWild, HistoryIndicate, action);
    }

    /// <summary>The sheet header plus its own way back to the hub, which every meta screen
    /// needs and none of them may be without.</summary>
    public static void HemlockVine(Transform parent, string title, System.Action onBack)
    {
HeatherClover = BirchPeachIvory(103,HeatherClover);HeatherClover = RidgePeridotOyster(36,HeatherClover);        StoneRhodiumAzure(parent, title);
        CharcoalMallowCherry(parent, global::FirEbony.TwilightSorrelBay(new byte[]{133, 123, 147, 156, 36, 19, 129}), BlossomOysterMyrtle.DialogueboxProcess, BlossomOysterMyrtle.ShoreStipend,
            BlossomOysterMyrtle.MeadowLuckyDrum, BlossomOysterMyrtle.RunekeeperPodWest, BlossomOysterMyrtle.WillowBrotherEase,
            TwilightOliveCove.ReboundSentryLoad, TwilightOliveCove.SomeoneWild, HistoryIndicate, onBack);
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
    public static Button CoalSunset(Transform parent, string name, float centreX, float centreY,
                              float width, float height, string caption, string sub,
                              Color face, int layer, System.Action action)
    {
bool ElderwoodSlate = default;float DuneCrimsonTidal = default;global::AspenBoulder SableMarble = default;float VermilionCharcoalHemlock = default;int MarigoldLindenFlax = 54952;global::UnityEngine.RectTransform GladeIvory = default;global::UnityEngine.UI.Button FrostRidgeKestrel = default;global::UnityEngine.RectTransform OrchardDaisy = default;while(MarigoldLindenFlax!=0){switch(MarigoldLindenFlax){case 30211:        FrostRidgeKestrel.onClick.AddListener(() => action());
MarigoldLindenFlax=60933;break;case 73529:        TealMarble.BurrowVine(GladeIvory, TwilightOliveCove.MarigoldGrove(Color.white, 0.5f), 18f);
MarigoldLindenFlax=32284;break;case 29569:FrostRidgeKestrel=MintCedar.MarshTeal(GladeIvory);MarigoldLindenFlax=30211;break;case 95472:        if (ElderwoodSlate)
        {
            VermilionCharcoalHemlock = height * 0.4f;
            DuneCrimsonTidal = -height * 0.1f;
        }
MarigoldLindenFlax=73276;break;case 67352:GladeIvory=TealMarble.LotusCrimson(parent, name, centreX, centreY, width, height);MarigoldLindenFlax=74353;break;case 31158:SableMarble=AspenBoulder.PerhapsYarn;MarigoldLindenFlax=11200;break;case 32284:ElderwoodSlate=sub.Length > 0;MarigoldLindenFlax=50952;break;case 26211:DuneCrimsonTidal=0f;MarigoldLindenFlax=95472;break;case 74353:        TealMarble.SavannaHemlock(GladeIvory, AzureSummit.IrisElderwood(), face, BlossomOysterMyrtle.MusterCodicil);
MarigoldLindenFlax=63800;break;case 11832:        TealMarble.DeltaGarnet(OrchardDaisy, SableMarble == null ? null : SableMarble.HazardStoryline, TwilightOliveCove.MarigoldGrove(Color.white, 0.4f));
MarigoldLindenFlax=73529;break;default:MarigoldLindenFlax=0;break;case 54952:HeatherClover = BirchPeachIvory(155,HeatherClover);MarigoldLindenFlax=31158;break;case 60933:        ElmWillowBirch(FrostRidgeKestrel,GladeIvory,layer);
MarigoldLindenFlax=67141;break;case 21859:        if (ElderwoodSlate)
        {
            RectTransform DuneJayLavender = TealMarble.LagoonDuskVermilion(GladeIvory, global::FirEbony.TwilightSorrelBay(new byte[]{148, 111, 146}), 0f, height * 0.28f, width - 150f, 64f);
            TealMarble.SavannaHemlock(DuneJayLavender, AzureSummit.IrisElderwood(), TwilightOliveCove.MarigoldGrove(TwilightOliveCove.CrustTrinketslot, 0.92f), 26f);
            TealMarble.BrambleHolly(DuneJayLavender, Font(), sub, BlossomOysterMyrtle.EmergeTexture, TwilightOliveCove.AdvanceQuarry, width - 190f, 50f);
        }
MarigoldLindenFlax=29569;break;case 50952:VermilionCharcoalHemlock=height * 0.46f;MarigoldLindenFlax=26211;break;case 11200:        TealMarble.MyrtleSummitFlax(parent, name + global::FirEbony.TwilightSorrelBay(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, AzureSummit.IrisElderwood(), BlossomOysterMyrtle.MusterCodicil);
MarigoldLindenFlax=67352;break;case 67141:        return FrostRidgeKestrel;
case 63800:OrchardDaisy=TealMarble.LagoonDuskVermilion(GladeIvory, global::FirEbony.TwilightSorrelBay(new byte[]{129, 123, 147, 146}), 0f, 0f, width, height);MarigoldLindenFlax=11832;break;case 73276:
        CrimsonGladeTeal(VermilionCharcoalHemlock,DuneCrimsonTidal,caption,width,GladeIvory);
MarigoldLindenFlax=21859;break;}}return default;    }

    /// <summary>A key placed relative to the CENTRE of its parent - what a key living
    /// inside a card needs, because a card body is a stretched rect whose top-left corner
    /// is not where anything is measured from.</summary>
    public static Button LagoonElm(Transform parent, string name, float offsetX, float offsetDown,
                                  float width, float height, string caption, Color face, Color ink,
                                  int layer, System.Action action)
    {
global::UnityEngine.RectTransform CoveBeech = default;global::UnityEngine.UI.Button HeatherLilac = default;int JayHoney = 46382;while(JayHoney!=0){switch(JayHoney){case 93628:CoveBeech=TealMarble.LagoonDuskVermilion(parent, name, offsetX, offsetDown, width, height);JayHoney=97503;break;case 38003:        HeatherLilac.onClick.AddListener(() => action());
JayHoney=64390;break;case 11349:        TealMarble.LaurelMint(parent, name + global::FirEbony.TwilightSorrelBay(new byte[]{148, 114, 145, 147, 0, 1}), offsetX, offsetDown, width, height, AzureSummit.IrisElderwood(), BlossomOysterMyrtle.MusterCodicil);
JayHoney=93628;break;case 64390:        ElmWillowBirch(HeatherLilac,CoveBeech,layer);
JayHoney=33105;break;case 97503:        TealMarble.BasaltFernVine(CoveBeech, AzureSummit.IrisElderwood(), face, BlossomOysterMyrtle.MusterCodicil, TwilightOliveCove.FolkBarley, 4f);
JayHoney=12426;break;case 12426:        TealMarble.BurrowVine(CoveBeech, TwilightOliveCove.MarigoldGrove(Color.white, 0.55f), 12f);
JayHoney=83185;break;case 46382:HeatherClover = AshSage(242,HeatherClover);JayHoney=26830;break;default:JayHoney=0;break;case 61925:HeatherLilac=MintCedar.MarshTeal(CoveBeech);JayHoney=38003;break;case 26830:HeatherClover = FinchCairnPeony(192,HeatherClover);JayHoney=11349;break;case 33105:        return HeatherLilac;
case 83185:        TealMarble.BrambleHolly(CoveBeech, Font(), caption, BlossomOysterMyrtle.EducateBorder, ink, width - 40f, height - 32f);
JayHoney=61925;break;}}return default;    }

    /// <summary>A key wearing the drawn round face with a glyph on it: the two navigation
    /// pills of the board header. The glyph IS the meaning, so a word underneath says it as
    /// well and the review walker has something to read.</summary>
    public static Button CypressUmber(Transform parent, string name, float centreX, float centreY,
                                  float width, float height, Sprite glyph, string caption,
                                  int layer, System.Action action)
    {
global::UnityEngine.RectTransform JayOpalOpal = default;global::UnityEngine.RectTransform SavannaWalnutValley = default;global::UnityEngine.UI.Button BreezeMintJay = default;global::UnityEngine.RectTransform IrisGladeMarble = default;global::UnityEngine.RectTransform QuartzZinniaBasalt = default;int AspenElm = 58482;global::AspenBoulder SummitThyme = default;while(AspenElm!=0){switch(AspenElm){case 12134:        ElmWillowBirch(BreezeMintJay,SavannaWalnutValley,layer);
AspenElm=40581;break;case 45229:        TealMarble.SorrelMoss(IrisGladeMarble, Font(), caption, BlossomOysterMyrtle.WreckTier, TwilightOliveCove.AdvanceQuarry);
AspenElm=3706;break;case 88391:        TealMarble.VinePalmElderwood(JayOpalOpal, glyph, Color.white);
AspenElm=73375;break;case 59553:        TealMarble.VinePalmElderwood(QuartzZinniaBasalt, SummitThyme == null ? null : SummitThyme.DismissFurther, TwilightOliveCove.MarigoldGrove(Color.white, 0.85f));
AspenElm=85966;break;case 85966:JayOpalOpal=TealMarble.LagoonDuskVermilion(SavannaWalnutValley, global::FirEbony.TwilightSorrelBay(new byte[]{128, 118, 137, 135, 7}), 0f, -height * 0.1f, height * 0.44f, height * 0.44f);AspenElm=88391;break;case 73375:IrisGladeMarble=TealMarble.LagoonDuskVermilion(SavannaWalnutValley, global::FirEbony.TwilightSorrelBay(new byte[]{144, 117, 130, 147}), 0f, height * 0.3f, width - 20f, height * 0.26f);AspenElm=45229;break;case 25595:SummitThyme=AspenBoulder.PerhapsYarn;AspenElm=7853;break;case 36393:SavannaWalnutValley=TealMarble.LotusCrimson(parent, name, centreX, centreY, width, height);AspenElm=16652;break;case 20438:QuartzZinniaBasalt=TealMarble.LagoonDuskVermilion(SavannaWalnutValley, global::FirEbony.TwilightSorrelBay(new byte[]{131, 115, 131, 148}), 0f, 0f, width - 18f, height - 18f);AspenElm=59553;break;case 58482:HeatherClover = FinchCairnPeony(157,HeatherClover);AspenElm=29747;break;case 7853:        TealMarble.MyrtleSummitFlax(parent, name + global::FirEbony.TwilightSorrelBay(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, AzureSummit.IrisElderwood(), BlossomOysterMyrtle.MusterCodicil);
AspenElm=36393;break;case 47737:        BreezeMintJay.onClick.AddListener(() => action());
AspenElm=12134;break;case 3706:BreezeMintJay=MintCedar.MarshTeal(SavannaWalnutValley);AspenElm=47737;break;case 40581:        return BreezeMintJay;
case 29747:HeatherClover = FinchCairnPeony(98,HeatherClover);AspenElm=25595;break;case 16652:        TealMarble.BasaltFernVine(SavannaWalnutValley, AzureSummit.IrisElderwood(), TwilightOliveCove.ReboundSentryLoad, BlossomOysterMyrtle.MusterCodicil, TwilightOliveCove.FolkBarley, BlossomOysterMyrtle.CookieSlateStall);
AspenElm=20438;break;default:AspenElm=0;break;}}return default;    }

    /// <summary>A secondary key cut from the engine plate: the shape every route, footer
    /// and in-card control uses. Its face is already pale, so the caption sits straight on
    /// it.</summary>
    public static Button CharcoalMallowCherry(Transform parent, string name, float centreX, float centreY,
                             float width, float height, string caption, Color face, Color ink,
                             int layer, System.Action action)
    {
HeatherClover = FinchCairnPeony(243,HeatherClover);        TealMarble.MyrtleSummitFlax(parent, name + global::FirEbony.TwilightSorrelBay(new byte[]{148, 114, 145, 147, 0, 1}), centreX, centreY, width, height, AzureSummit.IrisElderwood(), BlossomOysterMyrtle.MusterCodicil);
        RectTransform PeonyIvySky = TealMarble.LotusCrimson(parent, name, centreX, centreY, width, height);
        TealMarble.BasaltFernVine(PeonyIvySky, AzureSummit.IrisElderwood(), face, BlossomOysterMyrtle.MusterCodicil, TwilightOliveCove.FolkBarley, BlossomOysterMyrtle.CookieSlateStall);
        TealMarble.BurrowVine(PeonyIvySky, TwilightOliveCove.MarigoldGrove(Color.white, 0.55f), 14f);
        TealMarble.BrambleHolly(PeonyIvySky, Font(), caption, BlossomOysterMyrtle.EducateBorder, ink, width - 44f, height - 36f);
        Button BellHollyRavine = MintCedar.MarshTeal(PeonyIvySky);
        BellHollyRavine.onClick.AddListener(() => action());
        ElmWillowBirch(BellHollyRavine,PeonyIvySky,layer);
        return BellHollyRavine;
    }

    /// <summary>A row of up to three stars, lit for the ones earned and pale for the rest,
    /// so a card says the result at a glance and in the same shape everywhere.</summary>
    public static void MyrtleVineDelta(Transform parent, string name, float centreX, float centreY,
                               float size, float step, int earned)
    {
int ElderwoodBlossomFlax = 2207;while(ElderwoodBlossomFlax!=0){switch(ElderwoodBlossomFlax){case 15805:        for (int OrchardBrookWillow = 0; OrchardBrookWillow < 3; OrchardBrookWillow++)
        {
            Color PineMoss = TwilightOliveCove.PeregrinePurple;
            if (OrchardBrookWillow < earned)
            {
                PineMoss = TwilightOliveCove.WispExamplePlanet;
            }

            TealMarble.NightshadeSaltVermilion(parent, name + OrchardBrookWillow.ToString(), centreX + (OrchardBrookWillow - 1) * step, centreY, size, AzureSummit.IrisElderwood(), PineMoss);
        }
ElderwoodBlossomFlax=0;break;default:ElderwoodBlossomFlax=0;break;case 2207:HeatherClover = BirchPeachIvory(185,HeatherClover);ElderwoodBlossomFlax=46560;break;case 46560:HeatherClover = FinchCairnPeony(130,HeatherClover);ElderwoodBlossomFlax=15805;break;}}    }

    /// <summary>A caption with nothing under it, centred where the content would have been.
    /// Every list in this app that can come back empty says so in its own words rather than
    /// leaving a blank sheet.</summary>
    public static void CedarLagoon(Transform parent, float centreY, string message)
    {
int MarblePalm = 9092;global::UnityEngine.RectTransform TundraOysterSapphire = default;while(MarblePalm!=0){switch(MarblePalm){case 36989:        TealMarble.BrambleHolly(TundraOysterSapphire, Font(), message, BlossomOysterMyrtle.EmergeTexture, TwilightOliveCove.AdvanceQuarry, 840f, 170f);
MarblePalm=0;break;case 49788:TundraOysterSapphire=TealMarble.LotusCrimson(parent, global::FirEbony.TwilightSorrelBay(new byte[]{130, 119, 128, 131, 22}), BlossomOysterMyrtle.IdentCookieFinish, centreY, 900f, 200f);MarblePalm=70325;break;case 9092:HeatherClover = VermilionTopaz(63,HeatherClover);MarblePalm=49788;break;default:MarblePalm=0;break;case 70325:        TealMarble.SavannaHemlock(TundraOysterSapphire, AzureSummit.IrisElderwood(), TwilightOliveCove.MarigoldGrove(TwilightOliveCove.CrustTrinketslot, 0.95f), BlossomOysterMyrtle.OutlawShawl);
MarblePalm=36989;break;}}    }
private static int RidgePeridotOyster(int b,int a)
{
var LaurelIris = ((a ^ 18) << 1) ^ b; var MidnightSky = ((b ^ 35) >> 1) ^ a; HeatherClover = HeatherClover + LaurelIris - MidnightSky; return HeatherClover ^ LaurelIris;
}
    private static void ElmWillowBirch(Button button,RectTransform rect,int layer)
    {
HeatherClover = AshSage(184,HeatherClover);HeatherClover = CoralLotusHarbor(7,HeatherClover);        TealCharcoal LilacMarbleObsidian = TealCharcoal.BlazestoneMeshShaft;
        if (LilacMarbleObsidian == null)
        {
            return;
        }

        LilacMarbleObsidian.Register(rect, button, layer);
    }
}
