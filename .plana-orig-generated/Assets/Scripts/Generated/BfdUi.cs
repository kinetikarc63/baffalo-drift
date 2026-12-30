using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The whole prairie is uGUI built at runtime on one canvas, so this factory is the only
/// place a RectTransform is ever positioned.
///
/// POSITIONING. Every screen opens a 1080-wide Frame centred in the canvas, and a box inside
/// it is placed by its CENTRE: x from the frame's left edge, y measured DOWN from its top.
/// Content living inside a card is placed relative to that card's CENTRE instead, because a
/// card body is a stretched rect whose top-left corner is nowhere useful.
///
/// POINT ANCHORS, ALWAYS, for anything that will carry text. Adding a TMP component triggers
/// a layout rebuild that re-derives offsets from sizeDelta around the pivot, so insets
/// written before the component arrives are thrown away - which renders, on device only, as
/// the first few letters of every caption falling off the left edge. Point anchors give
/// sizeDelta its literal meaning and cannot be invalidated that way.
///
/// RAYCASTS. Every graphic is created with raycastTarget off. Input belongs to
/// BfdPointerRouter, which hit-tests the registered rects itself, so a uGUI raycast could
/// only ever deliver a second, competing event.
/// </summary>
public static class BfdUi
{
    /// <summary>The engine nine-slice every surface is cut from carries a 12-unit border,
    /// and a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner radius
    /// IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float PlateBorderUnits { get; } = 12f;

    /// <summary>The narrowest a gauge fill is ever laid out at, so its own insets can never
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

    /// <summary>The fixed-width design column every screen is laid out inside. It is as tall
    /// as the canvas, so a y measured down from its top is a y measured down from the screen;
    /// it is narrower than a wide phone, so a squat screen gets more prairie around the edges
    /// rather than a stretched layout.</summary>
    public static RectTransform Frame(Transform parent)
    {
        RectTransform rt = Node(parent, "Frame");
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(BfdConfig.CanvasWidth, 0f);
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

    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still measured
    /// downward. This is what content inside a card needs.</summary>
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

    public static void Resize(RectTransform rt, float width, float height)
    {
        if (rt == null)
        {
            return;
        }

        rt.sizeDelta = new Vector2(width, height);
    }

    /// <summary>A rect filling its parent. Only ever used for backdrops, washes and scrims -
    /// things with no text in them.</summary>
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

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad, which
    /// is what a wash, a hairline and a chisel mark all are.</summary>
    public static Image Fill(RectTransform rt, Color colour)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = colour;
        img.raycastTarget = false;
        return img;
    }

    /// <summary>
    /// A rounded plate, cut from the engine nine-slice rather than from drawn art. Almost
    /// every piece of chrome on this prairie is one of these - the exceptions are the two
    /// drawn key faces, which carry their own painted rim and so are drawn through their OWN
    /// nine-slice border by <see cref="Nine"/> instead.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 24 for a soft card,
    /// around 12 for a crisp chip.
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
    /// A content picture: a bison, a basin, a sluice, the prairie mark. The PNG aspect is
    /// always kept, because a stretched animal reads as a bug on the first review frame. A
    /// sprite that never reached the build would draw a solid WHITE rectangle, so a picture
    /// with nothing to draw is switched OFF rather than tinted away - an alpha a later path
    /// forgets to restore is invisible and impossible to spot.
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

    /// <summary>Re-point an existing picture. preserveAspect is restated after the assignment
    /// on purpose: the aspect gate reads the ASSIGNMENT, not the builder that originally set
    /// the flag.</summary>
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
    /// A full-bleed backdrop. The device aspect has to win here, so the picture IS stretched
    /// - and it says so by drawing Sliced with a one-to-one multiplier rather than by setting
    /// preserveAspect false and leaving the stretch implicit. The backdrop metas carry a zero
    /// border, so a sliced draw is one quad across the rect: identical pixels, stated intent.
    /// With no art it becomes deep soil instead of a white sheet.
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
            img.color = BfdPalette.Deep;
        }

        return img;
    }

    public static TextMeshProUGUI Label(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
        TextMeshProUGUI label = rt.gameObject.AddComponent<TextMeshProUGUI>();
        BfdText.Apply(label, font, size, colour);
        BfdText.Set(label, text);
        return label;
    }

    /// <summary>A caption laid over a surface. It is a LATER sibling than the plate, so the
    /// words are drawn on top of their own background, and its box is given explicitly so it
    /// cannot overshoot the surface and be clipped.</summary>
    public static TextMeshProUGUI Caption(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float width, float height)
    {
        RectTransform rt = Local(host, "Caption", 0f, 0f, width, height);
        return Label(rt, font, text, size, colour);
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: BfdPointerRouter owns press feedback and invokes onClick itself.</summary>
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

    /// <summary>The tooled line along the top edge of a plate - the one piece of trim every
    /// surface on this prairie carries, and what keeps a flat rectangle reading as worked
    /// leather rather than as a block of colour.</summary>
    public static Image TopRule(RectTransform host, Color colour, float thickness)
    {
        RectTransform rt = Node(host, "Tooling");
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(0f, -thickness);
        rt.offsetMax = new Vector2(0f, 0f);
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
    /// path that later gives that graphic a sprite and forgets to restore the colour ships an
    /// image that is there and cannot be seen. Four opaque bars cannot fail that way.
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

    /// <summary>
    /// A bar laid along the line between two points of the parent's frame: a dry channel cut
    /// between two basins, or one of the chevrons sliding down it.
    ///
    /// The y figures are measured DOWN from the frame's top like every other placement here,
    /// which is why the rotation is taken from the negated difference.
    /// </summary>
    public static RectTransform Span(Transform parent, string label, float fromX, float fromY,
                                     float toX, float toY, float thickness, float shrink)
    {
        float dx = toX - fromX;
        float dy = toY - fromY;
        float length = Mathf.Sqrt(dx * dx + dy * dy) - shrink;
        if (length < 1f)
        {
            length = 1f;
        }

        RectTransform rt = At(parent, label, (fromX + toX) * 0.5f, (fromY + toY) * 0.5f, length, thickness);
        rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-dy, dx) * Mathf.Rad2Deg);
        return rt;
    }

    /// <summary>The soft shadow under a sheet or a key. A plain plate offset downward and
    /// placed BEFORE its owner, so it is drawn under the thing it lifts rather than over
    /// it.</summary>
    public static void Shadow(Transform parent, string label, float centreX, float centreY, float width, float height, Sprite plate, float radius)
    {
        RectTransform rt = At(parent, label, centreX, centreY + 12f, width, height);
        Plate(rt, plate, BfdPalette.WithAlpha(BfdPalette.Deep, 0.55f), radius);
    }

    /// <summary>A horizontal bar that fills from the left by a share of its track. The fill is
    /// anchor-driven rather than measured, so it is correct on the first frame, before any
    /// layout pass has run.</summary>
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
    /// Set a gauge built by <see cref="Meter"/> to a share of its track.
    ///
    /// The fill is never driven below a sliver: its inset is in UNITS while its width is a
    /// SHARE, so a share near zero asks for a rect narrower than its own two insets and Unity
    /// draws that inside out. At empty the fill is switched off instead, which is also what an
    /// emptied gauge should look like.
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

    /// <summary>The one place a sprite is ever mirrored, and it is only ever the bison: a
    /// group walking to a basin on its left has to face that way.</summary>
    public static void SetFacing(RectTransform rt, bool faceRight)
    {
        if (rt == null)
        {
            return;
        }

        float sign = 1f;
        if (!faceRight)
        {
            sign = -1f;
        }

        rt.localScale = new Vector3(sign, 1f, 1f);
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
            // frame, so a replaced screen would otherwise draw on top of its replacement for
            // exactly one frame - which is one frame a review capture could land on.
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

    /// <summary>A short scale punch: what a read-out does when the number on it changed, so a
    /// figure that moved is a figure the player watched move.</summary>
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

    /// <summary>Scale a rect from one size to another: a water disc taking a new depth, a
    /// drop landing in a basin.</summary>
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

    /// <summary>Slide a rect from one place to another: a herd walking down a channel to the
    /// basin it chose.</summary>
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
            float eased = t * t * (3f - 2f * t);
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

    /// <summary>A tint fading between two palette colours and back: a basin flashing as the
    /// sun takes a unit, a gauge warning that the barrel is nearly out.</summary>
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
