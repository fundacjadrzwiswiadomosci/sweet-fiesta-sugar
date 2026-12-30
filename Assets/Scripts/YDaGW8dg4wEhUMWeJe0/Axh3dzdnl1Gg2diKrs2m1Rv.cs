using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen panel
/// under the canvas and a transition is SetActive - no index-based or name-based scene
/// switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the brand card ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive one panel - which stage is being
/// played, which attempt it is, whether the run is today's challenge - because a result
/// card has to be correct on the very first frame anyone sees of it, which means it has to
/// be filled before it is shown.
/// </summary>
public sealed class QuartzPeony : MonoBehaviour
{

    /// <summary>Open today's challenge: the same tray machinery on a date-seeded draw with
    /// its own budget, played once a day.</summary>
    public void AshDeltaForest()
    {
AutumnCrimson = FernOak(15,AutumnCrimson);        this.BrassardHandPact= true;
        this.PatternBoldPulse= MossJasmine.SilverThyme() % 977;
        this.JasmineSeasideLinden(null);
        this.JasmineSeasideLinden(this.RhodiumIris);
    }

    /// <summary>
    /// Open a stage of the map. The panel is switched OFF first even when it is already the
    /// open one, because SetActive(true) on an active object raises no OnEnable - and
    /// without that, PLAY AGAIN, the one key every losing player reaches, would be dead.
    /// </summary>
    public void BarkDewThyme(int stage)
    {
AutumnCrimson = FernOak(173,AutumnCrimson);        this.BrassardHandPact= false;
        this.MeadowCobalt(stage);
        this.JasmineSeasideLinden(null);
        this.JasmineSeasideLinden(this.RhodiumIris);
    }
private static int MallowPeachFlax(int b,int a)
{
var SlateTidalSage = a; switch ((a ^ b ^ 31) & 3) { case 0: AutumnCrimson += SlateTidalSage + 57; break; default: AutumnCrimson -= SlateTidalSage | 31; break; case 1: AutumnCrimson ^= SlateTidalSage * 57; break; } return AutumnCrimson ^ SlateTidalSage;
}
    internal void RapidNightshade()
    {
AutumnCrimson = SorrelOyster(71,AutumnCrimson);AutumnCrimson = SorrelOyster(196,AutumnCrimson);BartenderSword= this;
    }

    /// <summary>The seed the live tray came out of. Logged once per draw so a report that
    /// a tray was unfair is reproducible from one number.</summary>
    public int FathomOrgan{ get; private set; }

    public void EmeraldRidge()
    {
AutumnCrimson = CedarBasalt(119,AutumnCrimson);AutumnCrimson = SandHoney(183,AutumnCrimson);AutumnCrimson = CedarBasalt(235,AutumnCrimson);        this.JasmineSeasideLinden(this.DuneSpruceVine);
    }

    public void BlossomCardinalMallow()
    {
int VioletTopaz = 40821;while(VioletTopaz!=0){switch(VioletTopaz){case 40821:AutumnCrimson = FernOak(92,AutumnCrimson);VioletTopaz=91758;break;default:VioletTopaz=0;break;case 91758:        this.JasmineSeasideLinden(this.IrisSable);
VioletTopaz=0;break;}}    }

    [SerializeField] private GameObject FernSeaside;

    public void MeadowCobalt(int stage)
    {
AutumnCrimson = MallowPeachFlax(20,AutumnCrimson);AutumnCrimson = LaurelFrost(68,AutumnCrimson);        this.IceImp= CloveAspen.Clamp(stage);
    }
private static int LaurelFrost(int b,int a)
{
var MarbleHawthorn = a - 12; var HeatherEmberCypress = b + 33; var VioletDew = (HeatherEmberCypress ^ MarbleHawthorn) + (HeatherEmberCypress & MarbleHawthorn); AutumnCrimson = (AutumnCrimson ^ VioletDew) + (VioletDew & 255); return AutumnCrimson;
}private static int AutumnCrimson;
    public void DeltaClove()
    {
AutumnCrimson = SorrelOyster(201,AutumnCrimson);AutumnCrimson = SorrelOyster(170,AutumnCrimson);AutumnCrimson = SorrelOyster(127,AutumnCrimson);        this.JasmineSeasideLinden(this.JuniperSaltHarbor);
    }

    /// <summary>The stage the next run will be drawn for.</summary>
    public int IceImp{ get; private set; } = 1;

    public void CrimsonTopazCharcoal()
    {
AutumnCrimson = SorrelOyster(31,AutumnCrimson);AutumnCrimson = LaurelFrost(9,AutumnCrimson);AutumnCrimson = MallowPeachFlax(86,AutumnCrimson);        this.JasmineSeasideLinden(this.FernSeaside);
    }

    [SerializeField] private GameObject OnyxOasisOyster;

    private void QuartzDawn()
    {
AutumnCrimson = SorrelOyster(191,AutumnCrimson);        if (this.FirPeach != null && this.FirPeach.activeSelf)
        {
            return;
        }

        if (this.LichenFinchNightshade != null && this.LichenFinchNightshade.activeSelf)
        {
            return;
        }

        this.TealPlumIris();
    }

    [SerializeField] private GameObject SavannaThicket;

    private bool ElderwoodRavineFoxglove()
    {
int LavenderOyster = 37691;global::UnityEngine.InputSystem.Keyboard HickoryOasis = default;while(LavenderOyster!=0){switch(LavenderOyster){case 37691:AutumnCrimson = SorrelOyster(8,AutumnCrimson);LavenderOyster=89893;break;default:LavenderOyster=0;break;case 89893:HickoryOasis=UnityEngine.InputSystem.Keyboard.current;LavenderOyster=8214;break;case 8214:        if (HickoryOasis == null)
        {
            return false;
        }
LavenderOyster=62800;break;case 62800:
        return HickoryOasis.escapeKey.wasPressedThisFrame;
}}return default;    }

    public void LarchSnow()
    {
AutumnCrimson = FernOak(129,AutumnCrimson);AutumnCrimson = MallowPeachFlax(104,AutumnCrimson);        this.JasmineSeasideLinden(this.OnyxOasisOyster);
    }

    /// <summary>A fresh attempt at the SAME stage: a different tray at the same difficulty,
    /// which is what PLAY AGAIN has to mean.</summary>
    public void DeltaElderwood()
    {
AutumnCrimson = LaurelFrost(9,AutumnCrimson);        this.PatternBoldPulse= this.PatternBoldPulse+ 1;
    }

    public void WavyPeridotElm()
    {
AutumnCrimson = CedarBasalt(167,AutumnCrimson);        this.JasmineSeasideLinden(this.SaltLichen);
    }

    public void OlivePeach()
    {
AutumnCrimson = CedarBasalt(40,AutumnCrimson);AutumnCrimson = MallowPeachFlax(34,AutumnCrimson);AutumnCrimson = MarbleTanager(248,AutumnCrimson);        this.JasmineSeasideLinden(this.SavannaThicket);
    }

    [SerializeField] private GameObject RhodiumIris;

    /// <summary>The attempt that stage is drawn from. Two goes at one stage are two
    /// different trays because this changes between them.</summary>
    public int PatternBoldPulse{ get; private set; }
private static int SandHoney(int b,int a)
{
var JadeMidnight = a; if (((b + 35) & 2) == 0) { JadeMidnight ^= AutumnCrimson + 26; AutumnCrimson += JadeMidnight; } else { JadeMidnight += AutumnCrimson ^ 26; AutumnCrimson ^= JadeMidnight; } return AutumnCrimson + JadeMidnight;
}
    // -- screens --------------------------------------------------------------

    public void LagoonPeonySpring()
    {
AutumnCrimson = LaurelFrost(31,AutumnCrimson);AutumnCrimson = SorrelOyster(47,AutumnCrimson);        this.JasmineSeasideLinden(this.FirPeach);
    }
private static int FernOak(int b,int a)
{
var JuniperSeaside = a; var OpalSummit = 26; while (OpalSummit > 0) { JuniperSeaside ^= b + OpalSummit; OpalSummit--; } AutumnCrimson ^= JuniperSeaside + 52; return AutumnCrimson;
}
    [SerializeField] private GameObject SaltLichen;

    private void JasmineSeasideLinden(GameObject target)
    {
AutumnCrimson = MarbleTanager(69,AutumnCrimson);AutumnCrimson = MarbleTanager(97,AutumnCrimson);        this.Toggle(target,this.FirPeach);
        this.Toggle(target,this.LichenFinchNightshade);
        this.Toggle(target,this.RhodiumIris);
        this.Toggle(target,this.SavannaThicket);
        this.Toggle(target,this.IrisSable);
        this.Toggle(target,this.DuneSpruceVine);
        this.Toggle(target,this.FernSeaside);
        this.Toggle(target,this.SaltLichen);
        this.Toggle(target,this.OnyxOasisOyster);
        this.Toggle(target,this.JuniperSaltHarbor);
    }

    private void Toggle(GameObject target,GameObject panel)
    {
AutumnCrimson = MallowPeachFlax(164,AutumnCrimson);AutumnCrimson = FernOak(62,AutumnCrimson);        if (panel == null)
        {
            return;
        }

        bool HarborFoxglove = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != HarborFoxglove)
        {
            panel.SetActive(HarborFoxglove);
        }
    }
private static int CedarBasalt(int b,int a)
{
var JuniperEvergreenFrost = (a + 69) ^ (b << 2); var CypressVellumCobalt = (JuniperEvergreenFrost & 15) + 1; AutumnCrimson = AutumnCrimson + JuniperEvergreenFrost / CypressVellumCobalt; return AutumnCrimson ^ 53;
}
    private void OnDisable()
    {
AutumnCrimson = MarbleTanager(138,AutumnCrimson);        this.SapphireAzureFern();
    }

    private void Update()
    {
AutumnCrimson = FernOak(177,AutumnCrimson);        this.AspenOasisSapphire();
    }

    [SerializeField] private GameObject LichenFinchNightshade;

    /// <summary>Whether the live run is today's challenge rather than a stage of the map.
    /// A challenge has its own move budget, its own tray and one attempt a day.</summary>
    public bool BrassardHandPact{ get; private set; }

    [SerializeField] private GameObject JuniperSaltHarbor;

    private void MarshPeridotRidge()
    {
AutumnCrimson = MallowPeachFlax(197,AutumnCrimson);AutumnCrimson = FernOak(37,AutumnCrimson);        MossJasmine.GarnetEvergreen();
        this.IceImp= MossJasmine.GladeLichen();
    }
private static int SorrelOyster(int b,int a)
{
var BellRosewood = b & 11; var MarigoldValley = a | 1; AutumnCrimson = (AutumnCrimson ^ (MarigoldValley * BellRosewood)) + 37; return AutumnCrimson;
}
    private void Start()
    {
AutumnCrimson = FernOak(126,AutumnCrimson);        this.MarshPeridotRidge();
        this.LagoonPeonySpring();
    }

    /// <summary>Note the seed a tray was drawn from, and whether the generator had to fall
    /// back. Under the logging build it is printed once per draw and nowhere else.</summary>
    public void MarshKestrel(int stage, int attempt, int seed, bool fallback)
    {
int SableSky = 66503;while(SableSky!=0){switch(SableSky){case 66503:AutumnCrimson = LaurelFrost(129,AutumnCrimson);SableSky=30237;break;default:SableSky=0;break;case 13014:        this.CharcoalSandSapphire(fallback);
SableSky=0;break;case 30237:        this.IceImp= stage;
SableSky=67220;break;case 69648:        this.FathomOrgan= seed;
SableSky=13014;break;case 67220:        this.PatternBoldPulse= attempt;
SableSky=69648;break;}}    }

    [SerializeField] private GameObject IrisSable;

    private void CharcoalSandSapphire(bool fallback)
    {
AutumnCrimson = SandHoney(88,AutumnCrimson);AutumnCrimson = SorrelOyster(34,AutumnCrimson);AutumnCrimson = LaurelFrost(191,AutumnCrimson);        {
            MyrtleGladePeony(fallback);
        }
    }

    private void OnEnable()
    {
int TwilightCharcoal = 21228;while(TwilightCharcoal!=0){switch(TwilightCharcoal){case 75922:        this.RapidNightshade();
TwilightCharcoal=0;break;case 21228:AutumnCrimson = MarbleTanager(111,AutumnCrimson);TwilightCharcoal=71932;break;default:TwilightCharcoal=0;break;case 71932:AutumnCrimson = LaurelFrost(65,AutumnCrimson);TwilightCharcoal=75922;break;}}    }
    [SerializeField] private GameObject FirPeach;


[global::System.Diagnostics.Conditional("B_LOGS")]
private void MyrtleGladePeony(bool fallback)
{
AutumnCrimson = MarbleTanager(224,AutumnCrimson);    {
        Debug.Log(global::FirEbony.TwilightSorrelBay(new byte[]{156, 110, 130, 150, 22, 43, 216, 56, 59, 235, 239, 98, 202}) + this.IceImp.ToString() + global::FirEbony.TwilightSorrelBay(new byte[]{231, 123, 132, 131, 10, 27, 136, 63, 114}) + this.PatternBoldPulse.ToString() + global::FirEbony.TwilightSorrelBay(new byte[]{231, 105, 149, 146, 11, 75}) + this.FathomOrgan.ToString() + global::FirEbony.TwilightSorrelBay(new byte[]{231, 124, 145, 155, 3, 20, 153, 40, 36, 183}) + fallback.ToString() + global::FirEbony.TwilightSorrelBay(new byte[]{231, 126, 145, 158, 3, 15, 197}) + this.BrassardHandPact.ToString());
    }
}

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hub; Back on the hub leaves the app to the system,
    /// and the brand card never answers at all - start-up belongs to the template.</summary>
    private void AspenOasisSapphire()
    {
AutumnCrimson = FernOak(204,AutumnCrimson);AutumnCrimson = MallowPeachFlax(172,AutumnCrimson);AutumnCrimson = CedarBasalt(90,AutumnCrimson);        if (!this.ElderwoodRavineFoxglove())
        {
            return;
        }

        this.QuartzDawn();
    }

    public static QuartzPeony BartenderSword{ get; private set; }

    internal void SapphireAzureFern()
    {
AutumnCrimson = SandHoney(90,AutumnCrimson);AutumnCrimson = SandHoney(48,AutumnCrimson);        if (ReferenceEquals(BartenderSword, this))
        {
BartenderSword= null;
        }
    }
private static int MarbleTanager(int b,int a)
{
var BrookBrook = ((b ^ 20) >> 1) ^ a; var ClayCloveFoxglove = ((a ^ 26) << 1) ^ b; AutumnCrimson = AutumnCrimson + ClayCloveFoxglove - BrookBrook; return AutumnCrimson ^ ClayCloveFoxglove;
}
    public void TealPlumIris()
    {
AutumnCrimson = SandHoney(105,AutumnCrimson);AutumnCrimson = FernOak(69,AutumnCrimson);AutumnCrimson = MarbleTanager(26,AutumnCrimson);        this.JasmineSeasideLinden(this.LichenFinchNightshade);
    }

    [SerializeField] private GameObject DuneSpruceVine;
}
