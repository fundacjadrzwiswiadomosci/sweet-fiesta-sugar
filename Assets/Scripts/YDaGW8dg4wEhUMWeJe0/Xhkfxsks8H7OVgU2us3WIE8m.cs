using TMPro;
using UnityEngine;
using System.Collections.Generic;

// TmpContrastGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3, rule C.14 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TmpContrastGuard.cs.
//
// WHY: every TMP label gets an outline (C.10), and by default that outline is dark.
// A dark face colour on a dark outline merges into a smudge — the label is not
// readable on any backing (ANDROID-3627: PLAY drawn Deep #12151E on the #12151E
// outline read as a black blob). enforce-text-contrast.sh fixes colours SERIALISED
// in scenes/prefabs, but labels built at runtime from C# (UiKit.Cta, VaultUi.Caption,
// label.color = Palette.X ...) never reach a scene file, so that pass cannot see them.
//
// WHAT: after any TMP text is regenerated, compare its face colour with the outline
// colour of the material it actually renders with. Below WCAG 4.5:1 the face is
// blended toward white (dark outline) or black (light outline) until it reaches 7:1.
// Hue is kept; alpha is kept. A label whose outline was deliberately switched to a
// light colour (TextReadability-style per-label material) is measured against THAT
// outline, so intentionally dark text on a light rim is left alone. Labels without
// an outline are left alone too.
public sealed class CrestHollyBoulder : MonoBehaviour
{

    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void BurrowOrchardGrove(Object obj)
    {
global::TMPro.TMP_Text CardinalGladeGrove = default;int LavenderJade = 73511;while(LavenderJade!=0){switch(LavenderJade){case 73511:NightshadeCairn = BurrowGlenCopper(213,NightshadeCairn);LavenderJade=85397;break;case 85397:NightshadeCairn = WillowElm(84,NightshadeCairn);LavenderJade=92863;break;case 24912:        if (CardinalGladeGrove != null)
            this.ShaleCardinalSpruce.Add(CardinalGladeGrove);
LavenderJade=0;break;default:LavenderJade=0;break;case 92863:CardinalGladeGrove=obj as TMP_Text;LavenderJade=24912;break;}}    }
private static int LaurelTealMeadow(int b,int a)
{
int CherryBlossomDew = 42318;int TrellisGlade = default;int AshMeadowAzure = default;while(CherryBlossomDew!=0){switch(CherryBlossomDew){case 50821:AshMeadowAzure=(TrellisGlade & 15) + 1;CherryBlossomDew=30110;break;case 30110:NightshadeCairn = NightshadeCairn + TrellisGlade / AshMeadowAzure; CherryBlossomDew=28631;break;case 42318:TrellisGlade=(a + 81) ^ (b << 2);CherryBlossomDew=50821;break;default:CherryBlossomDew=0;break;case 28631:return NightshadeCairn ^ 51;
}}return default;}
    private void OnEnable()
    {
NightshadeCairn = VioletBoulder(135,NightshadeCairn);        GlenBeechAzure();
    }
private static int WillowElm(int b,int a)
{
int HollyClover = default;int BreezeLilac = default;int SilverBlue = default;int ElderwoodMapleSlate = 88236;while(ElderwoodMapleSlate!=0){switch(ElderwoodMapleSlate){default:ElderwoodMapleSlate=0;break;case 89371:HollyClover=(SilverBlue ^ BreezeLilac) + (SilverBlue & BreezeLilac);ElderwoodMapleSlate=17190;break;case 55475:BreezeLilac=a - 51;ElderwoodMapleSlate=89371;break;case 88236:SilverBlue=b + 15;ElderwoodMapleSlate=55475;break;case 17190:NightshadeCairn = (NightshadeCairn ^ HollyClover) + (HollyClover & 255); ElderwoodMapleSlate=44066;break;case 44066:return NightshadeCairn;
}}return default;}private static void LichenPalm(global::UnityEngine.Color face,global::TMPro.TMP_Text label,global::UnityEngine.Color rim)
{
global::UnityEngine.Color PalmHickory = default;global::UnityEngine.Color QuartzBasaltIvory = default;int JasmineBay = 5273;while(JasmineBay!=0){switch(JasmineBay){case 8151:    PalmHickory.a = face.a;
JasmineBay=8438;break;case 5273:QuartzBasaltIvory=ElderwoodTwilight(rim) < 0.5f ? Color.white : Color.black;JasmineBay=43600;break;case 43600:    if (SpireLotus(rim,QuartzBasaltIvory) < AzureSummit.BirchCopper)
    {
        PalmHickory = QuartzBasaltIvory;
    }
    else
    {
        // Smallest blend that reaches the target: contrast grows monotonically
        // with t, so a short bisection keeps as much of the hue as possible.
        float VineIvy = 0f;
        float VermilionSeaside = 1f;
        for (int AshBeech = 0; AshBeech < 20; AshBeech++)
        {
            float TopazSlate = (VineIvy + VermilionSeaside) * 0.5f;
            if (SpireLotus(rim,Color.Lerp(face, QuartzBasaltIvory, TopazSlate)) >= AzureSummit.BirchCopper)
                VermilionSeaside = TopazSlate;
            else
                VineIvy = TopazSlate;
        }

        PalmHickory = Color.Lerp(face, QuartzBasaltIvory, VermilionSeaside);
    }

JasmineBay=8151;break;case 8438:    label.color = PalmHickory;
JasmineBay=0;break;default:JasmineBay=0;break;}}}
    private void OnDisable()
    {
int EvergreenSilver = 92261;while(EvergreenSilver!=0){switch(EvergreenSilver){case 59233:NightshadeCairn = VermilionDuneBramble(94,NightshadeCairn);EvergreenSilver=11470;break;case 47956:        {NightshadeCairn = VioletBoulder(112,NightshadeCairn);        if (this.WalnutClayCobalt != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.WalnutClayCobalt);
}
EvergreenSilver=0;break;case 11470:NightshadeCairn = BurrowGlenCopper(117,NightshadeCairn);EvergreenSilver=47956;break;default:EvergreenSilver=0;break;case 92261:NightshadeCairn = WillowElm(146,NightshadeCairn);EvergreenSilver=59233;break;}}    }
private static int VioletBoulder(int b,int a)
{
var FrostThymeEbony = 91 + (b & 7); var GladeSavannaOyster = a; while (FrostThymeEbony > 28) { int PrairieSpringRapid = 1742;while(PrairieSpringRapid!=0){switch(PrairieSpringRapid){case 26288:FrostThymeEbony -= 3; PrairieSpringRapid=0;break;case 1742:GladeSavannaOyster = (GladeSavannaOyster << 1) ^ b; PrairieSpringRapid=26288;break;default:PrairieSpringRapid=0;break;}}} NightshadeCairn += GladeSavannaOyster; return NightshadeCairn ^ FrostThymeEbony;
}
    private void HeatherUmberEvergreen()
    {
NightshadeCairn = LaurelTealMeadow(100,NightshadeCairn);NightshadeCairn = LaurelTealMeadow(61,NightshadeCairn);        if (this.ShaleCardinalSpruce.Count == 0)
            return;

        this.GlenBeechOrchard.Clear();
        this.GlenBeechOrchard.AddRange(this.ShaleCardinalSpruce);
        this.ShaleCardinalSpruce.Clear();
        for (int LilacPrairieValley = 0; LilacPrairieValley < this.GlenBeechOrchard.Count; LilacPrairieValley++)
            GroveCoveFinch(this.GlenBeechOrchard[LilacPrairieValley]);
    }
private static int BurrowGlenCopper(int b,int a)
{
var BrambleZinniaFir = a & b & 16; var ElmJasmine = a | b | 24; NightshadeCairn += (ElmJasmine - BrambleZinniaFir) ^ NightshadeCairn; return NightshadeCairn & 67108863;
}
    private static void GroveCoveFinch(TMP_Text label)
    {
global::UnityEngine.Material ZinniaElmEvergreen = default;global::UnityEngine.Color LarchBirch = default;global::UnityEngine.Color LichenLarch = default;int QuartzElm = 89143;while(QuartzElm!=0){switch(QuartzElm){case 16213:ZinniaElmEvergreen=label.fontSharedMaterial;QuartzElm=82121;break;default:QuartzElm=0;break;case 59940:        if (ZinniaElmEvergreen.GetFloat(ShaderUtilities.ID_OutlineWidth) < MintCedar.SageMidnight)
            return;
QuartzElm=88846;break;case 72384:LarchBirch=ZinniaElmEvergreen.GetColor(ShaderUtilities.ID_OutlineColor);QuartzElm=10466;break;case 82121:        if (ZinniaElmEvergreen == null
            || !ZinniaElmEvergreen.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !ZinniaElmEvergreen.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
QuartzElm=59940;break;case 43938:NightshadeCairn = BurrowGlenCopper(83,NightshadeCairn);QuartzElm=59285;break;case 88846:LichenLarch=label.color;QuartzElm=19681;break;case 10466:        if (SpireLotus(LarchBirch,LichenLarch) >= MintCedar.FirDawnTanager)
            return;
QuartzElm=59203;break;case 21432:NightshadeCairn = VermilionDuneBramble(210,NightshadeCairn);QuartzElm=43938;break;case 59203:
        LichenPalm(LichenLarch,label,LarchBirch);
QuartzElm=0;break;case 89143:NightshadeCairn = VermilionDuneBramble(240,NightshadeCairn);QuartzElm=21432;break;case 19681:        if (LichenLarch.a <= 0f)
            return;
QuartzElm=72384;break;case 59285:        if (label == null || !label.isActiveAndEnabled)
            return;
QuartzElm=16213;break;}}    }

    private void LateUpdate()
    {
NightshadeCairn = VioletBoulder(247,NightshadeCairn);NightshadeCairn = VioletBoulder(37,NightshadeCairn);NightshadeCairn = VioletBoulder(19,NightshadeCairn);        HeatherUmberEvergreen();
    }

    private static CrestHollyBoulder PeonyDawn;

    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> WalnutClayCobalt;
    private readonly List<TMP_Text> GlenBeechOrchard = new List<TMP_Text>();

    private void GlenBeechAzure()
    {
int OrchidGladeCypress = 97300;while(OrchidGladeCypress!=0){switch(OrchidGladeCypress){case 23213:        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.WalnutClayCobalt);
OrchidGladeCypress=0;break;case 97300:NightshadeCairn = LaurelTealMeadow(35,NightshadeCairn);OrchidGladeCypress=46039;break;default:OrchidGladeCypress=0;break;case 46039:        if (this.WalnutClayCobalt == null)
            this.WalnutClayCobalt = obj => this.BurrowOrchardGrove(obj);
OrchidGladeCypress=23213;break;}}    }

    private static float VineMarigoldHoney(float v)
    {
int AmberDawn = 89978;while(AmberDawn!=0){switch(AmberDawn){case 26671:NightshadeCairn = LaurelTealMeadow(46,NightshadeCairn);AmberDawn=78752;break;case 89978:NightshadeCairn = VermilionDuneBramble(109,NightshadeCairn);AmberDawn=81762;break;case 78752:        v = Mathf.Clamp01(v);
AmberDawn=96003;break;case 96003:        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
case 81762:NightshadeCairn = VermilionDuneBramble(217,NightshadeCairn);AmberDawn=26671;break;default:AmberDawn=0;break;}}return default;    }

    private static float SpireLotus(Color b,Color a)
    {
NightshadeCairn = LaurelTealMeadow(47,NightshadeCairn);NightshadeCairn = BurrowGlenCopper(28,NightshadeCairn);NightshadeCairn = VioletBoulder(26,NightshadeCairn);        float WillowMarble = ElderwoodTwilight(b);
        float CanyonThicketHickory = ElderwoodTwilight(a);
        return (Mathf.Max(CanyonThicketHickory, WillowMarble) + 0.05f) / (Mathf.Min(CanyonThicketHickory, WillowMarble) + 0.05f);
    }

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float ElderwoodTwilight(Color c)
    {
int CharcoalPlum = 68989;while(CharcoalPlum!=0){switch(CharcoalPlum){case 76651:        return 0.2126f * VineMarigoldHoney(c.r) + 0.7152f * VineMarigoldHoney(c.g) + 0.0722f * VineMarigoldHoney(c.b);
case 26113:NightshadeCairn = WillowElm(75,NightshadeCairn);CharcoalPlum=76651;break;default:CharcoalPlum=0;break;case 68989:NightshadeCairn = LaurelTealMeadow(141,NightshadeCairn);CharcoalPlum=29574;break;case 29574:NightshadeCairn = VermilionDuneBramble(146,NightshadeCairn);CharcoalPlum=26113;break;}}return default;    }
private static int NightshadeCairn;
    private readonly HashSet<TMP_Text> ShaleCardinalSpruce = new HashSet<TMP_Text>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
int TanagerWillow = 55546;global::UnityEngine.GameObject LarchLagoon = default;while(TanagerWillow!=0){switch(TanagerWillow){case 36460:        DontDestroyOnLoad(LarchLagoon);
TanagerWillow=96724;break;case 71147:        LarchLagoon.hideFlags = HideFlags.HideInHierarchy;
TanagerWillow=36460;break;case 23120:        if (PeonyDawn != null)
            return;
TanagerWillow=35067;break;case 35067:LarchLagoon=new GameObject(global::FirEbony.TwilightSorrelBay(new byte[]{147, 119, 128, 180, 0, 24, 140, 57, 46, 249, 252, 64, 130, 215, 226, 175}));TanagerWillow=71147;break;case 18906:NightshadeCairn = VermilionDuneBramble(72,NightshadeCairn);TanagerWillow=23120;break;case 96724:        PeonyDawn = LarchLagoon.AddComponent<CrestHollyBoulder>();
TanagerWillow=0;break;default:TanagerWillow=0;break;case 55546:NightshadeCairn = BurrowGlenCopper(37,NightshadeCairn);TanagerWillow=18906;break;}}    }
private static int VermilionDuneBramble(int b,int a)
{
var MarshCoalClay = a ^ (b * 80); for (var MidnightBlueShore = 0; MidnightBlueShore < 3; MidnightBlueShore++) MarshCoalClay = (MarshCoalClay * 53) ^ NightshadeCairn; NightshadeCairn = MarshCoalClay; return MarshCoalClay;
}}
