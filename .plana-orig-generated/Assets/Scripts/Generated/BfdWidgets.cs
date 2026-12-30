using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The parts every screen of this prairie is assembled from: keys, sheets, cards, chips,
/// gauges, pips, empty states and the header each sheet opens with.
///
/// Keeping them here is what makes the app read as one thing. A card on the stage list and a
/// card in the rules are the same object with different words in it, and a change to the
/// tooled rule or the corner radius moves every screen at once.
///
/// Registration with the pointer router happens INSIDE the key calls. A key a view forgot to
/// register would look perfect in a screenshot and do nothing at all, so there is no way to
/// build one without it.
/// </summary>
public static class BfdWidgets
{
    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public static int LayerScreen { get; } = 0;

    public static int LayerMap { get; } = 0;

    public static int LayerCard { get; } = 10;

    private static Sprite Slice()
    {
        BfdArt art = BfdArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Slice;
    }

    private static TMP_FontAsset Font()
    {
        BfdArt art = BfdArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Font;
    }

    private static void Wire(RectTransform rect, Button button, int layer)
    {
        BfdPointerRouter router = BfdPointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.Register(rect, button, layer);
    }

    // -- screens ---------------------------------------------------------------

    /// <summary>The backdrop plus wash every screen opens on. The wash is what makes the
    /// brand card, the menu and the map read as three different frames even when two of them
    /// share one picture of the same prairie.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
        RectTransform back = BfdUi.Stretch(parent, "Backdrop", 0f);
        BfdUi.Backdrop(back, backdrop, Color.white);
        RectTransform tint = BfdUi.Stretch(parent, "Wash", 0f);
        BfdUi.Fill(tint, wash);
        return BfdUi.Frame(parent);
    }

    /// <summary>The dim behind a card, with a catcher registered on the card layer so a stray
    /// tap outside the card reaches nothing underneath. It has no handler of its own: a
    /// mis-tap does nothing rather than closing the card by accident.</summary>
    public static RectTransform Scrim(Transform parent)
    {
        RectTransform rect = BfdUi.Stretch(parent, "Scrim", 0f);
        BfdUi.Fill(rect, BfdPalette.WithAlpha(BfdPalette.Deep, 0.82f));
        Button catcher = BfdUi.Press(rect);
        catcher.onClick.AddListener(() => Ignore());
        Wire(rect, catcher, LayerCard);
        return BfdUi.Frame(parent);
    }

    private static void Ignore()
    {
    }

    /// <summary>The header board every sheet opens with. It runs the full width so it sits
    /// under the status bar, and its content starts low enough to clear it.</summary>
    public static void HeaderBoard(Transform parent, string title)
    {
        RectTransform bar = BfdUi.At(parent, "HeaderBoard", BfdConfig.CanvasHalf,
                                     BfdConfig.SheetHeadHeight * 0.5f,
                                     BfdConfig.CanvasWidth, BfdConfig.SheetHeadHeight);
        BfdUi.Plate(bar, Slice(), BfdPalette.WithAlpha(BfdPalette.Ink, 0.95f), 2f);
        BfdUi.BottomRule(bar, BfdPalette.WithAlpha(BfdPalette.Clay, 0.65f), 4f);
        RectTransform caption = BfdUi.At(parent, "HeaderTitle", BfdConfig.SheetTitleX,
                                         BfdConfig.SheetHeadY, BfdConfig.SheetTitleWidth, 92f);
        BfdUi.Label(caption, Font(), title, BfdConfig.TitleSize, BfdPalette.Sand);
    }

    /// <summary>The sheet header plus its own way back to the menu, which every added screen
    /// needs and none of them may be without.</summary>
    public static void SheetHead(Transform parent, string title, System.Action onBack)
    {
        HeaderBoard(parent, title);
        Key(parent, "BackKey", BfdConfig.SheetBackX, BfdConfig.SheetHeadY,
            BfdConfig.SheetBackWidth, BfdConfig.SheetBackHeight, BfdConfig.Menu,
            BfdPalette.Loam, BfdPalette.Dune, LayerScreen, onBack);
    }

    // -- keys ------------------------------------------------------------------

    /// <summary>
    /// The primary key of a screen: the drawn leather face at its own nine-slice with the
    /// caption stamped on top of it.
    ///
    /// The caption is light on sage, because one shared font material means one outline for
    /// the whole app and this palette's outline is soil brown. A dark word on a dark outline
    /// is a smudge no backing can rescue.
    /// </summary>
    public static TextMeshProUGUI Slab(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string caption, Color face,
                                       int layer, System.Action action)
    {
        BfdArt art = BfdArt.Instance;
        BfdUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), BfdConfig.KeyRadius);
        RectTransform rect = BfdUi.At(parent, name, centreX, centreY, width, height);
        BfdUi.Plate(rect, Slice(), face, BfdConfig.KeyRadius);
        RectTransform plate = BfdUi.Local(rect, "Face", 0f, 0f, width, height);
        BfdUi.Nine(plate, art == null ? null : art.KeyFace, BfdPalette.WithAlpha(Color.white, 0.5f));
        BfdUi.TopRule(rect, BfdPalette.WithAlpha(BfdPalette.Clay, 0.5f), 4f);
        TextMeshProUGUI label = BfdUi.Caption(rect, Font(), caption, BfdConfig.TitleSize,
                                              BfdPalette.Sand, width - 72f, height - 52f);
        Button button = BfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return label;
    }

    /// <summary>Re-tint the face of a key built by <see cref="Slab"/>, from the caption it
    /// handed back. The caption is a child of the key rect and the key rect carries the face
    /// plate, so this needs no lookup by name and no second reference kept alive.</summary>
    public static void SetSlabFace(TextMeshProUGUI caption, Color face)
    {
        if (caption == null || caption.transform.parent == null)
        {
            return;
        }

        Image plate = caption.transform.parent.GetComponent<Image>();
        if (plate == null)
        {
            return;
        }

        plate.color = face;
    }

    /// <summary>A secondary key cut from the engine plate: the shape every route, footer and
    /// in-card control uses.</summary>
    public static TextMeshProUGUI Key(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, string caption, Color face, Color ink,
                                      int layer, System.Action action)
    {
        BfdUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), BfdConfig.KeyRadius);
        RectTransform rect = BfdUi.At(parent, name, centreX, centreY, width, height);
        BfdUi.Surface(rect, Slice(), face, BfdConfig.KeyRadius, BfdPalette.Clay, BfdConfig.RimWidth);
        TextMeshProUGUI label = BfdUi.Caption(rect, Font(), caption, BfdConfig.HeadSize, ink,
                                              width - 44f, height - 36f);
        Button button = BfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return label;
    }

    /// <summary>A key placed relative to the CENTRE of its parent - what a key living inside
    /// a card needs, because a card body is a stretched rect whose top-left corner is not where
    /// anything is measured from.</summary>
    public static TextMeshProUGUI LocalKey(Transform parent, string name, float offsetX, float offsetDown,
                                           float width, float height, string caption, Color face, Color ink,
                                           int layer, System.Action action)
    {
        RectTransform rect = BfdUi.Local(parent, name, offsetX, offsetDown, width, height);
        BfdUi.Surface(rect, Slice(), face, BfdConfig.KeyRadius, BfdPalette.Clay, 3f);
        TextMeshProUGUI label = BfdUi.Caption(rect, Font(), caption, BfdConfig.HeadSize, ink,
                                              width - 36f, height - 30f);
        Button button = BfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
        return label;
    }

    /// <summary>A key whose cost cannot be paid: the same shape, drained, and with NO handler
    /// at all - a state read-out rather than a control that does nothing. Returns the caption
    /// so the owner can keep writing a counter into it.</summary>
    public static TextMeshProUGUI DeadKey(Transform parent, string name, float centreX, float centreY,
                                          float width, float height, string caption)
    {
        RectTransform rect = BfdUi.At(parent, name, centreX, centreY, width, height);
        BfdUi.Surface(rect, Slice(), BfdPalette.WithAlpha(BfdPalette.Bark, 0.9f), BfdConfig.KeyRadius,
                      BfdPalette.WithAlpha(BfdPalette.Loam, 0.9f), 3f);
        return BfdUi.Caption(rect, Font(), caption, BfdConfig.HeadSize,
                             BfdPalette.WithAlpha(BfdPalette.Muted, 0.85f), width - 44f, height - 36f);
    }

    /// <summary>A round key wearing the drawn leather disc with a glyph on it: the two header
    /// pills of the map. The glyph IS the meaning, so a word underneath says it as well and the
    /// review walker has something to read.</summary>
    public static void RoundKey(Transform parent, string name, float centreX, float centreY,
                                float size, Sprite glyph, string caption,
                                int layer, System.Action action)
    {
        BfdArt art = BfdArt.Instance;
        RectTransform rect = BfdUi.At(parent, name, centreX, centreY, size, size);
        BfdUi.Plate(rect, Slice(), BfdPalette.Loam, size * 0.5f);
        RectTransform disc = BfdUi.Local(rect, "Disc", 0f, 0f, size, size);
        BfdUi.Picture(disc, art == null ? null : art.RoundFace, BfdPalette.WithAlpha(Color.white, 0.9f));
        RectTransform mark = BfdUi.Local(rect, "Glyph", 0f, -size * 0.09f, size * 0.42f, size * 0.42f);
        BfdUi.Picture(mark, glyph, BfdPalette.Sand);
        if (caption.Length > 0)
        {
            RectTransform word = BfdUi.Local(rect, "Word", 0f, size * 0.30f, size - 22f, size * 0.22f);
            BfdUi.Label(word, Font(), caption, BfdConfig.CaptionSize, BfdPalette.Dune);
        }

        Button button = BfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, layer);
    }

    /// <summary>The pill a setting is switched with. The word on it IS the state, and so is
    /// its colour, so one screenshot says which way it is set.</summary>
    public static void Switch(Transform parent, string name, float centreX, float centreY,
                              float width, float height, bool on, System.Action action)
    {
        RectTransform rect = BfdUi.At(parent, name, centreX, centreY, width, height);
        Color face = BfdPalette.WithAlpha(BfdPalette.Loam, 0.95f);
        Color ink = BfdPalette.Muted;
        if (on)
        {
            face = BfdPalette.Water;
            ink = BfdPalette.Sand;
        }

        BfdUi.Surface(rect, Slice(), face, height * 0.5f, BfdPalette.Clay, 3f);
        RectTransform knob = BfdUi.Local(rect, "Knob", (width * 0.5f - height * 0.5f) * Side(on),
                                         0f, height - 26f, height - 26f);
        BfdUi.Plate(knob, Slice(), BfdPalette.Sand, (height - 26f) * 0.5f);
        RectTransform word = BfdUi.Local(rect, "State", -height * 0.4f * Side(on), 0f,
                                         width - height - 10f, height - 30f);
        BfdUi.Label(word, Font(), BfdText.Switch(on), BfdConfig.CaptionSize, ink);
        Button button = BfdUi.Press(rect);
        button.onClick.AddListener(() => action());
        Wire(rect, button, LayerScreen);
    }

    private static float Side(bool on)
    {
        if (on)
        {
            return 1f;
        }

        return -1f;
    }

    // -- surfaces ---------------------------------------------------------------

    /// <summary>A sheet: the plate a block of content sits on, with the tooled rule this
    /// prairie puts along the top of every worked surface. Returns the BODY.</summary>
    public static RectTransform Sheet(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, float alpha)
    {
        BfdUi.Shadow(parent, name + "Shadow", centreX, centreY, width, height, Slice(), BfdConfig.SheetRadius);
        RectTransform rect = BfdUi.At(parent, name, centreX, centreY, width, height);
        RectTransform body = BfdUi.Surface(rect, Slice(), BfdPalette.WithAlpha(BfdPalette.Ink, alpha),
                                           BfdConfig.SheetRadius, BfdPalette.Clay, 3f);
        BfdUi.TopRule(body, BfdPalette.WithAlpha(BfdPalette.Clay, 0.45f), 3f);
        return body;
    }

    /// <summary>A chip: the small plate a figure and its label sit on. Returns the value label
    /// so the owner can keep writing into it.</summary>
    public static TextMeshProUGUI Chip(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string value, string label, Color tint)
    {
        RectTransform rect = BfdUi.At(parent, name, centreX, centreY, width, height);
        BfdUi.Plate(rect, Slice(), BfdPalette.WithAlpha(BfdPalette.Bark, 0.95f), BfdConfig.ChipRadius);
        RectTransform dot = BfdUi.Local(rect, "Accent", -width * 0.5f + 16f, 0f, 8f, height - 28f);
        BfdUi.Plate(dot, Slice(), tint, 4f);
        RectTransform valueRect = BfdUi.Local(rect, "Value", 10f, -height * 0.17f, width - 56f, height * 0.5f);
        TextMeshProUGUI figure = BfdUi.Label(valueRect, Font(), value, BfdConfig.ValueSize, tint);
        RectTransform labelRect = BfdUi.Local(rect, "Label", 10f, height * 0.26f, width - 56f, height * 0.33f);
        BfdUi.Label(labelRect, Font(), label, BfdConfig.CaptionSize, BfdPalette.Muted);
        return figure;
    }

    /// <summary>A chip laid out inside a card, measured from the card's centre.</summary>
    public static TextMeshProUGUI LocalChip(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, float height, string value, string label, Color tint)
    {
        RectTransform rect = BfdUi.Local(parent, name, offsetX, offsetDown, width, height);
        BfdUi.Plate(rect, Slice(), BfdPalette.WithAlpha(BfdPalette.Bark, 0.95f), BfdConfig.ChipRadius);
        RectTransform valueRect = BfdUi.Local(rect, "Value", 0f, -height * 0.16f, width - 24f, height * 0.5f);
        TextMeshProUGUI figure = BfdUi.Label(valueRect, Font(), value, BfdConfig.ValueSize, tint);
        RectTransform labelRect = BfdUi.Local(rect, "Label", 0f, height * 0.28f, width - 20f, height * 0.3f);
        BfdUi.Label(labelRect, Font(), label, BfdConfig.CaptionSize, BfdPalette.Muted);
        return figure;
    }

    /// <summary>A gauge. Returns the fill so the owner can keep driving it.</summary>
    public static Image Rail(Transform parent, string name, float centreX, float centreY,
                             float width, float height, float share, Color tint)
    {
        RectTransform track = BfdUi.At(parent, name, centreX, centreY, width, height);
        Image fill = BfdUi.Meter(track, Slice(), BfdPalette.WithAlpha(BfdPalette.Deep, 0.9f), tint, height * 0.5f, 4f);
        BfdUi.SetMeter(fill, share);
        return fill;
    }

    /// <summary>One pip of the drift ribbon: a sunken clay socket that fills with water as the
    /// reserve banks up.</summary>
    public static Image Pip(Transform parent, string name, float centreX, float centreY,
                            float size, bool filled)
    {
        RectTransform rect = BfdUi.At(parent, name, centreX, centreY, size, size);
        BfdUi.Surface(rect, Slice(), BfdPalette.WithAlpha(BfdPalette.Deep, 0.9f), size * 0.5f,
                      BfdPalette.WithAlpha(BfdPalette.Clay, 0.8f), 3f);
        RectTransform core = BfdUi.Local(rect, "Drop", 0f, 0f, size * 0.52f, size * 0.52f);
        Image drop = BfdUi.Plate(core, Slice(), BfdPalette.Water, size * 0.26f);
        drop.enabled = filled;
        return drop;
    }

    /// <summary>A caption with nothing under it, centred where the content would have been.
    /// Every list in this app that can come back empty says so in its own words rather than
    /// leaving a blank sheet.</summary>
    public static void EmptyState(Transform parent, float centreY, string message)
    {
        RectTransform rect = BfdUi.At(parent, "Empty", BfdConfig.CanvasHalf, centreY, 900f, 200f);
        BfdUi.Plate(rect, Slice(), BfdPalette.WithAlpha(BfdPalette.Ink, 0.88f), BfdConfig.CardRadius);
        BfdUi.Caption(rect, Font(), message, BfdConfig.BodySize, BfdPalette.Muted, 840f, 170f);
    }

    /// <summary>A line of quiet copy: hints, footers, the rule under a card title.</summary>
    public static TextMeshProUGUI Note(Transform parent, string name, float centreX, float centreY,
                                       float width, string text, float size, Color colour)
    {
        RectTransform rect = BfdUi.At(parent, name, centreX, centreY, width, size * 2.2f);
        return BfdUi.Label(rect, Font(), text, size, colour);
    }

    public static TextMeshProUGUI LocalNote(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, string text, float size, Color colour)
    {
        RectTransform rect = BfdUi.Local(parent, name, offsetX, offsetDown, width, size * 2.2f);
        return BfdUi.Label(rect, Font(), text, size, colour);
    }

    // -- the tab rail -----------------------------------------------------------

    /// <summary>
    /// The rail along the foot of every added sheet. Three tabs, so the stage list, the rules
    /// and the settings are each one press from each other as well as from the menu - which is
    /// what stops a review album from being the same menu frame three times. The tab for the
    /// sheet you are already on is lit and has no handler.
    /// </summary>
    public static void TabRail(Transform parent, int active, System.Action onStages,
                               System.Action onRules, System.Action onOptions)
    {
        RectTransform plate = BfdUi.At(parent, "RailPlate", BfdConfig.CanvasHalf, BfdConfig.RailY,
                                       BfdConfig.CanvasWidth, BfdConfig.RailTabHeight + 36f);
        BfdUi.Plate(plate, Slice(), BfdPalette.WithAlpha(BfdPalette.Ink, 0.94f), 2f);
        BfdUi.TopRule(plate, BfdPalette.WithAlpha(BfdPalette.Clay, 0.55f), 3f);
        Tab(parent, 0, active, BfdConfig.Levels, onStages);
        Tab(parent, 1, active, BfdConfig.HowTo, onRules);
        Tab(parent, 2, active, BfdConfig.Options, onOptions);
    }

    private static void Tab(Transform parent, int index, int active, string caption, System.Action action)
    {
        float x = BfdConfig.RailTabX(index);
        if (index == active)
        {
            RectTransform rect = BfdUi.At(parent, "Tab" + index.ToString(), x, BfdConfig.RailY,
                                          BfdConfig.RailTabWidth, BfdConfig.RailTabHeight);
            BfdUi.Surface(rect, Slice(), BfdPalette.WithAlpha(BfdPalette.Water, 0.45f),
                          BfdConfig.KeyRadius, BfdPalette.Clay, 3f);
            BfdUi.Caption(rect, Font(), caption, BfdConfig.HeadSize, BfdPalette.Sand,
                          BfdConfig.RailTabWidth - 32f, BfdConfig.RailTabHeight - 36f);
            return;
        }

        Key(parent, "Tab" + index.ToString(), x, BfdConfig.RailY,
            BfdConfig.RailTabWidth, BfdConfig.RailTabHeight, caption,
            BfdPalette.Loam, BfdPalette.Dune, LayerScreen, action);
    }
}
