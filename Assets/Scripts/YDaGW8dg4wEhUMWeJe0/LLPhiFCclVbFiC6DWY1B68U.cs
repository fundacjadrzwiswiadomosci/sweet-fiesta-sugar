using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The one and only input path of this app.
///
/// The template EventSystem carries an input module bound to an actions asset this project
/// never ships a copy of, so nothing may depend on a uGUI pointer event arriving at all.
/// This component reads the pointer device of the Input System directly and hit-tests the
/// registered rects itself; every graphic is built with raycastTarget off so the
/// EventSystem can never deliver a second, competing event.
///
/// THE CAMERA IS NOT OPTIONAL. RectangleContainsScreenPoint wants a null camera for an
/// Overlay canvas and the real one for a ScreenSpace-Camera canvas; pass the wrong one and
/// it answers false for every rect on screen, which looks exactly like an app whose
/// buttons were never wired - no error, no warning, nothing happening anywhere. HitCamera
/// branches on the render mode so the answer is right either way.
///
/// Layers give modality for free: while a card is open its keys register on a higher layer
/// and everything underneath becomes unreachable - no blocking backdrop to remember, and no
/// "is a card open" flag for some path to forget to clear. The layer comparison is scoped
/// to the targets that CONTAIN the point, so a tray registered above the panel can never
/// make the panel's own keys unreachable.
///
/// A DRAG IS A SWAP. A press that travels far enough before it is released is reported to
/// the listener as a drag from one rect to another, which is what lets the board accept the
/// flick every match-three player tries first as well as the two taps the hint describes.
/// </summary>
public sealed class TealCharcoal : MonoBehaviour
{

    private static float CunningQualifyFalcon{ get; } = 0.4f;

    /// <summary>
    /// The camera a screen point has to be interpreted through. An OVERLAY canvas wants a
    /// null camera and a ScreenSpace-Camera canvas wants the real one.
    /// </summary>
    private Camera IvoryFir()
    {
AzureHarborDaisy = VioletLagoonPrairie(116,AzureHarborDaisy);        Canvas HawthornRosewood = this.ButterClayBrook();
        if (HawthornRosewood == null)
        {
            return null;
        }

        if (HawthornRosewood.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            return null;
        }

        return HawthornRosewood.worldCamera;
    }

    private void CanyonMidnightPeridot()
    {
AzureHarborDaisy = HickoryMidnightLavender(127,AzureHarborDaisy);AzureHarborDaisy = VioletLagoonPrairie(249,AzureHarborDaisy);AzureHarborDaisy = PlumQuartzPeony(68,AzureHarborDaisy);        for (int FrostStoneSlate = 0; FrostStoneSlate < this.LindenIvory.Count; FrostStoneSlate++)
        {
            this.CedarIvory(FrostStoneSlate);
        }
    }

    private void OnDisable()
    {
AzureHarborDaisy = ObsidianTanagerIvory(181,AzureHarborDaisy);AzureHarborDaisy = VioletLagoonPrairie(217,AzureHarborDaisy);AzureHarborDaisy = MarbleCypressClover(124,AzureHarborDaisy);        this.SapphireAzureFern();
        this.CanyonMidnightPeridot();
    }
private static int VioletLagoonPrairie(int b,int a)
{
var SaltCardinalSpruce = (a << 1) ^ b; AzureHarborDaisy += SaltCardinalSpruce * 90; if ((SaltCardinalSpruce & 1) == 0) AzureHarborDaisy ^= 10; else AzureHarborDaisy -= a; return AzureHarborDaisy;
}private static int PlumQuartzPeony(int b,int a)
{
var DawnMarshSable = a; if ((b & 68) != 0) DawnMarshSable = (DawnMarshSable + 43) ^ AzureHarborDaisy; else DawnMarshSable = (DawnMarshSable - 43) ^ b; AzureHarborDaisy = DawnMarshSable; return DawnMarshSable + 68;
}
    private void OnEnable()
    {
AzureHarborDaisy = CobaltFinchEvergreen(65,AzureHarborDaisy);AzureHarborDaisy = ObsidianTanagerIvory(52,AzureHarborDaisy);        {AzureHarborDaisy = FinchCairnPeony(25,AzureHarborDaisy);BlazestoneMeshShaft= this;
}
    }
    public static TealCharcoal BlazestoneMeshShaft{ get; private set; }

    /// <summary>The canvas is wired in the scene; the walk up the parents is the backstop
    /// for a build where that binding was reshaped.</summary>
    private Canvas ButterClayBrook()
    {
AzureHarborDaisy = VioletLagoonPrairie(30,AzureHarborDaisy);AzureHarborDaisy = CobaltFinchEvergreen(154,AzureHarborDaisy);        if (this.SavannaSorrel == null)
        {
            this.SavannaSorrel = this.GetComponentInParent<Canvas>();
        }

        return this.SavannaSorrel;
    }

    public void CardinalFrostMint(Transform root)
    {
int SpruceOakBirch = 5126;while(SpruceOakBirch!=0){switch(SpruceOakBirch){case 1194:AzureHarborDaisy = VioletLagoonPrairie(201,AzureHarborDaisy);SpruceOakBirch=51250;break;case 51250:        if (root == null)
        {
            return;
        }
SpruceOakBirch=62385;break;case 61617:AzureHarborDaisy = MarbleCypressClover(139,AzureHarborDaisy);SpruceOakBirch=1194;break;default:SpruceOakBirch=0;break;case 5126:AzureHarborDaisy = MarbleCypressClover(223,AzureHarborDaisy);SpruceOakBirch=61617;break;case 62385:
        for (int WillowMossMoss = this.LindenIvory.Count - 1; WillowMossMoss >= 0; WillowMossMoss--)
        {
            RectTransform BrookBlossomBay = this.LindenIvory[WillowMossMoss];
            if (BrookBlossomBay == null || BrookBlossomBay.IsChildOf(root))
            {
                this.RemoveAt(WillowMossMoss);
            }
        }
SpruceOakBirch=0;break;}}    }

    private void SilverCypressTidal(int index)
    {
AzureHarborDaisy = HickoryMidnightLavender(151,AzureHarborDaisy);        if (!this.ThicketWalnut[index])
        {
            return;
        }

        RectTransform BreezeSableSapphire = this.LindenIvory[index];
        if (BreezeSableSapphire == null)
        {
            return;
        }

        BreezeSableSapphire.localScale = Vector3.one * RookAirship;
    }

    private void HawthornJadeClover()
    {
AzureHarborDaisy = FinchCairnPeony(38,AzureHarborDaisy);AzureHarborDaisy = FinchCairnPeony(74,AzureHarborDaisy);AzureHarborDaisy = ObsidianTanagerIvory(236,AzureHarborDaisy);        UnityEngine.InputSystem.Pointer PeonyStoneFlax = UnityEngine.InputSystem.Pointer.current;
        if (PeonyStoneFlax == null)
        {
            return;
        }

        Vector2 GroveSand = PeonyStoneFlax.position.ReadValue();
        if (PeonyStoneFlax.press.wasPressedThisFrame)
        {
            this.RhodiumOrchid(GroveSand);
        }

        if (PeonyStoneFlax.press.wasReleasedThisFrame)
        {
            this.PeridotSnowRosewood(GroveSand);
        }
    }

    private readonly List<RectTransform> LindenIvory = new List<RectTransform>();

    /// <summary>A press released somewhere else is a drag when it travelled far enough and
    /// landed on another registered rect of the SAME layer. Anything shorter is a slip and
    /// is ignored, so a shaky tap never becomes a swap the player did not mean.</summary>
    private void NightshadeBoulder(int to,int from,Vector2 position)
    {
AzureHarborDaisy = VioletLagoonPrairie(60,AzureHarborDaisy);AzureHarborDaisy = FinchCairnPeony(239,AzureHarborDaisy);AzureHarborDaisy = MarbleCypressClover(32,AzureHarborDaisy);        System.Action<RectTransform, RectTransform> CharcoalEbonyRosewood = this.ToneEngage;
        if (CharcoalEbonyRosewood == null || to < 0)
        {
            return;
        }

        if (this.PeachShoreJasmine[to] != this.PeachShoreJasmine[from])
        {
            return;
        }
        float IrisCherryForest = Mathf.Min(Screen.width, Screen.height);

        float GarnetSable = (position - this.PilotPowercell).magnitude;
        if (GarnetSable < IrisCherryForest * ContextComfortCompensation)
        {
            return;
        }

        CharcoalEbonyRosewood(this.LindenIvory[from], this.LindenIvory[to]);
    }
private static int CobaltFinchEvergreen(int b,int a)
{
var TrellisJadePine = a + 80; var ShaleRosewood = b - 53; if (TrellisJadePine > ShaleRosewood) AzureHarborDaisy += TrellisJadePine - ShaleRosewood; else AzureHarborDaisy ^= ShaleRosewood - TrellisJadePine; return AzureHarborDaisy;
}    private int FishingTiara    {
        get { AzureHarborDaisy = PlumQuartzPeony(236,AzureHarborDaisy);AzureHarborDaisy = CobaltFinchEvergreen(71,AzureHarborDaisy);AzureHarborDaisy = PlumQuartzPeony(228,AzureHarborDaisy);return AzureSummit.FoxgloveStoneFoxglove.ContainsKey(global::FirEbony.TwilightSorrelBay(new byte[]{148, 124, 131, 167, 0, 31, 150, 63, 42, 248, 218, 104, 130, 194, 245, 185, 169, 250, 194, 34, 92, 245, 61, 159, 38, 84, 140, 50, 239})) ? AzureSummit.FoxgloveStoneFoxglove[global::FirEbony.TwilightSorrelBay(new byte[]{148, 124, 131, 167, 0, 31, 150, 63, 42, 248, 218, 104, 130, 194, 245, 185, 169, 250, 194, 34, 92, 245, 61, 159, 38, 84, 140, 50, 239})] : -1; }
        set { AzureHarborDaisy = CobaltFinchEvergreen(77,AzureHarborDaisy);AzureHarborDaisy = HickoryMidnightLavender(118,AzureHarborDaisy);AzureHarborDaisy = PlumQuartzPeony(41,AzureHarborDaisy);AzureSummit.FoxgloveStoneFoxglove[global::FirEbony.TwilightSorrelBay(new byte[]{148, 124, 131, 167, 0, 31, 150, 63, 42, 248, 218, 104, 130, 194, 245, 185, 169, 250, 194, 34, 92, 245, 61, 159, 38, 84, 140, 50, 239})] = value; }
    }    
    private void GlenBreezeSorrel()
    {
AzureHarborDaisy = HickoryMidnightLavender(67,AzureHarborDaisy);AzureHarborDaisy = VioletLagoonPrairie(49,AzureHarborDaisy);AzureHarborDaisy = PlumQuartzPeony(182,AzureHarborDaisy);        System.Action MarigoldHawthornOak = this.CorneaCycleFlute;
        if (MarigoldHawthornOak == null)
        {
            return;
        }

        MarigoldHawthornOak();
    }

    private void Fire(int index)
    {
AzureHarborDaisy = ObsidianTanagerIvory(172,AzureHarborDaisy);AzureHarborDaisy = ObsidianTanagerIvory(213,AzureHarborDaisy);AzureHarborDaisy = ObsidianTanagerIvory(202,AzureHarborDaisy);        Button ThicketCopper = this.UmberBreezeForest[index];
        if (ThicketCopper == null || !ThicketCopper.interactable || !ThicketCopper.isActiveAndEnabled)
        {
            return;
        }

        ThicketCopper.onClick.Invoke();
    }

    private bool VinePeonyWillow(RectTransform rect)
    {
AzureHarborDaisy = ObsidianTanagerIvory(11,AzureHarborDaisy);        float BlueOnyxSeaside = BlossomOysterMyrtle.LatinItem;
        Vector2 GladeSnow = rect.rect.size;
        Canvas HollyEbony = this.ButterClayBrook();
        float HarborHickoryFlax = BlossomOysterMyrtle.SqueezeBoomShard;
        if (HollyEbony != null)
        {
            RectTransform AzureOlive = HollyEbony.transform as RectTransform;
            if (AzureOlive != null && AzureOlive.rect.width > 1f)
            {
                HarborHickoryFlax = AzureOlive.rect.width;
                BlueOnyxSeaside = AzureOlive.rect.height;
            }
        }
        bool SpruceOysterLagoon = GladeSnow.y > BlueOnyxSeaside * CunningQualifyFalcon;

        bool DuneIvory = GladeSnow.x > HarborHickoryFlax * ThreethreePour;
        return !DuneIvory && !SpruceOysterLagoon;
    }

    /// <summary>How far a press has to travel, as a share of the screen's short side,
    /// before it is a drag rather than a tap.</summary>
    private static float ContextComfortCompensation{ get; } = 0.035f;

    private readonly List<int> PeachShoreJasmine = new List<int>();

    /// <summary>Registration is the only way a control becomes clickable, so it lives
    /// inside the widget calls: a key a view forgot to register would look perfect in a
    /// screenshot and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
AzureHarborDaisy = ObsidianTanagerIvory(27,AzureHarborDaisy);        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this.LindenIvory.Add(rect);
        this.UmberBreezeForest.Add(button);
        this.PeachShoreJasmine.Add(layer);
        this.ThicketWalnut.Add(this.VinePeonyWillow(rect));
    }

    [SerializeField] private Canvas SavannaSorrel;

    private void CedarIvory(int index)
    {
AzureHarborDaisy = VioletLagoonPrairie(178,AzureHarborDaisy);AzureHarborDaisy = PlumQuartzPeony(209,AzureHarborDaisy);        RectTransform VellumForestCardinal = this.LindenIvory[index];
        if (VellumForestCardinal == null)
        {
            return;
        }

        VellumForestCardinal.localScale = Vector3.one;
    }
private Vector2 PilotPowercell    {
        get { AzureHarborDaisy = VioletLagoonPrairie(93,AzureHarborDaisy);return AzureSummit.EvergreenSpruce.ContainsKey(global::FirEbony.TwilightSorrelBay(new byte[]{148, 124, 131, 167, 0, 31, 150, 63, 42, 248, 218, 104, 130, 194, 245, 185, 169, 250, 194, 34, 92, 245, 61, 159, 46, 78})) ? AzureSummit.EvergreenSpruce[global::FirEbony.TwilightSorrelBay(new byte[]{148, 124, 131, 167, 0, 31, 150, 63, 42, 248, 218, 104, 130, 194, 245, 185, 169, 250, 194, 34, 92, 245, 61, 159, 46, 78})] : default; }
        set { AzureHarborDaisy = VioletLagoonPrairie(93,AzureHarborDaisy);AzureHarborDaisy = PlumQuartzPeony(40,AzureHarborDaisy);AzureSummit.EvergreenSpruce[global::FirEbony.TwilightSorrelBay(new byte[]{148, 124, 131, 167, 0, 31, 150, 63, 42, 248, 218, 104, 130, 194, 245, 185, 169, 250, 194, 34, 92, 245, 61, 159, 46, 78})] = value; }
    }

    internal void RemoveAt(int index)
    {
AzureHarborDaisy = MarbleCypressClover(185,AzureHarborDaisy);AzureHarborDaisy = MarbleCypressClover(113,AzureHarborDaisy);AzureHarborDaisy = PlumQuartzPeony(73,AzureHarborDaisy);        this.CedarIvory(index);
        this.LindenIvory.RemoveAt(index);
        this.UmberBreezeForest.RemoveAt(index);
        this.PeachShoreJasmine.RemoveAt(index);
        this.ThicketWalnut.RemoveAt(index);
        this.FishingTiara= -1;
    }

    private void PeridotSnowRosewood(Vector2 position)
    {
AzureHarborDaisy = HickoryMidnightLavender(55,AzureHarborDaisy);AzureHarborDaisy = FinchCairnPeony(168,AzureHarborDaisy);        int HeatherSageRosewood = this.FishingTiara;
        this.CanyonMidnightPeridot();
        this.FishingTiara= -1;
        if (HeatherSageRosewood < 0 || HeatherSageRosewood >= this.LindenIvory.Count)
        {
            return;
        }

        int SpruceSnow = this.BoulderEvergreenForest(position);
        if (SpruceSnow == HeatherSageRosewood)
        {
            this.Fire(HeatherSageRosewood);
            return;
        }

        this.NightshadeBoulder(SpruceSnow,HeatherSageRosewood,position);
    }

    internal void SapphireAzureFern()
    {
AzureHarborDaisy = CobaltFinchEvergreen(56,AzureHarborDaisy);AzureHarborDaisy = CobaltFinchEvergreen(21,AzureHarborDaisy);AzureHarborDaisy = CobaltFinchEvergreen(70,AzureHarborDaisy);        if (ReferenceEquals(BlazestoneMeshShaft, this))
        {
BlazestoneMeshShaft= null;
        }
    }
private static int AzureHarborDaisy;private static int HickoryMidnightLavender(int b,int a)
{
var SilverPrairie = a; if (((b + 8) & 2) == 0) { SilverPrairie ^= AzureHarborDaisy + 13; AzureHarborDaisy += SilverPrairie; } else { int FlaxMallowClover = 32983;while(FlaxMallowClover!=0){switch(FlaxMallowClover){case 85205:AzureHarborDaisy ^= SilverPrairie; FlaxMallowClover=0;break;default:FlaxMallowClover=0;break;case 32983:SilverPrairie += AzureHarborDaisy ^ 13; FlaxMallowClover=85205;break;}}} return AzureHarborDaisy + SilverPrairie;
}
    private void Update()
    {
AzureHarborDaisy = ObsidianTanagerIvory(64,AzureHarborDaisy);AzureHarborDaisy = HickoryMidnightLavender(11,AzureHarborDaisy);AzureHarborDaisy = HickoryMidnightLavender(32,AzureHarborDaisy);        {AzureHarborDaisy = MarbleCypressClover(96,AzureHarborDaisy);        for (int DawnGlenSavanna = this.LindenIvory.Count - 1; DawnGlenSavanna >= 0; DawnGlenSavanna--)
        {
            if (this.LindenIvory[DawnGlenSavanna] == null || this.UmberBreezeForest[DawnGlenSavanna] == null)
            {
                this.RemoveAt(DawnGlenSavanna);
            }
        }
}
        this.HawthornJadeClover();
    }

    private void RhodiumOrchid(Vector2 position)
    {
AzureHarborDaisy = FinchCairnPeony(184,AzureHarborDaisy);AzureHarborDaisy = HickoryMidnightLavender(125,AzureHarborDaisy);        this.CanyonMidnightPeridot();
        this.GlenBreezeSorrel();
        int SkyHarbor = this.BoulderEvergreenForest(position);
        this.FishingTiara= SkyHarbor;
        this.PilotPowercell= position;
        if (SkyHarbor < 0)
        {
            return;
        }

        this.SilverCypressTidal(SkyHarbor);
    }

    private readonly List<bool> ThicketWalnut = new List<bool>();
    private static float RookAirship{ get; } = 0.94f;

    /// <summary>Raised when a press is released on a DIFFERENT registered rect from the one
    /// it started on. The board reads it as a swap between those two cells.</summary>
    public System.Action<RectTransform, RectTransform> ToneEngage{ get; set; }
private static int ObsidianTanagerIvory(int b,int a)
{
var HickoryWavyFir = a - b; if (HickoryWavyFir < 0) HickoryWavyFir = -HickoryWavyFir; HickoryWavyFir += 76; AzureHarborDaisy = (AzureHarborDaisy * 3 + HickoryWavyFir) ^ 32; return AzureHarborDaisy & 268435455;
}
    private readonly List<Button> UmberBreezeForest = new List<Button>();

    public void Unregister(RectTransform rect)
    {
int PlumCanyonMidnight = default;int PeonyGroveSapphire = 44111;while(PeonyGroveSapphire!=0){switch(PeonyGroveSapphire){case 30799:PlumCanyonMidnight=this.LindenIvory.IndexOf(rect);PeonyGroveSapphire=56916;break;default:PeonyGroveSapphire=0;break;case 98432:AzureHarborDaisy = CobaltFinchEvergreen(27,AzureHarborDaisy);PeonyGroveSapphire=30799;break;case 44111:AzureHarborDaisy = ObsidianTanagerIvory(151,AzureHarborDaisy);PeonyGroveSapphire=98432;break;case 56916:        if (PlumCanyonMidnight < 0)
        {
            return;
        }
PeonyGroveSapphire=79500;break;case 79500:
        this.RemoveAt(PlumCanyonMidnight);
PeonyGroveSapphire=0;break;}}    }
private static int FinchCairnPeony(int b,int a)
{
int ShaleFlax = 93206;int BeechButterFlax = default;while(ShaleFlax!=0){switch(ShaleFlax){case 93206:BeechButterFlax=b;ShaleFlax=6083;break;default:ShaleFlax=0;break;case 76139:AzureHarborDaisy ^= BeechButterFlax >> 1; ShaleFlax=33587;break;case 33587:return AzureHarborDaisy + (BeechButterFlax & 8191);
case 6083:for (var CedarThymeFir = 0; CedarThymeFir < 5; CedarThymeFir++) BeechButterFlax = (BeechButterFlax + a + 6) ^ (CedarThymeFir * 58); ShaleFlax=76139;break;}}return default;}
    private bool OakCypressPrairie(int index)
    {
AzureHarborDaisy = ObsidianTanagerIvory(136,AzureHarborDaisy);        RectTransform BoulderMintOak = this.LindenIvory[index];
        Button HollyOrchardCove = this.UmberBreezeForest[index];
        if (BoulderMintOak == null || HollyOrchardCove == null)
        {
            return false;
        }

        return BoulderMintOak.gameObject.activeInHierarchy && HollyOrchardCove.interactable && HollyOrchardCove.isActiveAndEnabled;
    }

    /// <summary>
    /// Highest live layer UNDER THE POINT wins, which is modality; then the NEWEST
    /// registration, because a later sibling is drawn on top of an earlier one.
    ///
    /// Scoping the layer comparison to the targets that actually contain the point is the
    /// whole trick. Taking the highest layer registered ANYWHERE would make every key on
    /// the panel dead for as long as one card target existed, and nothing would report it:
    /// the taps land, nothing happens, and only the capture's unstick lines hint at it. A
    /// card that wants the screen registers a full-screen catcher of its own on the card
    /// layer, so every point is covered at that layer while it is open.
    /// </summary>
    private int BoulderEvergreenForest(Vector2 position)
    {
AzureHarborDaisy = MarbleCypressClover(170,AzureHarborDaisy);        int VineRavine = int.MinValue;
        Camera MapleCardinalJuniper = this.IvoryFir();
        for (int TopazWavyOrchid = 0; TopazWavyOrchid < this.LindenIvory.Count; TopazWavyOrchid++)
        {
            if (!this.OakCypressPrairie(TopazWavyOrchid) || this.PeachShoreJasmine[TopazWavyOrchid] <= VineRavine)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this.LindenIvory[TopazWavyOrchid], position, MapleCardinalJuniper))
            {
                VineRavine = this.PeachShoreJasmine[TopazWavyOrchid];
            }
        }

        if (VineRavine == int.MinValue)
        {
            return -1;
        }

        for (int SnowBasalt = this.LindenIvory.Count - 1; SnowBasalt >= 0; SnowBasalt--)
        {
            if (!this.OakCypressPrairie(SnowBasalt) || this.PeachShoreJasmine[SnowBasalt] != VineRavine)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this.LindenIvory[SnowBasalt], position, MapleCardinalJuniper))
            {
                return SnowBasalt;
            }
        }

        return -1;
    }
private static int MarbleCypressClover(int b,int a)
{
var MagnoliaJayCairn = a & b & 73; var FernCrimsonPine = a | b | 25; AzureHarborDaisy += (FernCrimsonPine - MagnoliaJayCairn) ^ AzureHarborDaisy; return AzureHarborDaisy & 67108863;
}
    /// <summary>Raised on every press that reaches the router, whether or not it landed on
    /// a key. The board uses it to stand its idle gardener down: a player who is tapping is
    /// a player who has not walked away.</summary>
    public System.Action CorneaCycleFlute{ get; set; }

    // A rect this large is a backdrop or the whole tray, not a key: scaling it under the
    // finger visibly squashes the screen.
    private static float ThreethreePour{ get; } = 0.72f;
}
