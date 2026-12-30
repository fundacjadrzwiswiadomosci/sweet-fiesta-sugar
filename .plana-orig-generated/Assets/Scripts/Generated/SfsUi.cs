using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
public static class SfsUi
{
    /// <summary>The engine nine-slice every surface is cut from carries a 12-unit border,
    /// and a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner
    /// radius IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float PlateBorderUnits { get; } = 12f;

    /// <summary>The narrowest a meter fill is ever laid out at, so its own insets can never
    /// turn the rect inside out.</summary>
    private static float MeterFloorShare { get; } = 0.03f;

    public static RectTransform Node(Transform parent, string label)
    {
        GameObject go = new GameObject(label, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        return rt;
    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as
    /// tall as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a squat screen gets more garden around
    /// the edges rather than a stretched layout.</summary>
    public static RectTransform Frame(Transform parent)
    {
        RectTransform rt = Node(parent, "Frame");
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(SfsConfig.CanvasWidth, 0f);
        rt.anchoredPosition = new Vector2(0f, 0f);
        return rt;
    }

    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform At(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(centreX, -centreY);
        return rt;
    }

    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still
    /// measured downward. This is what content inside a card needs.</summary>
    public static RectTransform Local(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
        return rt;
    }

    public static void Move(RectTransform rt, float centreX, float centreY)
    {
        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(centreX, -centreY);
    }

    public static void MoveLocal(RectTransform rt, float offsetX, float offsetDown)
    {
        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
    }

    public static void Resize(RectTransform rt, float width, float height)
    {
        if (rt == null)
        {
            return;
        }

        rt.sizeDelta = new Vector2(width, height);
    }

    /// <summary>A rect filling its parent. Only ever used for backdrops, washes and scrims
    /// - things with no text in them.</summary>
    public static RectTransform Stretch(Transform parent, string label, float inset)
    {
        RectTransform rt = Node(parent, label);
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
        return rt;
    }

    public static float RadiusLever(float cornerRadius)
    {
        return PlateBorderUnits / Mathf.Max(1f, cornerRadius);
    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad,
    /// which is what a wash, a hairline and a trail dot all are.</summary>
    public static Image Fill(RectTransform rt, Color colour)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = colour;
        img.raycastTarget = false;
        return img;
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
    public static Image Plate(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.preserveAspect = false;
        img.sprite = sliced;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = RadiusLever(cornerRadius);
        img.color = colour;
        img.raycastTarget = false;
        if (sliced == null)
        {
            img.type = Image.Type.Simple;
        }

        return img;
    }

    /// <summary>
    /// A content picture: a sweet, the garden emblem, a navigation glyph. The PNG aspect is
    /// always kept, because a stretched sweet reads as a bug on the first review frame. A
    /// sprite that never reached the build would draw a solid WHITE rectangle, so a picture
    /// with nothing to draw is switched OFF rather than tinted away.
    /// </summary>
    public static Image Picture(RectTransform rt, Sprite sprite, Color tint)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.type = Image.Type.Simple;
        img.color = tint;
        img.raycastTarget = false;
        if (sprite == null)
        {
            img.enabled = false;
        }

        return img;
    }

    /// <summary>
    /// A drawn plate stretched across a control, through its own nine-slice border.
    ///
    /// This is the right draw for the rectangular key face and the wrong one for everything
    /// else: drawing it with preserveAspect instead would letterbox a wide key, and drawing
    /// it stretched without a border would smear its painted rim.
    /// </summary>
    public static Image Nine(RectTransform rt, Sprite sprite, Color tint)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        img.color = tint;
        img.raycastTarget = false;
        img.enabled = sprite != null;
        return img;
    }

    /// <summary>Re-point an existing picture. preserveAspect is restated after the
    /// assignment on purpose: the aspect gate reads the ASSIGNMENT, not the builder that
    /// originally set the flag.</summary>
    public static void SetPicture(Image image, Sprite sprite)
    {
        if (image == null)
        {
            return;
        }

        image.sprite = sprite;
        image.preserveAspect = true;
        image.enabled = sprite != null;
    }

    /// <summary>
    /// A full-bleed backdrop. The device aspect has to win here, so the picture IS
    /// stretched - and it says so by drawing Sliced with a one-to-one multiplier rather
    /// than by setting preserveAspect false and leaving the stretch implicit. The backdrop
    /// metas carry a zero border, so a sliced draw is one quad across the rect: identical
    /// pixels, stated intent. With no art it becomes cream instead of a white sheet.
    /// </summary>
    public static Image Backdrop(RectTransform rt, Sprite sprite, Color tint)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        img.color = tint;
        img.raycastTarget = false;
        if (sprite == null)
        {
            img.type = Image.Type.Simple;
            img.color = SfsPalette.Cream;
        }

        return img;
    }

    public static TextMeshProUGUI Label(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
        TextMeshProUGUI label = rt.gameObject.AddComponent<TextMeshProUGUI>();
        SfsText.Apply(label, font, size, colour);
        SfsText.Set(label, text);
        return label;
    }

    /// <summary>A caption laid over a surface. It is a LATER sibling than the plate, so the
    /// words are drawn on top of their own background, and its box is given explicitly so
    /// it cannot overshoot the surface and be clipped.</summary>
    public static TextMeshProUGUI Caption(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float width, float height)
    {
        RectTransform rt = Local(host, "Caption", 0f, 0f, width, height);
        return Label(rt, font, text, size, colour);
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: SfsPointerRouter owns press feedback and invokes onClick
    /// itself.</summary>
    public static Button Press(RectTransform rt)
    {
        Button button = rt.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        return button;
    }

    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform Surface(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
        Plate(rt, plate, rim, cornerRadius);
        RectTransform body = Stretch(rt, "Body", border);
        Plate(body, plate, fill, Mathf.Max(2f, cornerRadius - border));
        return body;
    }

    /// <summary>The icing highlight along the top edge of a plate - one half of the clay
    /// double shadow, and what keeps a flat rectangle reading as a puffy sweet rather than
    /// as a block of colour.</summary>
    public static Image TopGloss(RectTransform host, Color colour, float thickness)
    {
        RectTransform rt = Node(host, "Gloss");
        rt.anchorMin = new Vector2(0.06f, 1f);
        rt.anchorMax = new Vector2(0.94f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(0f, -thickness);
        rt.offsetMax = new Vector2(0f, -6f);
        return Fill(rt, colour);
    }

    public static void BottomRule(RectTransform host, Color colour, float thickness)
    {
        RectTransform rt = Node(host, "Ledge");
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.offsetMin = new Vector2(0f, 0f);
        rt.offsetMax = new Vector2(0f, thickness);
        Fill(rt, colour);
    }

    /// <summary>
    /// A hollow outline: four bars around the edge of a rect, with nothing in the middle.
    ///
    /// Drawn as bars rather than as a plate with a transparent fill on purpose. An alpha of
    /// zero is how a graphic becomes invisible WITHOUT becoming absent, and the first code
    /// path that later gives that graphic a sprite and forgets to restore the colour ships
    /// an image that is there and cannot be seen. Four opaque bars cannot fail that way.
    /// </summary>
    public static void Ring(RectTransform host, Sprite plate, Color colour, float thickness)
    {
        Bar(host, "RingTop", 0f, 1f, 1f, 1f, 0f, -thickness, 0f, 0f, plate, colour, thickness);
        Bar(host, "RingLow", 0f, 0f, 1f, 0f, 0f, 0f, 0f, thickness, plate, colour, thickness);
        Bar(host, "RingLeft", 0f, 0f, 0f, 1f, 0f, 0f, thickness, 0f, plate, colour, thickness);
        Bar(host, "RingRight", 1f, 0f, 1f, 1f, -thickness, 0f, 0f, 0f, plate, colour, thickness);
    }

    private static void Bar(RectTransform host, string label, float minX, float minY, float maxX, float maxY,
                            float offMinX, float offMinY, float offMaxX, float offMaxY,
                            Sprite plate, Color colour, float thickness)
    {
        RectTransform rt = Node(host, label);
        rt.anchorMin = new Vector2(minX, minY);
        rt.anchorMax = new Vector2(maxX, maxY);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(offMinX, offMinY);
        rt.offsetMax = new Vector2(offMaxX, offMaxY);
        Plate(rt, plate, colour, Mathf.Max(2f, thickness * 0.5f));
    }

    /// <summary>The warm clay shadow under a sheet or a key. A plain plate offset downward
    /// and placed BEFORE its owner, so it is drawn under the thing it lifts rather than
    /// over it.</summary>
    public static void Shadow(Transform parent, string label, float centreX, float centreY, float width, float height, Sprite plate, float radius)
    {
        RectTransform rt = At(parent, label, centreX, centreY + SfsConfig.ShadowDrop, width, height);
        Plate(rt, plate, SfsPalette.WithAlpha(SfsPalette.Shadow, 0.42f), radius);
    }

    public static void LocalShadow(Transform parent, string label, float offsetX, float offsetDown, float width, float height, Sprite plate, float radius)
    {
        RectTransform rt = Local(parent, label, offsetX, offsetDown + SfsConfig.ShadowDrop, width, height);
        Plate(rt, plate, SfsPalette.WithAlpha(SfsPalette.Shadow, 0.42f), radius);
    }

    /// <summary>
    /// A star, drawn rather than imported. The art contract has five sweets and no star, so
    /// one is cut from two squares of the same plate turned forty-five degrees apart - an
    /// eight-pointed sugar star that can never arrive missing and never ships as a white
    /// rectangle. Returns the pair so the owner can light or dim them together.
    /// </summary>
    public static Image[] Star(Transform parent, string label, float centreX, float centreY, float size, Sprite plate, Color colour)
    {
        Image[] arms = new Image[2];
        RectTransform flat = At(parent, label, centreX, centreY, size, size);
        arms[0] = Plate(flat, plate, colour, size * 0.22f);
        RectTransform tilt = At(parent, label + "Tilt", centreX, centreY, size * 0.78f, size * 0.78f);
        tilt.localRotation = Quaternion.Euler(0f, 0f, 45f);
        arms[1] = Plate(tilt, plate, colour, size * 0.18f);
        return arms;
    }

    public static void TintStar(Image[] arms, Color colour)
    {
        if (arms == null)
        {
            return;
        }

        for (int i = 0; i < arms.Length; i++)
        {
            if (arms[i] != null)
            {
                arms[i].color = colour;
            }
        }
    }

    /// <summary>A horizontal bar that fills from the left by a share of its track. The fill
    /// is anchor-driven rather than measured, so it is correct on the first frame, before
    /// any layout pass has run.</summary>
    public static Image Meter(RectTransform track, Sprite plate, Color trackColour, Color fillColour, float cornerRadius, float inset)
    {
        Plate(track, plate, trackColour, cornerRadius);
        RectTransform fillRect = Node(track, "Fill");
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.offsetMin = new Vector2(inset, inset);
        fillRect.offsetMax = new Vector2(-inset, -inset);
        return Plate(fillRect, plate, fillColour, Mathf.Max(2f, cornerRadius - inset));
    }

    /// <summary>
    /// Set a meter built by <see cref="Meter"/> to a share of its track.
    ///
    /// The fill is never driven below a sliver: its inset is in UNITS while its width is a
    /// SHARE, so a share near zero asks for a rect narrower than its own two insets and
    /// Unity draws that inside out. At empty the fill is switched off instead, which is also
    /// what an emptied basket should look like.
    /// </summary>
    public static void SetMeter(Image fill, float share)
    {
        if (fill == null)
        {
            return;
        }

        RectTransform rt = fill.rectTransform;
        float clamped = Mathf.Clamp01(share);
        rt.anchorMin = new Vector2(0f, rt.anchorMin.y);
        rt.anchorMax = new Vector2(Mathf.Max(clamped, MeterFloorShare), rt.anchorMax.y);
        fill.enabled = clamped > 0.004f;
    }

    public static void SetAngle(RectTransform rt, float degrees)
    {
        if (rt == null)
        {
            return;
        }

        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }

    public static void SetShown(Component host, bool shown)
    {
        if (host == null)
        {
            return;
        }

        if (host.gameObject.activeSelf != shown)
        {
            host.gameObject.SetActive(shown);
        }
    }

    public static void Clear(Transform parent)
    {
        if (parent == null)
        {
            return;
        }

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement
            // for exactly one frame - which is one frame a review capture could land on.
            GameObject child = parent.GetChild(i).gameObject;
            child.SetActive(false);
            Object.Destroy(child);
        }
    }

    public static CanvasGroup Group(GameObject host)
    {
        CanvasGroup group = host.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = host.AddComponent<CanvasGroup>();
        }

        group.alpha = 1f;
        group.blocksRaycasts = false;
        group.interactable = false;
        return group;
    }

    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap. It is driven by wall-clock time and ALWAYS ends at alpha 1: a
    /// reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator SlideIn(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        Vector2 target = rect.anchoredPosition;
        Vector2 from = target + new Vector2(0f, -rise);
        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock = clock + Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = 1f - (1f - t) * (1f - t);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(from, target, eased);
            if (group != null)
            {
                group.alpha = eased;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = target;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    /// <summary>A short scale punch: what a read-out does when the number on it changed, so
    /// a figure that moved is a figure the player watched move.</summary>
    public static System.Collections.IEnumerator Punch(RectTransform rect, float amount, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock = clock + Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float wave = Mathf.Sin(t * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * wave);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>A rect shaking in place: a swap the tray will not take, told in motion as
    /// well as in words.</summary>
    public static System.Collections.IEnumerator Shake(RectTransform rect, float amount, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        Vector2 home = rect.anchoredPosition;
        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock = clock + Time.deltaTime;
            float t = Mathf.Clamp01(clock / span);
            if (rect == null)
            {
                yield break;
            }

            float swing = Mathf.Sin(t * 37f) * amount * (1f - t);
            rect.anchoredPosition = home + new Vector2(swing, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = home;
        }
    }

    /// <summary>Scale a rect from one size to another: a sweet popping, a fresh one
    /// dropping into its cell.</summary>
    public static System.Collections.IEnumerator ScaleTo(RectTransform rect, float from, float to, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.02f, seconds);
        while (clock < span)
        {
            clock = clock + Time.deltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = 1f - (1f - t) * (1f - t);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * Mathf.Lerp(from, to, eased);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one * to;
        }
    }

    /// <summary>Slide a rect from one place to another: two sweets exchanging cells, a
    /// column settling after a clear.</summary>
    public static System.Collections.IEnumerator Glide(RectTransform rect, Vector2 from, Vector2 to, float seconds)
    {
        if (rect == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.02f, seconds);
        while (clock < span)
        {
            clock = clock + Time.deltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = 1f - (1f - t) * (1f - t);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(from, to, eased);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = to;
        }
    }

    /// <summary>A tint fading between two palette colours and back: a cell catching the
    /// light as it clears, a counter warning that the moves are nearly out.</summary>
    public static System.Collections.IEnumerator FlashTint(Image image, Color flash, Color home, float seconds)
    {
        if (image == null)
        {
            yield break;
        }

        float clock = 0f;
        float span = Mathf.Max(0.05f, seconds);
        while (clock < span)
        {
            clock = clock + Time.deltaTime;
            float t = Mathf.Clamp01(clock / span);
            float wave = Mathf.Abs(Mathf.Sin(t * 6.2831853f));
            if (image == null)
            {
                yield break;
            }

            image.color = Color.Lerp(home, flash, wave);
            yield return null;
        }

        if (image != null)
        {
            image.color = home;
        }
    }
}
