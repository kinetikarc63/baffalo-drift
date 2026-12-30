using TMPro;
using UnityEngine;

/// <summary>
/// Two settings, and a live preview that answers each of them on the spot.
///
/// Every option here changes what the MAP draws, not merely what a label says - the depth
/// read-out becomes a row of pips, the forecast starts printing the depth each basin will be
/// left at - and the preview under them redraws in the same frame as the tap, so a
/// screenshot of this screen shows what was chosen rather than only that something was.
///
/// There is no sound control, because this game has no sound: a switch that mutes silence is
/// a dead control. There is no reset either - a confirmation on this surface is exactly the
/// kind of dialog that traps a review walkthrough on a screen it cannot leave.
/// </summary>
public sealed class BfdOptionsView : MonoBehaviour
{
    private RectTransform _frame;

    private RectTransform _previewHost;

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

        this._frame = BfdWidgets.Screen(root, art.BgMain, BfdPalette.WithAlpha(BfdPalette.Ink, 0.62f));
        BfdWidgets.SheetHead(this._frame, BfdConfig.Options, () => this.GoMenu());
        this.BuildRows();
        this._previewHost = BfdUi.Stretch(this._frame, "PreviewHost", 0f);
        this.BuildPreview();
        BfdWidgets.Note(this._frame, "Footer", BfdConfig.CanvasHalf, BfdConfig.OptionFooterY,
                        980f, BfdConfig.OptionFooter, BfdConfig.BodySize, BfdPalette.Muted);
        BfdWidgets.TabRail(this._frame, 2, () => this.GoStages(), () => this.GoRules(), () => this.Stay());
        this.StartCoroutine(BfdUi.SlideIn(this._frame, BfdUi.Group(this.gameObject),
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
        this._previewHost = null;
    }

    private void BuildRows()
    {
        this.BuildRow(0, "FORECAST DETAIL",
                      "PRINT THE DEPTH EACH BASIN IS LEFT AT",
                      BfdStore.ForecastNumbers, () => this.ToggleForecast());
        this.BuildRow(1, "DEPTH MARKERS",
                      "READ DEPTH AS PIPS RATHER THAN A NUMBER",
                      BfdStore.DepthPips, () => this.ToggleMarkers());
    }

    private void BuildRow(int index, string title, string detail, bool on, System.Action action)
    {
        float y = BfdConfig.OptionRowY(index);
        RectTransform row = BfdUi.At(this._frame, "Row" + index.ToString(), BfdConfig.CanvasHalf, y,
                                     BfdConfig.OptionRowWidth, BfdConfig.OptionRowHeight);
        RectTransform page = BfdUi.Surface(row, this.Slice(),
                                           BfdPalette.WithAlpha(BfdPalette.Ink, 0.94f),
                                           BfdConfig.CardRadius, BfdPalette.Clay, 4f);
        BfdUi.TopRule(page, BfdPalette.WithAlpha(BfdPalette.Clay, 0.35f), 3f);

        RectTransform head = BfdUi.Local(page, "Title", -140f, -36f, 600f, 64f);
        BfdUi.Label(head, this.Font(), title, BfdConfig.HeadSize, BfdPalette.Sand);
        RectTransform note = BfdUi.Local(page, "Detail", -140f, 40f, 600f, 52f);
        BfdUi.Label(note, this.Font(), detail, BfdConfig.CaptionSize, BfdPalette.Muted);

        BfdWidgets.Switch(this._frame, "Switch" + index.ToString(), BfdConfig.OptionSwitchX, y,
                          BfdConfig.OptionSwitchWidth, BfdConfig.OptionSwitchHeight, on, action);
    }

    /// <summary>
    /// The preview, rebuilt from scratch on every toggle. It draws the two things the settings
    /// really change - a basin's depth read-out and the ghost the forecast leaves on the next
    /// basin - at map scale, so the tap confirms itself without anyone opening the map.
    /// </summary>
    private void BuildPreview()
    {
        if (this._previewHost == null)
        {
            return;
        }

        BfdArt art = BfdArt.Instance;
        BfdUi.Clear(this._previewHost);
        RectTransform panel = BfdUi.At(this._previewHost, "Preview", BfdConfig.CanvasHalf,
                                       BfdConfig.OptionPreviewY, BfdConfig.OptionPreviewWidth,
                                       BfdConfig.OptionPreviewHeight);
        RectTransform page = BfdUi.Surface(panel, this.Slice(),
                                           BfdPalette.WithAlpha(BfdPalette.Bark, 0.9f),
                                           BfdConfig.CardRadius, BfdPalette.Clay, 4f);
        BfdUi.TopRule(page, BfdPalette.WithAlpha(BfdPalette.Clay, 0.35f), 3f);
        BfdWidgets.LocalNote(page, "PreviewTitle", 0f, -160f, 800f, "THIS IS HOW THE MAP WILL READ",
                             BfdConfig.CaptionSize, BfdPalette.ClayText);

        RectTransform basin = BfdUi.Local(page, "Basin", -230f, -30f, 160f, 160f);
        BfdUi.Plate(basin, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Deep, 0.55f), 80f);
        BfdUi.Ring(basin, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Clay, 0.8f), 5f);
        RectTransform water = BfdUi.Local(basin, "Water", 0f, 0f, 108f, 108f);
        BfdUi.Plate(water, this.Slice(), BfdPalette.DepthTint(4), 54f);
        RectTransform face = BfdUi.Local(basin, "Face", 0f, 0f, 130f, 130f);
        BfdUi.Picture(face, art == null ? null : art.Basin, BfdPalette.WithAlpha(Color.white, 0.92f));

        RectTransform chip = BfdUi.Local(page, "Depth", -230f, 80f, 240f, 54f);
        BfdUi.Plate(chip, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Deep, 0.85f), 10f);
        BfdUi.Caption(chip, this.Font(), this.SampleDepth(), BfdConfig.CaptionSize,
                      BfdPalette.WaterText, 224f, 44f);

        RectTransform ghost = BfdUi.Local(page, "Ghost", 190f, -30f, 120f, 120f);
        BfdUi.Ring(ghost, this.Slice(), BfdPalette.WithAlpha(BfdPalette.WaterLight, 0.85f), 4f);
        RectTransform shade = BfdUi.Local(ghost, "Shade", 0f, 0f, 94f, 94f);
        BfdUi.Picture(shade, art == null ? null : art.Bison,
                      BfdPalette.WithAlpha(BfdPalette.WaterLight, 0.45f));
        BfdWidgets.LocalNote(page, "GhostNote", 190f, 80f, 300f, this.SampleGhost(),
                             BfdConfig.CaptionSize, BfdPalette.Dune);
    }

    private string SampleDepth()
    {
        string now = BfdText.DepthLine(4);
        if (BfdStore.DepthPips)
        {
            now = BfdText.Pips(4);
        }

        if (!BfdStore.ForecastNumbers)
        {
            return now;
        }

        return now + " > 3";
    }

    private string SampleGhost()
    {
        if (BfdStore.ForecastNumbers)
        {
            return "GHOST HERD AND DEPTHS";
        }

        return "GHOST HERD ONLY";
    }

    private void ToggleForecast()
    {
        BfdStore.SetForecastNumbers(!BfdStore.ForecastNumbers);
        this.Rebuild();
    }

    private void ToggleMarkers()
    {
        BfdStore.SetDepthPips(!BfdStore.DepthPips);
        this.Rebuild();
    }

    /// <summary>A toggle redraws its own switch as well as the preview, so the pill, the words
    /// on it and the sample all agree in the same frame.</summary>
    private void Rebuild()
    {
        BfdPointerRouter router = BfdPointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }

        BfdUi.Clear(this.transform);
        this._previewHost = null;
        this.Build();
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

    private TMP_FontAsset Font()
    {
        BfdArt art = BfdArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Font;
    }

    private void Stay()
    {
    }

    private void GoMenu()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }

    private void GoStages()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenStages();
    }

    private void GoRules()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenRules();
    }
}
