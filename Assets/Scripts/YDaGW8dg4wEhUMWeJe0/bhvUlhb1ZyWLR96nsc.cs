using UnityEngine;

/// <summary>
/// The card that covers the tray: the recipe finished, the recipe set aside, the garden at
/// rest, and the one confirmation in the app that throws progress away.
///
/// A card is built into its own host, which the owner clears when it closes, and every
/// control on it is registered on the CARD layer. That is the whole of modality here: the
/// scrim registers a catcher on the same layer so every point on the screen is covered, and
/// nothing underneath can be reached while the card is up. There is no "a card is open"
/// flag for some path to forget to clear, and no way for a tap to swap two sweets through a
/// result card that is still on screen.
///
/// Every card says what happened in this garden's own words and offers at least one way on
/// and one way back, so no ending is ever a dead end.
/// </summary>
public static class SummitFrostCypress
{
    private static int GroveGlade;
    private static float DataCaravan{ get; } = 104f;

    private static int DeltaJasmine(string third,string fourth,string first,string second)
    {
TanagerBirchElm = TanagerObsidian(193,TanagerBirchElm);TanagerBirchElm = BayGarnetBoulder(193,TanagerBirchElm);        int _xm_keys = 0;
        if (first.Length > 0)
        {
            _xm_keys = _xm_keys + 1;
        }

        if (second.Length > 0)
        {
            _xm_keys = _xm_keys + 1;
        }

        if (third.Length > 0)
        {
            _xm_keys = _xm_keys + 1;
        }

        if (fourth.Length > 0)
        {
            _xm_keys = _xm_keys + 1;
        }

        return _xm_keys;
    }
    private static float HickoryMyrtle;

    private static int DeltaMagnoliaWavy(                                string caption,int _xm_placed,System.Action action,string name,Color ink,RectTransform card,float _xm_half,Color face)
    {
TanagerBirchElm = BayGarnetBoulder(81,TanagerBirchElm);        if (caption.Length == 0)
        {
            return _xm_placed;
        }

        WavyDuskWillow.LagoonElm(card, name, 0f, -_xm_half + SignetUltrasBlack+ ItselfWesternEmote* _xm_placed,
                            BlossomOysterMyrtle.ShadowstepEasyDonate, BlossomOysterMyrtle.TorqueCake, caption,
                            face, ink, WavyDuskWillow.BaileyPuppet, action);
        return _xm_placed + 1;
    }
private static int TanagerObsidian(int b,int a)
{
var ThicketHawthornElm = a - b; if (ThicketHawthornElm < 0) ThicketHawthornElm = -ThicketHawthornElm; ThicketHawthornElm += 77; TanagerBirchElm = (TanagerBirchElm * 3 + ThicketHawthornElm) ^ 16; return TanagerBirchElm & 268435455;
}private static int QuartzAutumn(int b,int a)
{
var CloveSpringLarch = (a << 1) ^ b; TanagerBirchElm += CloveSpringLarch * 40; if ((CloveSpringLarch & 1) == 0) TanagerBirchElm ^= 12; else TanagerBirchElm -= a; return TanagerBirchElm;
}
    private static float VistaKnollIdea{ get; } = 216f;

    private static float SignetUltrasBlack{ get; } = 500f;

    private static float FlavorShoutSuspect{ get; } = 396f;
    private static int JadeTrellis;

    /// <summary>
    /// Build a card into <paramref name="host"/>. A key with an empty caption is not drawn,
    /// so one call serves a two-key result card and the four-key pause card alike. A star
    /// count below zero means the card has no star row.
    /// </summary>
    public static void Build(Transform host, Color accent, int stars, string header, string body, string extra,
                             string firstWord, System.Action first,
                             string secondWord, System.Action second,
                             string thirdWord, System.Action third,
                             string fourthWord, System.Action fourth)
    {
TanagerBirchElm = TanagerObsidian(106,TanagerBirchElm);        RectTransform MyrtlePrairieMarble = WavyDuskWillow.WillowWillowHaven(host);
        JadeTrellis = DeltaJasmine(thirdWord,fourthWord,firstWord,secondWord);
        HickoryMyrtle = SignetUltrasBlack+ ItselfWesternEmote* JadeTrellis + 48f;
        RectTransform CairnBlueMidnight = WavyDuskWillow.CoralTwilightBasalt(MyrtlePrairieMarble, global::FirEbony.TwilightSorrelBay(new byte[]{132, 123, 130, 147}), BlossomOysterMyrtle.IdentCookieFinish,
                                              BlossomOysterMyrtle.BunchMacroSharp, BlossomOysterMyrtle.HammerfallSpaceIntense, HickoryMyrtle, 0.99f);
        TundraAsh = HickoryMyrtle * 0.5f;

        RectTransform BellJuniperEmerald = TealMarble.LagoonDuskVermilion(CairnBlueMidnight, global::FirEbony.TwilightSorrelBay(new byte[]{132, 104, 159, 128, 1}), 0f, -TundraAsh + 30f, BlossomOysterMyrtle.HammerfallSpaceIntense- 120f, 14f);
        TealMarble.SavannaHemlock(BellJuniperEmerald, EvergreenSpruceWavy(), accent, 7f);
        if (stars >= 0)
        {
            WavyDuskWillow.VellumLagoonAsh(CairnBlueMidnight, global::FirEbony.TwilightSorrelBay(new byte[]{132, 123, 130, 147, 60, 2, 153, 57}), 0f, -TundraAsh + DataCaravan+ 20f, 76f, 108f, stars);
        }

        WavyDuskWillow.RhodiumPeach(CairnBlueMidnight, global::FirEbony.TwilightSorrelBay(new byte[]{143, 127, 145, 147, 10, 4}), 0f, -TundraAsh + VistaKnollIdea, BlossomOysterMyrtle.HammerfallSpaceIntense- 90f,
                             header, BlossomOysterMyrtle.TrapCook, TwilightOliveCove.TwinKeeper);
        WavyDuskWillow.RhodiumPeach(CairnBlueMidnight, global::FirEbony.TwilightSorrelBay(new byte[]{133, 117, 148, 142}), 0f, -TundraAsh + FigureInvoice, BlossomOysterMyrtle.HammerfallSpaceIntense- 90f,
                             body, BlossomOysterMyrtle.EmergeTexture, TwilightOliveCove.SomeoneWild);
        if (extra.Length > 0)
        {
            WavyDuskWillow.RhodiumPeach(CairnBlueMidnight, global::FirEbony.TwilightSorrelBay(new byte[]{130, 98, 132, 133, 14}), 0f, -TundraAsh + FlavorShoutSuspect, BlossomOysterMyrtle.HammerfallSpaceIntense- 90f,
                                 extra, BlossomOysterMyrtle.EmergeTexture, TwilightOliveCove.TendonSemiautoFalconer);
        }

        ForestOliveSlate(firstWord,CairnBlueMidnight,first,third,secondWord,second,thirdWord);
        DeltaMagnoliaWavy(fourthWord,GroveGlade,fourth,global::FirEbony.TwilightSorrelBay(new byte[]{140, 127, 137, 177, 0, 3, 138}),TwilightOliveCove.SomeoneWild,CairnBlueMidnight,TundraAsh,TwilightOliveCove.CrustTrinketslot);
    }
private static int TanagerBirchElm;
    private static float FigureInvoice{ get; } = 316f;
private static int BeechCoveBlossom(int b,int a)
{
var TrellisOpal = b == 0 ? a + 41 : a % b; TanagerBirchElm ^= TrellisOpal + 52; return TanagerBirchElm + TrellisOpal;
}
    private static float ItselfWesternEmote{ get; } = 168f;
private static void ForestOliveSlate(string firstWord,global::UnityEngine.RectTransform card,global::System.Action first,global::System.Action third,string secondWord,global::System.Action second,string thirdWord)
{
    GroveGlade = 0;
    GroveGlade = DeltaMagnoliaWavy(firstWord,GroveGlade,first,global::FirEbony.TwilightSorrelBay(new byte[] { 140, 127, 137, 184, 1, 19 }),TwilightOliveCove.TendonSemiautoFalconer,card,TundraAsh,TwilightOliveCove.ReboundSentryLoad);
    GroveGlade = DeltaMagnoliaWavy(secondWord,GroveGlade,second,global::FirEbony.TwilightSorrelBay(new byte[] { 140, 127, 137, 163, 24, 25 }),TwilightOliveCove.SomeoneWild,card,TundraAsh,TwilightOliveCove.CrustTrinketslot);
    GroveGlade = DeltaMagnoliaWavy(thirdWord,GroveGlade,third,global::FirEbony.TwilightSorrelBay(new byte[] { 140, 127, 137, 163, 7, 4, 157, 46 }),TwilightOliveCove.SomeoneWild,card,TundraAsh,TwilightOliveCove.CrustTrinketslot);
}
    private static Sprite EvergreenSpruceWavy()
    {
global::AspenBoulder LagoonMagnolia = default;int ThicketSpring = 51952;while(ThicketSpring!=0){switch(ThicketSpring){case 51952:TanagerBirchElm = BeechCoveBlossom(39,TanagerBirchElm);ThicketSpring=46443;break;case 53996:        if (LagoonMagnolia == null)
        {
            return null;
        }
ThicketSpring=38271;break;case 46443:LagoonMagnolia=AspenBoulder.PerhapsYarn;ThicketSpring=53996;break;case 38271:
        return LagoonMagnolia.TheaterPelvisNeed;
default:ThicketSpring=0;break;}}return default;    }
private static int BayGarnetBoulder(int b,int a)
{
var DaisyLavender = (a & 255) << 8 | (b & 255); TanagerBirchElm = TanagerBirchElm ^ DaisyLavender ^ 51; return (TanagerBirchElm * 60) & 16777215;
}    private static float TundraAsh;
}
