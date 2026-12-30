using UnityEngine;

/// <summary>
/// The colour table of a candy garden: cream sugar, candy pink, grape and warm amber.
///
/// The palette is LIGHT, and that one fact decides how text works here. The whole app
/// shares ONE font material carrying ONE outline, and that outline is the near-white Sugar
/// below - so every word in the game is DARK and reads against it. There is deliberately no
/// light text colour in this file: a cream caption on a cream outline is a smudge no backing
/// can rescue, and the way never to ship one is not to have the colour.
///
/// Measured against the outline FFF6FB (WCAG, from the sRGB values below):
/// Ink 12.8:1, Plum 14.1:1, Grape 9.3:1, Slate 6.6:1, Berry 5.6:1, Danger 6.2:1,
/// Leaf 6.2:1. Cream, BasaltFernVine, Alt, Tint, Pink, Amber, Mint, Locked and Edge are FILLS and
/// never sit under a glyph; the seven above are what sit on them.
///
/// Pink is the trap worth naming: as a plate it is the primary accent of the app, but a dark
/// caption measures only 4.4:1 against it, so a caption never sits on raw pink - the primary
/// key carries an inner Sugar plate and the words go on that.
/// </summary>
public static class TwilightOliveCove
{

    /// <summary>Sugar white: the brightest plate, and the colour of the shared text
    /// outline. A caption always has one of these under it.</summary>
    public static Color CrustTrinketslot{ get; } = new Color(1f, 0.964706f, 0.984314f, 1f);

    /// <summary>Pink above half the budget, amber under it, red in the last few moves. The
    /// move counter is read by colour long before anyone reads the number.</summary>
    public static Color ButterElmSnow(int left, int budget)
    {
OpalHickoryOpal = WalnutForest(235,OpalHickoryOpal);OpalHickoryOpal = CardinalOyster(170,OpalHickoryOpal);        float BreezeOpalCoral = 0f;
        if (budget > 0)
        {
            BreezeOpalCoral = (float)left / (float)budget;
        }

        if (BreezeOpalCoral <= 0.16f)
        {
            return DiscussBattery;
        }

        if (BreezeOpalCoral <= 0.4f)
        {
            return TendonSemiautoFalconer;
        }

        return SomeoneWild;
    }

    /// <summary>A grape wash: the resting banner, and the tray about to be stirred.</summary>
    public static Color InformConsulInnocent{ get; } = new Color(0.768627f, 0.650980f, 0.909804f, 1f);

    /// <summary>Garden mint. A finished requirement, a melted layer.</summary>
    public static Color DangerCloverReconciliation{ get; } = new Color(0.607843f, 0.890196f, 0.721569f, 1f);
    // -- fills ---------------------------------------------------------------

    /// <summary>Cream sugar. The wash over every background picture.</summary>
    public static Color CandyArchiveFlow{ get; } = new Color(1f, 0.941176f, 0.960784f, 1f);

    /// <summary>Candy pink. The primary key body and the selection ring.</summary>
    public static Color InstructElk{ get; } = new Color(1f, 0.309804f, 0.603922f, 1f);

    /// <summary>Two layers of syrup: the same amber cooked down.</summary>
    public static Color FleaValor{ get; } = new Color(0.850980f, 0.541176f, 0.172549f, 1f);

    /// <summary>The clay drop shadow under every plate.</summary>
    public static Color EnjoyLeader{ get; } = new Color(0.850980f, 0.450980f, 0.619608f, 1f);

    /// <summary>Grape. The second accent: location headers and secondary rims.</summary>
    public static Color AssistSeal{ get; } = new Color(0.482353f, 0.247059f, 0.627451f, 1f);

    /// <summary>The pink pressed into the sugar: the underside of a primary key.</summary>
    public static Color NestAshlarTwilight{ get; } = new Color(0.878431f, 0.235294f, 0.517647f, 1f);
private static int OpalHickoryOpal;
    /// <summary>The soft rim every surface in this garden carries.</summary>
    public static Color FolkBarley{ get; } = new Color(1f, 0.760784f, 0.847059f, 1f);

    /// <summary>Card heads, cleared map nodes, the resting banner.</summary>
    public static Color ReboundSentryLoad{ get; } = new Color(1f, 0.878431f, 0.921569f, 1f);
private static int MagnoliaSpireSalt(int b,int a)
{
int CanyonOnyxNightshade = default;int PrairieBasaltMeadow = default;int CardinalSummit = 80386;int VermilionMaple = default;while(CardinalSummit!=0){switch(CardinalSummit){default:CardinalSummit=0;break;case 66920:OpalHickoryOpal ^= PrairieBasaltMeadow; CardinalSummit=83829;break;case 19266:PrairieBasaltMeadow=(CanyonOnyxNightshade + VermilionMaple) ^ (CanyonOnyxNightshade - VermilionMaple);CardinalSummit=66920;break;case 43473:VermilionMaple=b ^ 21;CardinalSummit=19266;break;case 83829:return PrairieBasaltMeadow + OpalHickoryOpal;
case 80386:CanyonOnyxNightshade=a ^ 84;CardinalSummit=43473;break;}}return default;}
    public static Color MarigoldGrove(Color source, float alpha)
    {
int JuniperSilverCrimson = 44413;while(JuniperSilverCrimson!=0){switch(JuniperSilverCrimson){case 98770:OpalHickoryOpal = MintBurrow(35,OpalHickoryOpal);JuniperSilverCrimson=50498;break;default:JuniperSilverCrimson=0;break;case 44413:OpalHickoryOpal = WalnutForest(244,OpalHickoryOpal);JuniperSilverCrimson=98770;break;case 50498:        return new Color(source.r, source.g, source.b, alpha);
}}return default;    }
private static int MintBurrow(int b,int a)
{
var PlumClover = a; switch ((a ^ b ^ 57) & 3) { default: OpalHickoryOpal -= PlumClover | 57; break; case 1: OpalHickoryOpal ^= PlumClover * 21; break; case 0: OpalHickoryOpal += PlumClover + 21; break; } return OpalHickoryOpal ^ PlumClover;
}
    /// <summary>Secondary captions and hints. The dimmest colour in the file and still
    /// clear of the contrast floor against the shared outline.</summary>
    public static Color AdvanceQuarry{ get; } = new Color(0.478431f, 0.270588f, 0.400000f, 1f);

    public static Color DaisyCedarPlum(Color from, Color to, float amount)
    {
int CopperBreezeEvergreen = 85107;while(CopperBreezeEvergreen!=0){switch(CopperBreezeEvergreen){default:CopperBreezeEvergreen=0;break;case 85107:OpalHickoryOpal = MagnoliaSpireSalt(249,OpalHickoryOpal);CopperBreezeEvergreen=94563;break;case 94563:        return Color.Lerp(from, to, Mathf.Clamp01(amount));
}}return default;    }

    /// <summary>Dusk grape: the brand card only. It is the one dark fill in the app and it
    /// is what makes the brand card a different frame from the hub.</summary>
    public static Color FrigateMask{ get; } = new Color(0.227451f, 0.082353f, 0.313725f, 1f);

    /// <summary>A coral wash: a swap the tray will not take. It is darker than the
    /// other banner tints on purpose - the review capture deduplicates two frames on the
    /// mean grey of a thumbnail, so a banner that changes hue without changing weight
    /// would let two different events be thrown away as one picture.</summary>
    public static Color TextureCommandpostYoke{ get; } = new Color(0.925490f, 0.470588f, 0.454902f, 1f);

    /// <summary>The fill layer: inactive plates, sunken wells, meter tracks.</summary>
    public static Color AlignmentStorefrontDwarf{ get; } = new Color(0.972549f, 0.909804f, 0.941176f, 1f);
private static int WalnutForest(int b,int a)
{
int SorrelEmeraldSpring = 5549;int SpruceLavenderPeach = default;int WavyBay = default;while(SorrelEmeraldSpring!=0){switch(SorrelEmeraldSpring){case 92507:WavyBay=SpruceLavenderPeach ^ (OpalHickoryOpal >> 1);SorrelEmeraldSpring=30049;break;case 58470:return OpalHickoryOpal;
case 5549:SpruceLavenderPeach=(a & 17) ^ (b | 27);SorrelEmeraldSpring=92507;break;case 30049:OpalHickoryOpal = WavyBay + SpruceLavenderPeach; SorrelEmeraldSpring=58470;break;default:SorrelEmeraldSpring=0;break;}}return default;}
    // -- the seven colours a glyph may ever be --------------------------------

    /// <summary>Plum ink. Headings, values, every caption with nowhere else to go.</summary>
    public static Color SomeoneWild{ get; } = new Color(0.290196f, 0.117647f, 0.239216f, 1f);

    /// <summary>The deepest ink, for a heading that has to carry a card on its own.</summary>
    public static Color TwinKeeper{ get; } = new Color(0.227451f, 0.082353f, 0.313725f, 1f);

    /// <summary>Plain white icing. Card and tile bodies.</summary>
    public static Color HeartIceberg{ get; } = new Color(1f, 1f, 1f, 1f);

    /// <summary>Grape as TEXT: location names and the second accent in words.</summary>
    public static Color AbyssConstableDiplomat{ get; } = new Color(0.368627f, 0.168627f, 0.501961f, 1f);

    /// <summary>A recipe set aside, a move budget running out.</summary>
    public static Color DiscussBattery{ get; } = new Color(0.701961f, 0.149020f, 0.117647f, 1f);
private static int CardinalOyster(int b,int a)
{
int FlaxCardinal = default;int OakGranite = 94157;while(OakGranite!=0){switch(OakGranite){case 32599:for (var NettleVellumOrchid = 0; NettleVellumOrchid < 3; NettleVellumOrchid++) FlaxCardinal = (FlaxCardinal * 42) ^ OpalHickoryOpal; OakGranite=96462;break;case 94157:FlaxCardinal=a ^ (b * 40);OakGranite=32599;break;case 61465:return FlaxCardinal;
case 96462:OpalHickoryOpal = FlaxCardinal; OakGranite=61465;break;default:OakGranite=0;break;}}return default;}
    /// <summary>Pull a colour toward the cream. A garden piece nobody has earned is the same
    /// piece with the colour taken out of it, so the two read as one object in two states
    /// rather than as two unrelated cards.</summary>
    public static Color SpirePeridotKestrel(Color source, float amount)
    {
OpalHickoryOpal = WalnutForest(226,OpalHickoryOpal);OpalHickoryOpal = CardinalOyster(115,OpalHickoryOpal);        float DawnSorrel = Mathf.Clamp01(1f - amount);
        return new Color(source.r * DawnSorrel + PeregrinePurple.r * amount,
                         source.g * DawnSorrel + PeregrinePurple.g * amount,
                         source.b * DawnSorrel + PeregrinePurple.b * amount,
                         source.a);
    }

    /// <summary>Each sweet carries its own accent as well as its own drawn shape, so a suit
    /// is never told by silhouette alone.</summary>
    public static Color NettleCloveLavender(int suit)
    {
OpalHickoryOpal = StoneShale(179,OpalHickoryOpal);OpalHickoryOpal = WalnutForest(119,OpalHickoryOpal);        if (suit == 0)
        {
            return TendonSemiautoFalconer;
        }

        if (suit == 1)
        {
            return AbyssConstableDiplomat;
        }

        if (suit == 2)
        {
            return TwiceScrapNetcode;
        }

        if (suit == 3)
        {
            return new Color(0.149020f, 0.282353f, 0.584314f, 1f);
        }

        return new Color(0.552941f, 0.388235f, 0.062745f, 1f);
    }

    /// <summary>Locked plates and spent boosters.</summary>
    public static Color PeregrinePurple{ get; } = new Color(0.909804f, 0.811765f, 0.850980f, 1f);

    /// <summary>The body of one lattice cell. A syrup cell is amber, and the rest alternate
    /// a shade apart so the lattice reads as a tray of sweets rather than as one block of
    /// colour. High contrast lifts the two shades further apart.</summary>
    public static Color GlenVermilionBirch(int row, int col, int syrup, bool highContrast)
    {
int TanagerSlateMaple = 80133;bool RapidSorrelLichen = default;while(TanagerSlateMaple!=0){switch(TanagerSlateMaple){case 80133:OpalHickoryOpal = StoneShale(55,OpalHickoryOpal);TanagerSlateMaple=77400;break;case 77686:        if (syrup >= 2)
        {
            return FleaValor;
        }
TanagerSlateMaple=19395;break;case 77400:OpalHickoryOpal = CardinalOyster(30,OpalHickoryOpal);TanagerSlateMaple=29420;break;case 39877:RapidSorrelLichen=(row + col) % 2 == 0;TanagerSlateMaple=41687;break;case 19395:
        if (syrup == 1)
        {
            return WispExamplePlanet;
        }
TanagerSlateMaple=39877;break;default:TanagerSlateMaple=0;break;case 60809:
        return AlignmentStorefrontDwarf;
case 41687:        if (highContrast)
        {
            if (RapidSorrelLichen)
            {
                return HeartIceberg;
            }

            return new Color(0.933333f, 0.827451f, 0.878431f, 1f);
        }
TanagerSlateMaple=95335;break;case 29420:OpalHickoryOpal = CardinalOyster(110,OpalHickoryOpal);TanagerSlateMaple=77686;break;case 95335:
        if (RapidSorrelLichen)
        {
            return HeartIceberg;
        }
TanagerSlateMaple=60809;break;}}return default;    }

    /// <summary>Warm amber. Syrup, stars and anything claimable.</summary>
    public static Color WispExamplePlanet{ get; } = new Color(1f, 0.698039f, 0.309804f, 1f);
private static int StoneShale(int b,int a)
{
var SeasideHarbor = (a + b + 76) & 4095; var MossLilac = (SeasideHarbor << 4) ^ 34; OpalHickoryOpal ^= MossLilac + SeasideHarbor; return (OpalHickoryOpal + MossLilac) & 16777215;
}
    /// <summary>A requirement met, a layer melted, a reward claimed.</summary>
    public static Color TwiceScrapNetcode{ get; } = new Color(0.105882f, 0.419608f, 0.227451f, 1f);

    /// <summary>Candy pink as TEXT. The plate colour itself is far too light for a glyph,
    /// so this is the only pink a caption is ever given.</summary>
    public static Color TendonSemiautoFalconer{ get; } = new Color(0.760784f, 0.090196f, 0.356863f, 1f);
}
