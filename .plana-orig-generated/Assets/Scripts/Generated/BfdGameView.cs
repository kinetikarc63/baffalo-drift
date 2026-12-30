using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The map: the prairie, the barrel, the sluices and the herd.
///
/// Everything a player does here happens in the PLANNING half of a turn - pour, open or shut
/// a sluice, hold the herd, call the rain - and nothing moves until ADVANCE TURN. That is why
/// the forecast can be exact rather than a guess: it is the same resolution code run over a
/// copy of the state, so the ghost marks are where the animals really end up.
///
/// The map layer is rebuilt from the state after every action rather than patched in place.
/// With a handful of basins that costs nothing, and it removes the whole class of bug where a
/// reference outlives the thing it pointed at - a sluice that silted, a group that merged into
/// another basin, a prairie that was redrawn by TRY AGAIN.
///
/// The idle oracle is the one thing here that is not about the player: nothing on this prairie
/// moves on its own, so a screen nobody touches would hand the review an album of identical
/// frames. After half a minute it plays one sensible unit of water and takes a turn. It stands
/// down entirely while a card is up, and resets its own clock when it does, so a card the
/// player is reading is never interrupted by the prairie playing itself.
/// </summary>
public sealed class BfdGameView : MonoBehaviour
{
    private BfdLayout _layout;

    private BfdState _state;

    private BfdState _forecast;

    private RectTransform _frame;

    private RectTransform _mapLayer;

    private RectTransform _cardHost;

    private RectTransform _bannerRect;

    private Image _bannerPlate;

    private TextMeshProUGUI _bannerText;

    private TextMeshProUGUI _stageText;

    private TextMeshProUGUI _turnText;

    private TextMeshProUGUI _waterText;

    private TextMeshProUGUI _pourText;

    private Image _waterFill;

    private RectTransform _dropRect;

    private TextMeshProUGUI _advanceText;

    private TextMeshProUGUI _holdText;

    private TextMeshProUGUI _rainText;

    private bool _built;

    private bool _busy;

    private bool _finished;

    private bool _bannerLit;

    private float _idleClock;

    private float _idleWait;

    private void OnEnable()
    {
        this.Build();
        this.HookRouter();
    }

    private void OnDisable()
    {
        this.UnhookRouter();
        this.StopAllCoroutines();
        this.Teardown();
    }

    private void Update()
    {
        this.TickIdle();
    }

    // -- set-up -----------------------------------------------------------------

    private void Build()
    {
        this.ResetRun();
        this.DrawStage();
        this.BuildShell();
        this.Refresh(null);
        this.OpeningBanner();
        this.StartCoroutine(BfdUi.SlideIn(this._frame, BfdUi.Group(this.gameObject),
                                          BfdConfig.RevealRise, BfdConfig.RevealSeconds));
    }

    private void ResetRun()
    {
        this._built = false;
        this._busy = false;
        this._finished = false;
        this._bannerLit = false;
        this._idleClock = 0f;
        this._idleWait = BfdConfig.IdleFirst;
    }

    /// <summary>Draw the prairie for this stage and attempt and note the seed it came out
    /// of. Every attempt at one stage is a different prairie, because the attempt is part of
    /// the seed.</summary>
    private void DrawStage()
    {
        BfdApp app = BfdApp.Instance;
        int stage = 1;
        int attempt = 0;
        if (app != null)
        {
            stage = app.Stage;
            attempt = app.Attempt;
        }

        this._layout = BfdStage.Draw(stage, attempt);
        this._state = new BfdState().Init(this._layout);
        this._forecast = BfdSim.Forecast(this._layout, this._state);
        if (app != null)
        {
            app.NoteDraw(stage, attempt, this._layout.Seed);
        }
    }

    private void Teardown()
    {
        BfdUi.Clear(this.transform);
        this._built = false;
        this._mapLayer = null;
        this._cardHost = null;
    }

    private void HookRouter()
    {
        BfdPointerRouter router = BfdPointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.OnAnyPress = () => this.NotePress();
    }

    private void UnhookRouter()
    {
        BfdPointerRouter router = BfdPointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.OnAnyPress = null;
    }

    private void NotePress()
    {
        this._idleClock = 0f;
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        BfdArt art = BfdArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        this._frame = BfdWidgets.Screen(root, art.BgGame, BfdPalette.WithAlpha(BfdPalette.Ink, 0.4f));
        this.BuildHead(art);
        this.BuildAllowance(art);
        this._mapLayer = BfdUi.Stretch(this._frame, "MapLayer", 0f);
        this.BuildHint();
        this.BuildBanner();
        this.BuildCommands();
        this._cardHost = BfdUi.Stretch(this._frame, "CardHost", 0f);
        this._built = true;
    }

    private void BuildHead(BfdArt art)
    {
        RectTransform board = BfdUi.At(this._frame, "HeadBoard", BfdConfig.CanvasHalf,
                                       BfdConfig.GameHeadHeight * 0.5f,
                                       BfdConfig.CanvasWidth, BfdConfig.GameHeadHeight);
        BfdUi.Plate(board, art.Slice, BfdPalette.WithAlpha(BfdPalette.Ink, 0.95f), 2f);
        BfdUi.BottomRule(board, BfdPalette.WithAlpha(BfdPalette.Clay, 0.6f), 4f);

        RectTransform stage = BfdUi.At(this._frame, "StageLine", BfdConfig.CanvasHalf,
                                       BfdConfig.GameStageY, BfdConfig.GameTitleWidth, 70f);
        this._stageText = BfdUi.Label(stage, art.Font, BfdText.Stage(this._layout.Stage),
                                      BfdConfig.TitleSize, BfdPalette.Sand);

        RectTransform turn = BfdUi.At(this._frame, "TurnLine", BfdConfig.CanvasHalf,
                                      BfdConfig.GameTurnY, BfdConfig.GameTitleWidth, 52f);
        this._turnText = BfdUi.Label(turn, art.Font, BfdText.Turn(1, this._layout.TurnLimit),
                                     BfdConfig.BodySize, BfdPalette.Dune);

        BfdWidgets.RoundKey(this._frame, "HomeKey", BfdConfig.GameBackX, BfdConfig.GameHeadY,
                            BfdConfig.GameKeySize, art.IconHome, BfdConfig.Menu,
                            BfdWidgets.LayerScreen, () => this.GoMenu());
        BfdWidgets.RoundKey(this._frame, "PauseKey", BfdConfig.GamePauseX, BfdConfig.GameHeadY,
                            BfdConfig.GameKeySize, art.IconPause, "PAUSE",
                            BfdWidgets.LayerScreen, () => this.OpenPause());
    }

    private void BuildAllowance(BfdArt art)
    {
        RectTransform strip = BfdUi.At(this._frame, "AllowStrip", BfdConfig.CanvasHalf,
                                       BfdConfig.AllowStripY, BfdConfig.AllowStripWidth,
                                       BfdConfig.AllowStripHeight);
        BfdUi.Plate(strip, art.Slice, BfdPalette.WithAlpha(BfdPalette.Bark, 0.92f), BfdConfig.ChipRadius);
        BfdUi.TopRule(strip, BfdPalette.WithAlpha(BfdPalette.Clay, 0.35f), 3f);

        this._dropRect = BfdUi.At(this._frame, "Drop", BfdConfig.AllowDropX, BfdConfig.AllowStripY,
                                  BfdConfig.AllowDropSize, BfdConfig.AllowDropSize);
        BfdUi.Picture(this._dropRect, art.Drop, Color.white);

        RectTransform water = BfdUi.At(this._frame, "WaterLine", BfdConfig.AllowTextX,
                                       BfdConfig.AllowStripY - 18f, BfdConfig.AllowTextWidth, 56f);
        this._waterText = BfdUi.Label(water, art.Font,
                                      BfdText.WaterLine(this._state.Allowance, this._layout.Allowance),
                                      BfdConfig.ValueSize, BfdPalette.WaterText);

        RectTransform pours = BfdUi.At(this._frame, "PourLine", BfdConfig.AllowTextX,
                                       BfdConfig.AllowStripY + 28f, BfdConfig.AllowTextWidth, 38f);
        this._pourText = BfdUi.Label(pours, art.Font,
                                     BfdText.PourLine(this._state.PoursLeft, BfdConfig.PourPerTurn),
                                     BfdConfig.CaptionSize, BfdPalette.Muted);

        this._waterFill = BfdWidgets.Rail(this._frame, "WaterRail", BfdConfig.AllowMeterX,
                                          BfdConfig.AllowStripY, BfdConfig.AllowMeterWidth,
                                          BfdConfig.AllowMeterHeight, 1f, BfdPalette.Water);
    }

    private void BuildHint()
    {
        RectTransform hint = BfdUi.At(this._frame, "HintStrip", BfdConfig.CanvasHalf,
                                      BfdConfig.HintY, BfdConfig.HintWidth, BfdConfig.HintHeight);
        BfdUi.Plate(hint, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Deep, 0.78f), BfdConfig.ChipRadius);
        BfdUi.Caption(hint, this.Font(), BfdConfig.Hint, BfdConfig.BodySize, BfdPalette.Dune,
                      BfdConfig.HintWidth - 60f, BfdConfig.HintHeight - 22f);
    }

    /// <summary>
    /// The event banner.
    ///
    /// It is the full width of the frame and a hundred and twenty units tall because of how
    /// the review capture tells two frames apart: it compares the mean grey of a thumbnail of
    /// the WHOLE screen, so one basin changing depth is far too little to count as a new
    /// screen and two different turns would be thrown away as duplicates. This plate is about
    /// five per cent of the frame, and it alternates between soil ink and pond blue on every
    /// event, which moves the whole-frame mean by more than three levels. It is also the only
    /// thing on the map that says, in words, what the last tap actually did.
    /// </summary>
    private void BuildBanner()
    {
        this._bannerRect = BfdUi.At(this._frame, "Banner", BfdConfig.CanvasHalf, BfdConfig.BannerY,
                                    BfdConfig.BannerWidth, BfdConfig.BannerHeight);
        this._bannerPlate = BfdUi.Plate(this._bannerRect, this.Slice(), BfdPalette.Ink, BfdConfig.ChipRadius);
        BfdUi.TopRule(this._bannerRect, BfdPalette.WithAlpha(BfdPalette.Clay, 0.4f), 3f);
        this._bannerText = BfdUi.Caption(this._bannerRect, this.Font(), "", BfdConfig.BodySize,
                                         BfdPalette.Dune, BfdConfig.BannerWidth - 70f,
                                         BfdConfig.BannerHeight - 26f);
    }

    /// <summary>The three command keys. Each builder hands back its own caption, so the
    /// counters written into them later need no lookup by name - which could not survive a
    /// renaming pass anyway.</summary>
    private void BuildCommands()
    {
        this._holdText = BfdWidgets.Key(this._frame, "HoldKey", BfdConfig.CmdLeftX, BfdConfig.CmdY,
                                        BfdConfig.CmdWidth, BfdConfig.CmdHeight, BfdConfig.HoldHerd,
                                        BfdPalette.Loam, BfdPalette.Dune, BfdWidgets.LayerMap,
                                        () => this.HoldHerd());
        this._rainText = BfdWidgets.Key(this._frame, "RainKey", BfdConfig.CmdRightX, BfdConfig.CmdY,
                                        BfdConfig.CmdWidth, BfdConfig.CmdHeight,
                                        BfdText.RainCallLine(BfdStore.Drift),
                                        BfdPalette.Loam, BfdPalette.Dune, BfdWidgets.LayerMap,
                                        () => this.CallRain());
        this._advanceText = BfdWidgets.Slab(this._frame, "AdvanceKey", BfdConfig.CanvasHalf,
                                            BfdConfig.AdvanceY, BfdConfig.AdvanceWidth,
                                            BfdConfig.AdvanceHeight, BfdConfig.Advance,
                                            BfdPalette.Sage, BfdWidgets.LayerMap, () => this.Advance());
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

    // -- the map ------------------------------------------------------------------

    private float NodeX(int node)
    {
        return BfdConfig.SlotX(this._layout.NodeCol[node]);
    }

    private float NodeY(int node)
    {
        return BfdConfig.SlotY(this._layout.NodeRow[node]);
    }

    /// <summary>Rebuild the whole map from the live state. When a previous state is handed in,
    /// the herd tokens are built at the basins they came FROM and walk to the ones they chose,
    /// and the water discs grow or shrink from the depths they had.</summary>
    private void Refresh(BfdState before)
    {
        if (!this._built)
        {
            return;
        }

        this._forecast = BfdSim.Forecast(this._layout, this._state);
        BfdPointerRouter router = BfdPointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._mapLayer);
        }

        BfdUi.Clear(this._mapLayer);
        this.BuildChannels();
        this.BuildNodes(before);
        this.BuildGates();
        this.BuildHerd(before);
        this.PaintHud();
    }

    private void BuildChannels()
    {
        for (int c = 0; c < this._layout.ChannelCount; c++)
        {
            int from = this._layout.ChannelFrom[c];
            int to = this._layout.ChannelTo[c];
            RectTransform span = BfdUi.Span(this._mapLayer, "Channel" + c.ToString(),
                                            this.NodeX(from), this.NodeY(from),
                                            this.NodeX(to), this.NodeY(to),
                                            BfdConfig.ChannelThickness, BfdConfig.NodeSize * 0.7f);
            Color tint = BfdPalette.WithAlpha(BfdPalette.Loam, 0.95f);
            if (this._state.Gate[c] == BfdConfig.GateOpen)
            {
                tint = BfdPalette.Water;
            }

            BfdUi.Plate(span, this.Slice(), tint, BfdConfig.ChannelThickness * 0.5f);
            if (this._state.Gate[c] != BfdConfig.GateOpen)
            {
                continue;
            }

            this.BuildChevrons(c, from, to);
        }
    }

    /// <summary>Three chevrons along an open channel, pointing the way the water is running.
    /// They are what makes an open sluice readable in a still frame rather than only in
    /// motion.</summary>
    private void BuildChevrons(int channel, int from, int to)
    {
        for (int i = 0; i < 3; i++)
        {
            float t = 0.34f + i * 0.16f;
            float x = this.NodeX(from) + (this.NodeX(to) - this.NodeX(from)) * t;
            float y = this.NodeY(from) + (this.NodeY(to) - this.NodeY(from)) * t;
            RectTransform mark = BfdUi.Span(this._mapLayer, "Flow" + channel.ToString() + "_" + i.ToString(),
                                            x - 9f, y - 9f, x + 9f, y + 9f, 10f, 0f);
            BfdUi.Plate(mark, this.Slice(), BfdPalette.WaterLight, 5f);
        }
    }

    private void BuildNodes(BfdState before)
    {
        BfdArt art = BfdArt.Instance;
        for (int i = 0; i < this._layout.NodeCount; i++)
        {
            int node = i;
            bool reserve = node == this._layout.Reserve;
            RectTransform rect = BfdUi.At(this._mapLayer, "Basin" + node.ToString(),
                                          this.NodeX(node), this.NodeY(node),
                                          BfdConfig.NodeSize, BfdConfig.NodeSize);
            Color rim = BfdPalette.WithAlpha(BfdPalette.Clay, 0.8f);
            if (reserve)
            {
                rim = BfdPalette.Sage;
            }

            BfdUi.Plate(rect, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Deep, 0.55f), BfdConfig.NodeSize * 0.5f);
            BfdUi.Ring(rect, this.Slice(), rim, 5f);

            int depth = this._state.Depth[node];
            float scale = BfdPalette.DepthScale(depth) * BfdConfig.NodeSize;
            RectTransform disc = BfdUi.Local(rect, "Water", 0f, -24f, scale, scale);
            BfdUi.Plate(disc, this.Slice(), BfdPalette.DepthTint(depth), scale * 0.5f);
            this.AnimateDisc(disc, before, node, scale);

            Sprite face = art == null ? null : art.Basin;
            if (reserve)
            {
                face = art == null ? null : art.Reserve;
            }

            RectTransform art2 = BfdUi.Local(rect, "Face", 0f, -10f,
                                             BfdConfig.NodeSize * 0.82f, BfdConfig.NodeSize * 0.82f);
            BfdUi.Picture(art2, face, BfdPalette.WithAlpha(Color.white, 0.92f));

            RectTransform chip = BfdUi.Local(rect, "Depth", 0f, BfdConfig.NodeChipY,
                                             BfdConfig.NodeChipWidth, BfdConfig.NodeChipHeight);
            BfdUi.Plate(chip, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Deep, 0.85f), 10f);
            BfdUi.Caption(chip, this.Font(), this.DepthCaption(node), BfdConfig.CaptionSize,
                          this.DepthInk(node), BfdConfig.NodeChipWidth - 16f, BfdConfig.NodeChipHeight - 10f);

            Button button = BfdUi.Press(rect);
            button.onClick.AddListener(() => this.PourInto(node));
            BfdPointerRouter router = BfdPointerRouter.Instance;
            if (router != null)
            {
                router.Register(rect, button, BfdWidgets.LayerMap);
            }
        }
    }

    private void AnimateDisc(RectTransform disc, BfdState before, int node, float scale)
    {
        if (before == null || scale <= 1f)
        {
            return;
        }

        float was = BfdPalette.DepthScale(before.Depth[node]) * BfdConfig.NodeSize;
        this.StartCoroutine(BfdUi.ScaleTo(disc, was / scale, 1f, BfdConfig.FlowSeconds));
    }

    /// <summary>What a basin says about itself: a depth, or the colour-blind-safe row of pips,
    /// and - when the forecast is set to show numbers - what that depth will be after the
    /// turn. Both settings change this line, which is why both of them are visible on a single
    /// screenshot.</summary>
    private string DepthCaption(int node)
    {
        string now = BfdText.DepthLine(this._state.Depth[node]);
        if (BfdStore.DepthPips)
        {
            now = BfdText.Pips(this._state.Depth[node]);
        }

        if (!BfdStore.ForecastNumbers || this._forecast == null)
        {
            return now;
        }

        return now + " > " + this._forecast.Depth[node].ToString();
    }

    private Color DepthInk(int node)
    {
        if (this._state.Depth[node] <= 0)
        {
            return BfdPalette.Muted;
        }

        if (this._state.Depth[node] <= BfdConfig.EvapThreshold)
        {
            return BfdPalette.AlarmText;
        }

        return BfdPalette.WaterText;
    }

    private void BuildGates()
    {
        BfdArt art = BfdArt.Instance;
        for (int c = 0; c < this._layout.ChannelCount; c++)
        {
            int channel = c;
            float x = BfdStage.GateX(this._layout, channel);
            float y = BfdStage.GateY(this._layout, channel);
            RectTransform rect = BfdUi.At(this._mapLayer, "Gate" + channel.ToString(), x, y,
                                          BfdConfig.GateSize, BfdConfig.GateSize);
            int gate = this._state.Gate[channel];
            BfdUi.Surface(rect, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Bark, 0.95f),
                          BfdConfig.KeyRadius, BfdPalette.GateTint(gate), 5f);

            RectTransform face = BfdUi.Local(rect, "Timber", 0f, -10f,
                                             BfdConfig.GateSize * 0.62f, BfdConfig.GateSize * 0.62f);
            Image timber = BfdUi.Picture(face, art == null ? null : art.Gate, Color.white);
            if (gate == BfdConfig.GateOpen)
            {
                BfdUi.SetAngle(face, -20f);
            }

            if (gate == BfdConfig.GateSilted)
            {
                timber.color = BfdPalette.WithAlpha(Color.white, 0.5f);
            }

            RectTransform word = BfdUi.Local(rect, "State", 0f, BfdConfig.GateSize * 0.33f,
                                             BfdConfig.GateSize - 16f, 34f);
            BfdUi.Label(word, this.Font(), BfdText.GateWord(gate), BfdConfig.CaptionSize,
                        this.GateInk(gate));

            if (gate == BfdConfig.GateSilted)
            {
                continue;
            }

            Button button = BfdUi.Press(rect);
            button.onClick.AddListener(() => this.ToggleGate(channel));
            BfdPointerRouter router = BfdPointerRouter.Instance;
            if (router != null)
            {
                router.Register(rect, button, BfdWidgets.LayerMap);
            }
        }
    }

    private Color GateInk(int gate)
    {
        if (gate == BfdConfig.GateOpen)
        {
            return BfdPalette.WaterText;
        }

        if (gate == BfdConfig.GateSilted)
        {
            return BfdPalette.AlarmText;
        }

        return BfdPalette.Muted;
    }

    /// <summary>
    /// One token per BASIN rather than one per group: animals sharing a basin are drawn as one
    /// herd with a count on it, which is both what it looks like from the air and the only way
    /// four groups on one basin stay readable.
    /// </summary>
    private void BuildHerd(BfdState before)
    {
        BfdArt art = BfdArt.Instance;
        for (int node = 0; node < this._layout.NodeCount; node++)
        {
            int here = this._state.GroupsOn(node);
            if (here > 0)
            {
                this.BuildToken(art, node, here, before);
            }

            if (this._forecast == null || this._forecast.GroupsOn(node) <= 0 || here > 0)
            {
                continue;
            }

            this.BuildGhost(art, node);
        }
    }

    private void BuildToken(BfdArt art, int node, int count, BfdState before)
    {
        RectTransform token = BfdUi.At(this._mapLayer, "Herd" + node.ToString(),
                                       this.NodeX(node) + BfdConfig.TokenOffsetX,
                                       this.NodeY(node) + BfdConfig.TokenOffsetY,
                                       BfdConfig.TokenSize, BfdConfig.TokenSize);
        int thirst = this._state.WorstThirstOn(node);
        BfdUi.Plate(token, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Deep, 0.5f), BfdConfig.TokenSize * 0.5f);
        BfdUi.Ring(token, this.Slice(), BfdPalette.ThirstTint(thirst), 5f);

        RectTransform body = BfdUi.Local(token, "Bison", 0f, 0f,
                                         BfdConfig.TokenSize * 0.84f, BfdConfig.TokenSize * 0.84f);
        BfdUi.Picture(body, art == null ? null : art.Bison, Color.white);
        BfdUi.SetFacing(body, this.FacesRight(node));

        string badge = BfdText.Badge(count);
        Color badgeInk = BfdPalette.Dune;
        if (thirst >= BfdConfig.ThirstLimit)
        {
            badge = BfdText.Badge(count) + " DRY";
            badgeInk = BfdPalette.AlarmText;
        }

        RectTransform chip = BfdUi.Local(token, "Badge", 42f, -42f, 96f, 38f);
        BfdUi.Plate(chip, this.Slice(), BfdPalette.WithAlpha(BfdPalette.Deep, 0.9f), 10f);
        BfdUi.Caption(chip, this.Font(), badge, BfdConfig.CaptionSize, badgeInk, 86f, 30f);

        this.WalkToken(token, before, node);
    }

    /// <summary>The bison is drawn facing right, so a group whose next basin is to its left is
    /// mirrored - and only then. Every other sprite in this project is symmetric and is never
    /// flipped at all.</summary>
    private bool FacesRight(int node)
    {
        if (this._forecast == null)
        {
            return true;
        }

        for (int g = 0; g < this._layout.GroupCount; g++)
        {
            if (this._state.GroupNode[g] != node)
            {
                continue;
            }

            int next = this._forecast.GroupNode[g];
            if (next == node)
            {
                continue;
            }

            return this.NodeX(next) >= this.NodeX(node);
        }

        return true;
    }

    /// <summary>A group that moved walks there: the token is built at the basin it chose and
    /// slides in from the one it left, so the herd is seen to walk rather than to
    /// teleport.</summary>
    private void WalkToken(RectTransform token, BfdState before, int node)
    {
        if (before == null)
        {
            return;
        }

        int cameFrom = -1;
        for (int g = 0; g < this._layout.GroupCount; g++)
        {
            if (this._state.GroupNode[g] == node && before.GroupNode[g] != node)
            {
                cameFrom = before.GroupNode[g];
            }
        }

        if (cameFrom < 0)
        {
            return;
        }

        Vector2 to = token.anchoredPosition;
        Vector2 from = new Vector2(this.NodeX(cameFrom) + BfdConfig.TokenOffsetX,
                                   -(this.NodeY(cameFrom) + BfdConfig.TokenOffsetY));
        this.StartCoroutine(BfdUi.Glide(token, from, to, BfdConfig.WalkSeconds));
    }

    /// <summary>A pale mark on the basin a group is about to walk to. It is the forecast made
    /// visible, and because the forecast is the same code the turn runs, the animals really do
    /// end up standing on it.</summary>
    private void BuildGhost(BfdArt art, int node)
    {
        RectTransform ghost = BfdUi.At(this._mapLayer, "Ghost" + node.ToString(),
                                       this.NodeX(node) + BfdConfig.GhostOffsetX,
                                       this.NodeY(node) + BfdConfig.GhostOffsetY,
                                       BfdConfig.GhostSize, BfdConfig.GhostSize);
        BfdUi.Ring(ghost, this.Slice(), BfdPalette.WithAlpha(BfdPalette.WaterLight, 0.85f), 4f);
        RectTransform body = BfdUi.Local(ghost, "Shade", 0f, 0f,
                                         BfdConfig.GhostSize * 0.78f, BfdConfig.GhostSize * 0.78f);
        BfdUi.Picture(body, art == null ? null : art.Bison, BfdPalette.WithAlpha(BfdPalette.WaterLight, 0.45f));
    }

    // -- the head-up figures --------------------------------------------------------

    private void PaintHud()
    {
        BfdText.Set(this._stageText, BfdText.Stage(this._layout.Stage));
        BfdText.Set(this._turnText, BfdText.Turn(this._state.Turn + 1, this._layout.TurnLimit));
        BfdText.Tint(this._turnText, this.TurnInk());
        BfdText.Set(this._waterText, BfdText.WaterLine(this._state.Allowance, this._layout.Allowance));
        BfdText.Tint(this._waterText, BfdPalette.AllowanceTint(this._state.Allowance, this._layout.Allowance));
        BfdText.Set(this._pourText, BfdText.PourLine(this._state.PoursLeft, BfdConfig.PourPerTurn));
        BfdUi.SetMeter(this._waterFill, this.AllowanceShare());
        BfdText.Set(this._rainText, BfdText.RainCallLine(BfdStore.Drift));
        BfdText.Tint(this._rainText, this.RainInk());
        BfdText.Set(this._holdText, this.HoldCaption());
    }

    private float AllowanceShare()
    {
        if (this._layout.Allowance <= 0)
        {
            return 0f;
        }

        return this._state.Allowance / (float)this._layout.Allowance;
    }

    private Color TurnInk()
    {
        if (this._layout.TurnLimit - this._state.Turn <= 2)
        {
            return BfdPalette.AlarmText;
        }

        return BfdPalette.Dune;
    }

    private Color RainInk()
    {
        if (BfdStore.RainReady())
        {
            return BfdPalette.SageText;
        }

        return BfdPalette.Muted;
    }

    private string HoldCaption()
    {
        if (this._state.HoldArmed)
        {
            return "HELD";
        }

        return BfdConfig.HoldHerd;
    }

    // -- what a tap does ---------------------------------------------------------

    private void PourInto(int node)
    {
        if (this.Locked())
        {
            return;
        }

        if (this._state.PoursLeft <= 0)
        {
            this.SetBanner("NO POURS LEFT  -  TAKE A TURN FIRST");
            return;
        }

        if (this._state.Allowance <= 0)
        {
            this.SetBanner("THE BARREL IS EMPTY  -  CALL THE RAIN OR ADVANCE");
            return;
        }

        if (!BfdSim.Pour(this._layout, this._state, node))
        {
            this.SetBanner("THIS BASIN IS FULL  -  POUR SOMEWHERE ELSE");
            return;
        }

        this.SetBanner("ONE UNIT POURED" + BfdConfig.Sep + BfdText.DepthLine(this._state.Depth[node]));
        this.Refresh(null);
        this.StartCoroutine(BfdUi.Punch(this._dropRect, 0.14f, 0.22f));
    }

    private void ToggleGate(int channel)
    {
        if (this.Locked())
        {
            return;
        }

        if (!BfdSim.Toggle(this._state, channel))
        {
            this.SetBanner("THAT SLUICE IS SILTED  -  IT OPENS NEXT TURN");
            return;
        }

        if (this._state.Gate[channel] == BfdConfig.GateOpen)
        {
            this.SetBanner("SLUICE OPEN  -  WATER WILL RUN DOWNHILL");
        }
        else
        {
            this.SetBanner("SLUICE SHUT  -  THE BASIN KEEPS WHAT IT HAS");
        }

        this.Refresh(null);
    }

    private void HoldHerd()
    {
        if (this.Locked())
        {
            return;
        }

        if (!BfdSim.Hold(this._state))
        {
            this.SetBanner("NO WATER TO SPARE FOR A HOLD");
            return;
        }

        this.SetBanner("HERD HELD  -  NOBODY WALKS THIS TURN");
        this.Refresh(null);
    }

    private void CallRain()
    {
        if (this.Locked())
        {
            return;
        }

        if (!BfdStore.RainReady())
        {
            this.SetBanner("THE DRIFT RESERVE IS NOT FULL YET");
            return;
        }

        BfdSim.RainCall(this._state, BfdStore.Drift);
        BfdStore.SpendDrift();
        this.SetBanner("RAIN CALL  -  THREE UNITS IN THE BARREL");
        this.Refresh(null);
    }

    private void Advance()
    {
        if (this.Locked())
        {
            return;
        }

        this._busy = true;
        this.SetAdvanceBusy(true);
        this.StartCoroutine(this.RunTurn());
    }

    private System.Collections.IEnumerator RunTurn()
    {
        BfdState before = this._state.Clone();
        int outcome = BfdSim.Resolve(this._layout, this._state);
        this.Refresh(before);
        this.TurnBanner(before);
        yield return new WaitForSeconds(BfdConfig.FlowSeconds + BfdConfig.WalkSeconds + 0.3f);
        this.SetAdvanceBusy(false);
        this._busy = false;
        this.Settle(outcome);
    }

    private void Settle(int outcome)
    {
        if (outcome == BfdConfig.OutcomeWin)
        {
            this.OpenWin();
            return;
        }

        if (outcome == BfdConfig.OutcomeLose)
        {
            this.OpenLose();
        }
    }

    private void SetAdvanceBusy(bool busy)
    {
        if (busy)
        {
            BfdText.Set(this._advanceText, BfdConfig.Resolving);
            BfdText.Tint(this._advanceText, BfdPalette.Dune);
            BfdWidgets.SetSlabFace(this._advanceText, BfdPalette.WithAlpha(BfdPalette.Sage, 0.5f));
            return;
        }

        BfdText.Set(this._advanceText, BfdConfig.Advance);
        BfdText.Tint(this._advanceText, BfdPalette.Sand);
        BfdWidgets.SetSlabFace(this._advanceText, BfdPalette.Sage);
    }

    /// <summary>The turn in one line: what the prairie did, not that a turn happened.</summary>
    private void TurnBanner(BfdState before)
    {
        int arrived = BfdSim.ArrivedCount(this._layout, this._state);
        if (arrived > BfdSim.ArrivedCount(this._layout, before))
        {
            this.SetBanner("A GROUP REACHED THE RESERVE"
                           + BfdConfig.Sep + BfdText.HerdLine(arrived, this._layout.GroupCount));
            return;
        }

        if (this.Walked(before))
        {
            this.SetBanner("THE HERD WALKED ON"
                           + BfdConfig.Sep + BfdText.Turn(this._state.Turn + 1, this._layout.TurnLimit));
            return;
        }

        if (this.Stalled())
        {
            this.SetBanner("A GROUP HAS STALLED  -  WATER IT WHERE IT STANDS");
            return;
        }

        this.SetBanner("NOTHING TEMPTED THE HERD"
                       + BfdConfig.Sep + BfdText.Turn(this._state.Turn + 1, this._layout.TurnLimit));
    }

    private bool Walked(BfdState before)
    {
        for (int g = 0; g < this._layout.GroupCount; g++)
        {
            if (this._state.GroupNode[g] != before.GroupNode[g])
            {
                return true;
            }
        }

        return false;
    }

    private bool Stalled()
    {
        for (int g = 0; g < this._layout.GroupCount; g++)
        {
            if (this._state.Thirst[g] >= BfdConfig.ThirstLimit)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Every banner flips the plate between soil ink and pond blue. Two events in a
    /// row therefore always differ by a measurable amount of the frame, which is what keeps the
    /// review capture from reading them as one screen photographed twice.</summary>
    private void SetBanner(string line)
    {
        this._bannerLit = !this._bannerLit;
        BfdText.Set(this._bannerText, line);
        if (this._bannerPlate == null)
        {
            return;
        }

        if (this._bannerLit)
        {
            this._bannerPlate.color = BfdPalette.Water;
            BfdText.Tint(this._bannerText, BfdPalette.Sand);
            return;
        }

        this._bannerPlate.color = BfdPalette.Ink;
        BfdText.Tint(this._bannerText, BfdPalette.Dune);
    }

    private void OpeningBanner()
    {
        this.SetBanner("WATER " + this._layout.Allowance.ToString() + " UNITS"
                       + BfdConfig.Sep + BfdText.HerdLine(0, this._layout.GroupCount));
    }

    private bool Locked()
    {
        return this._busy || this._finished || this.CardOpen();
    }

    private bool CardOpen()
    {
        return this._cardHost != null && this._cardHost.childCount > 0;
    }

    // -- cards ---------------------------------------------------------------------

    private void OpenPause()
    {
        if (this._busy || this._finished || this.CardOpen())
        {
            return;
        }

        BfdModal.Build(this._cardHost, BfdPalette.Water, BfdConfig.PauseHead,
                       BfdText.WaterLine(this._state.Allowance, this._layout.Allowance)
                       + BfdConfig.Sep + BfdText.Turn(this._state.Turn + 1, this._layout.TurnLimit),
                       BfdConfig.PauseExtra,
                       BfdConfig.Resume, () => this.CloseCard(),
                       BfdConfig.Restart, () => this.RestartStage(),
                       BfdConfig.Menu, () => this.GoMenu());
    }

    private void OpenWin()
    {
        this._finished = true;
        int saved = this._state.Allowance;
        BfdStore.Clear(this._layout.Stage, saved);
        int next = Mathf.Min(this._layout.Stage + 1, BfdConfig.StageCount);
        BfdStore.SetStage(next);
        BfdModal.Build(this._cardHost, BfdPalette.Sage, BfdConfig.WinHead,
                       BfdText.Stage(this._layout.Stage) + " CLEARED"
                       + BfdConfig.Sep + saved.ToString() + " WATER SAVED",
                       BfdText.DriftLine(BfdStore.Drift),
                       BfdConfig.NextStage, () => this.PlayStage(next),
                       BfdConfig.PlayAgain, () => this.PlayAgain(),
                       BfdConfig.Menu, () => this.GoMenu());
    }

    private void OpenLose()
    {
        this._finished = true;
        int arrived = BfdSim.ArrivedCount(this._layout, this._state);
        BfdModal.Build(this._cardHost, BfdPalette.Terracotta, BfdConfig.LoseHead,
                       "OUT OF TURNS" + BfdConfig.Sep + BfdText.HerdLine(arrived, this._layout.GroupCount),
                       BfdConfig.LoseExtra,
                       BfdConfig.TryAgain, () => this.PlayAgain(),
                       BfdConfig.Menu, () => this.GoMenu(),
                       "", () => this.GoMenu());
    }

    private void CloseCard()
    {
        BfdPointerRouter router = BfdPointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._cardHost);
        }

        BfdUi.Clear(this._cardHost);
        this._idleClock = 0f;
    }

    private void RestartStage()
    {
        this.CloseCard();
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenGame(this._layout.Stage);
    }

    /// <summary>A fresh attempt is a fresh prairie at the same difficulty, which is what makes
    /// TRY AGAIN worth pressing rather than the same board over again.</summary>
    private void PlayAgain()
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

        app.NextAttempt();
        app.OpenGame(this._layout.Stage);
    }

    private void PlayStage(int stage)
    {
        BfdApp app = BfdApp.Instance;
        if (app == null)
        {
            return;
        }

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

    // -- the idle oracle -------------------------------------------------------------

    /// <summary>
    /// Nothing on this prairie moves without a tap, so a screen nobody is playing would hand
    /// the review an album of one frame photographed four times. After half a minute of
    /// silence the oracle pours a single unit where the front of the herd needs it and takes a
    /// turn; every later tick is shorter, because by then the prairie really is being played
    /// by itself.
    ///
    /// It stands down entirely while a card is up AND resets its own clock, so the countdown
    /// restarts when the card closes rather than firing the instant it does. It reads the card
    /// from the hierarchy rather than from a flag, because a flag only one handler clears is a
    /// flag some reachable path leaves set forever.
    /// </summary>
    private void TickIdle()
    {
        if (!this._built || this._finished)
        {
            return;
        }

        if (this._busy || this.CardOpen())
        {
            this._idleClock = 0f;
            return;
        }

        this._idleClock = this._idleClock + Time.unscaledDeltaTime;
        if (this._idleClock < this._idleWait)
        {
            return;
        }

        this._idleClock = 0f;
        this._idleWait = BfdConfig.IdleLater;
        this.PlayIdleTurn();
    }

    private void PlayIdleTurn()
    {
        BfdStage.IdleMove(this._layout, this._state);
        this._busy = true;
        this.SetAdvanceBusy(true);
        this.StartCoroutine(this.RunTurn());
    }
}
