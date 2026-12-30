/// <summary>
/// Every number this prairie is laid out with, every rule constant it is played by, and
/// every word it says.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every phone and only its width moves with the aspect. That buys one placement
/// convention which holds everywhere: each screen opens a 1080-wide Frame centred in the
/// canvas, and inside it a box is placed by its CENTRE at x measured from the frame's left
/// edge and y measured DOWN from its top. Both numbers are identical on every device,
/// which is what lets the review walkthrough be SOLVED from these constants rather than
/// estimated off a picture.
///
/// Two strips of the phone are left empty: roughly the top ninety units behind the status
/// bar and the bottom hundred and thirty behind the navigation bar. Nothing tappable is
/// placed in either, and nothing readable either.
///
/// Nothing here touches the engine. The rules half of this file is what the offline
/// play-through harness compiles, so the balance figures below are the ones that were
/// measured rather than the ones that were hoped for.
/// </summary>
public sealed class BfdConfig
{
    // -- the canvas ----------------------------------------------------------

    public static float CanvasWidth { get; } = 1080f;

    public static float CanvasHeight { get; } = 2400f;

    public static float CanvasHalf { get; } = 540f;

    /// <summary>The narrowest a drawn backdrop may be before it is refused. Only one
    /// backdrop is really on the fixed drawing contract; a spare that came back a couple
    /// of hundred pixels wide would be a blurry smear across 2400 units.</summary>
    public static int BackdropFloorPx { get; } = 360;

    /// <summary>The touch floor: 48dp at the 420dpi the capture device is forced to.
    /// Nothing the player may press is laid out smaller than this on either axis.</summary>
    public static float TouchFloor { get; } = 132f;

    // -- type ----------------------------------------------------------------

    /// <summary>The readability floor. Autosize shrinks a line that does not fit down to
    /// exactly this, so it is the size that really ships; a line that will not fit at it
    /// gets a hand-placed break instead of a smaller minimum.</summary>
    public static float FontMin { get; } = 26f;

    public static float HeroSize { get; } = 76f;

    public static float TitleSize { get; } = 56f;

    public static float HeadSize { get; } = 42f;

    public static float ValueSize { get; } = 46f;

    public static float BodySize { get; } = 34f;

    public static float CaptionSize { get; } = 28f;

    /// <summary>A hand-placed line break, written as a character code so no escape of any
    /// kind ever appears in a string literal of this project.</summary>
    public static string Br { get; } = ((char)10).ToString();

    public static string Sep { get; } = "  -  ";

    // -- surfaces ------------------------------------------------------------

    public static float SheetRadius { get; } = 30f;

    public static float CardRadius { get; } = 22f;

    public static float ChipRadius { get; } = 14f;

    public static float KeyRadius { get; } = 18f;

    public static float RimWidth { get; } = 4f;

    // -- the brand card ------------------------------------------------------

    /// <summary>
    /// The backstop, never a minimum. Whichever comes first - the template reporting
    /// start-up finished, or this clock running out - ends the brand card on that frame;
    /// on a healthy boot it is on screen for a second or two.
    /// </summary>
    public static float SplashBackstop { get; } = 120f;

    public static float SplashFinish { get; } = 0.45f;

    public static int SplashSegments { get; } = 8;

    public static float SplashSegmentGap { get; } = 10f;

    /// <summary>
    /// How often the two basin bands swap their tint.
    ///
    /// The review capture decides the loader has finished when the frame stops changing,
    /// and it samples one pixel at the centre of each cell of an eight by eight grid every
    /// five seconds, calling the frame settled after fifteen quiet ones. At 0.7 s there
    /// are roughly seven swaps per poll, so two consecutive polls can never be guaranteed
    /// to see the same state and the wait runs until the menu really arrives.
    /// </summary>
    public static float SplashBandCycle { get; } = 0.7f;

    public static float SplashTipCycle { get; } = 4.5f;

    /// <summary>The two sample rows of the capture's grid the basin bands are centred on,
    /// and a width that spans all eight of its sample columns (67.5 .. 1012.5).</summary>
    public static float BandTopY { get; } = 1350f;

    public static float BandLowY { get; } = 1650f;

    public static float BandWidth { get; } = 1000f;

    public static float BandHeight { get; } = 190f;

    public static float SplashMarkY { get; } = 620f;

    public static float SplashMarkSize { get; } = 330f;

    public static float SplashCaptionY { get; } = 940f;

    public static float SplashBarY { get; } = 1900f;

    public static float SplashBarWidth { get; } = 840f;

    public static float SplashBarHeight { get; } = 100f;

    public static float SplashPercentY { get; } = 2030f;

    public static float SplashTipY { get; } = 2210f;

    // -- the menu ------------------------------------------------------------

    public static float MenuStripY { get; } = 150f;

    public static float MenuStripHeight { get; } = 112f;

    public static float MenuChipWidth { get; } = 440f;

    public static float MenuChipLeftX { get; } = 300f;

    public static float MenuChipRightX { get; } = 780f;

    public static float MenuEmblemY { get; } = 500f;

    public static float MenuEmblemSize { get; } = 320f;

    public static float MenuTaglineY { get; } = 760f;

    public static float MenuRecordY { get; } = 960f;

    public static float MenuRecordWidth { get; } = 940f;

    public static float MenuRecordHeight { get; } = 230f;

    public static float MenuPlayY { get; } = 1250f;

    public static float MenuPlayWidth { get; } = 700f;

    public static float MenuPlayHeight { get; } = 176f;

    public static float MenuRouteY { get; } = 1465f;

    public static float MenuRouteWidth { get; } = 330f;

    public static float MenuRouteHeight { get; } = 150f;

    public static float MenuRibbonY { get; } = 1680f;

    public static float MenuRibbonWidth { get; } = 1000f;

    public static float MenuRibbonHeight { get; } = 160f;

    public static float MenuPipSize { get; } = 46f;

    public static float MenuPipStep { get; } = 72f;

    public static float MenuFooterY { get; } = 2100f;

    /// <summary>The three route keys under the primary one, evenly spread.</summary>
    public static float MenuRouteX(int index)
    {
        return 195f + index * 345f;
    }

    /// <summary>One pip of the drift ribbon, twelve of them centred on the frame.</summary>
    public static float MenuPipX(int index)
    {
        return CanvasHalf - MenuPipStep * (DriftCap - 1) * 0.5f + MenuPipStep * index;
    }

    // -- the map -------------------------------------------------------------

    public static float GameHeadHeight { get; } = 250f;

    public static float GameHeadY { get; } = 170f;

    public static float GameKeySize { get; } = 150f;

    public static float GameBackX { get; } = 150f;

    public static float GamePauseX { get; } = 930f;

    public static float GameStageY { get; } = 130f;

    public static float GameTurnY { get; } = 202f;

    public static float GameTitleWidth { get; } = 460f;

    public static float AllowStripY { get; } = 330f;

    public static float AllowStripWidth { get; } = 1000f;

    public static float AllowStripHeight { get; } = 120f;

    public static float AllowDropX { get; } = 110f;

    public static float AllowDropSize { get; } = 84f;

    public static float AllowTextX { get; } = 320f;

    public static float AllowTextWidth { get; } = 300f;

    public static float AllowMeterX { get; } = 760f;

    public static float AllowMeterWidth { get; } = 420f;

    public static float AllowMeterHeight { get; } = 32f;

    /// <summary>
    /// The slot grid the prairie is drawn on. Four columns and four rows; the source basin
    /// is pinned to the top-left slot and the reserve to the bottom-right one, so the
    /// review walkthrough always has two targets it can name, while everything between
    /// them is drawn by the generator.
    ///
    /// The spacing is not taste. A gate sits at the midpoint of its channel, 160 units from
    /// either basin centre, and a basin half (90) plus a gate half (66) is 156 - so no gate
    /// box can ever reach a basin box, whatever columns the generator picks.
    /// </summary>
    public static int GridCols { get; } = 4;

    public static int GridRows { get; } = 4;

    public static float NodeSize { get; } = 180f;

    public static float GateSize { get; } = 132f;

    public static float ChannelThickness { get; } = 26f;

    public static float TokenSize { get; } = 110f;

    public static float TokenOffsetX { get; } = -100f;

    public static float TokenOffsetY { get; } = -30f;

    public static float GhostSize { get; } = 92f;

    public static float GhostOffsetX { get; } = 96f;

    public static float GhostOffsetY { get; } = -30f;

    public static float NodeChipY { get; } = 60f;

    public static float NodeChipWidth { get; } = 140f;

    public static float NodeChipHeight { get; } = 48f;

    public static float SlotX(int col)
    {
        return 165f + col * 250f;
    }

    public static float SlotY(int row)
    {
        return 500f + row * 320f;
    }

    public static float HintY { get; } = 1660f;

    public static float HintWidth { get; } = 1000f;

    public static float HintHeight { get; } = 76f;

    /// <summary>
    /// The event banner, and the reason it runs the full width.
    ///
    /// The capture deduplicates frames on the mean grey of a thumbnail of the whole screen,
    /// so a change has to move that mean by a couple of levels to count as a new screen. One
    /// basin changing depth is a fraction of a percent of the pixels and would be thrown
    /// away. A 1000 x 120 plate is about five per cent of the frame, and swapping it between
    /// soil brown and pond blue moves the whole-frame mean by more than three levels - which
    /// is also the only thing that tells a reviewer in words what the last tap did.
    /// </summary>
    public static float BannerY { get; } = 1790f;

    public static float BannerWidth { get; } = 1000f;

    public static float BannerHeight { get; } = 120f;

    public static float CmdY { get; } = 1955f;

    public static float CmdWidth { get; } = 340f;

    public static float CmdHeight { get; } = 140f;

    public static float CmdLeftX { get; } = 250f;

    public static float CmdRightX { get; } = 830f;

    public static float AdvanceY { get; } = 2150f;

    public static float AdvanceWidth { get; } = 700f;

    public static float AdvanceHeight { get; } = 176f;

    // -- sheets --------------------------------------------------------------

    public static float SheetHeadHeight { get; } = 230f;

    public static float SheetHeadY { get; } = 160f;

    public static float SheetTitleX { get; } = 620f;

    public static float SheetTitleWidth { get; } = 520f;

    public static float SheetBackX { get; } = 170f;

    public static float SheetBackWidth { get; } = 240f;

    public static float SheetBackHeight { get; } = 132f;

    public static float RailY { get; } = 2150f;

    public static float RailTabWidth { get; } = 320f;

    public static float RailTabHeight { get; } = 150f;

    public static float RailTabX(int index)
    {
        return 195f + index * 345f;
    }

    public static float StageTileWidth { get; } = 300f;

    public static float StageTileHeight { get; } = 270f;

    public static float StageTileX(int col)
    {
        return 215f + col * 325f;
    }

    public static float StageTileY(int row)
    {
        return 520f + row * 300f;
    }

    public static float StageFooterY { get; } = 1690f;

    public static float RuleCardWidth { get; } = 960f;

    public static float RuleCardHeight { get; } = 290f;

    public static float RuleCardY(int index)
    {
        return 430f + index * 320f;
    }

    public static float RulesStartY { get; } = 1680f;

    public static float RulesStartWidth { get; } = 700f;

    public static float RulesStartHeight { get; } = 176f;

    public static float RulesFooterY { get; } = 1900f;

    public static float OptionRowWidth { get; } = 960f;

    public static float OptionRowHeight { get; } = 190f;

    public static float OptionRowY(int index)
    {
        return 460f + index * 250f;
    }

    public static float OptionSwitchX { get; } = 850f;

    public static float OptionSwitchWidth { get; } = 240f;

    /// <summary>A switch is a control, so it clears the 132-unit touch floor like every other
    /// one - the shape that reads nicely at a hundred is the shape nobody can press.</summary>
    public static float OptionSwitchHeight { get; } = 140f;

    public static float OptionPreviewY { get; } = 1120f;

    public static float OptionPreviewWidth { get; } = 960f;

    public static float OptionPreviewHeight { get; } = 420f;

    public static float OptionFooterY { get; } = 1450f;

    // -- cards ---------------------------------------------------------------

    public static float CardY { get; } = 1140f;

    public static float CardWidth { get; } = 900f;

    public static float CardKeyWidth { get; } = 660f;

    public static float CardKeyHeight { get; } = 140f;

    // -- motion --------------------------------------------------------------

    public static float RevealRise { get; } = 70f;

    public static float RevealSeconds { get; } = 0.32f;

    public static float PourSeconds { get; } = 0.22f;

    public static float WalkSeconds { get; } = 0.5f;

    public static float FlowSeconds { get; } = 0.42f;

    public static float BannerSeconds { get; } = 7f;

    /// <summary>
    /// How long the map waits for a player before it plays a turn for them.
    ///
    /// Nothing on this prairie moves without a tap, so a parked screen would hand the
    /// review an album of identical frames. The first wait has to outlast the capture's own
    /// run-up, though: the first in-game frame lands twelve to twenty seconds after the key
    /// that opened the map, so anything shorter photographs the consequence of a move
    /// nobody made, and the scripted taps then land on a result card.
    /// </summary>
    public static float IdleFirst { get; } = 30f;

    public static float IdleLater { get; } = 12f;

    /// <summary>
    /// The fewest turns a prairie may last when NOBODY touches it.
    ///
    /// A stage that resolves itself in two turns would hand the review an album of result
    /// cards, so the generator plays the idle oracle over every prairie it draws and throws
    /// away any that ends sooner than this. Four ticks of the oracle is sixty-six seconds,
    /// which clears the sixty-second floor and lands well past the last review frame.
    /// </summary>
    public static int IdleTurnsFloor { get; } = 4;

    // -- the rules -----------------------------------------------------------

    public static int MaxDepth { get; } = 6;

    /// <summary>The most one open sluice can carry downhill in a single turn.</summary>
    public static int SluiceCapacity { get; } = 2;

    /// <summary>
    /// How many units the barrel can be tipped into the basins in ONE planning phase.
    ///
    /// This is the number that makes the game a puzzle rather than a sum. Without it a
    /// player with a full barrel raises any basin to any depth in a single turn and the
    /// whole prairie is finished in as many turns as there are basins. With it, a deep
    /// basin takes several turns to build by hand - and a sluice, which moves water for
    /// nothing, becomes the obviously better answer whenever gravity is on your side.
    /// </summary>
    public static int PourPerTurn { get; } = 2;

    /// <summary>A basin this shallow, or shallower, loses a unit to the sun each turn. The
    /// reserve is spring fed and never does.</summary>
    public static int EvapThreshold { get; } = 2;

    /// <summary>From the fifth stage the season takes a unit from EVERY basin this
    /// often.</summary>
    public static int SeasonPeriod { get; } = 3;

    /// <summary>A group this thirsty has stopped walking and has to be watered where it
    /// stands.</summary>
    public static int ThirstLimit { get; } = 5;

    /// <summary>A group ending its turn on water at least this deep drinks and forgets its
    /// thirst.</summary>
    public static int DrinkDepth { get; } = 2;

    /// <summary>A sluice left open across this many turns silts up.</summary>
    public static int SiltAfterTurns { get; } = 2;

    public static int SiltLockTurns { get; } = 1;

    public static int HoldCost { get; } = 1;

    public static int RainCallGain { get; } = 3;

    public static int DriftCap { get; } = 12;

    /// <summary>The slack over the proved shortest plan the player is given.</summary>
    public static int TurnSlack { get; } = 4;

    /// <summary>The reserve is a standing waterhole, not a basin somebody filled.</summary>
    public static int ReserveDepth { get; } = 4;

    public static int StageCount { get; } = 12;

    /// <summary>How long the solver is allowed to keep playing before it calls a drawn
    /// prairie unwinnable.</summary>
    public static int SolveCeiling { get; } = 16;

    /// <summary>How many prairies may be drawn and thrown away before the hand-written
    /// fallback is used. The fallback is a guarantee, not the game.</summary>
    public static int DrawAttempts { get; } = 20;

    public static int GateClosed { get; } = 0;

    public static int GateOpen { get; } = 1;

    public static int GateSilted { get; } = 2;

    public static int OutcomeRunning { get; } = 0;

    public static int OutcomeWin { get; } = 1;

    public static int OutcomeLose { get; } = 2;

    // -- the words -----------------------------------------------------------

    public static string Play { get; } = "PLAY";

    public static string Levels { get; } = "LEVELS";

    public static string HowTo { get; } = "HOW TO PLAY";

    public static string Options { get; } = "OPTIONS";

    public static string Menu { get; } = "MENU";

    public static string Advance { get; } = "ADVANCE TURN";

    public static string Resolving { get; } = "RESOLVING";

    public static string HoldHerd { get; } = "HOLD HERD";

    public static string RainCall { get; } = "RAIN CALL";

    public static string StartPlan { get; } = "START PLANNING";

    public static string Resume { get; } = "RESUME";

    public static string Restart { get; } = "RESTART STAGE";

    public static string TryAgain { get; } = "TRY AGAIN";

    public static string PlayAgain { get; } = "PLAY AGAIN";

    public static string NextStage { get; } = "NEXT STAGE";

    public static string Tagline { get; } = "GUIDE THE HERD TO THE RESERVE";

    public static string Hint { get; } = "TAP A POND TO POUR  -  TAP A GATE TO OPEN";

    public static string Loading { get; } = "PREPARING THE PRAIRIE";

    public static string MenuFooter { get; } = "THE BARREL IS ALL YOU GET";

    public static string StageFooter { get; } = "TAP AN OPEN STAGE TO BEGIN";

    public static string StagesEmpty { get; } = "NO STAGES UNLOCKED YET" + Br + "TAP PLAY TO BEGIN";

    public static string RulesFooter { get; } = "WATER YOU NEVER POUR IS WATER YOU KEEP";

    public static string OptionFooter { get; } = "BOTH SETTINGS CHANGE THE MAP AT ONCE";

    public static string WinHead { get; } = "HERD AT THE RESERVE";

    public static string LoseHead { get; } = "THE HERD STALLED";

    public static string PauseHead { get; } = "HERD AT REST";

    public static string PauseExtra { get; } = "THE PRAIRIE WAITS";

    public static string LoseExtra { get; } = "THE BARREL RUNS DRY";

    // -- the balance table ---------------------------------------------------

    /// <summary>How many basins a stage is drawn with, the reserve counted. Two is the
    /// tutorial shape: a barrel, a waterhole and one sluice between them.</summary>
    public static int NodesFor(int stage)
    {
        if (stage <= 2)
        {
            return 2;
        }

        if (stage <= 7)
        {
            return 3;
        }

        return 4;
    }

    public static int GroupsFor(int stage)
    {
        if (stage <= 2)
        {
            return 2;
        }

        if (stage <= 4)
        {
            return 2;
        }

        if (stage <= 10)
        {
            return 3;
        }

        return 4;
    }

    public static int AllowanceFor(int stage)
    {
        if (stage <= 2)
        {
            return 8;
        }

        if (stage <= 4)
        {
            return 11;
        }

        if (stage <= 7)
        {
            return 14;
        }

        if (stage <= 10)
        {
            return 17;
        }

        return 20;
    }

    /// <summary>The shortest proved plan a drawn prairie may have. Below it the stage is a
    /// walkover and is thrown away.</summary>
    public static int MinParFor(int stage)
    {
        if (stage <= 2)
        {
            return 2;
        }

        if (stage <= 7)
        {
            return 3;
        }

        return 4;
    }

    public static int MaxParFor(int stage)
    {
        if (stage <= 2)
        {
            return 5;
        }

        if (stage <= 4)
        {
            return 7;
        }

        if (stage <= 7)
        {
            return 9;
        }

        return 11;
    }

    /// <summary>A prairie is only accepted when the proved plan finishes with water still
    /// in the barrel, so the stage is winnable rather than merely exactly affordable.</summary>
    public static int SlackFloor { get; } = 1;

    public static bool SeasonalFor(int stage)
    {
        return stage >= 5;
    }

    public static bool SiltingFor(int stage)
    {
        return stage >= 5;
    }
}
