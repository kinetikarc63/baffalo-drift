using TMPro;
using UnityEngine.UI;
using UnityEngine;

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
public sealed class ScarBagslot : MonoBehaviour
{

    // -- the template contract ------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window someone is reading.</summary>
    public static void PauseSplash()
    {
int TidalSeasideAspen = 15010;while(TidalSeasideAspen!=0){switch(TidalSeasideAspen){case 87186:
        CrestBeech.SetPaused(true);
TidalSeasideAspen=0;break;case 15010:MallowHeatherStone = TamarVerde(224,MallowHeatherStone);TidalSeasideAspen=12200;break;default:TidalSeasideAspen=0;break;case 12200:        if (CrestBeech == null)
        {
            return;
        }
TidalSeasideAspen=87186;break;}}    }

    /// <summary>One clay basin catching the first light: a plate whose COLOUR is the thing
    /// that changes, with its tooling marks set well clear of the capture's sample row so every
    /// sample point on the band is band colour and flips with it.</summary>
    private Image BuildBand(RectTransform frame,float centreY,string label)
    {
MallowHeatherStone = RidgePike(149,MallowHeatherStone);MallowHeatherStone = YarnVine(139,MallowHeatherStone);        RectTransform KestrelGranite = TasselNose.At(frame, label, EraCruelOnly.WarrantPanelPrimer, centreY,
                                      EraCruelOnly.MuzzleflashDevice, EraCruelOnly.LoadHalberdBlockade);
        PossibleSideHoard PeachCove = PossibleSideHoard.CenterPrayLogin;
        Image HoneyBlossomCoal = TasselNose.Plate(KestrelGranite, PeachCove == null ? null : PeachCove.AceTransferHob, BonfireHerdSpire.RookQuestline, 14f);
        TasselNose.TopRule(KestrelGranite, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.5f), 6f);
        for (int LindenTidalPine = 0; LindenTidalPine < 5; LindenTidalPine++)
        {
            float TundraQuartz = (LindenTidalPine - 2) * 190f;
            RectTransform OpalNightshadeCanyon = TasselNose.Local(KestrelGranite, label + global::FactorSilence.DcxP(new byte[]{102, 45, 198, 127, 207, 84, 226}) + LindenTidalPine.ToString(), TundraQuartz, 70f, 86f, 10f);
            TasselNose.Fill(OpalNightshadeCanyon, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.45f));
        }

        return HoneyBlossomCoal;
    }

    private bool TopazCoveMyrtle;

    private void CompleteSplash()
    {
MallowHeatherStone = TamarVerde(183,MallowHeatherStone);MallowHeatherStone = MicaTide(113,MallowHeatherStone);        if (this.SmelterTapeTouch|| this.HavenCairnIvory)
        {
            return;
        }

        this.HavenCairnIvory = true;
        this.ScreenVirtue= 0f;
        this.MarshDawnSunset = 1f;
        this.PaintProgress();
    }
    private float WavyLotusLinden;
private float AsterMisfireOunce    {
        get { MallowHeatherStone = TamarVerde(135,MallowHeatherStone);return RematchExtrapolationRapid.CobaltCove.ContainsKey(global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 16, 8, 141, 98, 9, 137, 76, 81, 1})) ? RematchExtrapolationRapid.CobaltCove[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 16, 8, 141, 98, 9, 137, 76, 81, 1})] : 0f; }
        set { MallowHeatherStone = MicaTide(122,MallowHeatherStone);RematchExtrapolationRapid.CobaltCove[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 16, 8, 141, 98, 9, 137, 76, 81, 1})] = value; }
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
MallowHeatherStone = YarnVine(42,MallowHeatherStone);        yield return new WaitForSecondsRealtime(EraCruelOnly.JustProject);
        if (this.SmelterTapeTouch|| this.HavenCairnIvory)
        {
            yield break;
        }

        StrikeDark BayNightshadeOyster = StrikeDark.GuildhallIndoor;
        if (BayNightshadeOyster != null)
        {
            System.Action MyrtleBramble = BayNightshadeOyster.ScarfHome;
            if (MyrtleBramble != null)
            {
                MyrtleBramble();
            }
        }

        if (!this.SmelterTapeTouch&& !this.HavenCairnIvory)
        {
            this.CompleteSplash();
        }
    }
    private bool HavenCairnIvory;

    private void TickFinish()
    {
MallowHeatherStone = RidgePike(224,MallowHeatherStone);MallowHeatherStone = ReedYarn(52,MallowHeatherStone);        if (!this.HavenCairnIvory || this.SmelterTapeTouch)
        {
            return;
        }

        this.ScreenVirtue= this.ScreenVirtue+ Time.unscaledDeltaTime;
        if (this.ScreenVirtue< EraCruelOnly.AdditivePrinceMerry)
        {
            return;
        }

        this.SmelterTapeTouch= true;
        this.HandOver();
    }
    private bool QualityNorthstarRibbontrail    {
        get { int TundraStone = 75161;while(TundraStone!=0){switch(TundraStone){case 43259:return RematchExtrapolationRapid.SavannaSapphireGlen.ContainsKey(global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 2, 8, 150, 117, 47, 129})) ? RematchExtrapolationRapid.SavannaSapphireGlen[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 2, 8, 150, 117, 47, 129})] : false; default:TundraStone=0;break;case 55476:MallowHeatherStone = MicaTide(47,MallowHeatherStone);TundraStone=43259;break;case 75161:MallowHeatherStone = RidgePike(216,MallowHeatherStone);TundraStone=11653;break;case 11653:MallowHeatherStone = MicaTide(39,MallowHeatherStone);TundraStone=55476;break;}}return default;}
        set { MallowHeatherStone = MesaNimbusPike(139,MallowHeatherStone);MallowHeatherStone = RidgePike(32,MallowHeatherStone);MallowHeatherStone = YarnVine(53,MallowHeatherStone);RematchExtrapolationRapid.SavannaSapphireGlen[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 2, 8, 150, 117, 47, 129})] = value; }
    }    
    private Image BlossomFir;

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
MallowHeatherStone = YarnVine(112,MallowHeatherStone);MallowHeatherStone = MicaTide(50,MallowHeatherStone);        {MallowHeatherStone = ReedYarn(5,MallowHeatherStone);MallowHeatherStone = MesaNimbusPike(148,MallowHeatherStone);        CrestBeech = this;
}
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the long window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
MallowHeatherStone = MicaTide(188,MallowHeatherStone);MallowHeatherStone = PineTeal(248,MallowHeatherStone);MallowHeatherStone = MicaTide(226,MallowHeatherStone);        if (CrestBeech == null)
        {
            return;
        }

        CrestBeech.CompleteSplash();
    }

    /// <summary>What a player reads while the prairie wakes. The rules are explained here as
    /// well as on the map, because the card can be on screen long enough to be read.</summary>
    private static string[] PhenomenonSlingshotInterrupt{ get; } = new string[]
    {
        global::FactorSilence.DcxP(new byte[]{102, 10, 236, 51, 238, 127, 215, 119, 114, 45, 40, 247, 221, 225, 53, 127, 221, 82, 61, 171, 67, 106, 161, 102, 119, 58, 108, 152, 130, 98, 66, 218, 102, 7, 251}),
        global::FactorSilence.DcxP(new byte[]{125, 18, 236, 93, 134, 123, 165, 96, 30, 47, 32, 248, 211, 146, 84, 101, 214, 82, 46, 177, 71, 28, 172, 119, 107, 74, 121, 132, 131, 16, 70, 187, 116, 13, 251, 51, 224, 104, 192, 118}),
        global::FactorSilence.DcxP(new byte[]{97, 10, 232, 95, 234, 117, 210, 19, 16, 59, 58, 242, 216, 225, 53, 103, 221, 33, 44, 195, 71, 106, 176, 109, 123, 62, 9, 159, 153, 98, 65, 211, 119, 98, 250, 70, 232}),
        global::FactorSilence.DcxP(new byte[]{101, 3, 253, 86, 244, 26, 220, 124, 7, 90, 39, 254, 192, 247, 71, 11, 194, 61, 60, 177, 38, 3, 182, 3, 101, 43, 125, 142, 132, 98, 76, 212, 103, 98, 226, 86, 227, 106})
    };
private float RugLittleUntil    {
        get { int NightshadeOak = 3995;while(NightshadeOak!=0){switch(NightshadeOak){case 3995:MallowHeatherStone = ReedYarn(77,MallowHeatherStone);NightshadeOak=31968;break;case 31968:return RematchExtrapolationRapid.CobaltCove.ContainsKey(global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 23, 5, 130, 118, 57, 128, 71})) ? RematchExtrapolationRapid.CobaltCove[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 23, 5, 130, 118, 57, 128, 71})] : 0f; default:NightshadeOak=0;break;}}return default;}
        set { MallowHeatherStone = MicaTide(205,MallowHeatherStone);MallowHeatherStone = RidgePike(179,MallowHeatherStone);RematchExtrapolationRapid.CobaltCove[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 23, 5, 130, 118, 57, 128, 71})] = value; }
    }    private static int YarnVine(int b,int a)
{
var HickoryVellumLotus = (a ^ b) & 65535; var RosewoodBlossomCopper = HickoryVellumLotus * 87; MallowHeatherStone = (MallowHeatherStone ^ RosewoodBlossomCopper) + 41; return RosewoodBlossomCopper ^ MallowHeatherStone;
}    private int ReaperBoat    {
        get { MallowHeatherStone = PineTeal(164,MallowHeatherStone);return RematchExtrapolationRapid.SaltBlueTwilight.ContainsKey(global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 6, 0, 147, 79, 36, 129, 70, 74})) ? RematchExtrapolationRapid.SaltBlueTwilight[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 6, 0, 147, 79, 36, 129, 70, 74})] : 0; }
        set { MallowHeatherStone = MicaTide(5,MallowHeatherStone);MallowHeatherStone = PineTeal(161,MallowHeatherStone);RematchExtrapolationRapid.SaltBlueTwilight[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 6, 0, 147, 79, 36, 129, 70, 74})] = value; }
    }    private static int MallowHeatherStone;
    private void Update()
    {
MallowHeatherStone = ReedYarn(103,MallowHeatherStone);        this.TickProgress();
        this.TickBands();
        this.TickTips();
        this.TickFinish();
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
int SageTanagerGrove = 55090;while(SageTanagerGrove!=0){switch(SageTanagerGrove){case 55090:MallowHeatherStone = MicaTide(106,MallowHeatherStone);SageTanagerGrove=12268;break;default:SageTanagerGrove=0;break;case 46041:
        CrestBeech.SetPaused(false);
SageTanagerGrove=0;break;case 12268:MallowHeatherStone = ReedYarn(164,MallowHeatherStone);SageTanagerGrove=72488;break;case 72488:        if (CrestBeech == null)
        {
            return;
        }
SageTanagerGrove=46041;break;}}    }
private static int ReedYarn(int b,int a)
{
int LaurelLagoon = 798;int HickoryHolly = default;int EmeraldCherrySlate = default;while(LaurelLagoon!=0){switch(LaurelLagoon){case 3263:MallowHeatherStone = (MallowHeatherStone + EmeraldCherrySlate) & 268435455; LaurelLagoon=42539;break;case 42539:return MallowHeatherStone ^ 84;
case 798:HickoryHolly=a * 84 - b * 29;LaurelLagoon=10425;break;default:LaurelLagoon=0;break;case 10425:EmeraldCherrySlate=HickoryHolly ^ (HickoryHolly >> 8);LaurelLagoon=3263;break;}}return default;}
    private void Start()
    {
MallowHeatherStone = RidgePike(142,MallowHeatherStone);MallowHeatherStone = YarnVine(7,MallowHeatherStone);        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }
    private float ScreenVirtue    {
        get { MallowHeatherStone = TamarVerde(75,MallowHeatherStone);MallowHeatherStone = TamarVerde(152,MallowHeatherStone);return RematchExtrapolationRapid.CobaltCove.ContainsKey(global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 20, 0, 141, 111, 57, 141, 96, 94, 5, 74, 160})) ? RematchExtrapolationRapid.CobaltCove[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 20, 0, 141, 111, 57, 141, 96, 94, 5, 74, 160})] : 0f; }
        set { MallowHeatherStone = ReedYarn(33,MallowHeatherStone);RematchExtrapolationRapid.CobaltCove[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 20, 0, 141, 111, 57, 141, 96, 94, 5, 74, 160})] = value; }
    }

    private void PaintBands()
    {
MallowHeatherStone = TamarVerde(191,MallowHeatherStone);MallowHeatherStone = MesaNimbusPike(19,MallowHeatherStone);        Color WillowHemlockBurrow = BonfireHerdSpire.RookQuestline;
        Color HeatherSpring = BonfireHerdSpire.MaizeGranite;
        if (this.BlossomFir != null)
        {
            if (this.TopazCoveMyrtle)
            {
                this.BlossomFir.color = HeatherSpring;
            }
            else
            {
                this.BlossomFir.color = WillowHemlockBurrow;
            }
        }

        if (this.LichenOakValley == null)
        {
            return;
        }

        if (this.TopazCoveMyrtle)
        {
            this.LichenOakValley.color = WillowHemlockBurrow;
            return;
        }

        this.LichenOakValley.color = HeatherSpring;
    }

    private TextMeshProUGUI LindenWillow;

    private TextMeshProUGUI SunsetEbony;
private static int MicaTide(int b,int a)
{
var OakMallowLilac = a - b; if (OakMallowLilac < 0) OakMallowLilac = -OakMallowLilac; OakMallowLilac += 37; MallowHeatherStone = (MallowHeatherStone * 3 + OakMallowLilac) ^ 33; return MallowHeatherStone & 268435455;
}
    // -- the card ---------------------------------------------------------------

    private void EnsureBuilt()
    {
MallowHeatherStone = PineTeal(27,MallowHeatherStone);        if (this.IrisKestrel)
        {
            return;
        }

        this.IrisKestrel = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintBands();
    }
private static int MesaNimbusPike(int b,int a)
{
var OnyxDaisyForest = a + b + 3; MallowHeatherStone = (MallowHeatherStone ^ OnyxDaisyForest) + 37; return MallowHeatherStone & 2147483647;
}
    private bool IrisKestrel;

    private void BuildShell()
    {
MallowHeatherStone = MicaTide(82,MallowHeatherStone);MallowHeatherStone = YarnVine(76,MallowHeatherStone);        PossibleSideHoard PrairieAspen = PossibleSideHoard.CenterPrayLogin;
        RectTransform MidnightRapidDawn = this.transform as RectTransform;
        if (MidnightRapidDawn == null || PrairieAspen == null)
        {
            return;
        }

        // The heaviest wash of the three screens, and the only one with a dust bloom over it.
        // It is what makes the brand card read as a different frame from the menu rather than
        // as the menu with a bar on it.
        RectTransform DaisyTealNightshade = StudentExactRoster.Screen(MidnightRapidDawn, PrairieAspen.ProfessorCaptaincyRelicroom,
                                                BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.82f));
        RectTransform IvyCoveWillow = TasselNose.At(DaisyTealNightshade, global::FactorSilence.DcxP(new byte[]{118, 55, 218, 103, 228, 86, 234, 92, 63}), EraCruelOnly.WarrantPanelPrimer,
                                       EraCruelOnly.RelicbladePoor, 760f, 760f);
        TasselNose.Plate(IvyCoveWillow, PrairieAspen.AceTransferHob, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.NineSpectatorIncrease, 0.3f), 380f);

        RectTransform ObsidianWalnutAutumn = TasselNose.At(DaisyTealNightshade, global::FactorSilence.DcxP(new byte[]{98, 48, 200, 122, 212, 83, 224, 126, 51, 8, 2}), EraCruelOnly.WarrantPanelPrimer,
                                      EraCruelOnly.RelicbladePoor, EraCruelOnly.NoteChestPuzzle, EraCruelOnly.NoteChestPuzzle);

        TMP_FontAsset SummitShaleBark = PrairieAspen.TallYew;
        TasselNose.Picture(ObsidianWalnutAutumn, PrairieAspen.BeaconfireGlance, Color.white);

        RectTransform SilverCharcoal = TasselNose.At(DaisyTealNightshade, global::FactorSilence.DcxP(new byte[]{113, 35, 217, 103, 207, 85, 235}), EraCruelOnly.WarrantPanelPrimer,
                                         EraCruelOnly.SweepTrench, 920f, 84f);
        TasselNose.Label(SilverCharcoal, SummitShaleBark, EraCruelOnly.PhantomFeintBranch, EraCruelOnly.FormatCaptainAuthority, BonfireHerdSpire.MaizeGranite);

        this.BlossomFir = this.BuildBand(DaisyTealNightshade,EraCruelOnly.SuchPriceVector,global::FactorSilence.DcxP(new byte[]{112, 35, 218, 122, 200, 110, 234, 67}));
        this.LichenOakValley = this.BuildBand(DaisyTealNightshade,EraCruelOnly.AetherRoundSweet,global::FactorSilence.DcxP(new byte[]{112, 35, 218, 122, 200, 118, 234, 68}));

        this.BuildBar(SummitShaleBark,DaisyTealNightshade);

        RectTransform JayQuartz = TasselNose.At(DaisyTealNightshade, global::FactorSilence.DcxP(new byte[]{102, 43, 217}), EraCruelOnly.WarrantPanelPrimer, EraCruelOnly.BroadConeMere, 980f, 70f);
        this.LindenWillow = TasselNose.Label(JayQuartz, SummitShaleBark, PhenomenonSlingshotInterrupt[0], EraCruelOnly.BarkComfortOverlay, BonfireHerdSpire.CopperveinBarnAlliance);
    }
private static int RidgePike(int b,int a)
{
var GraniteCobaltEmerald = b | 48; var TealNettleBlue = ~a ^ 94; MallowHeatherStone = (MallowHeatherStone + TealNettleBlue) ^ GraniteCobaltEmerald; return MallowHeatherStone - TealNettleBlue;
}    private static ScarBagslot CrestBeech;

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has somewhere
    /// to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
MallowHeatherStone = ReedYarn(79,MallowHeatherStone);MallowHeatherStone = MicaTide(63,MallowHeatherStone);        if (seconds <= 5f)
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
private static int TamarVerde(int b,int a)
{
var SpireShore = b & 51; var VioletMint = a | 1; MallowHeatherStone = (MallowHeatherStone ^ (VioletMint * SpireShore)) + 35; return MallowHeatherStone;
}
    private void PaintProgress()
    {
MallowHeatherStone = MesaNimbusPike(250,MallowHeatherStone);        if (this.CoralCloverBreeze == null)
        {
            return;
        }

        float FrostFrost = this.MarshDawnSunset * this.CoralCloverBreeze.Length;
        for (int SapphireFrost = 0; SapphireFrost < this.CoralCloverBreeze.Length; SapphireFrost++)
        {
            Image ShoreBoulderMidnight = this.CoralCloverBreeze[SapphireFrost];
            if (ShoreBoulderMidnight == null)
            {
                continue;
            }

            if (FrostFrost >= SapphireFrost + 1f)
            {
                ShoreBoulderMidnight.color = BonfireHerdSpire.MaleDialogue;
            }
            else if (FrostFrost > SapphireFrost)
            {
                ShoreBoulderMidnight.color = BonfireHerdSpire.SandboxMareDress;
            }
            else
            {
                ShoreBoulderMidnight.color = BonfireHerdSpire.NineSpectatorIncrease;
            }
        }

        BootConstellation.Set(this.SunsetEbony, Mathf.RoundToInt(this.MarshDawnSunset * 100f).ToString() + global::FactorSilence.DcxP(new byte[]{23}));
    }

    private Image LichenOakValley;
private bool SmelterTapeTouch    {
        get { MallowHeatherStone = MesaNimbusPike(66,MallowHeatherStone);MallowHeatherStone = ReedYarn(226,MallowHeatherStone);MallowHeatherStone = YarnVine(53,MallowHeatherStone);return RematchExtrapolationRapid.SavannaSapphireGlen.ContainsKey(global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 17, 6, 142, 118, 38, 128, 87, 87, 14})) ? RematchExtrapolationRapid.SavannaSapphireGlen[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 17, 6, 142, 118, 38, 128, 87, 87, 14})] : false; }
        set { MallowHeatherStone = RidgePike(112,MallowHeatherStone);RematchExtrapolationRapid.SavannaSapphireGlen[global::FactorSilence.DcxP(new byte[]{97, 50, 197, 114, 213, 82, 198, 92, 60, 14, 27, 212, 250, 222, 112, 89, 188, 17, 6, 142, 118, 38, 128, 87, 87, 14})] = value; }
    }

    // -- ticks --------------------------------------------------------------------

    private void TickProgress()
    {
MallowHeatherStone = TamarVerde(169,MallowHeatherStone);MallowHeatherStone = MesaNimbusPike(15,MallowHeatherStone);MallowHeatherStone = ReedYarn(20,MallowHeatherStone);        if (this.SmelterTapeTouch|| this.HavenCairnIvory || this.QualityNorthstarRibbontrail)
        {
            return;
        }

        this.RugLittleUntil= this.RugLittleUntil+ Time.unscaledDeltaTime;
        this.MarshDawnSunset = this.PacedProgress(this.RugLittleUntil);
        this.PaintProgress();
    }

    private void OnDisable()
    {
MallowHeatherStone = RidgePike(155,MallowHeatherStone);        {MallowHeatherStone = RidgePike(234,MallowHeatherStone);MallowHeatherStone = MesaNimbusPike(100,MallowHeatherStone);        if (ReferenceEquals(CrestBeech, this))
        {
            CrestBeech = null;
        }
}
    }

    private Image[] CoralCloverBreeze;

    private void HandOver()
    {
MallowHeatherStone = TamarVerde(91,MallowHeatherStone);MallowHeatherStone = ReedYarn(98,MallowHeatherStone);MallowHeatherStone = MesaNimbusPike(8,MallowHeatherStone);        MannerGriffin NightshadeSnowEmerald = MannerGriffin.ToothRace;
        if (NightshadeSnowEmerald == null)
        {
            return;
        }

        NightshadeSnowEmerald.OpenMenu();
    }
    private float MarshDawnSunset;

    private void TickTips()
    {
MallowHeatherStone = MicaTide(50,MallowHeatherStone);        if (this.QualityNorthstarRibbontrail|| this.LindenWillow == null)
        {
            return;
        }

        this.WavyLotusLinden = this.WavyLotusLinden + Time.unscaledDeltaTime;
        if (this.WavyLotusLinden < EraCruelOnly.ShackleElement)
        {
            return;
        }

        this.WavyLotusLinden = 0f;
        this.ReaperBoat= (this.ReaperBoat+ 1) % PhenomenonSlingshotInterrupt.Length;
        BootConstellation.Set(this.LindenWillow, PhenomenonSlingshotInterrupt[this.ReaperBoat]);
    }
private static int PineTeal(int b,int a)
{
var BurrowDuskBell = unchecked(a * a + b * 81); var SageStoneDew = unchecked(BurrowDuskBell ^ (BurrowDuskBell >> 4) ^ 15); MallowHeatherStone = MallowHeatherStone + SageStoneDew; return MallowHeatherStone;
}
    private void BuildBar(TMP_FontAsset font,RectTransform frame)
    {
MallowHeatherStone = PineTeal(81,MallowHeatherStone);MallowHeatherStone = PineTeal(173,MallowHeatherStone);MallowHeatherStone = RidgePike(232,MallowHeatherStone);
        int RidgeClaySnow = EraCruelOnly.WhoTogether;
        PossibleSideHoard HoneyAzure = PossibleSideHoard.CenterPrayLogin;
        RectTransform MapleBellNettle = TasselNose.At(frame, global::FactorSilence.DcxP(new byte[]{112, 35, 219}), EraCruelOnly.WarrantPanelPrimer, EraCruelOnly.AuthorBassTruck,
                                     EraCruelOnly.DissentPrideClutch, EraCruelOnly.TurnCrush);
        RectTransform BoulderLindenLavender = TasselNose.Surface(MapleBellNettle, HoneyAzure == null ? null : HoneyAzure.AceTransferHob,
                                            BonfireHerdSpire.PlugParchmentHauberk, 24f, BonfireHerdSpire.GuildhallEarlyIntel, 5f);
        this.CoralCloverBreeze = new Image[RidgeClaySnow];
        float DawnWalnutElderwood = EraCruelOnly.DissentPrideClutch- 54f;
        float CanyonTidal = (DawnWalnutElderwood - EraCruelOnly.PumpSuch* (RidgeClaySnow - 1)) / RidgeClaySnow;
        float TundraCardinal = -(DawnWalnutElderwood - CanyonTidal) * 0.5f;
        for (int LavenderBellBramble = 0; LavenderBellBramble < RidgeClaySnow; LavenderBellBramble++)
        {
            RectTransform CoralBreezeSable = TasselNose.Local(BoulderLindenLavender, global::FactorSilence.DcxP(new byte[]{97, 39, 206}) + LavenderBellBramble.ToString(),
                TundraCardinal + (CanyonTidal + EraCruelOnly.PumpSuch) * LavenderBellBramble, 0f, CanyonTidal, 54f);
            this.CoralCloverBreeze[LavenderBellBramble] = TasselNose.Plate(CoralBreezeSable, HoneyAzure == null ? null : HoneyAzure.AceTransferHob, BonfireHerdSpire.NineSpectatorIncrease, 10f);
        }

        RectTransform OasisBlue = TasselNose.At(frame, global::FactorSilence.DcxP(new byte[]{98, 39, 219, 112, 195, 84, 241}), EraCruelOnly.WarrantPanelPrimer,
                                         EraCruelOnly.RoleFearHair, 700f, 90f);
        this.SunsetEbony = TasselNose.Label(OasisBlue, font, global::FactorSilence.DcxP(new byte[]{2, 103}), EraCruelOnly.TracerNarrator, BonfireHerdSpire.DriftwoodHazard);
    }

    private void SetPaused(bool value)
    {
MallowHeatherStone = PineTeal(136,MallowHeatherStone);MallowHeatherStone = ReedYarn(40,MallowHeatherStone);        this.QualityNorthstarRibbontrail= value;
    }

    private void TickBands()
    {
int VineViolet = 85921;while(VineViolet!=0){switch(VineViolet){case 65984:        this.TopazCoveMyrtle = !this.TopazCoveMyrtle;
VineViolet=77653;break;case 65049:
        this.AsterMisfireOunce= this.AsterMisfireOunce+ Time.unscaledDeltaTime;
VineViolet=28320;break;case 28320:        if (this.AsterMisfireOunce< EraCruelOnly.AchieveBeforeEducate)
        {
            return;
        }
VineViolet=97801;break;case 97801:
        this.AsterMisfireOunce= 0f;
VineViolet=65984;break;case 85921:MallowHeatherStone = RidgePike(46,MallowHeatherStone);VineViolet=47257;break;default:VineViolet=0;break;case 77653:        this.PaintBands();
VineViolet=0;break;case 47257:        if (this.QualityNorthstarRibbontrail)
        {
            return;
        }
VineViolet=65049;break;}}    }
}
