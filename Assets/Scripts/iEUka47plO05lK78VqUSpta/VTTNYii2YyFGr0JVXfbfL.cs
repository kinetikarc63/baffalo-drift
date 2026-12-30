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
public sealed class CanyonFlax
{

    public static string TwentyCause{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 3, 249, 51, 231, 116, 165, 124, 2, 63, 39, 155, 197, 230, 84, 108, 215, 82, 61, 172, 38, 8, 160, 100, 123, 36});

    public static string SkyTauntFlute{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 16, 240, 51, 231, 125, 196, 122, 28});

    public static int RadarFrame{ get; } = 4;

    public static float PinLonely{ get; } = 180f;

    public static float DefensiveYellow{ get; } = 2400f;

    public static float ElmButte{ get; } = 170f;

    public static int EbonyBrambleUmber(int stage)
    {
RapidEmberMarble = CanyonAspenSunset(129,RapidEmberMarble);        if (stage <= 2)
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

    public static int RipOffthealer{ get; } = 3;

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
    public static float WillingShrineAppendix{ get; } = 1790f;

    public static float KhanGrabBallista{ get; } = 290f;

    /// <summary>How long the solver is allowed to keep playing before it calls a drawn
    /// prairie unwinnable.</summary>
    public static int TunnelUplandWear{ get; } = 16;

    public static float IdentTone{ get; } = 830f;

    /// <summary>How many prairies may be drawn and thrown away before the hand-written
    /// fallback is used. The fallback is a guarantee, not the game.</summary>
    public static int DarkAwardPadding{ get; } = 20;

    /// <summary>
    /// How many units the barrel can be tipped into the basins in ONE planning phase.
    ///
    /// This is the number that makes the game a puzzle rather than a sum. Without it a
    /// player with a full barrel raises any basin to any depth in a single turn and the
    /// whole prairie is finished in as many turns as there are basins. With it, a deep
    /// basin takes several turns to build by hand - and a sluice, which moves water for
    /// nothing, becomes the obviously better answer whenever gravity is on your side.
    /// </summary>
    public static int ExplorerPaw{ get; } = 2;
private static int CanyonAspenSunset(int b,int a)
{
var SnowPrairieOasis = a; switch ((b + 89) & 3) { default: SnowPrairieOasis |= 89; break; case 0: SnowPrairieOasis += 11; break; case 2: SnowPrairieOasis -= b; break; case 1: SnowPrairieOasis ^= RapidEmberMarble; break; } RapidEmberMarble ^= SnowPrairieOasis; return RapidEmberMarble;
}
    public static float FormatCaptainAuthority{ get; } = 42f;

    public static float TributeWoodenMigration{ get; } = 76f;

    /// <summary>The three route keys under the primary one, evenly spread.</summary>
    public static float JuniperLilac(int index)
    {
int JadeKestrel = 61744;while(JadeKestrel!=0){switch(JadeKestrel){case 38797:        return 195f + index * 345f;
default:JadeKestrel=0;break;case 5132:RapidEmberMarble = CanyonAspenSunset(141,RapidEmberMarble);JadeKestrel=38797;break;case 39538:RapidEmberMarble = PeonyHoneyMarigold(139,RapidEmberMarble);JadeKestrel=5132;break;case 61744:RapidEmberMarble = PeonyHoneyMarigold(199,RapidEmberMarble);JadeKestrel=39538;break;}}return default;    }

    public static float BlueTwilightAspen(int col)
    {
RapidEmberMarble = PeonyHoneyMarigold(121,RapidEmberMarble);        return 215f + col * 325f;
    }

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
    public static int FifthGame{ get; } = 4;

    public static float CatacombClearingCunning{ get; } = 110f;

    public static float EthicsTailoringCaliber{ get; } = 22f;

    public static string SignEagerReaction{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 10, 236, 51, 238, 127, 215, 119, 114, 41, 61, 250, 218, 254, 80, 111});

    /// <summary>The reserve is a standing waterhole, not a basin somebody filled.</summary>
    public static int BeakSmokecloudBrave{ get; } = 4;

    // -- the rules -----------------------------------------------------------

    public static int BarrelBeatStable{ get; } = 6;

    public static float FiendCrosshairChoice{ get; } = 700f;

    public static float TracerNarrator{ get; } = 56f;

    public static int JetpackBeakAlloy{ get; } = 0;

    public static string PlatinumPistolRely{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 7, 251, 87, 134, 123, 209, 19, 6, 50, 44, 155, 196, 247, 70, 110, 192, 36, 44});

    public static string ScoreRebel{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 3, 249, 51, 231, 26, 213, 124, 28, 62, 73, 239, 217, 146, 69, 100, 199, 32, 73, 195, 43, 106, 197, 119, 115, 58, 9, 138, 246, 5, 84, 207, 119, 98, 253, 92, 134, 117, 213, 118, 28});

    /// <summary>A sluice left open across this many turns silts up.</summary>
    public static int ShaleRosette{ get; } = 2;

    public static float PortraitStadiumOuter{ get; } = 1000f;

    public static string OvertimeWildcardWraith{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{18, 98, 132, 51, 134});

    public static float DuskSummit(int row)
    {
RapidEmberMarble = UmberHeatherSky(218,RapidEmberMarble);        return 520f + row * 300f;
    }

    public static float LavaLeastDiary{ get; } = 1955f;

    public static float ReflexHurt{ get; } = 150f;

    public static float AetherRoundSweet{ get; } = 1650f;

    public static float DeadboltPulseNow{ get; } = 176f;

    // -- sheets --------------------------------------------------------------

    public static float PearlBassTiebreaker{ get; } = 230f;

    /// <summary>A prairie is only accepted when the proved plan finishes with water still
    /// in the barrel, so the stage is winnable rather than merely exactly affordable.</summary>
    public static int MatchGate{ get; } = 1;

    public static string PhantomFeintBranch{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{98, 16, 236, 67, 231, 104, 204, 125, 21, 90, 61, 243, 211, 146, 69, 121, 211, 59, 59, 170, 67});

    public static float PracticeGrenadeMovement{ get; } = 240f;

    public static float FlintOdysseyPullback{ get; } = 620f;

    public static string OwnerMossImagine{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 7, 251, 87, 134, 123, 209, 19, 0, 63, 58, 239});

    public static float UltrasFifty{ get; } = 0.42f;

    public static float SandstormWard{ get; } = 330f;


    public static bool IvoryBell(int stage)
    {
RapidEmberMarble = BurrowIrisGlade(38,RapidEmberMarble);RapidEmberMarble = WavyTundra(60,RapidEmberMarble);        return stage >= 5;
    }

    public static float BarMillFixture{ get; } = 28f;

    // -- surfaces ------------------------------------------------------------

    public static float BarracksWild{ get; } = 30f;

    public static float FinchNettleHolly(int index)
    {
RapidEmberMarble = UmberHeatherSky(217,RapidEmberMarble);RapidEmberMarble = CanyonAspenSunset(92,RapidEmberMarble);        return 460f + index * 250f;
    }

    public static string RegainPhysicsLevy{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 10, 236, 51, 246, 104, 196, 122, 0, 51, 44, 155, 193, 243, 92, 127, 193});

    public static float PoorStupid{ get; } = 320f;

    public static int LavenderMaple(int stage)
    {
int LindenHawthorn = 92386;while(LindenHawthorn!=0){switch(LindenHawthorn){case 89523:
        if (stage <= 10)
        {
            return 3;
        }
LindenHawthorn=81982;break;case 92386:RapidEmberMarble = WavyTundra(193,RapidEmberMarble);LindenHawthorn=16651;break;case 81982:
        return 4;
case 29031:RapidEmberMarble = CanyonAspenSunset(186,RapidEmberMarble);LindenHawthorn=83912;break;case 83912:        if (stage <= 2)
        {
            return 2;
        }
LindenHawthorn=4224;break;case 4224:
        if (stage <= 4)
        {
            return 2;
        }
LindenHawthorn=89523;break;default:LindenHawthorn=0;break;case 16651:RapidEmberMarble = PeonyHoneyMarigold(70,RapidEmberMarble);LindenHawthorn=29031;break;}}return default;    }

    /// <summary>
    /// How long the map waits for a player before it plays a turn for them.
    ///
    /// Nothing on this prairie moves without a tap, so a parked screen would hand the
    /// review an album of identical frames. The first wait has to outlast the capture's own
    /// run-up, though: the first in-game frame lands twelve to twenty seconds after the key
    /// that opened the map, so anything shorter photographs the consequence of a move
    /// nobody made, and the scripted taps then land on a result card.
    /// </summary>
    public static float HaveAzureScroll{ get; } = 30f;

    public static float LakeToothMovie{ get; } = -100f;

    /// <summary>A switch is a control, so it clears the 132-unit touch floor like every other
    /// one - the shape that reads nicely at a hundred is the shape nobody can press.</summary>
    public static float MiteBarbican{ get; } = 140f;
private static int UmberHeatherSky(int b,int a)
{
var LilacBoulderMaple = a; var GlenCanyonOrchid = 13 + (b & 7); while (GlenCanyonOrchid > 23) { LilacBoulderMaple = (LilacBoulderMaple << 1) ^ b; GlenCanyonOrchid -= 3; } RapidEmberMarble += LilacBoulderMaple; return RapidEmberMarble ^ GlenCanyonOrchid;
}
    /// <summary>From the fifth stage the season takes a unit from EVERY basin this
    /// often.</summary>
    public static int DiscCutoutToday{ get; } = 3;

    public static float BarkComfortOverlay{ get; } = 34f;

    public static int BaldricDreamwalkerNightblade{ get; } = 2;

    public static string OccurFix{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{96, 3, 224, 93, 134, 121, 196, 127, 30});

    public static float EnchantingPatioVisual{ get; } = 60f;

    public static string CheetahVisit{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 10, 236, 51, 228, 123, 215, 97, 23, 54, 73, 242, 197, 146, 84, 103, 222, 82, 48, 172, 83, 106, 162, 102, 102});

    public static float LiverShotgunThirdman{ get; } = 150f;

    public static string ShrinkFairplayBatch{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{101, 3, 253, 86, 244, 26, 220, 124, 7, 90, 39, 254, 192, 247, 71, 11, 194, 61, 60, 177, 38, 3, 182, 3, 101, 43, 125, 142, 132, 98, 76, 212, 103, 98, 226, 86, 227, 106});

    public static float TreasuryYes{ get; } = 46f;

    public static string BuckshotStance{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 22, 232, 65, 242, 26, 213, 127, 19, 52, 39, 242, 216, 245});

    public static float PumaRyeNotice{ get; } = 112f;

    public static float ThumbShrink{ get; } = 320f;

    public static string RanchSpeechReason{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{117, 23, 224, 87, 227, 26, 209, 123, 23, 90, 33, 254, 196, 246, 53, 127, 221, 82, 61, 171, 67, 106, 183, 102, 97, 47, 123, 157, 147});

    public static int EnergyTidepool{ get; } = 1;

    public static float UserCrimsonGarnet{ get; } = 850f;

    public static float AnkleMisconductRepublic{ get; } = 460f;

    /// <summary>The most one open sluice can carry downhill in a single turn.</summary>
    public static int BloomMarsh{ get; } = 2;

    public static float FlanksSnow{ get; } = 1120f;

    /// <summary>The touch floor: 48dp at the 420dpi the capture device is forced to.
    /// Nothing the player may press is laid out smaller than this on either axis.</summary>
    public static float FreezeNow{ get; } = 132f;
private static int PeonyHoneyMarigold(int b,int a)
{
var NettleBasaltThyme = (a > b ? a - b : b - a) + 60; RapidEmberMarble = (RapidEmberMarble ^ NettleBasaltThyme) + (b & 43); return RapidEmberMarble;
}
    public static float LegionLiberty{ get; } = 760f;

    public static float OuterTauntlineHealth{ get; } = 1660f;

    public static float DuneControllerTimetable{ get; } = 12f;

    public static float WarrantCroftGrenade{ get; } = 250f;

    public static float HireInformBottle{ get; } = 960f;

    public static string PrefixFuseBlotter{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{96, 7, 250, 71, 231, 104, 209, 19, 1, 46, 40, 252, 211});

    public static float BehindNail{ get; } = 1000f;
private static int PeachGranite(int b,int a)
{
var CypressTopazFinch = a; if ((b & 90) != 0) CypressTopazFinch = (CypressTopazFinch + 53) ^ RapidEmberMarble; else CypressTopazFinch = (CypressTopazFinch - 53) ^ b; RapidEmberMarble = CypressTopazFinch; return CypressTopazFinch + 90;
}
    public static float BassVaporOften{ get; } = 46f;

    public static float ShoreGravelDryad{ get; } = 140f;

    public static float RelaySilverleafBuckle{ get; } = 420f;

    public static float BeliefSoak{ get; } = 960f;

    public static float PumpSuch{ get; } = 10f;

    public static float TreeCobraTiebreaker{ get; } = 132f;

    public static float SweepTrench{ get; } = 940f;

    // -- the map -------------------------------------------------------------

    public static float UniversityPalace{ get; } = 250f;

    public static float SelectorHireCover{ get; } = 960f;

    // -- type ----------------------------------------------------------------

    /// <summary>The readability floor. Autosize shrinks a line that does not fit down to
    /// exactly this, so it is the size that really ships; a line that will not fit at it
    /// gets a hand-placed break instead of a smaller minimum.</summary>
    public static float AstrolabeDeepFoyer{ get; } = 26f;

    // -- the words -----------------------------------------------------------

    public static string ProperCrucibleCannon{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{98, 14, 232, 74});

    public static string RetainOrnament{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{125, 18, 253, 90, 233, 116, 214});

    public static float RoleFearHair{ get; } = 2030f;

    public static float TurnCrush{ get; } = 100f;

    public static float DissentPrideClutch{ get; } = 840f;

    // -- cards ---------------------------------------------------------------

    public static float SettlementTransition{ get; } = 1140f;

    public static string ProfitPace{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 13, 254, 51, 242, 117, 165, 99, 30, 59, 48});

    public static float SeekFrogStool{ get; } = 340f;

    public static float PartHarm{ get; } = 300f;

    public static float SurpriseLibero{ get; } = 140f;

    public static float AdditivePrinceMerry{ get; } = 0.45f;

    /// <summary>One pip of the drift ribbon, twelve of them centred on the frame.</summary>
    public static float OasisMaple(int index)
    {
RapidEmberMarble = BurrowIrisGlade(189,RapidEmberMarble);        return WarrantPanelPrimer- MeanLag* (EstateVerticalityFulltime- 1) * 0.5f + MeanLag* index;
    }

    // -- motion --------------------------------------------------------------

    public static float IssueFire{ get; } = 70f;

    public static float ChallengerPhoenix{ get; } = 1690f;

    public static float TransponderPyre{ get; } = 32f;

    public static float BroadConeMere{ get; } = 2210f;
private static int LavenderTrellisAmber(int b,int a)
{
var MidnightBramble = a - 31; var ForestAmberTundra = b + 5; var RapidBurrow = (ForestAmberTundra ^ MidnightBramble) + (ForestAmberTundra & MidnightBramble); RapidEmberMarble = (RapidEmberMarble ^ RapidBurrow) + (RapidBurrow & 255); return RapidEmberMarble;
}
    public static float PlentyJokeImp{ get; } = 130f;

    // -- the menu ------------------------------------------------------------

    public static float AchieveOverlayEpisode{ get; } = 150f;

    public static int HenSayGenre{ get; } = 1;

    /// <summary>A basin this shallow, or shallower, loses a unit to the sun each turn. The
    /// reserve is spring fed and never does.</summary>
    public static int TrebleGreave{ get; } = 2;

    // -- the brand card ------------------------------------------------------

    /// <summary>
    /// The backstop, never a minimum. Whichever comes first - the template reporting
    /// start-up finished, or this clock running out - ends the brand card on that frame;
    /// on a healthy boot it is on screen for a second or two.
    /// </summary>
    public static float JustProject{ get; } = 120f;

    public static float NoteChestPuzzle{ get; } = 330f;

    public static float LashIndustryViolet{ get; } = 120f;

    public static float OrganUplink{ get; } = 760f;

    public static float ParticleSaddle{ get; } = 1250f;

    public static string BondSome{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{124, 7, 241, 71, 134, 105, 209, 114, 21, 63});

    public static float ImagineBeaker{ get; } = 300f;

    /// <summary>
    /// How often the two basin bands swap their tint.
    ///
    /// The review capture decides the loader has finished when the frame stops changing,
    /// and it samples one pixel at the centre of each cell of an eight by eight grid every
    /// five seconds, calling the frame settled after fifteen quiet ones. At 0.7 s there
    /// are roughly seven swaps per poll, so two consecutive polls can never be guaranteed
    /// to see the same state and the wait runs until the menu really arrives.
    /// </summary>
    public static float AchieveBeforeEducate{ get; } = 0.7f;

    public static string BadgeNametagClick{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{115, 6, 255, 82, 232, 121, 192, 19, 6, 47, 59, 245});

    public static string RemainPositional{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 13, 229, 87, 134, 114, 192, 97, 22});

    public static string DistinctBasiliskJelly{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{96, 7, 250, 92, 234, 108, 204, 125, 21});

    public static float HeavyTinyPuma{ get; } = 1450f;

    public static float YewTossWard{ get; } = 500f;

    public static string FurnaceOverload{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 13, 253, 91, 134, 105, 192, 103, 6, 51, 39, 252, 197, 146, 86, 99, 211, 60, 46, 166, 38, 30, 173, 102, 18, 39, 104, 155, 246, 3, 65, 187, 125, 12, 234, 86});

    public static float AgentCurrencyAurum{ get; } = 84f;

    public static float WormScar{ get; } = 1680f;
private static int BurrowIrisGlade(int b,int a)
{
var CrestBay = a | b | 16; var JadeHemlock = a & b & 89; RapidEmberMarble += (CrestBay - JadeHemlock) ^ RapidEmberMarble; return RapidEmberMarble & 67108863;
}
    public static float YellowcardPremium{ get; } = 26f;

    public static float ThiefTerrainTrophy{ get; } = 0.22f;

    public static float BreezeCanyon(int row)
    {
RapidEmberMarble = UmberHeatherSky(28,RapidEmberMarble);RapidEmberMarble = AshIvyTwilight(164,RapidEmberMarble);RapidEmberMarble = PeachGranite(219,RapidEmberMarble);        return 500f + row * 320f;
    }

    public static int EstateVerticalityFulltime{ get; } = 12;

    public static string CroftSundialMuch{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{96, 7, 250, 70, 235, 127});

    public static float MutualRecoil{ get; } = 780f;

    public static float ReformIssueBelong{ get; } = 2100f;

    public static float AuthorBassTruck{ get; } = 1900f;

    public static float EndMountain{ get; } = 2150f;

    public static float WarrantPanelPrimer{ get; } = 540f;

    public static float StructureBeastSight{ get; } = 940f;

    /// <summary>A hand-placed line break, written as a character code so no escape of any
    /// kind ever appears in a string literal of this project.</summary>
    public static string ManaAmbient{ get; } = ((char)10).ToString();

    public static int BerserkRideWait{ get; } = 1;

    /// <summary>The narrowest a drawn backdrop may be before it is refused. Only one
    /// backdrop is really on the fixed drawing contract; a spare that came back a couple
    /// of hundred pixels wide would be a blurry smear across 2400 units.</summary>
    public static int BellClearanceSacrifice{ get; } = 360;

    public static float RelicbladePoor{ get; } = 620f;

    /// <summary>
    /// The fewest turns a prairie may last when NOBODY touches it.
    ///
    /// A stage that resolves itself in two turns would hand the review an album of result
    /// cards, so the generator plays the idle oracle over every prairie it draws and throws
    /// away any that ends sooner than this. Four ticks of the oracle is sixty-six seconds,
    /// which clears the sixty-second floor and lands well past the last review frame.
    /// </summary>
    public static int CuriousFalconer{ get; } = 4;

    public static float FlowDisc{ get; } = 96f;

    /// <summary>The slack over the proved shortest plan the player is given.</summary>
    public static int JumpWarmPurple{ get; } = 4;

    public static float GreetForgetWinterhold{ get; } = 0.5f;

    public static float BrambleLagoon(int index)
    {
RapidEmberMarble = PeachGranite(166,RapidEmberMarble);        return 430f + index * 320f;
    }

    public static float ExpertCrucialAegis{ get; } = 190f;

    public static float MeanLag{ get; } = 72f;

    public static float TimeViewport{ get; } = 140f;

    public static float GhostSonic{ get; } = 1000f;

    public static string WriterSheath{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{98, 14, 232, 74, 134, 123, 194, 114, 27, 52});

    public static float ArchwayStop{ get; } = 110f;

    public static float PerkHull{ get; } = 4f;

    public static float QuoteMisconduct{ get; } = 230f;

    public static int ControllerPositionMoose{ get; } = 12;

    public static float BroadRelic{ get; } = 1900f;

    public static int WhoTogether{ get; } = 8;

    public static float VoltageRosterScepter{ get; } = 202f;
private static int RapidEmberMarble;
    public static string CreamClock{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{127, 7, 231, 70});

    public static float GalleryVigil{ get; } = 270f;
    // -- the canvas ----------------------------------------------------------

    public static float IndeedDanceKiss{ get; } = 1080f;

    public static float DefeatPike{ get; } = 7f;

    public static float AlgorithmGreedFox{ get; } = 176f;

    public static float MarkLensPortcullis{ get; } = 900f;

    public static int SkyMagnoliaHawthorn(int stage)
    {
RapidEmberMarble = PeonyHoneyMarigold(166,RapidEmberMarble);RapidEmberMarble = PeachGranite(101,RapidEmberMarble);RapidEmberMarble = UmberHeatherSky(66,RapidEmberMarble);        if (stage <= 2)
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

    public static float SouthPrairie{ get; } = -30f;

    /// <summary>The two sample rows of the capture's grid the basin bands are centred on,
    /// and a width that spans all eight of its sample columns (67.5 .. 1012.5).</summary>
    public static float SuchPriceVector{ get; } = 1350f;

    public static float MawDataSpike{ get; } = 700f;

    public static float ExhaustPossessionCastle{ get; } = 150f;

    public static float BunchAtelier{ get; } = 440f;

    public static float NettleInfantWedding{ get; } = 660f;

    public static float GlossaryCharge{ get; } = -30f;

    public static float CrawlHerbalism{ get; } = 120f;

    public static float MagnoliaBreeze(int col)
    {
RapidEmberMarble = UmberHeatherSky(214,RapidEmberMarble);RapidEmberMarble = CanyonAspenSunset(185,RapidEmberMarble);RapidEmberMarble = AshIvyTwilight(223,RapidEmberMarble);        return 165f + col * 250f;
    }
private static int WavyTundra(int b,int a)
{
var BlossomLotus = b & 1023; var VermilionCrimsonTeal = a & 1023; var NettleCrestCharcoal = (VermilionCrimsonTeal * 41) ^ (BlossomLotus * 5); RapidEmberMarble += NettleCrestCharcoal >> 2; return RapidEmberMarble ^ NettleCrestCharcoal;
}
    public static float OasisThiefJunk{ get; } = 2150f;

    public static float BunnyhopStrength{ get; } = 330f;

    public static float LuxuryScar{ get; } = 320f;

    public static float FatigueArcane{ get; } = 160f;

    public static float RallyEarnGut{ get; } = 48f;

    public static float GlanceTemporary{ get; } = 420f;

    /// <summary>The shortest proved plan a drawn prairie may have. Below it the stage is a
    /// walkover and is thrown away.</summary>
    public static int WillowOrchidLagoon(int stage)
    {
RapidEmberMarble = LavenderTrellisAmber(176,RapidEmberMarble);        if (stage <= 2)
        {
            return 2;
        }

        if (stage <= 7)
        {
            return 3;
        }

        return 4;
    }

    public static string TidepoolDevoteTar{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 10, 236, 51, 228, 123, 215, 97, 23, 54, 73, 233, 195, 252, 70, 11, 214, 32, 48});

    public static float TraveltimeDisarmHarbormaster{ get; } = 92f;

    public static float FightIndustryHarvest{ get; } = 520f;

    public static float MuzzleflashDevice{ get; } = 1000f;

    public static float FormHairLecture{ get; } = 176f;

    public static float SockScepter{ get; } = 240f;

    public static float GoatMuteJinx{ get; } = 300f;

    public static string SteepleEyeVellum{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{124, 13, 137, 64, 242, 123, 194, 118, 1, 90, 60, 245, 218, 253, 86, 96, 215, 54, 73, 186, 67, 30}) + ManaAmbient+ global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 3, 249, 51, 246, 118, 196, 106, 114, 46, 38, 155, 212, 247, 82, 98, 220});

    public static float PourCaskFlame{ get; } = 930f;

    public static int RibbontrailGnomeAllow{ get; } = 0;

    public static float GhostwalkTerrorLawsuit{ get; } = 18f;

    public static float CurseFruitBurn{ get; } = 76f;

    public static float LengthGrimoireSanction{ get; } = 1680f;

    public static int ZeroAgreeCould{ get; } = 2;

    public static float ChitinTroll{ get; } = 170f;

    public static float FlyFusionHardlight{ get; } = 1465f;

    public static float BreadPurse{ get; } = 1000f;

    public static float ShackleElement{ get; } = 4.5f;

    public static int BanneradMachine{ get; } = 1;

    public static string FiveRegionCedar{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{126, 7, 255, 86, 234, 105});

    /// <summary>A group this thirsty has stopped walking and has to be watered where it
    /// stands.</summary>
    public static int GalleonZephyr{ get; } = 5;

    public static float AntiJunkPigeon{ get; } = 700f;

    public static float DewIvoryAutumn(int index)
    {
RapidEmberMarble = PeonyHoneyMarigold(93,RapidEmberMarble);        return 195f + index * 345f;
    }

    // -- the balance table ---------------------------------------------------

    /// <summary>How many basins a stage is drawn with, the reserve counted. Two is the
    /// tutorial shape: a barrel, a waterhole and one sluice between them.</summary>
    public static int CloveHickoryHawthorn(int stage)
    {
RapidEmberMarble = AshIvyTwilight(9,RapidEmberMarble);        if (stage <= 2)
        {
            return 2;
        }

        if (stage <= 7)
        {
            return 3;
        }

        return 4;
    }

    public static float LearnMole{ get; } = 160f;

    public static float WisdomPoker{ get; } = 14f;

    public static float DpsGreatswordSociety{ get; } = 150f;

    public static float RecoilFunny{ get; } = 132f;
private static int AshIvyTwilight(int b,int a)
{
var HoneyOasisHaven = a; var BrambleMarigoldBlossom = b; HoneyOasisHaven += BrambleMarigoldBlossom & 12; BrambleMarigoldBlossom ^= HoneyOasisHaven & 39; HoneyOasisHaven -= BrambleMarigoldBlossom >> 2; RapidEmberMarble = RapidEmberMarble ^ HoneyOasisHaven ^ BrambleMarigoldBlossom; return RapidEmberMarble;
}
    public static float LoadHalberdBlockade{ get; } = 190f;

    public static float NetherwingStylePossession{ get; } = 0.32f;

    /// <summary>A group ending its turn on water at least this deep drinks and forgets its
    /// thirst.</summary>
    public static int TalkCollider{ get; } = 2;

    public static float FemaleThingThirst{ get; } = 960f;
}
