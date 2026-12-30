using UnityEngine;

/// <summary>
/// The puzzle map: four garden locations, three stages each, and what it costs to open the
/// next one.
///
/// A node is a KEY only when it can really be played. A stage waiting on the one before it,
/// or on a star count the garden has not reached, is a drained plate with no handler at all
/// - a state read-out rather than a control that answers nothing when it is pressed. The
/// requirement is written on it, so a locked node says what to do about it.
/// </summary>
public sealed class EarringReduceByline : MonoBehaviour
{
private static int RhodiumClover;
    private void BuildShell()
    {
RhodiumClover = SpireDune(4,RhodiumClover);RhodiumClover = FlintIvory(146,RhodiumClover);        this.Release();
        GlimpseGuild.Clear(this.transform);
        RectTransform BayTealBark = this.transform as RectTransform;
        CultEntire OysterCairn = CultEntire.PerhapsYarn;
        if (OysterCairn == null || BayTealBark == null)
        {
            return;
        }

        TribeFifty.EnsureReady();
        RectTransform IrisOliveTrellis = ClickCharterAqueduct.Screen(BayTealBark, OysterCairn.JockeyDraw,
                                                PurposeStatusbar.WithAlpha(PurposeStatusbar.CandyArchiveFlow, 0.44f));
        ClickCharterAqueduct.SheetHead(IrisOliveTrellis, HelmImp.GuestWhipCaptain, () => this.OnMenu());
        for (int LagoonOysterBark = 0; LagoonOysterBark < EngageProgress.BeadChange; LagoonOysterBark++)
        {
            this.BuildBand(LagoonOysterBark,IrisOliveTrellis);
        }

        ClickCharterAqueduct.TabRail(IrisOliveTrellis, 0, () => this.OnMap(), () => this.OnRecipes(),
                           () => this.OnGarden(), () => this.OnRules());
    }

    private void OnEnable()
    {
RhodiumClover = LumenBasinBirch(194,RhodiumClover);RhodiumClover = FlintIvory(231,RhodiumClover);        this.BuildShell();
        {int FinchSableLotus = 61696;while(FinchSableLotus!=0){switch(FinchSableLotus){default:FinchSableLotus=0;break;case 16121:        this.StartCoroutine(GlimpseGuild.SlideIn(this.transform as RectTransform,
                                          GlimpseGuild.Group(this.gameObject), 36f, HelmImp.StockZealotInspire));
FinchSableLotus=0;break;case 61696:RhodiumClover = FlintIvory(178,RhodiumClover);FinchSableLotus=16121;break;}}}
    }

    private void OnRecipes()
    {
int HoneyBoulder = 45075;global::DazeFasttravelGilded QuartzBrambleHemlock = default;while(HoneyBoulder!=0){switch(HoneyBoulder){case 45075:RhodiumClover = SpireDune(115,RhodiumClover);HoneyBoulder=33498;break;case 33498:QuartzBrambleHemlock=DazeFasttravelGilded.BartenderSword;HoneyBoulder=71992;break;case 71992:        if (QuartzBrambleHemlock != null)
        {
            QuartzBrambleHemlock.OpenRecipes();
        }
HoneyBoulder=0;break;default:HoneyBoulder=0;break;}}    }

    private void OnStage(int stage)
    {
RhodiumClover = FlintIvory(79,RhodiumClover);        DazeFasttravelGilded SaltShale = DazeFasttravelGilded.BartenderSword;
        if (SaltShale != null)
        {
            SaltShale.OpenGame(stage);
        }
    }
    private static float RolequeueViewport{ get; } = 445f;

    private void BuildBand(int garden,RectTransform frame)
    {
float AutumnPalmAspen = default;bool BayBirch = default;int MidnightOlive = 20254;int CherryEvergreenNettle = default;while(MidnightOlive!=0){switch(MidnightOlive){case 37787:
        ClickCharterAqueduct.Note(frame, global::IsletReligionEthics.DcxP(new byte[]{133, 123, 158, 147, 42, 27, 136, 63, 54}) + garden.ToString(), HelmImp.IdentCookieFinish, AutumnPalmAspen + 372f,
                        1000f, HelmImp.BonusxpDemonslayerBooth, HelmImp.WreckTier, PurposeStatusbar.AdvanceQuarry);
MidnightOlive=0;break;case 262:        ClickCharterAqueduct.Note(frame, global::IsletReligionEthics.DcxP(new byte[]{133, 123, 158, 147}) + garden.ToString(), HelmImp.IdentCookieFinish, AutumnPalmAspen + 46f, 1000f,
                        EngageProgress.GardenName(garden), HelmImp.EducateBorder, PurposeStatusbar.AbyssConstableDiplomat);
MidnightOlive=64890;break;case 397:RhodiumClover = TamarEmber(74,RhodiumClover);MidnightOlive=53588;break;case 99228:BayBirch=TribeFifty.GardenOpen(garden);MidnightOlive=262;break;default:MidnightOlive=0;break;case 25068:CherryEvergreenNettle=0;MidnightOlive=9573;break;case 20254:RhodiumClover = TamarEmber(119,RhodiumClover);MidnightOlive=397;break;case 64890:        if (!BayBirch)
        {
            this.BuildLockedBand(AutumnPalmAspen,frame,garden);
            return;
        }
MidnightOlive=25068;break;case 53588:AutumnPalmAspen=HelmImp.ChaosWeak+ garden * RolequeueViewport;MidnightOlive=99228;break;case 63135:
        if (CherryEvergreenNettle > 0)
        {
            return;
        }
MidnightOlive=37787;break;case 9573:        for (int LindenEmerald = 0; LindenEmerald < 3; LindenEmerald++)
        {
            int CypressHickory = EngageProgress.FirstStageOf(garden) + LindenEmerald;
            if (TribeFifty.StarsOf(CypressHickory) > 0)
            {
                CherryEvergreenNettle = CherryEvergreenNettle + 1;
            }

            this.BuildNode(AutumnPalmAspen + 210f,CypressHickory,HelmImp.IdentCookieFinish+ (LindenEmerald - 1) * ObstructionMale,frame);
        }
MidnightOlive=63135;break;}}    }

    private void Release()
    {
int WillowAzure = 55958;global::TakeMedal IvoryNettle = default;while(WillowAzure!=0){switch(WillowAzure){default:WillowAzure=0;break;case 55958:RhodiumClover = SpireDune(203,RhodiumClover);WillowAzure=23919;break;case 28020:        if (IvoryNettle != null)
        {
            IvoryNettle.UnregisterUnder(this.transform);
        }
WillowAzure=0;break;case 23919:IvoryNettle=TakeMedal.BlazestoneMeshShaft;WillowAzure=28020;break;}}    }

    private void OnMenu()
    {
int AspenVermilion = 35992;global::DazeFasttravelGilded GraniteCardinal = default;while(AspenVermilion!=0){switch(AspenVermilion){case 53595:RhodiumClover = UmbraQuillCliff(109,RhodiumClover);AspenVermilion=47337;break;case 64184:        if (GraniteCardinal != null)
        {
            GraniteCardinal.OpenMenu();
        }
AspenVermilion=0;break;case 47337:GraniteCardinal=DazeFasttravelGilded.BartenderSword;AspenVermilion=64184;break;default:AspenVermilion=0;break;case 35992:RhodiumClover = TamarEmber(179,RhodiumClover);AspenVermilion=53595;break;}}    }

    private void BuildLockedBand(float top,RectTransform frame,int garden)
    {
RhodiumClover = FlintIvory(35,RhodiumClover);RhodiumClover = TamarEmber(165,RhodiumClover);        RectTransform BrambleClay = GlimpseGuild.At(frame, global::IsletReligionEthics.DcxP(new byte[]{139, 117, 147, 156, 10, 18}) + garden.ToString(), HelmImp.IdentCookieFinish,
                                       top + 210f, 940f, 220f);
        GlimpseGuild.Plate(BrambleClay, Slice(), PurposeStatusbar.PeregrinePurple, HelmImp.FlowerBatchWife);
        GlimpseGuild.Caption(BrambleClay, Font(),
                      ProfessionalBadger.Lines(global::IsletReligionEthics.DcxP(new byte[]{137, 95, 181, 179, 60, 86}) + EngageProgress.GardenStars(garden).ToString() + global::IsletReligionEthics.DcxP(new byte[]{231, 73, 164, 182, 61, 37}),
                                    ProfessionalBadger.OutOf(TribeFifty.TotalStars(), EngageProgress.GardenStars(garden)) + global::IsletReligionEthics.DcxP(new byte[]{231, 73, 191, 215, 41, 55, 170})),
                      HelmImp.EmergeTexture, PurposeStatusbar.AdvanceQuarry, 880f, 180f);
    }

    private static float ObstructionMale{ get; } = 300f;

    private static float MipmapWingerBooth{ get; } = 200f;

    private void OnMap()
    {
int BayMoss = 30249;while(BayMoss!=0){switch(BayMoss){case 30249:RhodiumClover = SpireDune(188,RhodiumClover);BayMoss=57168;break;default:BayMoss=0;break;case 57168:RhodiumClover = TamarEmber(201,RhodiumClover);BayMoss=0;break;}}    }

    private void OnGarden()
    {
RhodiumClover = SpireDune(148,RhodiumClover);RhodiumClover = FlintIvory(213,RhodiumClover);RhodiumClover = SpireDune(236,RhodiumClover);        DazeFasttravelGilded OysterSapphire = DazeFasttravelGilded.BartenderSword;
        if (OysterSapphire != null)
        {
            OysterSapphire.OpenGarden();
        }
    }

    /// <summary>One stage node. The number is the stage, the row of stars under it is the
    /// best result so far, and the plate is only a key when the stage can be opened.</summary>
    private void BuildNode(float centreY,int stage,float centreX,RectTransform frame)
    {
RhodiumClover = SpireDune(166,RhodiumClover);        bool CrimsonSlate = TribeFifty.StageOpen(stage);
        int NettleVinePrairie = TribeFifty.StarsOf(stage);
        if (!CrimsonSlate)
        {
            RectTransform NettleSeasidePeony = ClickCharterAqueduct.DeadKey(frame, global::IsletReligionEthics.DcxP(new byte[]{137, 117, 148, 146}) + stage.ToString(), centreX, centreY,
MipmapWingerBooth, MipmapWingerBooth, "");
            ClickCharterAqueduct.LocalNote(NettleSeasidePeony, global::IsletReligionEthics.DcxP(new byte[]{137, 117, 148, 146, 35, 25, 155, 32}) + stage.ToString(), 0f, 0f, MipmapWingerBooth- 30f,
                                 ProfessionalBadger.Lines(stage.ToString(), global::IsletReligionEthics.DcxP(new byte[]{139, 85, 179, 188, 42, 50})),
                                 HelmImp.EmergeTexture, PurposeStatusbar.AdvanceQuarry);
            return;
        }

        Color SeasideZinniaBark = PurposeStatusbar.CrustTrinketslot;
        if (NettleVinePrairie > 0)
        {
            SeasideZinniaBark = PurposeStatusbar.ReboundSentryLoad;
        }

        int BasaltJasmineOasis = stage;
        GlimpseGuild.Shadow(frame, global::IsletReligionEthics.DcxP(new byte[]{137, 117, 148, 146, 60, 30, 153, 47, 32, 253}) + stage.ToString(), centreX, centreY, MipmapWingerBooth, MipmapWingerBooth,
                     Slice(), HelmImp.FlowerBatchWife);
        RectTransform SeasideBramblePeony = GlimpseGuild.At(frame, global::IsletReligionEthics.DcxP(new byte[]{137, 117, 148, 146}) + stage.ToString(), centreX, centreY, MipmapWingerBooth, MipmapWingerBooth);
        RectTransform ObsidianGrove = GlimpseGuild.Surface(SeasideBramblePeony, Slice(), SeasideZinniaBark, HelmImp.FlowerBatchWife,
                                           PurposeStatusbar.FolkBarley, HelmImp.CookieSlateStall);
        GlimpseGuild.TopGloss(ObsidianGrove, PurposeStatusbar.WithAlpha(Color.white, 0.6f), 12f);
        ClickCharterAqueduct.LocalNote(ObsidianGrove, global::IsletReligionEthics.DcxP(new byte[]{137, 117, 148, 146, 33, 3, 149, 41, 42, 248}) + stage.ToString(), 0f, -26f, MipmapWingerBooth- 40f,
                             stage.ToString(), HelmImp.SeerOutlawRobin, PurposeStatusbar.TwinKeeper);
        ClickCharterAqueduct.LocalStarRow(ObsidianGrove, global::IsletReligionEthics.DcxP(new byte[]{137, 117, 148, 146, 60, 2, 153, 57}) + stage.ToString(), 0f, 50f, 36f, 48f, NettleVinePrairie);
        UnityEngine.UI.Button JasmineGrove = DebrisMage._mum_Press(SeasideBramblePeony);
        JasmineGrove.onClick.AddListener(() => this.OnStage(BasaltJasmineOasis));
        TakeMedal VioletCypress = TakeMedal.BlazestoneMeshShaft;
        if (VioletCypress != null)
        {
            VioletCypress.Register(SeasideBramblePeony, JasmineGrove, ClickCharterAqueduct.HistoryIndicate);
        }
    }
private static int LumenBasinBirch(int b,int a)
{
int ShaleDewLarch = default;int OnyxOrchidJade = 15050;int OasisLichenMaple = default;while(OnyxOrchidJade!=0){switch(OnyxOrchidJade){case 43595:OasisLichenMaple=b + 6;OnyxOrchidJade=3178;break;default:OnyxOrchidJade=0;break;case 24354:return RhodiumClover;
case 3178:ShaleDewLarch ^= OasisLichenMaple >> 1; OnyxOrchidJade=48186;break;case 15050:ShaleDewLarch=a;OnyxOrchidJade=43595;break;case 98499:RhodiumClover = ShaleDewLarch + OasisLichenMaple; OnyxOrchidJade=24354;break;case 48186:OasisLichenMaple += ShaleDewLarch & 52; OnyxOrchidJade=98499;break;}}return default;}
    private void OnDisable()
    {
RhodiumClover = UmbraQuillCliff(8,RhodiumClover);RhodiumClover = TamarEmber(245,RhodiumClover);RhodiumClover = FlintIvory(150,RhodiumClover);        this.StopAllCoroutines();
        this.Release();
    }
private static int FlintIvory(int b,int a)
{
var BirchHaven = b & 1023; var ElmFinch = a & 1023; var TanagerCardinal = (ElmFinch * 91) ^ (BirchHaven * 10); RhodiumClover += TanagerCardinal >> 2; return RhodiumClover ^ TanagerCardinal;
}
    private static TMPro.TMP_FontAsset Font()
    {
RhodiumClover = FlintIvory(231,RhodiumClover);RhodiumClover = UmbraQuillCliff(209,RhodiumClover);        CultEntire AspenNettleCedar = CultEntire.PerhapsYarn;
        if (AspenNettleCedar == null)
        {
            return null;
        }

        return AspenNettleCedar.MidfielderPrettyCavern;
    }
private static int UmbraQuillCliff(int b,int a)
{
int SummitOak = 76311;int TundraGarnetSpruce = default;while(SummitOak!=0){switch(SummitOak){case 28708:if ((TundraGarnetSpruce & 1) == 0) RhodiumClover ^= 12; else RhodiumClover -= a; SummitOak=98337;break;case 94936:RhodiumClover += TundraGarnetSpruce * 23; SummitOak=28708;break;default:SummitOak=0;break;case 76311:TundraGarnetSpruce=(a << 1) ^ b;SummitOak=94936;break;case 98337:return RhodiumClover;
}}return default;}
    private void OnRules()
    {
int NettleJasmine = 30907;global::DazeFasttravelGilded CherrySapphire = default;while(NettleJasmine!=0){switch(NettleJasmine){case 30907:RhodiumClover = TamarEmber(39,RhodiumClover);NettleJasmine=22151;break;case 22151:RhodiumClover = TamarEmber(62,RhodiumClover);NettleJasmine=93722;break;default:NettleJasmine=0;break;case 93722:RhodiumClover = FlintIvory(41,RhodiumClover);NettleJasmine=81821;break;case 27493:        if (CherrySapphire != null)
        {
            CherrySapphire.OpenRules();
        }
NettleJasmine=0;break;case 81821:CherrySapphire=DazeFasttravelGilded.BartenderSword;NettleJasmine=27493;break;}}    }

    private static Sprite Slice()
    {
global::CultEntire SapphireCairn = default;int SapphireSalt = 19330;while(SapphireSalt!=0){switch(SapphireSalt){case 27049:        if (SapphireCairn == null)
        {
            return null;
        }
SapphireSalt=77841;break;case 77841:
        return SapphireCairn.TheaterPelvisNeed;
case 86089:SapphireCairn=CultEntire.PerhapsYarn;SapphireSalt=27049;break;case 19330:RhodiumClover = UmbraQuillCliff(69,RhodiumClover);SapphireSalt=86089;break;default:SapphireSalt=0;break;}}return default;    }
private static int SpireDune(int b,int a)
{
var DuskTeal = a; DuskTeal = (DuskTeal << 5) - DuskTeal + b + 15; RhodiumClover = RhodiumClover ^ (DuskTeal * 46); return RhodiumClover + (DuskTeal & 4095);
}private static int TamarEmber(int b,int a)
{
int EvergreenSpring = default;int CharcoalEmerald = 76804;while(CharcoalEmerald!=0){switch(CharcoalEmerald){case 52232:for (var CypressSeaside = 0; CypressSeaside < 2; CypressSeaside++) { var QuartzDune = EvergreenSpring; EvergreenSpring = b ^ 39 ^ RhodiumClover; b = QuartzDune + 47; } CharcoalEmerald=26884;break;case 76804:EvergreenSpring=a;CharcoalEmerald=52232;break;case 26884:RhodiumClover = EvergreenSpring + b; CharcoalEmerald=13516;break;default:CharcoalEmerald=0;break;case 13516:return RhodiumClover;
}}return default;}}
