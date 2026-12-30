using UnityEngine;

/// <summary>
/// The menu: where the drift stands, what it has saved, and the four ways on from here.
///
/// It is built once each time the panel opens and then it STAYS STILL. That is deliberate
/// rather than lazy: the review capture decides the loading screen is over when the frame
/// stops changing, and an idling animation on the first screen after the brand card keeps
/// resetting that judgement until the whole wait is burnt. The motion in this app belongs on
/// the brand card and on the map; the menu earns its life from the art behind it.
/// </summary>
public sealed class BfdMenuView : MonoBehaviour
{
    private void OnEnable()
    {
        this.Build();
    }

    private void OnDisable()
    {
        this.Teardown();
    }

    private void Build()
    {
        BfdStore.EnsureReady();
        RectTransform root = this.transform as RectTransform;
        BfdArt art = BfdArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform frame = BfdWidgets.Screen(root, art.BgMain,
                                                BfdPalette.WithAlpha(BfdPalette.Ink, 0.3f));
        this.BuildHeadline(frame, art);
        this.BuildRecord(frame);
        this.BuildRoutes(frame);
        this.BuildRibbon(frame);
        BfdWidgets.Note(frame, "Footer", BfdConfig.CanvasHalf, BfdConfig.MenuFooterY,
                        960f, BfdConfig.MenuFooter, BfdConfig.BodySize, BfdPalette.Muted);
        this.StartCoroutine(BfdUi.SlideIn(frame, BfdUi.Group(this.gameObject),
                                          BfdConfig.RevealRise, BfdConfig.RevealSeconds));
    }

    private void Teardown()
    {
        BfdPointerRouter router = BfdPointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }

        BfdUi.Clear(this.transform);
    }

    /// <summary>The two figures that are never zero - the stage standing and the furthest one
    /// ever opened - over the mark and the objective. A pair of chips whose values are always
    /// real is worth more than a row of them that reads nothing but noughts on a fresh
    /// install.</summary>
    private void BuildHeadline(RectTransform frame, BfdArt art)
    {
        RectTransform strip = BfdUi.At(frame, "Strip", BfdConfig.CanvasHalf, BfdConfig.MenuStripY,
                                       BfdConfig.CanvasWidth, BfdConfig.MenuStripHeight);
        BfdUi.Plate(strip, art.Slice, BfdPalette.WithAlpha(BfdPalette.Ink, 0.9f), 2f);
        BfdUi.BottomRule(strip, BfdPalette.WithAlpha(BfdPalette.Clay, 0.5f), 3f);

        BfdWidgets.Chip(frame, "StageChip", BfdConfig.MenuChipLeftX, BfdConfig.MenuStripY,
                        BfdConfig.MenuChipWidth, BfdConfig.MenuStripHeight - 22f,
                        BfdText.Number(BfdStore.Stage), "STAGE", BfdPalette.WaterText);
        BfdWidgets.Chip(frame, "BestChip", BfdConfig.MenuChipRightX, BfdConfig.MenuStripY,
                        BfdConfig.MenuChipWidth, BfdConfig.MenuStripHeight - 22f,
                        BfdText.Number(BfdStore.Best), "FURTHEST", BfdPalette.SageText);

        RectTransform mark = BfdUi.At(frame, "Mark", BfdConfig.CanvasHalf, BfdConfig.MenuEmblemY,
                                      BfdConfig.MenuEmblemSize, BfdConfig.MenuEmblemSize);
        BfdUi.Picture(mark, art.Logo, Color.white);

        BfdWidgets.Note(frame, "Tagline", BfdConfig.CanvasHalf, BfdConfig.MenuTaglineY,
                        980f, BfdConfig.Tagline, BfdConfig.HeadSize, BfdPalette.Dune);
    }

    /// <summary>
    /// The record sheet, and its empty state.
    ///
    /// On a first run there is nothing to record, so rather than three chips all reading
    /// nought the sheet says what the first drift is instead. A list that can be empty says so
    /// in its own words here, in the same place the figures will later appear.
    /// </summary>
    private void BuildRecord(RectTransform frame)
    {
        int cleared = BfdStore.ClearedCount();
        if (cleared <= 0)
        {
            BfdWidgets.EmptyState(frame, BfdConfig.MenuRecordY,
                                  "NO STAGE CLEARED YET" + BfdConfig.Br
                                  + "TWO BASINS AND ONE SLUICE TO BEGIN");
            this.BuildPlay(frame);
            return;
        }

        RectTransform sheet = BfdWidgets.Sheet(frame, "Record", BfdConfig.CanvasHalf,
                                               BfdConfig.MenuRecordY, BfdConfig.MenuRecordWidth,
                                               BfdConfig.MenuRecordHeight, 0.92f);
        BfdWidgets.LocalChip(sheet, "ClearedChip", -300f, 0f, 270f, 150f,
                             BfdText.OutOf(cleared, BfdConfig.StageCount), "CLEARED",
                             BfdPalette.SageText);
        BfdWidgets.LocalChip(sheet, "SavedChip", 0f, 0f, 270f, 150f,
                             BfdText.Number(BfdStore.Saved), "WATER SAVED", BfdPalette.WaterText);
        BfdWidgets.LocalChip(sheet, "DriftChip", 300f, 0f, 270f, 150f,
                             BfdText.OutOf(BfdStore.Drift, BfdConfig.DriftCap), "DRIFT",
                             BfdPalette.ClayText);
        this.BuildPlay(frame);
    }

    private void BuildPlay(RectTransform frame)
    {
        BfdWidgets.Slab(frame, "PlayKey", BfdConfig.CanvasHalf, BfdConfig.MenuPlayY,
                        BfdConfig.MenuPlayWidth, BfdConfig.MenuPlayHeight, BfdConfig.Play,
                        BfdPalette.Sage, BfdWidgets.LayerScreen, () => this.OpenGame());
    }

    private void BuildRoutes(RectTransform frame)
    {
        BfdWidgets.Key(frame, "StagesKey", BfdConfig.MenuRouteX(0), BfdConfig.MenuRouteY,
                       BfdConfig.MenuRouteWidth, BfdConfig.MenuRouteHeight, BfdConfig.Levels,
                       BfdPalette.Loam, BfdPalette.Dune, BfdWidgets.LayerScreen, () => this.OpenStages());
        BfdWidgets.Key(frame, "RulesKey", BfdConfig.MenuRouteX(1), BfdConfig.MenuRouteY,
                       BfdConfig.MenuRouteWidth, BfdConfig.MenuRouteHeight, BfdConfig.HowTo,
                       BfdPalette.Loam, BfdPalette.Dune, BfdWidgets.LayerScreen, () => this.OpenRules());
        BfdWidgets.Key(frame, "OptionsKey", BfdConfig.MenuRouteX(2), BfdConfig.MenuRouteY,
                       BfdConfig.MenuRouteWidth, BfdConfig.MenuRouteHeight, BfdConfig.Options,
                       BfdPalette.Loam, BfdPalette.Dune, BfdWidgets.LayerScreen, () => this.OpenOptions());
    }

    /// <summary>The drift ribbon: every unit of water carried out of a finished stage, banked
    /// toward a rain call. At twelve it lights, and the map's RAIN CALL key stops being a
    /// read-out and becomes a control.</summary>
    private void BuildRibbon(RectTransform frame)
    {
        RectTransform ribbon = BfdUi.At(frame, "Ribbon", BfdConfig.CanvasHalf, BfdConfig.MenuRibbonY,
                                        BfdConfig.MenuRibbonWidth, BfdConfig.MenuRibbonHeight);
        BfdUi.Plate(ribbon, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Ink, 0.9f), BfdConfig.ChipRadius);
        BfdUi.TopRule(ribbon, BfdPalette.WithAlpha(BfdPalette.Clay, 0.4f), 3f);

        string caption = BfdText.DriftLine(BfdStore.Drift);
        Color ink = BfdPalette.Muted;
        if (BfdStore.RainReady())
        {
            caption = "RAIN CALL READY";
            ink = BfdPalette.SageText;
        }

        BfdWidgets.LocalNote(ribbon, "DriftCaption", 0f, -42f, BfdConfig.MenuRibbonWidth - 80f,
                             caption, BfdConfig.CaptionSize, ink);
        for (int i = 0; i < BfdConfig.DriftCap; i++)
        {
            BfdWidgets.Pip(frame, "Pip" + i.ToString(), BfdConfig.MenuPipX(i),
                           BfdConfig.MenuRibbonY + 22f, BfdConfig.MenuPipSize, i < BfdStore.Drift);
        }
    }

    private Sprite Slice()
    {
        BfdArt art = BfdArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Slice;
    }

    private void OpenGame()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenGame(BfdStore.Stage);
    }

    private void OpenStages()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenStages();
    }

    private void OpenRules()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenRules();
    }

    private void OpenOptions()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenOptions();
    }
}
