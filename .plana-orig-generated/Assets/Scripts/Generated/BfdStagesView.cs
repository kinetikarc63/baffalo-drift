using UnityEngine;

/// <summary>
/// The stage list: twelve tiles, one per prairie, from the two-basin tutorial up to the
/// four-basin season.
///
/// A tile that has been cleared carries its mark; the one standing is rimmed in clay; the
/// rest are locked and say so with a drawn latch rather than with a word. Tapping an open
/// tile goes straight to that stage, which is also the fastest route the review walkthrough
/// has into the map.
/// </summary>
public sealed class BfdStagesView : MonoBehaviour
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
                                                BfdPalette.WithAlpha(BfdPalette.Ink, 0.62f));
        BfdWidgets.SheetHead(frame, BfdConfig.Levels, () => this.GoMenu());
        this.BuildGrid(frame);
        this.BuildFooter(frame);
        BfdWidgets.TabRail(frame, 0, () => this.Stay(), () => this.GoRules(), () => this.GoOptions());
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

    private void BuildGrid(RectTransform frame)
    {
        for (int index = 0; index < BfdConfig.StageCount; index++)
        {
            int stage = index + 1;
            int col = index % 3;
            int row = index / 3;
            this.BuildTile(frame, stage, BfdConfig.StageTileX(col), BfdConfig.StageTileY(row));
        }
    }

    private void BuildTile(RectTransform frame, int stage, float x, float y)
    {
        bool open = BfdStore.IsOpen(stage);
        bool cleared = BfdStore.IsCleared(stage);
        bool standing = stage == BfdStore.Stage;

        Color face = BfdPalette.WithAlpha(BfdPalette.Bark, 0.95f);
        Color rim = BfdPalette.WithAlpha(BfdPalette.Clay, 0.45f);
        Color ink = BfdPalette.Dune;
        if (cleared)
        {
            face = BfdPalette.WithAlpha(BfdPalette.Loam, 0.98f);
            rim = BfdPalette.Sage;
        }

        if (standing)
        {
            rim = BfdPalette.Water;
        }

        if (!open)
        {
            face = BfdPalette.Shaded(BfdPalette.Bark, 0.45f);
            rim = BfdPalette.WithAlpha(BfdPalette.Loam, 0.9f);
            ink = BfdPalette.WithAlpha(BfdPalette.Muted, 0.6f);
        }

        RectTransform tile = BfdUi.At(frame, "Tile" + stage.ToString(), x, y,
                                      BfdConfig.StageTileWidth, BfdConfig.StageTileHeight);
        RectTransform body = BfdUi.Surface(tile, this.Slice(), face, BfdConfig.CardRadius, rim, 5f);
        BfdUi.TopRule(body, BfdPalette.WithAlpha(BfdPalette.Clay, 0.3f), 3f);

        BfdWidgets.LocalNote(body, "Number", 0f, -42f, BfdConfig.StageTileWidth - 40f,
                             BfdText.Number(stage), BfdConfig.HeroSize, ink);
        BfdWidgets.LocalNote(body, "Shape", 0f, 44f, BfdConfig.StageTileWidth - 40f,
                             this.ShapeWord(stage), BfdConfig.CaptionSize, BfdPalette.Muted);

        if (cleared)
        {
            BfdWidgets.LocalNote(body, "Mark", 0f, 92f, BfdConfig.StageTileWidth - 40f,
                                 "CLEARED", BfdConfig.CaptionSize, BfdPalette.SageText);
        }

        if (!open)
        {
            this.BuildLatch(body);
            return;
        }

        int target = stage;
        UnityEngine.UI.Button button = BfdUi.Press(tile);
        button.onClick.AddListener(() => this.PlayStage(target));
        BfdPointerRouter router = BfdPointerRouter.Instance;
        if (router != null)
        {
            router.Register(tile, button, BfdWidgets.LayerScreen);
        }
    }

    /// <summary>A latch drawn from three bars rather than written as a word or borrowed from a
    /// symbol font: the atlas is ASCII only, so a padlock glyph would arrive as an empty
    /// box.</summary>
    private void BuildLatch(RectTransform body)
    {
        RectTransform shackle = BfdUi.Local(body, "Shackle", 0f, 86f, 44f, 12f);
        BfdUi.Plate(shackle, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Clay, 0.7f), 6f);
        RectTransform left = BfdUi.Local(body, "ShackleLeft", -16f, 98f, 12f, 26f);
        BfdUi.Plate(left, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Clay, 0.7f), 6f);
        RectTransform right = BfdUi.Local(body, "ShackleRight", 16f, 98f, 12f, 26f);
        BfdUi.Plate(right, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Clay, 0.7f), 6f);
        RectTransform shell = BfdUi.Local(body, "Latch", 0f, 112f, 56f, 36f);
        BfdUi.Plate(shell, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Loam, 0.95f), 8f);
    }

    /// <summary>What a stage is shaped like, in one word, so the list reads as a route up
    /// rather than as twelve identical numbers.</summary>
    private string ShapeWord(int stage)
    {
        if (stage <= 2)
        {
            return "TWO BASINS";
        }

        if (stage <= 4)
        {
            return "THREE BASINS";
        }

        if (stage <= 7)
        {
            return "SEASON AND SILT";
        }

        return "FOUR BASINS";
    }

    /// <summary>The footer is the list's empty state as well as its summary: before anything
    /// has been cleared it says what to do instead of reading a nought.</summary>
    private void BuildFooter(RectTransform frame)
    {
        int cleared = BfdStore.ClearedCount();
        string line = BfdConfig.StageFooter;
        Color ink = BfdPalette.Muted;
        if (cleared > 0)
        {
            line = "STAGES CLEARED " + BfdText.OutOf(cleared, BfdConfig.StageCount)
                   + BfdConfig.Sep + BfdText.SavedLine(BfdStore.Saved);
            ink = BfdPalette.ClayText;
        }

        BfdWidgets.Note(frame, "Footer", BfdConfig.CanvasHalf, BfdConfig.StageFooterY,
                        980f, line, BfdConfig.BodySize, ink);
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

    private void Stay()
    {
    }

    private void PlayStage(int stage)
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        BfdStore.SetStage(stage);
        app.OpenGame(stage);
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

    private void GoRules()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenRules();
    }

    private void GoOptions()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenOptions();
    }
}
