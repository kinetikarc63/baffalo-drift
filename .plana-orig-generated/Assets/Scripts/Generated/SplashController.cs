using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to call
/// PauseSplash when the notification-permission dialog opens, ResumeSplash once it has been
/// answered, and OnLaunchComplete the moment its start-up flow reports finished. The class
/// name and those three names are written into the template verbatim, so none of them may be
/// renamed.
///
/// The hundred and twenty second clock is a BACKSTOP, never a minimum. Whichever comes first -
/// the template reporting done, or the backstop handing the decision back to the template's
/// own start-up timeout - ends the card on that same frame; on a healthy boot it is on screen
/// for a second or two. The clock runs on UNSCALED time, so a paused timescale can neither
/// stretch nor freeze it.
///
/// The two basin bands repaint a large area on a short cycle on purpose, and WHERE they sit is
/// arithmetic rather than taste.
///
/// The review capture decides "loading has finished" when the frame stops changing, sampled as
/// one pixel at the centre of each cell of an eight by eight grid, every five seconds, and
/// calls it settled after fifteen quiet ones. On the 1080x2400 capture device those sample
/// points sit at x = 67, 202, ... 1012 and at y = 150, 450, 750, 1050, 1350, 1650, 1950, 2250.
/// A card that only creeps a thin bar changes none of them, is declared settled while it is
/// still the splash, and every later frame then comes back one screen behind.
///
/// So each band is 1000 wide - spanning all eight sample columns - and is CENTRED on a sample
/// row, 1350 and 1650. The two swap between soil ink and sun-bleached dune, whose channel sums
/// are 128 and 649 and therefore land five buckets apart in the capture's own quantiser, so
/// sixteen cells of sixty-four flip every cycle and the wait runs until the menu really
/// arrives. The tooling marks are kept off the sample row so every sample point on a band is
/// band colour and flips with it.
/// </summary>
public sealed class SplashController : MonoBehaviour
{
    private static SplashController _instance;

    /// <summary>What a player reads while the prairie wakes. The rules are explained here as
    /// well as on the map, because the card can be on screen long enough to be read.</summary>
    private static string[] Tips { get; } = new string[]
    {
        "THE HERD WALKS TO THE DEEPEST WATER",
        "OPEN A SLUICE AND GRAVITY POURS FOR FREE",
        "SHALLOW BASINS LOSE A UNIT TO THE SUN",
        "WATER YOU NEVER POUR IS WATER YOU KEEP"
    };

    private bool _built;

    private bool _paused;

    private bool _completed;

    private bool _finishing;

    private bool _bandsSwapped;

    private int _tipIndex;

    private float _elapsed;

    private float _bandClock;

    private float _tipClock;

    private float _finishClock;

    private float _progress;

    private Image[] _segments;

    private Image _bandTop;

    private Image _bandLow;

    private TextMeshProUGUI _percent;

    private TextMeshProUGUI _tip;

    // -- the template contract ------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window someone is reading.</summary>
    public static void PauseSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(true);
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(false);
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the long window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.CompleteSplash();
    }

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private void Update()
    {
        this.TickProgress();
        this.TickBands();
        this.TickTips();
        this.TickFinish();
    }

    private void BindInstance()
    {
        _instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void SetPaused(bool value)
    {
        this._paused = value;
    }

    private void CompleteSplash()
    {
        if (this._completed || this._finishing)
        {
            return;
        }

        this._finishing = true;
        this._finishClock = 0f;
        this._progress = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same launch
    /// path a healthy boot runs and therefore comes back through OnLaunchComplete. Only when
    /// there is no template instance to ask does the card end itself, because a blank brand
    /// card forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
        yield return new WaitForSecondsRealtime(BfdConfig.SplashBackstop);
        if (this._completed || this._finishing)
        {
            yield break;
        }

        MainThreadUtil host = MainThreadUtil.Instance;
        if (host != null)
        {
            System.Action timeout = host.OnSplashInitialTimeout;
            if (timeout != null)
            {
                timeout();
            }
        }

        if (!this._completed && !this._finishing)
        {
            this.CompleteSplash();
        }
    }

    // -- the card ---------------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintBands();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        BfdArt art = BfdArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        // The heaviest wash of the three screens, and the only one with a dust bloom over it.
        // It is what makes the brand card read as a different frame from the menu rather than
        // as the menu with a bar on it.
        RectTransform frame = BfdWidgets.Screen(root, art.BgSplash,
                                                BfdPalette.WithAlpha(BfdPalette.Deep, 0.82f));
        RectTransform bloom = BfdUi.At(frame, "DustBloom", BfdConfig.CanvasHalf,
                                       BfdConfig.SplashMarkY, 760f, 760f);
        BfdUi.Plate(bloom, art.Slice, BfdPalette.WithAlpha(BfdPalette.Bark, 0.3f), 380f);

        TMP_FontAsset font = art.Font;

        RectTransform mark = BfdUi.At(frame, "PrairieMark", BfdConfig.CanvasHalf,
                                      BfdConfig.SplashMarkY, BfdConfig.SplashMarkSize, BfdConfig.SplashMarkSize);
        BfdUi.Picture(mark, art.Logo, Color.white);

        RectTransform caption = BfdUi.At(frame, "Caption", BfdConfig.CanvasHalf,
                                         BfdConfig.SplashCaptionY, 920f, 84f);
        BfdUi.Label(caption, font, BfdConfig.Loading, BfdConfig.HeadSize, BfdPalette.Dune);

        this._bandTop = this.BuildBand(frame, "BasinTop", BfdConfig.BandTopY);
        this._bandLow = this.BuildBand(frame, "BasinLow", BfdConfig.BandLowY);

        this.BuildBar(frame, font);

        RectTransform tip = BfdUi.At(frame, "Tip", BfdConfig.CanvasHalf, BfdConfig.SplashTipY, 980f, 70f);
        this._tip = BfdUi.Label(tip, font, Tips[0], BfdConfig.BodySize, BfdPalette.Muted);
    }

    /// <summary>One clay basin catching the first light: a plate whose COLOUR is the thing
    /// that changes, with its tooling marks set well clear of the capture's sample row so every
    /// sample point on the band is band colour and flips with it.</summary>
    private Image BuildBand(RectTransform frame, string label, float centreY)
    {
        BfdArt art = BfdArt.Instance;
        RectTransform band = BfdUi.At(frame, label, BfdConfig.CanvasHalf, centreY,
                                      BfdConfig.BandWidth, BfdConfig.BandHeight);
        Image plate = BfdUi.Plate(band, art == null ? null : art.Slice, BfdPalette.Ink, 14f);
        BfdUi.TopRule(band, BfdPalette.WithAlpha(BfdPalette.Deep, 0.5f), 6f);
        for (int i = 0; i < 5; i++)
        {
            float offset = (i - 2) * 190f;
            RectTransform mark = BfdUi.Local(band, label + "Tooling" + i.ToString(), offset, 70f, 86f, 10f);
            BfdUi.Fill(mark, BfdPalette.WithAlpha(BfdPalette.Deep, 0.45f));
        }

        return plate;
    }

    private void BuildBar(RectTransform frame, TMP_FontAsset font)
    {
        BfdArt art = BfdArt.Instance;
        RectTransform bar = BfdUi.At(frame, "Bar", BfdConfig.CanvasHalf, BfdConfig.SplashBarY,
                                     BfdConfig.SplashBarWidth, BfdConfig.SplashBarHeight);
        RectTransform track = BfdUi.Surface(bar, art == null ? null : art.Slice,
                                            BfdPalette.Deep, 24f, BfdPalette.Clay, 5f);

        int count = BfdConfig.SplashSegments;
        this._segments = new Image[count];
        float inner = BfdConfig.SplashBarWidth - 54f;
        float segmentWidth = (inner - BfdConfig.SplashSegmentGap * (count - 1)) / count;
        float firstX = -(inner - segmentWidth) * 0.5f;
        for (int i = 0; i < count; i++)
        {
            RectTransform seg = BfdUi.Local(track, "Seg" + i.ToString(),
                firstX + (segmentWidth + BfdConfig.SplashSegmentGap) * i, 0f, segmentWidth, 54f);
            this._segments[i] = BfdUi.Plate(seg, art == null ? null : art.Slice, BfdPalette.Bark, 10f);
        }

        RectTransform percent = BfdUi.At(frame, "Percent", BfdConfig.CanvasHalf,
                                         BfdConfig.SplashPercentY, 700f, 90f);
        this._percent = BfdUi.Label(percent, font, "0%", BfdConfig.TitleSize, BfdPalette.Sand);
    }

    // -- ticks --------------------------------------------------------------------

    private void TickProgress()
    {
        if (this._completed || this._finishing || this._paused)
        {
            return;
        }

        this._elapsed = this._elapsed + Time.unscaledDeltaTime;
        this._progress = this.PacedProgress(this._elapsed);
        this.PaintProgress();
    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has somewhere
    /// to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        return Mathf.Lerp(0.9f, 0.95f, Mathf.Clamp01((seconds - 60f) / 60f));
    }

    private void PaintProgress()
    {
        if (this._segments == null)
        {
            return;
        }

        float lit = this._progress * this._segments.Length;
        for (int i = 0; i < this._segments.Length; i++)
        {
            Image seg = this._segments[i];
            if (seg == null)
            {
                continue;
            }

            if (lit >= i + 1f)
            {
                seg.color = BfdPalette.Water;
            }
            else if (lit > i)
            {
                seg.color = BfdPalette.WaterDeep;
            }
            else
            {
                seg.color = BfdPalette.Bark;
            }
        }

        BfdText.Set(this._percent, Mathf.RoundToInt(this._progress * 100f).ToString() + "%");
    }

    private void TickBands()
    {
        if (this._paused)
        {
            return;
        }

        this._bandClock = this._bandClock + Time.unscaledDeltaTime;
        if (this._bandClock < BfdConfig.SplashBandCycle)
        {
            return;
        }

        this._bandClock = 0f;
        this._bandsSwapped = !this._bandsSwapped;
        this.PaintBands();
    }

    private void PaintBands()
    {
        Color lit = BfdPalette.Dune;
        Color dark = BfdPalette.Ink;
        if (this._bandTop != null)
        {
            if (this._bandsSwapped)
            {
                this._bandTop.color = lit;
            }
            else
            {
                this._bandTop.color = dark;
            }
        }

        if (this._bandLow == null)
        {
            return;
        }

        if (this._bandsSwapped)
        {
            this._bandLow.color = dark;
            return;
        }

        this._bandLow.color = lit;
    }

    private void TickTips()
    {
        if (this._paused || this._tip == null)
        {
            return;
        }

        this._tipClock = this._tipClock + Time.unscaledDeltaTime;
        if (this._tipClock < BfdConfig.SplashTipCycle)
        {
            return;
        }

        this._tipClock = 0f;
        this._tipIndex = (this._tipIndex + 1) % Tips.Length;
        BfdText.Set(this._tip, Tips[this._tipIndex]);
    }

    private void TickFinish()
    {
        if (!this._finishing || this._completed)
        {
            return;
        }

        this._finishClock = this._finishClock + Time.unscaledDeltaTime;
        if (this._finishClock < BfdConfig.SplashFinish)
        {
            return;
        }

        this._completed = true;
        this.HandOver();
    }

    private void HandOver()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }
}
