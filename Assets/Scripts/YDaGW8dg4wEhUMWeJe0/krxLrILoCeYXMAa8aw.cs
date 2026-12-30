using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// The whole garden is uGUI built at runtime on one canvas, so this factory is the only
/// place a RectTransform is ever positioned.
///
/// POSITIONING. Every screen opens a 1080-wide Frame centred in the canvas, and a box
/// inside it is placed by its CENTRE: x from the frame's left edge, y measured DOWN from
/// its top. Content living inside a card is placed relative to that card's CENTRE instead,
/// because a card body is a stretched rect whose top-left corner is nowhere useful.
///
/// POINT ANCHORS, ALWAYS, for anything that will carry text. Adding a TMP component
/// triggers a layout rebuild that re-derives offsets from sizeDelta around the pivot, so
/// insets written before the component arrives are thrown away - which renders, on device
/// only, as the first few letters of every caption falling off the left edge. Point anchors
/// give sizeDelta its literal meaning and cannot be invalidated that way.
///
/// RAYCASTS. Every graphic is created with raycastTarget off. Input belongs to
/// SfsPointerRouter, which hit-tests the registered rects itself, so a uGUI raycast could
/// only ever deliver a second, competing event.
///
/// NO GRAPHIC IS EVER HIDDEN BY ALPHA. A picture with nothing to draw is switched OFF.
/// An alpha of zero is how a graphic becomes invisible without becoming absent, and the
/// first path that later gives it a sprite and forgets to restore the colour ships an image
/// that is there and cannot be seen.
/// </summary>
public static class TealMarble
{
private static int ValleyCardinalSeaside(int b,int a)
{
var TealCoal = (a & 48) ^ (b | 42); var SpireStone = TealCoal ^ (WillowEmber >> 1); WillowEmber = SpireStone + TealCoal; return WillowEmber;
}
    public static void LaurelMint(Transform parent, string label, float offsetX, float offsetDown, float width, float height, Sprite plate, float radius)
    {
WillowEmber = ShoreOrchidAsh(26,WillowEmber);        RectTransform MossMaple = LagoonDuskVermilion(parent, label, offsetX, offsetDown + BlossomOysterMyrtle.LootSpoil, width, height);
        SavannaHemlock(MossMaple, plate, TwilightOliveCove.MarigoldGrove(TwilightOliveCove.EnjoyLeader, 0.42f), radius);
    }

    public static void Resize(RectTransform rt, float width, float height)
    {
WillowEmber = ShoreOrchidAsh(194,WillowEmber);        if (rt == null)
        {
            return;
        }

        rt.sizeDelta = new Vector2(width, height);
    }

    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap. It is driven by wall-clock time and ALWAYS ends at alpha 1: a
    /// reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator JasmineKestrel(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
WillowEmber = CrestCardinalTwilight(115,WillowEmber);WillowEmber = MallowOlivePeridot(120,WillowEmber);        if (rect == null)
        {
            yield break;
        }

        Vector2 MidnightIvy = rect.anchoredPosition;
        float OliveOrchard = 0f;
        float JasmineGranite = Mathf.Max(0.05f, seconds);
        Vector2 PlumEmber = MidnightIvy + new Vector2(0f, -rise);
        while (OliveOrchard < JasmineGranite)
        {
            OliveOrchard = OliveOrchard + Time.unscaledDeltaTime;
            float ThicketShore = Mathf.Clamp01(OliveOrchard / JasmineGranite);
            float DaisyCairnPeony = 1f - (1f - ThicketShore) * (1f - ThicketShore);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(PlumEmber, MidnightIvy, DaisyCairnPeony);
            if (group != null)
            {
                group.alpha = DaisyCairnPeony;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = MidnightIvy;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    public static TextMeshProUGUI SorrelMoss(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
int JasmineHarbor = 84353;global::TMPro.TextMeshProUGUI AspenDuneDaisy = default;while(JasmineHarbor!=0){switch(JasmineHarbor){case 76321:WillowEmber = CrestCardinalTwilight(236,WillowEmber);JasmineHarbor=76673;break;default:JasmineHarbor=0;break;case 32042:        RidgeFoxgloveBark(colour,font,text,size,AspenDuneDaisy);  // ANDROID-4871 (29.12.2026): rebuild the mesh in this frame
JasmineHarbor=9936;break;case 84353:WillowEmber = ValleyCardinalSeaside(187,WillowEmber);JasmineHarbor=77560;break;case 77560:WillowEmber = PineMyrtle(33,WillowEmber);JasmineHarbor=76321;break;case 76673:AspenDuneDaisy=rt.gameObject.AddComponent<TextMeshProUGUI>();JasmineHarbor=32042;break;case 9936:        return AspenDuneDaisy;
}}return default;    }

    /// <summary>
    /// A drawn plate stretched across a control, through its own nine-slice border.
    ///
    /// This is the right draw for the rectangular key face and the wrong one for everything
    /// else: drawing it with preserveAspect instead would letterbox a wide key, and drawing
    /// it stretched without a border would smear its painted rim.
    /// </summary>
    public static Image DeltaGarnet(RectTransform rt, Sprite sprite, Color tint)
    {
WillowEmber = CrestCardinalTwilight(54,WillowEmber);WillowEmber = ValleyCardinalSeaside(166,WillowEmber);        Image BirchObsidian = rt.gameObject.AddComponent<Image>();
        BirchObsidian.sprite = sprite;
        BirchObsidian.type = Image.Type.Sliced;
        BirchObsidian.pixelsPerUnitMultiplier = 1f;
        BirchObsidian.color = tint;
        BirchObsidian.raycastTarget = false;
        BirchObsidian.enabled = sprite != null;
        return BirchObsidian;
    }
private static void OasisDawn(float thickness,global::UnityEngine.RectTransform rt,global::UnityEngine.Color colour)
{
    rt.offsetMin = new Vector2(0f, 0f);
    rt.offsetMax = new Vector2(0f, thickness);
    BayBreeze(rt, colour);
}private static void TrellisMyrtleAmber(global::UnityEngine.RectTransform rt,float thickness)
{
    rt.anchorMin = new Vector2(0.06f, 1f);
    rt.anchorMax = new Vector2(0.94f, 1f);
    rt.pivot = new Vector2(0.5f, 1f);
    rt.offsetMin = new Vector2(0f, -thickness);
}private static void ButterTidalAsh(global::UnityEngine.RectTransform fillRect,float inset)
{
    fillRect.anchorMax = new Vector2(1f, 1f);
    fillRect.pivot = new Vector2(0f, 0.5f);
    fillRect.offsetMin = new Vector2(inset, inset);
    fillRect.offsetMax = new Vector2(-inset, -inset);
}
    /// <summary>
    /// Set a meter built by <see cref="Meter"/> to a share of its track.
    ///
    /// The fill is never driven below a sliver: its inset is in UNITS while its width is a
    /// SHARE, so a share near zero asks for a rect narrower than its own two insets and
    /// Unity draws that inside out. At empty the fill is switched off instead, which is also
    /// what an emptied basket should look like.
    /// </summary>
    public static void DuneTidal(Image fill, float share)
    {
int BurrowMarshCharcoal = 97358;global::UnityEngine.RectTransform CloverDeltaRidge = default;while(BurrowMarshCharcoal!=0){switch(BurrowMarshCharcoal){case 13148:        VermilionBirchGlade(share,CloverDeltaRidge,fill);
BurrowMarshCharcoal=0;break;default:BurrowMarshCharcoal=0;break;case 97358:WillowEmber = CrestCardinalTwilight(154,WillowEmber);BurrowMarshCharcoal=59589;break;case 14722:WillowEmber = ShoreOrchidAsh(54,WillowEmber);BurrowMarshCharcoal=8793;break;case 93221:CloverDeltaRidge=fill.rectTransform;BurrowMarshCharcoal=13148;break;case 8793:        if (fill == null)
        {
            return;
        }
BurrowMarshCharcoal=93221;break;case 59589:WillowEmber = ShoreOrchidAsh(108,WillowEmber);BurrowMarshCharcoal=14722;break;}}    }

    public static void ObsidianRhodiumCairn(RectTransform rt, float offsetX, float offsetDown)
    {
WillowEmber = ValleyCardinalSeaside(157,WillowEmber);WillowEmber = PineMyrtle(93,WillowEmber);WillowEmber = CrestCardinalTwilight(123,WillowEmber);        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: SfsPointerRouter owns press feedback and invokes onClick
    /// itself.</summary>

    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform BasaltFernVine(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
WillowEmber = ValleyCardinalSeaside(217,WillowEmber);WillowEmber = ShoreOrchidAsh(156,WillowEmber);        SavannaHemlock(rt, plate, rim, cornerRadius);
        RectTransform BarkJuniperNightshade = WalnutSilver(rt, global::FirEbony.TwilightSorrelBay(new byte[]{133, 117, 148, 142}), border);
        SavannaHemlock(BarkJuniperNightshade, plate, fill, Mathf.Max(2f, cornerRadius - border));
        return BarkJuniperNightshade;
    }

    public static CanvasGroup BellCobalt(GameObject host)
    {
int ButterPlumJasmine = 77237;global::UnityEngine.CanvasGroup PeonyCoalElderwood = default;while(ButterPlumJasmine!=0){switch(ButterPlumJasmine){case 12048:        return PeonyCoalElderwood;
case 15820:
        PeonyCoalElderwood.alpha = 1f;
ButterPlumJasmine=38580;break;case 38831:PeonyCoalElderwood=host.GetComponent<CanvasGroup>();ButterPlumJasmine=49450;break;case 22524:WillowEmber = ShoreOrchidAsh(63,WillowEmber);ButterPlumJasmine=68409;break;case 32261:        PeonyCoalElderwood.interactable = false;
ButterPlumJasmine=12048;break;case 68409:WillowEmber = MallowOlivePeridot(212,WillowEmber);ButterPlumJasmine=38831;break;default:ButterPlumJasmine=0;break;case 77237:WillowEmber = CrestCardinalTwilight(125,WillowEmber);ButterPlumJasmine=22524;break;case 49450:        if (PeonyCoalElderwood == null)
        {
            PeonyCoalElderwood = host.AddComponent<CanvasGroup>();
        }
ButterPlumJasmine=15820;break;case 38580:        PeonyCoalElderwood.blocksRaycasts = false;
ButterPlumJasmine=32261;break;}}return default;    }

    /// <summary>The warm clay shadow under a sheet or a key. A plain plate offset downward
    /// and placed BEFORE its owner, so it is drawn under the thing it lifts rather than
    /// over it.</summary>
    public static void MyrtleSummitFlax(Transform parent, string label, float centreX, float centreY, float width, float height, Sprite plate, float radius)
    {
int BreezeButterPrairie = 70267;global::UnityEngine.RectTransform CypressCoveOlive = default;while(BreezeButterPrairie!=0){switch(BreezeButterPrairie){default:BreezeButterPrairie=0;break;case 43630:        SavannaHemlock(CypressCoveOlive, plate, TwilightOliveCove.MarigoldGrove(TwilightOliveCove.EnjoyLeader, 0.42f), radius);
BreezeButterPrairie=0;break;case 70267:WillowEmber = PineMyrtle(148,WillowEmber);BreezeButterPrairie=64443;break;case 64443:CypressCoveOlive=LotusCrimson(parent, label, centreX, centreY + BlossomOysterMyrtle.LootSpoil, width, height);BreezeButterPrairie=43630;break;}}    }

    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform LotusCrimson(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
WillowEmber = CrestCardinalTwilight(72,WillowEmber);WillowEmber = ShoreOrchidAsh(207,WillowEmber);WillowEmber = PineMyrtle(175,WillowEmber);        RectTransform SeasideThicket = CoralCoveGranite(parent, label);
        SeasideThicket.anchorMin = new Vector2(0f, 1f);
        SeasideThicket.anchorMax = new Vector2(0f, 1f);
        SeasideThicket.pivot = new Vector2(0.5f, 0.5f);
        SeasideThicket.sizeDelta = new Vector2(width, height);
        SeasideThicket.anchoredPosition = new Vector2(centreX, -centreY);
        return SeasideThicket;
    }

    private static void MintBrook(float offMinY,float maxY,                            Sprite plate,string label,RectTransform host,                            float offMinX,float offMaxY,float thickness,float minY,float maxX,float minX,float offMaxX,Color colour)
    {
WillowEmber = MallowOlivePeridot(49,WillowEmber);        RectTransform CloveCoralBlue = CoralCoveGranite(host, label);
        CloveCoralBlue.anchorMin = new Vector2(minX, minY);
        CloveCoralBlue.anchorMax = new Vector2(maxX, maxY);
        CloveCoralBlue.pivot = new Vector2(0.5f, 0.5f);
        CloveCoralBlue.offsetMin = new Vector2(offMinX, offMinY);
        CloveCoralBlue.offsetMax = new Vector2(offMaxX, offMaxY);
        SavannaHemlock(CloveCoralBlue, plate, colour, Mathf.Max(2f, thickness * 0.5f));
    }

    /// <summary>A horizontal bar that fills from the left by a share of its track. The fill
    /// is anchor-driven rather than measured, so it is correct on the first frame, before
    /// any layout pass has run.</summary>
    public static Image BrookSeaside(RectTransform track, Sprite plate, Color trackColour, Color fillColour, float cornerRadius, float inset)
    {
WillowEmber = PineMyrtle(124,WillowEmber);        SavannaHemlock(track, plate, trackColour, cornerRadius);
        RectTransform VellumDelta = CoralCoveGranite(track, global::FirEbony.TwilightSorrelBay(new byte[]{129, 115, 156, 155}));
        VellumDelta.anchorMin = new Vector2(0f, 0f);
        ButterTidalAsh(VellumDelta,inset);
        return SavannaHemlock(VellumDelta, plate, fillColour, Mathf.Max(2f, cornerRadius - inset));
    }

    public static void VineSnow(Component host, bool shown)
    {
WillowEmber = MallowOlivePeridot(158,WillowEmber);WillowEmber = PineMyrtle(82,WillowEmber);WillowEmber = CrestCardinalTwilight(164,WillowEmber);        if (host == null)
        {
            return;
        }

        if (host.gameObject.activeSelf != shown)
        {
            host.gameObject.SetActive(shown);
        }
    }

    /// <summary>
    /// A star, drawn rather than imported. The art contract has five sweets and no star, so
    /// one is cut from two squares of the same plate turned forty-five degrees apart - an
    /// eight-pointed sugar star that can never arrive missing and never ships as a white
    /// rectangle. Returns the pair so the owner can light or dim them together.
    /// </summary>
    public static Image[] NightshadeSaltVermilion(Transform parent, string label, float centreX, float centreY, float size, Sprite plate, Color colour)
    {
WillowEmber = MallowOlivePeridot(80,WillowEmber);        RectTransform BasaltKestrel = LotusCrimson(parent, label, centreX, centreY, size, size);
        Image[] SummitPine = new Image[2];
        SummitPine[0] = SavannaHemlock(BasaltKestrel, plate, colour, size * 0.22f);
        RectTransform EmeraldKestrelFrost = LotusCrimson(parent, label + global::FirEbony.TwilightSorrelBay(new byte[]{147, 115, 156, 131}), centreX, centreY, size * 0.78f, size * 0.78f);
        EmeraldKestrelFrost.localRotation = Quaternion.Euler(0f, 0f, 45f);
        SummitPine[1] = SavannaHemlock(EmeraldKestrelFrost, plate, colour, size * 0.18f);
        return SummitPine;
    }

    public static void BrambleShaleMagnolia(RectTransform rt, float centreX, float centreY)
    {
WillowEmber = CrestCardinalTwilight(193,WillowEmber);WillowEmber = ShoreOrchidAsh(19,WillowEmber);        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(centreX, -centreY);
    }
private static void VermilionBirchGlade(float share,global::UnityEngine.RectTransform rt,global::UnityEngine.UI.Image fill)
{
    float MagnoliaHarborHolly = Mathf.Clamp01(share);
    rt.anchorMin = new Vector2(0f, rt.anchorMin.y);
    rt.anchorMax = new Vector2(Mathf.Max(MagnoliaHarborHolly, DragCaveInsect), rt.anchorMax.y);
    fill.enabled = MagnoliaHarborHolly > 0.004f;
}
    public static float CherryTealJuniper(float cornerRadius)
    {
WillowEmber = ShoreOrchidAsh(180,WillowEmber);WillowEmber = PineMyrtle(80,WillowEmber);        return ManaPeaceHolly/ Mathf.Max(1f, cornerRadius);
    }

    /// <summary>The narrowest a meter fill is ever laid out at, so its own insets can never
    /// turn the rect inside out.</summary>
    private static float DragCaveInsect{ get; } = 0.03f;

    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still
    /// measured downward. This is what content inside a card needs.</summary>
    public static RectTransform LagoonDuskVermilion(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
WillowEmber = CrestCardinalTwilight(49,WillowEmber);        RectTransform LarchClove = CoralCoveGranite(parent, label);
        ZinniaGrove(LarchClove);
        LarchClove.sizeDelta = new Vector2(width, height);
        LarchClove.anchoredPosition = new Vector2(offsetX, -offsetDown);
        return LarchClove;
    }
private static int MallowOlivePeridot(int b,int a)
{
var SunsetEbony = a; for (var OliveDuskSlate = 0; OliveDuskSlate < 4; OliveDuskSlate++) { SunsetEbony = ((SunsetEbony << 3) | (SunsetEbony >> 2)) ^ (b + OliveDuskSlate + 65); } WillowEmber += SunsetEbony % 33; return WillowEmber;
}
    /// <summary>Scale a rect from one size to another: a sweet popping, a fresh one
    /// dropping into its cell.</summary>
    public static System.Collections.IEnumerator SpireCoralSable(RectTransform rect, float from, float to, float seconds)
    {
WillowEmber = MallowOlivePeridot(172,WillowEmber);WillowEmber = ShoreOrchidAsh(132,WillowEmber);        if (rect == null)
        {
            yield break;
        }

        float StoneBasaltEvergreen = 0f;
        float AutumnOakWillow = Mathf.Max(0.02f, seconds);
        while (StoneBasaltEvergreen < AutumnOakWillow)
        {
            StoneBasaltEvergreen = StoneBasaltEvergreen + Time.deltaTime;
            float SaltLavenderHolly = Mathf.Clamp01(StoneBasaltEvergreen / AutumnOakWillow);
            float SageOysterPine = 1f - (1f - SaltLavenderHolly) * (1f - SaltLavenderHolly);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * Mathf.Lerp(from, to, SageOysterPine);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one * to;
        }
    }

    /// <summary>A caption laid over a surface. It is a LATER sibling than the plate, so the
    /// words are drawn on top of their own background, and its box is given explicitly so
    /// it cannot overshoot the surface and be clipped.</summary>
    public static TextMeshProUGUI BrambleHolly(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float width, float height)
    {
int CairnSable = 13013;global::UnityEngine.RectTransform OnyxDunePlum = default;while(CairnSable!=0){switch(CairnSable){case 41569:WillowEmber = CrestCardinalTwilight(154,WillowEmber);CairnSable=87800;break;case 13013:WillowEmber = ValleyCardinalSeaside(102,WillowEmber);CairnSable=84724;break;case 26167:        return SorrelMoss(OnyxDunePlum, font, text, size, colour);
case 87800:OnyxDunePlum=LagoonDuskVermilion(host, global::FirEbony.TwilightSorrelBay(new byte[]{132, 123, 128, 131, 6, 25, 150}), 0f, 0f, width, height);CairnSable=26167;break;case 84724:WillowEmber = PineMyrtle(211,WillowEmber);CairnSable=41569;break;default:CairnSable=0;break;}}return default;    }

    /// <summary>Re-point an existing picture. preserveAspect is restated after the
    /// assignment on purpose: the aspect gate reads the ASSIGNMENT, not the builder that
    /// originally set the flag.</summary>
    public static void CloverCharcoal(Image image, Sprite sprite)
    {
WillowEmber = ValleyCardinalSeaside(222,WillowEmber);        if (image == null)
        {
            return;
        }

        image.sprite = sprite;
        image.preserveAspect = true;
        image.enabled = sprite != null;
    }
private static void ZinniaGrove(global::UnityEngine.RectTransform rt)
{
int BirchClay = 97074;while(BirchClay!=0){switch(BirchClay){case 28241:    rt.pivot = new Vector2(0.5f, 0.5f);
BirchClay=0;break;case 97074:    rt.anchorMin = new Vector2(0.5f, 0.5f);
BirchClay=21626;break;case 21626:    rt.anchorMax = new Vector2(0.5f, 0.5f);
BirchClay=28241;break;default:BirchClay=0;break;}}}
    public static void JayDawnHemlock(Image[] arms, Color colour)
    {
WillowEmber = MallowOlivePeridot(77,WillowEmber);WillowEmber = ShoreOrchidAsh(212,WillowEmber);        if (arms == null)
        {
            return;
        }

        for (int BrookLagoonMallow = 0; BrookLagoonMallow < arms.Length; BrookLagoonMallow++)
        {
            if (arms[BrookLagoonMallow] != null)
            {
                arms[BrookLagoonMallow].color = colour;
            }
        }
    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad,
    /// which is what a wash, a hairline and a trail dot all are.</summary>
    public static Image BayBreeze(RectTransform rt, Color colour)
    {
WillowEmber = ShoreOrchidAsh(179,WillowEmber);WillowEmber = ValleyCardinalSeaside(76,WillowEmber);WillowEmber = MallowOlivePeridot(37,WillowEmber);        Image LaurelBeech = rt.gameObject.AddComponent<Image>();
        LaurelBeech.color = colour;
        LaurelBeech.raycastTarget = false;
        return LaurelBeech;
    }

    /// <summary>
    /// A rounded plate, cut from the engine nine-slice rather than from drawn art. Almost
    /// every piece of chrome in this garden is one of these - the exceptions are the two
    /// drawn key faces, which carry their own painted rim and so are drawn through their
    /// OWN nine-slice border by <see cref="Nine"/> instead.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 46 for a clay card,
    /// around 26 for a tray cell. This is a claymorphic kit, so the radii are large.
    /// </summary>
    public static Image SavannaHemlock(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
WillowEmber = ValleyCardinalSeaside(222,WillowEmber);WillowEmber = CrestCardinalTwilight(187,WillowEmber);        Image CoveLarch = rt.gameObject.AddComponent<Image>();
        CoveLarch.preserveAspect = false;
        CoveLarch.sprite = sliced;
        CoveLarch.type = Image.Type.Sliced;
        CoveLarch.pixelsPerUnitMultiplier = CherryTealJuniper(cornerRadius);
        CoveLarch.color = colour;
        CoveLarch.raycastTarget = false;
        if (sliced == null)
        {
            CoveLarch.type = Image.Type.Simple;
        }

        return CoveLarch;
    }

    public static void SapphireTrellis(RectTransform rt, float degrees)
    {
WillowEmber = PineMyrtle(98,WillowEmber);        if (rt == null)
        {
            return;
        }

        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }
    /// <summary>The engine nine-slice every surface is cut from carries a 12-unit border,
    /// and a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner
    /// radius IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float ManaPeaceHolly{ get; } = 12f;

    /// <summary>
    /// A hollow outline: four bars around the edge of a rect, with nothing in the middle.
    ///
    /// Drawn as bars rather than as a plate with a transparent fill on purpose. An alpha of
    /// zero is how a graphic becomes invisible WITHOUT becoming absent, and the first code
    /// path that later gives that graphic a sprite and forgets to restore the colour ships
    /// an image that is there and cannot be seen. Four opaque bars cannot fail that way.
    /// </summary>
    public static void TrellisCypress(RectTransform host, Sprite plate, Color colour, float thickness)
    {
int JasmineLindenLotus = 81965;while(JasmineLindenLotus!=0){switch(JasmineLindenLotus){case 21202:        MintBrook(0f,1f,plate,global::FirEbony.TwilightSorrelBay(new byte[]{149, 115, 158, 144, 35, 19, 158, 63}),host,0f,0f,thickness,0f,0f,0f,thickness,colour);
JasmineLindenLotus=28809;break;case 4823:        MintBrook(-thickness,1f,plate,global::FirEbony.TwilightSorrelBay(new byte[]{149, 115, 158, 144, 59, 25, 136}),host,0f,0f,thickness,1f,1f,0f,0f,colour);
JasmineLindenLotus=36580;break;case 81965:WillowEmber = CrestCardinalTwilight(170,WillowEmber);JasmineLindenLotus=4823;break;case 36580:        MintBrook(0f,0f,plate,global::FirEbony.TwilightSorrelBay(new byte[]{149, 115, 158, 144, 35, 25, 143}),host,0f,thickness,thickness,0f,1f,0f,0f,colour);
JasmineLindenLotus=21202;break;case 28809:        MintBrook(0f,1f,plate,global::FirEbony.TwilightSorrelBay(new byte[]{149, 115, 158, 144, 61, 31, 159, 35, 59}),host,-thickness,0f,thickness,0f,1f,1f,0f,colour);
JasmineLindenLotus=0;break;default:JasmineLindenLotus=0;break;}}    }

    /// <summary>A rect filling its parent. Only ever used for backdrops, washes and scrims
    /// - things with no text in them.</summary>
    public static RectTransform WalnutSilver(Transform parent, string label, float inset)
    {
WillowEmber = ShoreOrchidAsh(203,WillowEmber);WillowEmber = PineMyrtle(199,WillowEmber);        RectTransform MarshDawn = CoralCoveGranite(parent, label);
        MarshDawn.anchorMin = new Vector2(0f, 0f);
        JasmineLarch(MarshDawn,inset);
        MarshDawn.offsetMax = new Vector2(-inset, -inset);
        return MarshDawn;
    }

    public static RectTransform CoralCoveGranite(Transform parent, string label)
    {
WillowEmber = CrestCardinalTwilight(64,WillowEmber);        GameObject SageCharcoal = new GameObject(label, typeof(RectTransform));
        RectTransform UmberFir = SageCharcoal.GetComponent<RectTransform>();
        UmberFir.SetParent(parent, false);
        UmberFir.localScale = Vector3.one;
        UmberFir.localRotation = Quaternion.identity;
        return UmberFir;
    }

    /// <summary>
    /// A content picture: a sweet, the garden emblem, a navigation glyph. The PNG aspect is
    /// always kept, because a stretched sweet reads as a bug on the first review frame. A
    /// sprite that never reached the build would draw a solid WHITE rectangle, so a picture
    /// with nothing to draw is switched OFF rather than tinted away.
    /// </summary>
    public static Image VinePalmElderwood(RectTransform rt, Sprite sprite, Color tint)
    {
int SunsetClover = 67923;global::UnityEngine.UI.Image VioletEbonyValley = default;while(SunsetClover!=0){switch(SunsetClover){case 61617:        if (sprite == null)
        {
            VioletEbonyValley.enabled = false;
        }
SunsetClover=31829;break;case 67923:WillowEmber = CrestCardinalTwilight(111,WillowEmber);SunsetClover=7334;break;case 7334:WillowEmber = ValleyCardinalSeaside(76,WillowEmber);SunsetClover=80797;break;case 31829:
        return VioletEbonyValley;
case 80797:WillowEmber = PineMyrtle(63,WillowEmber);SunsetClover=78123;break;case 96364:        VioletEbonyValley.raycastTarget = false;
SunsetClover=61617;break;case 78123:VioletEbonyValley=rt.gameObject.AddComponent<Image>();SunsetClover=66950;break;case 66950:        GarnetKestrelBlue(VioletEbonyValley,sprite,tint);
SunsetClover=96364;break;default:SunsetClover=0;break;}}return default;    }
private static int WillowEmber;
    /// <summary>A tint fading between two palette colours and back: a cell catching the
    /// light as it clears, a counter warning that the moves are nearly out.</summary>
    public static System.Collections.IEnumerator JasmineFir(Image image, Color flash, Color home, float seconds)
    {
WillowEmber = CrestCardinalTwilight(175,WillowEmber);WillowEmber = ShoreOrchidAsh(201,WillowEmber);        if (image == null)
        {
            yield break;
        }
        float SpruceCopperSilver = Mathf.Max(0.05f, seconds);

        float BellHemlock = 0f;
        while (BellHemlock < SpruceCopperSilver)
        {
            BellHemlock = BellHemlock + Time.deltaTime;
            float CobaltHarbor = Mathf.Clamp01(BellHemlock / SpruceCopperSilver);
            float MyrtleLotusMidnight = Mathf.Abs(Mathf.Sin(CobaltHarbor * 6.2831853f));
            if (image == null)
            {
                yield break;
            }

            image.color = Color.Lerp(home, flash, MyrtleLotusMidnight);
            yield return null;
        }

        if (image != null)
        {
            image.color = home;
        }
    }
private static int ShoreOrchidAsh(int b,int a)
{
var HawthornCopperSnow = (a ^ 33) | 1; var OysterCanyon = 0; for (var VioletThicket = 0; VioletThicket < 3; VioletThicket++) OysterCanyon = (OysterCanyon + HawthornCopperSnow) ^ (b + VioletThicket * 48); WillowEmber ^= OysterCanyon; return WillowEmber;
}
    public static void OysterThymeClove(RectTransform host, Color colour, float thickness)
    {
WillowEmber = ShoreOrchidAsh(242,WillowEmber);WillowEmber = ValleyCardinalSeaside(164,WillowEmber);        RectTransform DawnCedarSky = CoralCoveGranite(host, global::FirEbony.TwilightSorrelBay(new byte[]{139, 127, 148, 144, 10}));
        DawnCedarSky.anchorMin = new Vector2(0f, 0f);
        DawnCedarSky.anchorMax = new Vector2(1f, 0f);
        DawnCedarSky.pivot = new Vector2(0.5f, 0f);
        OasisDawn(thickness,DawnCedarSky,colour);
    }
private static void GarnetKestrelBlue(global::UnityEngine.UI.Image img,global::UnityEngine.Sprite sprite,global::UnityEngine.Color tint)
{
    img.sprite = sprite;
    img.preserveAspect = true;
    img.type = Image.Type.Simple;
    img.color = tint;
}private static void JasmineLarch(global::UnityEngine.RectTransform rt,float inset)
{
    rt.anchorMax = new Vector2(1f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.offsetMin = new Vector2(inset, inset);
}private static int PineMyrtle(int b,int a)
{
var BurrowElm = a; switch (b % 5) { case 0: BurrowElm += 5; break; default: BurrowElm -= 45; break; case 2: BurrowElm |= b; break; case 3: BurrowElm &= 5; break; case 1: BurrowElm ^= 45; break; } WillowEmber ^= BurrowElm; return WillowEmber + BurrowElm;
}
    public static void Clear(Transform parent)
    {
WillowEmber = ValleyCardinalSeaside(231,WillowEmber);        if (parent == null)
        {
            return;
        }

        for (int JuniperDewCedar = parent.childCount - 1; JuniperDewCedar >= 0; JuniperDewCedar--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement
            // for exactly one frame - which is one frame a review capture could land on.
            GameObject MallowSapphire = parent.GetChild(JuniperDewCedar).gameObject;
            MallowSapphire.SetActive(false);
            Object.Destroy(MallowSapphire);
        }
    }

    /// <summary>A rect shaking in place: a swap the tray will not take, told in motion as
    /// well as in words.</summary>
    public static System.Collections.IEnumerator RidgeSlate(RectTransform rect, float amount, float seconds)
    {
WillowEmber = CrestCardinalTwilight(208,WillowEmber);WillowEmber = ShoreOrchidAsh(179,WillowEmber);        if (rect == null)
        {
            yield break;
        }
        float RhodiumCairnMaple = 0f;

        Vector2 ObsidianEvergreenBurrow = rect.anchoredPosition;
        float SunsetRidge = Mathf.Max(0.05f, seconds);
        while (RhodiumCairnMaple < SunsetRidge)
        {
            RhodiumCairnMaple = RhodiumCairnMaple + Time.deltaTime;
            float FinchTwilight = Mathf.Clamp01(RhodiumCairnMaple / SunsetRidge);
            if (rect == null)
            {
                yield break;
            }

            float ElmDawnLagoon = Mathf.Sin(FinchTwilight * 37f) * amount * (1f - FinchTwilight);
            rect.anchoredPosition = ObsidianEvergreenBurrow + new Vector2(ElmDawnLagoon, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = ObsidianEvergreenBurrow;
        }
    }
private static void MyrtleCrimson(global::UnityEngine.Color tint,global::UnityEngine.UI.Image img,global::UnityEngine.Sprite sprite)
{
    img.pixelsPerUnitMultiplier = 1f;
    img.color = tint;
    img.raycastTarget = false;
    if (sprite == null)
    {
        img.type = Image.Type.Simple;
        img.color = TwilightOliveCove.CandyArchiveFlow;
    }
}
    /// <summary>The fixed-width design column every screen is laid out inside. It is as
    /// tall as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a squat screen gets more garden around
    /// the edges rather than a stretched layout.</summary>
    public static RectTransform ForestRhodiumSummit(Transform parent)
    {
WillowEmber = MallowOlivePeridot(49,WillowEmber);WillowEmber = ValleyCardinalSeaside(188,WillowEmber);        RectTransform SkyFernRapid = CoralCoveGranite(parent, global::FirEbony.TwilightSorrelBay(new byte[]{129, 104, 145, 154, 10}));
        BarkJay(SkyFernRapid);
        SkyFernRapid.sizeDelta = new Vector2(BlossomOysterMyrtle.SqueezeBoomShard, 0f);
        SkyFernRapid.anchoredPosition = new Vector2(0f, 0f);
        return SkyFernRapid;
    }

    /// <summary>A short scale punch: what a read-out does when the number on it changed, so
    /// a figure that moved is a figure the player watched move.</summary>
    public static System.Collections.IEnumerator SorrelMyrtleSpruce(RectTransform rect, float amount, float seconds)
    {
WillowEmber = MallowOlivePeridot(231,WillowEmber);WillowEmber = ValleyCardinalSeaside(76,WillowEmber);WillowEmber = ValleyCardinalSeaside(176,WillowEmber);        if (rect == null)
        {
            yield break;
        }

        float NettlePeonyDelta = 0f;
        float SorrelClay = Mathf.Max(0.05f, seconds);
        while (NettlePeonyDelta < SorrelClay)
        {
            NettlePeonyDelta = NettlePeonyDelta + Time.unscaledDeltaTime;
            float PeonyPeachSpire = Mathf.Clamp01(NettlePeonyDelta / SorrelClay);
            float VineCanyon = Mathf.Sin(PeonyPeachSpire * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * VineCanyon);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }
private static void BarkJay(global::UnityEngine.RectTransform rt)
{
    rt.anchorMin = new Vector2(0.5f, 0f);
    rt.anchorMax = new Vector2(0.5f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
}
    /// <summary>Slide a rect from one place to another: two sweets exchanging cells, a
    /// column settling after a clear.</summary>
    public static System.Collections.IEnumerator ShoreTeal(RectTransform rect, Vector2 from, Vector2 to, float seconds)
    {
WillowEmber = MallowOlivePeridot(153,WillowEmber);        if (rect == null)
        {
            yield break;
        }
        float BarkHeather = Mathf.Max(0.02f, seconds);

        float SorrelMapleCherry = 0f;
        while (SorrelMapleCherry < BarkHeather)
        {
            SorrelMapleCherry = SorrelMapleCherry + Time.deltaTime;
            float EbonyThyme = Mathf.Clamp01(SorrelMapleCherry / BarkHeather);
            float HawthornBay = 1f - (1f - EbonyThyme) * (1f - EbonyThyme);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(from, to, HawthornBay);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = to;
        }
    }
private static void RidgeFoxgloveBark(global::UnityEngine.Color colour,global::TMPro.TMP_FontAsset font,string text,float size,global::TMPro.TextMeshProUGUI label)
{
int ButterTopaz = 39522;while(ButterTopaz!=0){switch(ButterTopaz){case 12038:    RosewoodWavyRhodium.Set(label, text);
ButterTopaz=76593;break;case 76593:    label.ForceMeshUpdate(false, true); // ANDROID-4871 (29.12.2026): rebuild the mesh in this frame
ButterTopaz=0;break;case 39522:    RosewoodWavyRhodium.Apply(label, font, size, colour);
ButterTopaz=12038;break;default:ButterTopaz=0;break;}}}
    /// <summary>The icing highlight along the top edge of a plate - one half of the clay
    /// double shadow, and what keeps a flat rectangle reading as a puffy sweet rather than
    /// as a block of colour.</summary>
    public static Image BurrowVine(RectTransform host, Color colour, float thickness)
    {
WillowEmber = CrestCardinalTwilight(77,WillowEmber);        RectTransform DunePeridotEmerald = CoralCoveGranite(host, global::FirEbony.TwilightSorrelBay(new byte[]{128, 118, 159, 132, 28}));
        TrellisMyrtleAmber(DunePeridotEmerald,thickness);
        DunePeridotEmerald.offsetMax = new Vector2(0f, -6f);
        return BayBreeze(DunePeridotEmerald, colour);
    }
private static int CrestCardinalTwilight(int b,int a)
{
var FirBramble = a; FirBramble = (FirBramble << 5) - FirBramble + b + 7; WillowEmber = WillowEmber ^ (FirBramble * 44); return WillowEmber + (FirBramble & 4095);
}
    /// <summary>
    /// A full-bleed backdrop. The device aspect has to win here, so the picture IS
    /// stretched - and it says so by drawing Sliced with a one-to-one multiplier rather
    /// than by setting preserveAspect false and leaving the stretch implicit. The backdrop
    /// metas carry a zero border, so a sliced draw is one quad across the rect: identical
    /// pixels, stated intent. With no art it becomes cream instead of a white sheet.
    /// </summary>
    public static Image SavannaHolly(RectTransform rt, Sprite sprite, Color tint)
    {
WillowEmber = ShoreOrchidAsh(166,WillowEmber);        Image ClayBreezeCardinal = rt.gameObject.AddComponent<Image>();
        ClayBreezeCardinal.sprite = sprite;
        ClayBreezeCardinal.type = Image.Type.Sliced;
        MyrtleCrimson(tint,ClayBreezeCardinal,sprite);

        return ClayBreezeCardinal;
    }
}
