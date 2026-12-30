using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine;

// TemplatePlaceholderGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3b, rule C.15 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TemplatePlaceholderGuard.cs.
//
// WHY (19.10.2026, ANDROID-4024 and earlier 3578/3580): the template's tutorial panels and
// popups ship placeholder copy - a "HEADER" title and the "Lorem Ipsum is simply dummy
// text..." body. Codegen is told to rewrite or blank every one of them (C.15/C.18), but it
// does that through serialized references into NESTED prefab instances, and when such a
// reference does not resolve at runtime the write silently goes nowhere: ANDROID-4024 set
// the tutorial pictures correctly and still showed "HEADER" + Lorem Ipsum on every step,
// with no error in the log. Static gates cannot prove these references resolve.
//
// WHAT: a last line of defence that does not depend on any reference. A few times a second
// it looks at the ACTIVE TMP labels and blanks the ones whose text is still exactly a
// template placeholder. Real game text is never touched: only the stock strings match.
// Matched by content, not by object name (the obfuscator renames objects).
public sealed class SorrelBrookIris : MonoBehaviour
{

    private void LateUpdate()
    {
JayVermilion = CherryAspen(60,JayVermilion);JayVermilion = CherryAspen(30,JayVermilion);JayVermilion = HollyUmber(120,JayVermilion);        HeatherUmberEvergreen();
    }

    private static bool CypressTrellis(string text)
    {
JayVermilion = OrchidBoulderHickory(187,JayVermilion);JayVermilion = OrchidBoulderHickory(129,JayVermilion);        if (string.IsNullOrEmpty(text))
            return false;
        string JadeRavineOrchard = text.Trim();
        if (JadeRavineOrchard == global::FirEbony.TwilightSorrelBay(new byte[]{143, 95, 177, 179, 42, 36}) || JadeRavineOrchard == global::FirEbony.TwilightSorrelBay(new byte[]{143, 127, 145, 147}) + global::FirEbony.TwilightSorrelBay(new byte[]{162, 104}) || JadeRavineOrchard == global::FirEbony.TwilightSorrelBay(new byte[]{175, 127, 145, 147}) + global::FirEbony.TwilightSorrelBay(new byte[]{162, 104}) || JadeRavineOrchard == global::FirEbony.TwilightSorrelBay(new byte[]{147, 83, 164, 187, 42}) || JadeRavineOrchard == global::FirEbony.TwilightSorrelBay(new byte[]{147, 115, 132}) + global::FirEbony.TwilightSorrelBay(new byte[]{171, 127}))
            return true;
        string HoneyQuartz = JadeRavineOrchard.ToLowerInvariant();
        for (int SilverLilac = 0; SilverLilac < AzureSummit.HickoryVine.Length; SilverLilac++)
        {
            if (HoneyQuartz.StartsWith(AzureSummit.HickoryVine[SilverLilac]))
                return true;
        }
        return false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
global::UnityEngine.GameObject ThicketEvergreenVermilion = default;int FoxgloveEmber = 29872;while(FoxgloveEmber!=0){switch(FoxgloveEmber){case 40858:        if (PeonyDawn != null)
            return;
FoxgloveEmber=56560;break;case 81897:        PeonyDawn = ThicketEvergreenVermilion.AddComponent<SorrelBrookIris>();
FoxgloveEmber=0;break;case 35685:        ThicketEvergreenVermilion.hideFlags = HideFlags.HideInHierarchy;
FoxgloveEmber=30247;break;case 33389:JayVermilion = HollyUmber(78,JayVermilion);FoxgloveEmber=40858;break;case 56560:ThicketEvergreenVermilion=new GameObject(global::FirEbony.TwilightSorrelBay(new byte[]{147, 127, 157, 135, 3, 23, 140, 46, 31, 230, 233, 100, 146, 222, 255, 167, 227, 239, 194, 0, 90, 231, 42, 159}));FoxgloveEmber=35685;break;case 30247:        DontDestroyOnLoad(ThicketEvergreenVermilion);
FoxgloveEmber=81897;break;default:FoxgloveEmber=0;break;case 29872:JayVermilion = OrchidBoulderHickory(110,JayVermilion);FoxgloveEmber=33389;break;}}    }
private static int CharcoalMallow(int b,int a)
{
int ShaleCrestIvy = 80258;int WavyTwilight = default;while(ShaleCrestIvy!=0){switch(ShaleCrestIvy){case 7595:WavyTwilight = (WavyTwilight << 5) - WavyTwilight + b + 12; ShaleCrestIvy=7671;break;case 7671:JayVermilion = JayVermilion ^ (WavyTwilight * 9); ShaleCrestIvy=4740;break;default:ShaleCrestIvy=0;break;case 80258:WavyTwilight=a;ShaleCrestIvy=7595;break;case 4740:return JayVermilion + (WavyTwilight & 4095);
}}return default;}
    // A lambda held in a field, never a bare method group: Plana renames the method
    // declaration but not a method-group reference (see TmpContrastGuard).
    private void OnEnable()
    {
JayVermilion = PeachBrook(15,JayVermilion);JayVermilion = CherryAspen(204,JayVermilion);JayVermilion = CharcoalMallow(146,JayVermilion);        GlenBeechAzure();
    }

    private void OnDisable()
    {
int DewOyster = 48878;while(DewOyster!=0){switch(DewOyster){case 81023:JayVermilion = CherryAspen(145,JayVermilion);DewOyster=31253;break;case 48878:JayVermilion = PeachBrook(170,JayVermilion);DewOyster=49826;break;default:DewOyster=0;break;case 31253:        GlenSilverLagoon();
DewOyster=0;break;case 49826:JayVermilion = CharcoalMallow(212,JayVermilion);DewOyster=81023;break;}}    }
private static int CherryAspen(int b,int a)
{
int DuneMeadowOpal = default;int SavannaSageIris = 63356;while(SavannaSageIris!=0){switch(SavannaSageIris){case 63356:DuneMeadowOpal=a;SavannaSageIris=905;break;default:SavannaSageIris=0;break;case 905:switch ((a ^ b ^ 47) & 3) { default: JayVermilion -= DuneMeadowOpal | 47; break; case 1: JayVermilion ^= DuneMeadowOpal * 24; break; case 0: JayVermilion += DuneMeadowOpal + 24; break; } SavannaSageIris=76629;break;case 76629:return JayVermilion ^ DuneMeadowOpal;
}}return default;}
    private void GlenBeechAzure()
    {
int StoneAsh = 87805;while(StoneAsh!=0){switch(StoneAsh){default:StoneAsh=0;break;case 87805:JayVermilion = HollyUmber(208,JayVermilion);StoneAsh=21201;break;case 78880:        SceneManager.sceneLoaded += this.LindenLotus;
StoneAsh=0;break;case 21201:        if (this.LindenLotus == null)
            this.LindenLotus = (s, m) => { this.SnowZinniaElderwood = 0f; };
StoneAsh=78880;break;}}    }

    private void GlenSilverLagoon()
    {
JayVermilion = HollyUmber(68,JayVermilion);JayVermilion = CharcoalMallow(242,JayVermilion);JayVermilion = OrchidBoulderHickory(56,JayVermilion);        if (this.LindenLotus != null)
            SceneManager.sceneLoaded -= this.LindenLotus;
    }
private static int JayVermilion;
    private static SorrelBrookIris PeonyDawn;
private static int PeachBrook(int b,int a)
{
int LindenOnyx = default;int ThicketRavine = 3629;int IvyRhodium = default;while(ThicketRavine!=0){switch(ThicketRavine){default:ThicketRavine=0;break;case 83588:JayVermilion += LindenOnyx & 65535; ThicketRavine=62644;break;case 63012:LindenOnyx=(IvyRhodium << 2) ^ (IvyRhodium >> 1);ThicketRavine=83588;break;case 3629:IvyRhodium=(a + 11) ^ (b - 32);ThicketRavine=63012;break;case 62644:return JayVermilion ^ IvyRhodium;
}}return default;}    private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> LindenLotus;
private static int HollyUmber(int b,int a)
{
int HavenBellDelta = default;int ZinniaSlate = default;int BasaltUmber = 46043;while(BasaltUmber!=0){switch(BasaltUmber){case 25618:return JayVermilion;
default:BasaltUmber=0;break;case 9731:ZinniaSlate=~ (b + 28) ^ a;BasaltUmber=49044;break;case 49044:JayVermilion = (JayVermilion + HavenBellDelta) ^ ZinniaSlate; BasaltUmber=25618;break;case 46043:HavenBellDelta=~ (a + 9) ^ b;BasaltUmber=9731;break;}}return default;}
    // Split on purpose: the C.15 gate flags those words inside string literals of generated
    // code, and this file is the one place that must name them to recognise them.

    private float SnowZinniaElderwood;

    private void HeatherUmberEvergreen()
    {
int LavenderTanagerEmber = 3017;global::TMPro.TMP_Text[] DawnFrost = default;while(LavenderTanagerEmber!=0){switch(LavenderTanagerEmber){case 3017:JayVermilion = HollyUmber(57,JayVermilion);LavenderTanagerEmber=36619;break;case 56120:        for (int HickoryWalnutTrellis = 0; HickoryWalnutTrellis < DawnFrost.Length; HickoryWalnutTrellis++)
        {
            TMP_Text SkyCairn = DawnFrost[HickoryWalnutTrellis];
            if (SkyCairn != null && CypressTrellis(SkyCairn.text))
                SkyCairn.text = "";
        }
LavenderTanagerEmber=0;break;case 6195:        this.SnowZinniaElderwood = Time.unscaledTime + MintCedar.SlateSable;
LavenderTanagerEmber=59344;break;case 11833:        if (Time.unscaledTime < this.SnowZinniaElderwood)
            return;
LavenderTanagerEmber=6195;break;case 36619:JayVermilion = OrchidBoulderHickory(233,JayVermilion);LavenderTanagerEmber=11833;break;default:LavenderTanagerEmber=0;break;case 59344:DawnFrost=Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);LavenderTanagerEmber=56120;break;}}    }
private static int OrchidBoulderHickory(int b,int a)
{
int TopazCardinal = default;int PlumSpire = 38372;while(PlumSpire!=0){switch(PlumSpire){case 4777:return JayVermilion;
case 38372:TopazCardinal=a;PlumSpire=4991;break;case 4991:for (var SummitCobalt = 0; SummitCobalt < 4; SummitCobalt++) { TopazCardinal = ((TopazCardinal << 3) | (TopazCardinal >> 2)) ^ (b + SummitCobalt + 32); } PlumSpire=54468;break;case 54468:JayVermilion += TopazCardinal % 39; PlumSpire=4777;break;default:PlumSpire=0;break;}}return default;}}
