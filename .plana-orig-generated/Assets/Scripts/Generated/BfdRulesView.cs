using TMPro;
using UnityEngine;

/// <summary>
/// How to play, in four cards: what moves the water, what the sun takes, what the herd
/// wants, and what the barrel is.
///
/// The sheet carries its own way INTO the game at the foot of it. A player who has just read
/// the rules should not have to walk back to the menu to use them, and it means the review
/// walkthrough can go menu, stage list, rules, map without ever photographing one screen
/// twice.
/// </summary>
public sealed class BfdRulesView : MonoBehaviour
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
        BfdWidgets.SheetHead(frame, BfdConfig.HowTo, () => this.GoMenu());

        this.BuildCard(frame, 0, art.Gate, "SLUICES MOVE WATER",
                       BfdText.Lines("AN OPEN SLUICE RUNS WATER FROM THE DEEPER BASIN",
                                     "TO THE SHALLOWER ONE, UP TO TWO UNITS A TURN."));
        this.BuildCard(frame, 1, art.Drop, "THE BARREL POURS SLOWLY",
                       BfdText.Lines("TWO UNITS A TURN, AND THE BARREL NEVER REFILLS.",
                                     "SHALLOW BASINS LOSE ONE UNIT TO THE SUN."));
        this.BuildCard(frame, 2, art.Bison, "THE HERD READS DEPTH",
                       BfdText.Lines("A GROUP WALKS TO THE DEEPEST BASIN IT CAN REACH,",
                                     "AND ONLY WHEN THAT WATER BEATS WHAT IT STANDS IN."));
        this.BuildCard(frame, 3, art.Reserve, "BRING THEM ALL IN",
                       BfdText.Lines("THE STAGE IS WON WHEN EVERY GROUP IS AT THE RESERVE.",
                                     "WATER LEFT IN THE BARREL FEEDS THE RAIN CALL."));

        BfdWidgets.Slab(frame, "StartKey", BfdConfig.CanvasHalf, BfdConfig.RulesStartY,
                        BfdConfig.RulesStartWidth, BfdConfig.RulesStartHeight, BfdConfig.StartPlan,
                        BfdPalette.Sage, BfdWidgets.LayerScreen, () => this.StartPlanning());
        BfdWidgets.Note(frame, "Footer", BfdConfig.CanvasHalf, BfdConfig.RulesFooterY,
                        980f, BfdConfig.RulesFooter, BfdConfig.BodySize, BfdPalette.Muted);
        BfdWidgets.TabRail(frame, 1, () => this.GoStages(), () => this.Stay(), () => this.GoOptions());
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

    /// <summary>
    /// One rule card: the painted subject in its own gutter on the left, the words in their
    /// own column on the right. The two bands never share any horizontal space - the picture
    /// ends at local -315 and the text begins at -260 - because text whose box slides under an
    /// icon reads as overlapping glyphs however the alignment is set.
    /// </summary>
    private void BuildCard(RectTransform frame, int index, Sprite subject, string title, string body)
    {
        RectTransform card = BfdUi.At(frame, "Rule" + index.ToString(), BfdConfig.CanvasHalf,
                                      BfdConfig.RuleCardY(index), BfdConfig.RuleCardWidth,
                                      BfdConfig.RuleCardHeight);
        RectTransform page = BfdUi.Surface(card, this.Slice(),
                                           BfdPalette.WithAlpha(BfdPalette.Ink, 0.94f),
                                           BfdConfig.CardRadius, BfdPalette.Clay, 4f);
        BfdUi.TopRule(page, BfdPalette.WithAlpha(BfdPalette.Clay, 0.35f), 3f);

        RectTransform well = BfdUi.Local(page, "Well", -370f, 0f, 150f, 150f);
        BfdUi.Plate(well, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Bark, 0.9f), 75f);
        RectTransform picture = BfdUi.Local(page, "Subject", -370f, 0f, 110f, 110f);
        BfdUi.Picture(picture, subject, Color.white);

        RectTransform head = BfdUi.Local(page, "Title", 90f, -56f, 700f, 70f);
        BfdUi.Label(head, this.Font(), title, BfdConfig.HeadSize, BfdPalette.Sand);

        RectTransform copy = BfdUi.Local(page, "Body", 90f, 50f, 700f, 110f);
        TextMeshProUGUI text = BfdUi.Label(copy, this.Font(), body, BfdConfig.CaptionSize,
                                           BfdPalette.Dune);
        BfdText.Align(text, TextAlignmentOptions.Center);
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

    private void StartPlanning()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenGame(BfdStore.Stage);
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
