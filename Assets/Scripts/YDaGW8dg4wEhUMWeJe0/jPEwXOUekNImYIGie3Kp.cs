using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity stores an asset reference as a GUID, so these bindings survive every
/// renaming pass - which is exactly why nothing in this project looks an image up by name
/// or by path.
///
/// The ONLY serialized references here are ASSETS. A reference to another MonoBehaviour
/// would be stored as a scene fileID, and a pass that reshapes that class can orphan the
/// binding so the field silently resolves to null; every script that needs another script
/// reaches it through its Instance instead.
///
/// The art budget is the fixed drawing contract and nothing else exists: two backdrops, one
/// abstract mark, two navigation glyphs, the five drawn sweets and two key faces. Every
/// plate, chip, rim, ring, tray cell, meter, star and card in this garden is cut from the
/// ENGINE nine-slice instead - the one surface that takes this palette cleanly and the one
/// that can never go missing.
/// </summary>
public sealed class AspenBoulder : MonoBehaviour
{

    /// <summary>The garden mark: three candy drops in a trefoil with a leaf. It carries no
    /// letters, here or anywhere - the name of this app exists only in the project
    /// settings.</summary>
    public Sprite LatticeEvidenceAudio{ get { EmberSpring = ZinniaTrellisCove(40,EmberSpring);EmberSpring = BurrowTrellisBlossom(124,EmberSpring);EmberSpring = LavenderTanagerBay(19,EmberSpring);return this.MarigoldCoral; } }
    [SerializeField] private Sprite MeadowMaple;

    [SerializeField] private Sprite CharcoalSnow;
private static int EmberSpring;
    [SerializeField] private Sprite MarigoldCoral;

    public TMP_FontAsset MidfielderPrettyCavern{ get { EmberSpring = ZinniaTrellisCove(140,EmberSpring);EmberSpring = ZinniaTrellisCove(64,EmberSpring);EmberSpring = DuskOasisNightshade(153,EmberSpring);return this.RidgeSable; } }

    /// <summary>The drawn rectangular key face. Keys draw it through its own nine-slice
    /// border so its painted rim keeps its size at any width.</summary>
    public Sprite HazardStoryline{ get { EmberSpring = ZinniaTrellisCove(38,EmberSpring);EmberSpring = BurrowTrellisBlossom(102,EmberSpring);EmberSpring = DuskOasisNightshade(244,EmberSpring);return this.WavyOnyxHickory; } }

    private void OnDisable()
    {
EmberSpring = BurrowTrellisBlossom(98,EmberSpring);EmberSpring = LavenderTanagerBay(179,EmberSpring);EmberSpring = BurrowTrellisBlossom(235,EmberSpring);        {EmberSpring = DuskOasisNightshade(185,EmberSpring);        if (ReferenceEquals(PerhapsYarn, this))
        {
PerhapsYarn= null;
        }
}
    }

    [SerializeField] private Sprite CherryThymeCherry;

    [SerializeField] private Sprite ButterAmberSapphire;

    /// <summary>The drawn round key face, worn by the header pills of the board.</summary>
    public Sprite DismissFurther{ get { EmberSpring = BurrowTrellisBlossom(75,EmberSpring);EmberSpring = LavenderTanagerBay(175,EmberSpring);return this.DunePeach; } }

    [SerializeField] private Sprite DunePeach;

    /// <summary>Two candy sticks forming a pause mark. Symmetric, never mirrored.</summary>
    public Sprite ExpandFireworksBroad{ get { EmberSpring = BurrowTrellisBlossom(134,EmberSpring);return this.CharcoalSnow; } }

    /// <summary>The engine nine-slice every plate, chip, cell and ring is cut from. A
    /// built-in sprite can never go missing, and its corner radius is a number rather than
    /// a drawing, which is what lets one kit carry the whole app.</summary>
    public Sprite TheaterPelvisNeed{ get { EmberSpring = LavenderTanagerBay(102,EmberSpring);return this.OlivePeony; } }
private static int LavenderTanagerBay(int b,int a)
{
var ButterTwilight = (a & 23) ^ (b | 27); var TanagerElm = ButterTwilight ^ (EmberSpring >> 1); EmberSpring = TanagerElm + ButterTwilight; return EmberSpring;
}private static int ZinniaTrellisCove(int b,int a)
{
var CobaltRhodium = a ^ (b * 74); for (var AspenFinchSapphire = 0; AspenFinchSapphire < 3; AspenFinchSapphire++) CobaltRhodium = (CobaltRhodium * 46) ^ EmberSpring; EmberSpring = CobaltRhodium; return CobaltRhodium;
}
    /// <summary>The garden one step closer, behind the tray.</summary>
    public Sprite LoyalNewsPunt{ get { EmberSpring = ZinniaTrellisCove(210,EmberSpring);EmberSpring = DuskOasisNightshade(85,EmberSpring);return this.SavannaHolly(this.MeadowMaple,this.PrairieCrimsonJasmine); } }

    public static AspenBoulder PerhapsYarn{ get; private set; }

    [SerializeField] private Sprite SlateMaple;

    private void OnEnable()
    {
EmberSpring = DuskOasisNightshade(146,EmberSpring);EmberSpring = BurrowTrellisBlossom(76,EmberSpring);        {EmberSpring = BurrowTrellisBlossom(104,EmberSpring);PerhapsYarn= this;
}
    }

    /// <summary>
    /// A picture is only worth stretching across a screen if it was really drawn as one.
    /// Only one backdrop is on the fixed art contract, so the other can come back from the
    /// spare-art stage a couple of hundred pixels wide; spread over 2400 units that is a
    /// blurry smear, and no gate catches it. Below the floor the picture is refused here
    /// and the real backdrop is used instead, so the worst case is the same garden twice
    /// under two different washes rather than a broken screen.
    /// </summary>
    internal Sprite SavannaHolly(Sprite spare,Sprite wanted)
    {
int DawnClove = 38887;while(DawnClove!=0){switch(DawnClove){default:DawnClove=0;break;case 89205:EmberSpring = BurrowTrellisBlossom(78,EmberSpring);DawnClove=1585;break;case 4925:EmberSpring = BurrowTrellisBlossom(46,EmberSpring);DawnClove=89205;break;case 38887:EmberSpring = LavenderTanagerBay(46,EmberSpring);DawnClove=4925;break;case 27546:
        if (this.HavenHickoryPlum(spare))
        {
            return spare;
        }
DawnClove=79858;break;case 79858:
        return null;
case 1585:        if (this.HavenHickoryPlum(wanted))
        {
            return wanted;
        }
DawnClove=27546;break;}}return default;    }

    /// <summary>The garden terrace, behind the hub and every sheet.</summary>
    public Sprite JockeyDraw{ get { EmberSpring = ZinniaTrellisCove(107,EmberSpring);EmberSpring = BurrowTrellisBlossom(55,EmberSpring);return this.SavannaHolly(this.PrairieCrimsonJasmine,this.MeadowMaple); } }

    [SerializeField] private Sprite PeridotMyrtleBramble;
private void BayMarshCanyon()
{
int GraniteCoralSpire = 71746;while(GraniteCoralSpire!=0){switch(GraniteCoralSpire){case 71746:    EmberSpring = LavenderTanagerBay(123,EmberSpring);
GraniteCoralSpire=53533;break;default:GraniteCoralSpire=0;break;case 53533:    EmberSpring = LavenderTanagerBay(221,EmberSpring);
GraniteCoralSpire=38559;break;case 38559:    EmberSpring = BurrowTrellisBlossom(157,EmberSpring);
GraniteCoralSpire=0;break;}}}
    [SerializeField] private Sprite CoveLagoonSpring;

    private bool HavenHickoryPlum(Sprite sprite)
    {
EmberSpring = LavenderTanagerBay(168,EmberSpring);EmberSpring = LavenderTanagerBay(201,EmberSpring);        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= BlossomOysterMyrtle.TravelQuest;
    }
private static int BurrowTrellisBlossom(int b,int a)
{
var SpringAshCove = a + b; var HickoryBrook = SpringAshCove ^ 7; var OysterPlumSapphire = HickoryBrook * 46; EmberSpring = (EmberSpring ^ OysterPlumSapphire) - (SpringAshCove & 31); return EmberSpring & 536870911;
}
    [SerializeField] private Sprite WavyOnyxHickory;

    [SerializeField] private TMP_FontAsset RidgeSable;

    [SerializeField] private Sprite PrairieCrimsonJasmine;

    [SerializeField] private Sprite BeechBark;

    /// <summary>A candy cottage seen head on. Symmetric, so it is never mirrored.</summary>
    public Sprite AdobeLatinTopic{ get { EmberSpring = LavenderTanagerBay(21,EmberSpring);return this.BeechBark; } }

    [SerializeField] private Sprite OlivePeony;

    /// <summary>
    /// One drawn sweet. All five are front on and symmetric, so no sweet is ever mirrored
    /// or rotated: the suits are told apart by shape AND by their own accent colour, and a
    /// flipped sweet would read as a sixth suit that does not exist.
    /// </summary>
    public Sprite FrostJasmine(int index)
    {
BayMarshCanyon();        if (index <= 0)
        {
            return this.PeridotMyrtleBramble;
        }

        if (index == 1)
        {
            return this.CherryThymeCherry;
        }

        if (index == 2)
        {
            return this.CoveLagoonSpring;
        }

        if (index == 3)
        {
            return this.ButterAmberSapphire;
        }

        return this.SlateMaple;
    }
private static int DuskOasisNightshade(int b,int a)
{
var WalnutBasaltHeather = unchecked(a * a + b * 25); var BrookRidgeIvy = unchecked(WalnutBasaltHeather ^ (WalnutBasaltHeather >> 4) ^ 50); EmberSpring = EmberSpring + BrookRidgeIvy; return EmberSpring;
}}
