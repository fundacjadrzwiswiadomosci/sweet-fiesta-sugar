/// <summary>
/// The one random source a tray is drawn from.
///
/// It wraps a LOCAL System.Random rather than the engine's global generator: two systems
/// pulling on one global stream start affecting each other, and "the same seed" quietly
/// stops meaning the same board. Everything in this file is engine free, so the rules layer
/// of this game compiles and can be played through without Unity.
///
/// There is no constructor anywhere in this project - a data object is built with field
/// initialisers and an Init that returns it.
/// </summary>
public sealed class TealViolet
{

    /// <summary>
    /// A suit drawn against a weight table. The stage's objective suit is weighted up a
    /// little so the recipe stays reachable; everything else shares the rest evenly.
    /// </summary>
    public int BreezeFirShore(int[] weights)
    {
DaisyOlive = EvergreenHawthorn(126,DaisyOlive);        int SummitLagoonEvergreen = 0;
        for (int LotusPalmZinnia = 0; LotusPalmZinnia < weights.Length; LotusPalmZinnia++)
        {
            SummitLagoonEvergreen = SummitLagoonEvergreen + weights[LotusPalmZinnia];
        }

        if (SummitLagoonEvergreen <= 0)
        {
            return 0;
        }

        int OrchardJuniper = this.DeltaOnyx.SageOlive(SummitLagoonEvergreen);
        for (int OasisLavender = 0; OasisLavender < weights.Length; OasisLavender++)
        {
            OrchardJuniper = OrchardJuniper - weights[OasisLavender];
            if (OrchardJuniper < 0)
            {
                return OasisLavender;
            }
        }

        return weights.Length - 1;
    }

    /// <summary>A Fisher-Yates shuffle in place, so a draw order is a permutation rather
    /// than a sequence of guesses that may repeat.</summary>
    public void BeechQuartz(int[] values)
    {
DaisyOlive = EvergreenHawthorn(250,DaisyOlive);        if (values == null)
        {
            return;
        }

        for (int CairnButter = values.Length - 1; CairnButter > 0; CairnButter--)
        {
            int GladeClaySorrel = this.DeltaOnyx.SageOlive(CairnButter + 1);
            int MossBlossomGarnet = values[CairnButter];
            values[CairnButter] = values[GladeClaySorrel];
            values[GladeClaySorrel] = MossBlossomGarnet;
        }
    }

    public int CrossguardRulePlasma{ get; private set; }
    private System.Random DeltaOnyx;
private static int IvyTrellis(int b,int a)
{
var OrchidBasaltValley = a + b + 94; DaisyOlive = (DaisyOlive ^ OrchidBasaltValley) + 29; return DaisyOlive & 2147483647;
}private static int RavinePalm(int b,int a)
{
var OakZinnia = ~ (b + 59) ^ a; var ObsidianWavy = ~ (a + 73) ^ b; DaisyOlive = (DaisyOlive + ObsidianWavy) ^ OakZinnia; return DaisyOlive;
}
    public bool UmberSkyOpal(int percent)
    {
int SummitDuneCedar = 56437;while(SummitDuneCedar!=0){switch(SummitDuneCedar){case 76112:DaisyOlive = IvyTrellis(165,DaisyOlive);SummitDuneCedar=4176;break;case 4176:DaisyOlive = SapphireMarble(82,DaisyOlive);SummitDuneCedar=52242;break;default:SummitDuneCedar=0;break;case 52242:        return this.DeltaOnyx.SageOlive(100) < percent;
case 56437:DaisyOlive = ThicketMossBlossom(122,DaisyOlive);SummitDuneCedar=76112;break;}}return default;    }

    /// <summary>A whole number in [0, bound).</summary>
    public int SageOlive(int bound)
    {
DaisyOlive = EvergreenHawthorn(33,DaisyOlive);DaisyOlive = MapleQuartz(11,DaisyOlive);DaisyOlive = MapleQuartz(164,DaisyOlive);        if (bound <= 1)
        {
            return 0;
        }

        return this.DeltaOnyx.SageOlive(bound);
    }
private static int ThicketMossBlossom(int b,int a)
{
var CoveNightshade = (a % 17) + (b % 19) + 58; var TwilightBoulderSapphire = (CoveNightshade * 56) ^ DaisyOlive; DaisyOlive = TwilightBoulderSapphire + CoveNightshade; return TwilightBoulderSapphire;
}private static int SapphireMarble(int b,int a)
{
var JayHickoryBoulder = b ^ 13; var CedarHemlockJay = a ^ 34; var ShoreCharcoal = (CedarHemlockJay + JayHickoryBoulder) ^ (CedarHemlockJay - JayHickoryBoulder); DaisyOlive ^= ShoreCharcoal; return ShoreCharcoal + DaisyOlive;
}private static int SpringGroveGrove(int b,int a)
{
var CloverHeather = a; var SunsetMarigold = b; CloverHeather += SunsetMarigold & 84; SunsetMarigold ^= CloverHeather & 40; CloverHeather -= SunsetMarigold >> 2; DaisyOlive = DaisyOlive ^ CloverHeather ^ SunsetMarigold; return DaisyOlive;
}private static int MapleQuartz(int b,int a)
{
var ObsidianQuartzCoal = b & 64; var QuartzCharcoalBurrow = a | 1; DaisyOlive = (DaisyOlive ^ (QuartzCharcoalBurrow * ObsidianQuartzCoal)) + 20; return DaisyOlive;
}private static int EvergreenHawthorn(int b,int a)
{
var CrimsonOak = a ^ b ^ 54; for (var EmberGlade = 1; EmberGlade <= 3; EmberGlade++) CrimsonOak += (CrimsonOak % (EmberGlade + 8)) ^ DaisyOlive; DaisyOlive = CrimsonOak; return CrimsonOak;
}
    /// <summary>The whole numbers 0 .. count-1 in a shuffled order.</summary>
    public int[] ValleyOlive(int count)
    {
DaisyOlive = RavinePalm(53,DaisyOlive);        int[] SpringBellSpruce = new int[count];
        for (int HeatherButter = 0; HeatherButter < count; HeatherButter++)
        {
            SpringBellSpruce[HeatherButter] = HeatherButter;
        }

        this.BeechQuartz(SpringBellSpruce);
        return SpringBellSpruce;
    }

    public TealViolet Init(int seed)
    {
int SaltSpruce = 54451;while(SaltSpruce!=0){switch(SaltSpruce){case 54451:DaisyOlive = SapphireMarble(230,DaisyOlive);SaltSpruce=83071;break;case 96953:        return this;
default:SaltSpruce=0;break;case 36362:        this.DeltaOnyx = new System.Random(seed);
SaltSpruce=96953;break;case 90341:        this.CrossguardRulePlasma= seed;
SaltSpruce=36362;break;case 87596:DaisyOlive = SpringGroveGrove(120,DaisyOlive);SaltSpruce=90341;break;case 83071:DaisyOlive = MapleQuartz(227,DaisyOlive);SaltSpruce=87596;break;}}return default;    }
private static int DaisyOlive;
    /// <summary>A whole number in [low, high).</summary>
    public int Range(int low, int high)
    {
int DawnPeony = 52906;while(DawnPeony!=0){switch(DawnPeony){default:DawnPeony=0;break;case 982:
        return low + this.DeltaOnyx.SageOlive(high - low);
case 52906:DaisyOlive = ThicketMossBlossom(151,DaisyOlive);DawnPeony=9333;break;case 9333:DaisyOlive = SpringGroveGrove(102,DaisyOlive);DawnPeony=11072;break;case 11072:        if (high <= low + 1)
        {
            return low;
        }
DawnPeony=982;break;}}return default;    }
}
