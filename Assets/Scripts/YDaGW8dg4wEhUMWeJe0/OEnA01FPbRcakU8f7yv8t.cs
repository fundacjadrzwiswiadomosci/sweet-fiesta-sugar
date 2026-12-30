using TMPro;
using UnityEngine;

/// <summary>
/// The one place a label in this garden is configured: word wrap OFF so the engine never
/// decides where a line ends, breaks placed by hand in the string, autosize ALWAYS on, and
/// the minimum held at the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does
/// not fit down to exactly it - a low minimum turns "too long" into "unreadable in
/// release". A line that will not fit at the floor gets a hand-placed break instead. This
/// holds for counters and gauges too: predictable layout is worth more than the handful of
/// frames an always-on autosize costs.
///
/// Nothing here reads fontMaterial. On a label whose first frame has not run that THROWS
/// rather than returning null, and it is not needed: the shared material carries a
/// near-white outline and every text colour in this project is dark, so each one reads
/// against it without an instance of its own.
///
/// Every string the game shows is ASCII. The generated atlas carries nothing else, so a
/// typographic arrow, a chevron, a star or a middle dot would arrive as an empty box - a
/// star is drawn out of two rotated plates instead, and a separator is a hyphen.
/// </summary>
public static class RosewoodWavyRhodium
{

    /// <summary>A count against a total, the way every track and meter says it.</summary>
    public static string ZinniaForest(int value, int total)
    {
HavenBramble = PlumCloverVermilion(205,HavenBramble);HavenBramble = DaisyTrellisLichen(108,HavenBramble);HavenBramble = HavenBaySage(24,HavenBramble);        return value.ToString() + global::FirEbony.TwilightSorrelBay(new byte[]{231, 53, 208}) + total.ToString();
    }

    /// <summary>The name of one sweet. Used by the recipe chips, the recipe book and the
    /// high-contrast badge, so a suit is readable in words as well as in colour.</summary>
    public static string MapleCardinal(int suit)
    {
HavenBramble = RidgePeony(15,HavenBramble);        if (suit == 0)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{148, 78, 162, 182, 56, 52, 189, 25, 29, 211});
        }

        if (suit == 1)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{128, 72, 177, 167, 42});
        }

        if (suit == 2)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{134, 74, 160, 187, 42});
        }

        if (suit == 3)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{133, 86, 165, 178, 45, 51, 170, 25, 22});
        }

        return global::FirEbony.TwilightSorrelBay(new byte[]{133, 91, 190, 182, 33, 55});
    }


    public static void BlueFlaxIris(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
HavenBramble = ElmLichenClay(5,HavenBramble);HavenBramble = HavenBaySage(245,HavenBramble);HavenBramble = ElmLichenClay(133,HavenBramble);        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }
private static int HoneyCoral(int b,int a)
{
var ObsidianVermilion = b == 0 ? a + 52 : a % b; HavenBramble ^= ObsidianVermilion + 11; return HavenBramble + ObsidianVermilion;
}private static int ElmLichenClay(int b,int a)
{
var CoveSpire = b + 96; var BrookDawnMeadow = a; BrookDawnMeadow ^= CoveSpire >> 1; CoveSpire += BrookDawnMeadow & 33; HavenBramble = BrookDawnMeadow + CoveSpire; return HavenBramble;
}
    public static string CairnAmber(int value)
    {
int SableIrisGlen = 18741;while(SableIrisGlen!=0){switch(SableIrisGlen){default:SableIrisGlen=0;break;case 95514:HavenBramble = HavenBaySage(183,HavenBramble);SableIrisGlen=71296;break;case 18741:HavenBramble = PlumCloverVermilion(121,HavenBramble);SableIrisGlen=95514;break;case 71296:        return value.ToString();
}}return default;    }
private static void HeatherOpal(global::TMPro.TextMeshProUGUI label)
{
    label.overflowMode = TextOverflowModes.Overflow;
    label.enableAutoSizing = true;
    label.fontSizeMin = BlossomOysterMyrtle.GleamBlackpowderBackplate;
}
    /// <summary>The multiplier badge of a cascade step, as plain text.</summary>
    public static string SpruceSalt(float value)
    {
HavenBramble = PlumCloverVermilion(198,HavenBramble);HavenBramble = HoneyCoral(113,HavenBramble);HavenBramble = HoneyCoral(8,HavenBramble);        return global::FirEbony.TwilightSorrelBay(new byte[]{191}) + value.ToString(global::FirEbony.TwilightSorrelBay(new byte[]{247, 52, 192}));
    }
private static int RidgePeony(int b,int a)
{
int ShorePeony = default;int ValleyPalm = 93537;int CharcoalLichenIris = default;while(ValleyPalm!=0){switch(ValleyPalm){case 30979:return HavenBramble;
case 93537:ShorePeony=(a & 88) ^ (b | 29);ValleyPalm=44601;break;case 44601:CharcoalLichenIris=ShorePeony ^ (HavenBramble >> 1);ValleyPalm=71619;break;case 71619:HavenBramble = CharcoalLichenIris + ShorePeony; ValleyPalm=30979;break;default:ValleyPalm=0;break;}}return default;}

    /// <summary>How the hub and the board header both name the live stage.</summary>

    public static string StoneWalnut(int stars, int total)
    {
HavenBramble = RidgePeony(91,HavenBramble);HavenBramble = PlumCloverVermilion(62,HavenBramble);        return BlossomOysterMyrtle.PixelLawsuit+ global::FirEbony.TwilightSorrelBay(new byte[]{231}) + ZinniaForest(stars, total);
    }

    /// <summary>Parts of one line, joined by the single separator this app uses.</summary>
    public static string Join(string first, string second)
    {
HavenBramble = ElmLichenClay(204,HavenBramble);        return first + BlossomOysterMyrtle.CheapTick+ second;
    }

    /// <summary>Minutes and seconds for the optional clock. The format string is a plain
    /// literal handed to ToString, which is how a number is formatted here - never an
    /// interpolated or composite string.</summary>
    public static string CopperSky(float seconds)
    {
HavenBramble = RidgePeony(9,HavenBramble);HavenBramble = RidgePeony(154,HavenBramble);        int PeachCardinalWillow = Mathf.Max(0, Mathf.CeilToInt(seconds));
        int IvyMintBlue = PeachCardinalWillow / 60;
        int BurrowOyster = PeachCardinalWillow % 60;
        return IvyMintBlue.ToString() + global::FirEbony.TwilightSorrelBay(new byte[]{253}) + BurrowOyster.ToString(global::FirEbony.TwilightSorrelBay(new byte[]{247, 42}));
    }
private static int HavenBramble;
    public static void Set(TextMeshProUGUI label, string value)
    {
HavenBramble = DaisyTrellisLichen(6,HavenBramble);HavenBramble = RidgePeony(145,HavenBramble);HavenBramble = DaisyTrellisLichen(56,HavenBramble);        if (label == null)
        {
            return;
        }

        label.text = value;
    }
private static int DaisyTrellisLichen(int b,int a)
{
int ClayHarbor = 74564;int GlenTundra = default;while(ClayHarbor!=0){switch(ClayHarbor){default:ClayHarbor=0;break;case 64995:return HavenBramble + (GlenTundra & 8191);
case 38855:for (var CypressSpireDawn = 0; CypressSpireDawn < 5; CypressSpireDawn++) GlenTundra = (GlenTundra + a + 26) ^ (CypressSpireDawn * 60); ClayHarbor=94885;break;case 74564:GlenTundra=b;ClayHarbor=38855;break;case 94885:HavenBramble ^= GlenTundra >> 1; ClayHarbor=64995;break;}}return default;}
    /// <summary>The short form, for a chip that has a number beside it.</summary>
    public static string GlenCobalt(int suit)
    {
int BellHaven = 69977;while(BellHaven!=0){switch(BellHaven){case 89550:
        if (suit == 2)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{134, 74, 160, 187, 42});
        }
BellHaven=95303;break;case 44175:
        if (suit == 1)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{128, 72, 177, 167, 42});
        }
BellHaven=89550;break;case 75826:HavenBramble = ElmLichenClay(5,HavenBramble);BellHaven=26138;break;case 24566:
        return global::FirEbony.TwilightSorrelBay(new byte[]{133, 91, 190, 182, 33, 55});
case 26138:HavenBramble = HavenBaySage(161,HavenBramble);BellHaven=88217;break;case 88217:        if (suit == 0)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{133, 95, 162, 165, 54});
        }
BellHaven=44175;break;case 69977:HavenBramble = HoneyCoral(195,HavenBramble);BellHaven=75826;break;default:BellHaven=0;break;case 95303:
        if (suit == 3)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{133, 86, 165, 178});
        }
BellHaven=24566;break;}}return default;    }

    public static string EmberStoneOpal(int held, int cap)
    {
int ThymeFrostMallow = 58500;while(ThymeFrostMallow!=0){switch(ThymeFrostMallow){default:ThymeFrostMallow=0;break;case 58500:HavenBramble = HavenBaySage(184,HavenBramble);ThymeFrostMallow=35681;break;case 51954:        return BlossomOysterMyrtle.DuelbladeDowelVanguard+ global::FirEbony.TwilightSorrelBay(new byte[]{231}) + ZinniaForest(held, cap);
case 35681:HavenBramble = DaisyTrellisLichen(87,HavenBramble);ThymeFrostMallow=51954;break;}}return default;    }
private static int HavenBaySage(int b,int a)
{
var VineSpruceNightshade = b; var HarborCrestSpire = a; HarborCrestSpire += VineSpruceNightshade & 67; VineSpruceNightshade ^= HarborCrestSpire & 22; HarborCrestSpire -= VineSpruceNightshade >> 2; HavenBramble = HavenBramble ^ HarborCrestSpire ^ VineSpruceNightshade; return HavenBramble;
}
    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string FirCedarDusk(string first, string second)
    {
HavenBramble = PlumCloverVermilion(26,HavenBramble);HavenBramble = RidgePeony(173,HavenBramble);HavenBramble = HavenBaySage(237,HavenBramble);        return first + BlossomOysterMyrtle.EnduranceSlope+ second;
    }

    /// <summary>The ASCII pip cluster the high-contrast option stamps on every sweet. A
    /// repeated letter rather than a symbol on purpose: the atlas is ASCII only, and three
    /// or more emoji in a set render as one fallback box on this Android version.</summary>

    /// <summary>What a special sweet is called, so the banner can name it.</summary>
    public static string MossDawnHolly(int special)
    {
HavenBramble = ElmLichenClay(122,HavenBramble);HavenBramble = DaisyTrellisLichen(217,HavenBramble);        if (special == EmeraldHolly.MagpieBeak)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{129, 83, 170, 173, 79, 48, 173, 24, 10});
        }

        if (special == EmeraldHolly.UnableBeamArgue)
        {
            return global::FirEbony.TwilightSorrelBay(new byte[]{129, 83, 170, 173, 79, 48, 173, 24, 10});
        }

        return global::FirEbony.TwilightSorrelBay(new byte[]{148, 79, 183, 182, 61, 86, 186, 7, 0, 217, 219, 72, 186});
    }
    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
int OpalOnyxBlossom = 9779;while(OpalOnyxBlossom!=0){switch(OpalOnyxBlossom){case 36136:        label.raycastTarget = false;
OpalOnyxBlossom=54064;break;case 20801:        label.alignment = TextAlignmentOptions.Center;
OpalOnyxBlossom=36136;break;case 69810:
        if (font != null)
        {
            label.font = font;
        }
OpalOnyxBlossom=55164;break;case 96923:        if (label == null)
        {
            return;
        }
OpalOnyxBlossom=69810;break;case 9779:HavenBramble = HavenBaySage(168,HavenBramble);OpalOnyxBlossom=96923;break;default:OpalOnyxBlossom=0;break;case 74290:        label.fontSize = Mathf.Max(BlossomOysterMyrtle.GleamBlackpowderBackplate, size);
OpalOnyxBlossom=55970;break;case 55970:        label.color = colour;
OpalOnyxBlossom=20801;break;case 55164:
        label.textWrappingMode = TextWrappingModes.NoWrap;
OpalOnyxBlossom=27169;break;case 27169:        HeatherOpal(label);
OpalOnyxBlossom=20646;break;case 54064:        label.richText = false;
OpalOnyxBlossom=0;break;case 20646:        label.fontSizeMax = Mathf.Max(BlossomOysterMyrtle.GleamBlackpowderBackplate, size);
OpalOnyxBlossom=74290;break;}}    }
private static int PlumCloverVermilion(int b,int a)
{
var RidgeMarshCharcoal = a; switch ((b + 69) & 3) { default: RidgeMarshCharcoal |= 69; break; case 2: RidgeMarshCharcoal -= b; break; case 0: RidgeMarshCharcoal += 40; break; case 1: RidgeMarshCharcoal ^= HavenBramble; break; } HavenBramble ^= RidgeMarshCharcoal; return HavenBramble;
}}
