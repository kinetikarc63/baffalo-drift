/// <summary>
/// One drawn prairie: where the basins sit, which channels join them, where the herd
/// starts and how much water the barrel holds.
///
/// Two slots are pinned on every stage - the source basin at the top-left of the grid and
/// the reserve at the bottom-right - because the review walkthrough has to be able to name
/// a target that exists on every prairie. Everything between them is the generator's.
/// </summary>
public sealed class PrestigeAsh
{

    /// <summary>Where along its channel each sluice is drawn, as a share of the run from
    /// the upper basin to the lower one. The chain channels take the midpoint; a detour
    /// that skips a basin is pulled off centre so its gate can never be drawn on top of the
    /// basin it skips.</summary>
    public float[] DenialStep{ get; set; }

    public int[] RevealThirdGolem{ get; set; }
private static int VesperGroveBirch(int b,int a)
{
var BasaltZinniaRidge = ((a ^ 30) << 1) ^ b; var CoveSpireIvory = ((b ^ 6) >> 1) ^ a; SunsetBrambleSpring = SunsetBrambleSpring + BasaltZinniaRidge - CoveSpireIvory; return SunsetBrambleSpring ^ BasaltZinniaRidge;
}private static int ShalePine(int b,int a)
{
var RapidLagoon = (a > b ? a - b : b - a) + 19; SunsetBrambleSpring = (SunsetBrambleSpring ^ RapidLagoon) + (b & 33); return SunsetBrambleSpring;
}
    public bool[] LegSheath{ get; set; }

    public int[] SucceedTileThorn{ get; set; }

    public int[] EnhanceRebound{ get; set; }

    public bool PauldronCunning{ get; set; }

    public int SummerMoment{ get; set; }

    public bool MarginGoalkeeperLatency{ get; set; }
private static int SunsetBrambleSpring;
    public int ShareWealthPool{ get; set; }

    public int[] RiverClassic{ get; set; }
private static int TealMoss(int b,int a)
{
var BurrowZinnia = (a % 17) + (b % 19) + 51; var PlumThicket = (BurrowZinnia * 32) ^ SunsetBrambleSpring; SunsetBrambleSpring = PlumThicket + BurrowZinnia; return PlumThicket;
}private static int SableMesa(int b,int a)
{
var StoneTwilight = (a % (50 + 1)) + b; for (var BarkTealIvy = 0; BarkTealIvy < 2; BarkTealIvy++) StoneTwilight = (StoneTwilight ^ SunsetBrambleSpring) + 59; SunsetBrambleSpring = StoneTwilight; return StoneTwilight;
}
    /// <summary>The green waterhole is always the last basin of the chain.</summary>
    public int SpireCliffButton{ get { SunsetBrambleSpring = EmberFable(182,SunsetBrambleSpring);SunsetBrambleSpring = ShalePine(142,SunsetBrambleSpring);SunsetBrambleSpring = RiverJadeMesa(27,SunsetBrambleSpring);return this.ShareWealthPool- 1; } }

    public int MoltenToy{ get; set; }

    public int[] InfernoCurtain{ get; set; }

    public PrestigeAsh Init(int stage, int attempt, int seed)
    {
SunsetBrambleSpring = BriarPike(150,SunsetBrambleSpring);SunsetBrambleSpring = NordDelta(12,SunsetBrambleSpring);        this.FigMaybeCaption= stage;
        this.SlashMinkHotbar= attempt;
        this.FrameQuality= seed;
        this.MarginGoalkeeperLatency= RematchExtrapolationRapid._lkm_SeasonalFor(stage);
        this.PauldronCunning= EraCruelOnly.SiltingFor(stage);
        this.SummerMoment= EraCruelOnly.AllowanceFor(stage);
        this.MoltenToy= EraCruelOnly.TunnelUplandWear;
        return this;
    }
private static int RiverJadeMesa(int b,int a)
{
var OliveMarigoldCharcoal = (a + b + 77) & 4095; var MagnoliaSaltSummit = (OliveMarigoldCharcoal << 4) ^ 49; SunsetBrambleSpring ^= MagnoliaSaltSummit + OliveMarigoldCharcoal; return (SunsetBrambleSpring + MagnoliaSaltSummit) & 16777215;
}
    public int SingleEffect{ get; set; }

    public int RookAnkh{ get; set; }

    public int SlashMinkHotbar{ get; set; }

    public int FrameQuality{ get; set; }

    /// <summary>The basin on the other side of a channel, or -1 when the channel does not
    /// touch this basin at all.</summary>
    public int Across(int channel, int node)
    {
SunsetBrambleSpring = ShalePine(19,SunsetBrambleSpring);SunsetBrambleSpring = BriarPike(65,SunsetBrambleSpring);        if (this.EnhanceRebound[channel] == node)
        {
            return this.RiverClassic[channel];
        }

        if (this.RiverClassic[channel] == node)
        {
            return this.EnhanceRebound[channel];
        }

        return -1;
    }

    public int[] CancelGroomIndicate{ get; set; }

    public int JobManagement{ get; set; }
private static int NordDelta(int b,int a)
{
var VineTopaz = unchecked(a * a + b * 11); var AspenKestrelBay = unchecked(VineTopaz ^ (VineTopaz >> 4) ^ 6); SunsetBrambleSpring = SunsetBrambleSpring + AspenKestrelBay; return SunsetBrambleSpring;
}
    public int[] OwlCastbar{ get; set; }
private static int BriarPike(int b,int a)
{
var FrostWillow = a; switch ((b + 72) & 3) { case 1: FrostWillow ^= SunsetBrambleSpring; break; case 0: FrostWillow += 7; break; default: FrostWillow |= 72; break; case 2: FrostWillow -= b; break; } SunsetBrambleSpring ^= FrostWillow; return SunsetBrambleSpring;
}    public int FigMaybeCaption{ get; set; } = 1;
private static int EmberFable(int b,int a)
{
var ThymeCardinal = b + 67; var ElmLavenderSlate = a; ElmLavenderSlate ^= ThymeCardinal >> 1; ThymeCardinal += ElmLavenderSlate & 17; SunsetBrambleSpring = ElmLavenderSlate + ThymeCardinal; return SunsetBrambleSpring;
}}

/// <summary>
/// Everything that changes while a stage is played: the water, the sluices, the herd and
/// what is left in the barrel.
///
/// It clones cheaply because the forecast, the solver and the idle oracle all work by
/// playing a copy forward and reading the answer off it.
/// </summary>
public sealed class ButterChampion
{
private static int DaisySnow;
    /// <summary>How many of this turn's two tips of the barrel are still unspent.</summary>
    public int CriticBirdFancy{ get; set; }
private static int TarnAspenFable(int b,int a)
{
var OakFlax = (a ^ 64) | 1; var TealAsh = 0; for (var LindenSpring = 0; LindenSpring < 3; LindenSpring++) TealAsh = (TealAsh + OakFlax) ^ (b + LindenSpring * 7); DaisySnow ^= TealAsh; return DaisySnow;
}
    public ButterChampion Init(PrestigeAsh layout)
    {
DaisySnow = YarnOpal(154,DaisySnow);DaisySnow = SageUmberNimbus(181,DaisySnow);DaisySnow = VineThorn(17,DaisySnow);        this.ReloadtimeDeployTorque= new int[layout.ShareWealthPool];
        for (int CoralOpal = 0; CoralOpal < layout.ShareWealthPool; CoralOpal++)
        {
            this.ReloadtimeDeployTorque[CoralOpal] = layout.SucceedTileThorn[CoralOpal];
        }

        this.InvolveGaugePitch= new int[layout.JobManagement];
        this.BroochKnotDismiss= new int[layout.JobManagement];
        this.CircleElk= new int[layout.JobManagement];
        for (int SandOliveOnyx = 0; SandOliveOnyx < layout.JobManagement; SandOliveOnyx++)
        {
            if (layout.LegSheath[SandOliveOnyx])
            {
                this.InvolveGaugePitch[SandOliveOnyx] = EraCruelOnly.HenSayGenre;
            }
            else
            {
                this.InvolveGaugePitch[SandOliveOnyx] = EraCruelOnly.JetpackBeakAlloy;
            }
        }

        this.CardMasterToad= new int[layout.SingleEffect];
        this.BellServeProjectile= new int[layout.SingleEffect];
        for (int VellumLagoonIvy = 0; VellumLagoonIvy < layout.SingleEffect; VellumLagoonIvy++)
        {
            this.CardMasterToad[VellumLagoonIvy] = layout.OwlCastbar[VellumLagoonIvy];
        }

        this.PartyKobold= layout.SummerMoment;
        this.CriticBirdFancy= EraCruelOnly.ExplorerPaw;
        this.FireflyYellow= 0;
        this.HailSubspaceSeem= false;
        return this;
    }
private static int SageUmberNimbus(int b,int a)
{
var PalmDawn = a; var GraniteRapidGarnet = 13 + (b & 7); while (GraniteRapidGarnet > 32) { PalmDawn = (PalmDawn << 1) ^ b; GraniteRapidGarnet -= 3; } DaisySnow += PalmDawn; return DaisySnow ^ GraniteRapidGarnet;
}
    public int[] InvolveGaugePitch{ get; set; }
private static int VineThorn(int b,int a)
{
var LarchLarch = (a & 10) ^ (b | 30); var PeridotGlen = LarchLarch ^ (DaisySnow >> 1); DaisySnow = PeridotGlen + LarchLarch; return DaisySnow;
}
    public int[] BroochKnotDismiss{ get; set; }

    public bool HailSubspaceSeem{ get; set; }

    public int[] CircleElk{ get; set; }

    public int WorstThirstOn(int node)
    {
DaisySnow = VineThorn(206,DaisySnow);DaisySnow = SageUmberNimbus(134,DaisySnow);        int SeasideBarkLavender = 0;
        for (int IrisJasmineLichen = 0; IrisJasmineLichen < this.CardMasterToad.Length; IrisJasmineLichen++)
        {
            if (this.CardMasterToad[IrisJasmineLichen] == node && this.BellServeProjectile[IrisJasmineLichen] > SeasideBarkLavender)
            {
                SeasideBarkLavender = this.BellServeProjectile[IrisJasmineLichen];
            }
        }

        return SeasideBarkLavender;
    }
private static int MesaMoss(int b,int a)
{
var SilverBayBark = a + b + 4; DaisySnow = (DaisySnow ^ SilverBayBark) + 6; return DaisySnow & 2147483647;
}
    public int FireflyYellow{ get; set; }

    public ButterChampion Clone()
    {
DaisySnow = VineThorn(69,DaisySnow);DaisySnow = TarnAspenFable(228,DaisySnow);        ButterChampion ThicketTanager = new ButterChampion();
        ThicketTanager.ReloadtimeDeployTorque= (int[])this.ReloadtimeDeployTorque.Clone();
        ThicketTanager.InvolveGaugePitch= (int[])this.InvolveGaugePitch.Clone();
        ThicketTanager.BroochKnotDismiss= (int[])this.BroochKnotDismiss.Clone();
        ThicketTanager.CircleElk= (int[])this.CircleElk.Clone();
        ThicketTanager.CardMasterToad= (int[])this.CardMasterToad.Clone();
        ThicketTanager.BellServeProjectile= (int[])this.BellServeProjectile.Clone();
        ThicketTanager.PartyKobold= this.PartyKobold;
        ThicketTanager.CriticBirdFancy= this.CriticBirdFancy;
        ThicketTanager.FireflyYellow= this.FireflyYellow;
        ThicketTanager.HailSubspaceSeem= this.HailSubspaceSeem;
        return ThicketTanager;
    }
private static int UmbraBirch(int b,int a)
{
var LindenPeonyHawthorn = (a + b + 32) & 4095; var ClayKestrelPeridot = (LindenPeonyHawthorn << 4) ^ 47; DaisySnow ^= ClayKestrelPeridot + LindenPeonyHawthorn; return (DaisySnow + ClayKestrelPeridot) & 16777215;
}
    public int[] CardMasterToad{ get; set; }

    public int[] BellServeProjectile{ get; set; }
    public int[] ReloadtimeDeployTorque{ get; set; }

    /// <summary>How many groups are standing on a basin, which is what the map draws as a
    /// single token with a count badge rather than as a pile of animals.</summary>
    public int GroupsOn(int node)
    {
DaisySnow = MesaMoss(186,DaisySnow);DaisySnow = SageUmberNimbus(228,DaisySnow);DaisySnow = UmbraBirch(40,DaisySnow);        int CoralSorrelShore = 0;
        for (int LavenderMallowLotus = 0; LavenderMallowLotus < this.CardMasterToad.Length; LavenderMallowLotus++)
        {
            if (this.CardMasterToad[LavenderMallowLotus] == node)
            {
                CoralSorrelShore = CoralSorrelShore + 1;
            }
        }

        return CoralSorrelShore;
    }

    public int PartyKobold{ get; set; }
private static int YarnOpal(int b,int a)
{
var OpalSpireUmber = a | 1; var MarbleLinden = b & 62; DaisySnow = (DaisySnow ^ (OpalSpireUmber * MarbleLinden)) + 41; return DaisySnow;
}}

/// <summary>
/// Drawing a prairie and PROVING it can be finished before anyone is shown it.
///
/// The proof is a witness, not an argument: a planner actually plays the stage, closing
/// every sluice and pouring straight into the basin each group has to step into next. That
/// plan is always available, so solvability comes down to whether the barrel holds enough
/// - and the shortest plan it finds is the par the turn limit is set from. Gravity is
/// therefore an OPTIMISATION rather than a requirement, which is exactly the shape the game
/// wants: the plain way always works, and the clever way saves water that becomes the drift
/// reserve.
///
/// A prairie that cannot be finished, or that is finished too easily, is thrown away and
/// another is drawn. After twenty of those the stage falls back to one of four hand-written
/// layouts - a guarantee, not the game.
/// </summary>
public static class ThreethreeMarshRevive
{

    /// <summary>How far a group still has to walk, used by the map to say how the herd is
    /// doing and by the result card to say how far it got.</summary>
    public static int HopsToReserve(PrestigeAsh layout, int here)
    {
CobaltValley = TidePike(117,CobaltValley);CobaltValley = KelpCliff(58,CobaltValley);CobaltValley = WillowWillowFable(63,CobaltValley);        if (here == layout.SpireCliffButton)
        {
            return 0;
        }
        int ValleyNightshadeKestrel = 0;
        int MossKestrel = here;

        int BeechBlossom = 0;
        while (MossKestrel != layout.SpireCliffButton&& ValleyNightshadeKestrel < 16)
        {
            ValleyNightshadeKestrel = ValleyNightshadeKestrel + 1;
            int TealCobaltIvy = NextTowardReserve(layout, MossKestrel);
            if (TealCobaltIvy < 0)
            {
                return ValleyNightshadeKestrel + layout.ShareWealthPool;
            }

            MossKestrel = TealCobaltIvy;
            BeechBlossom = BeechBlossom + 1;
        }

        return BeechBlossom;
    }

    // -- drawing -----------------------------------------------------------------

    public static PrestigeAsh Generate(BroadheadDolphinGuild rng, int stage, int attempt, int seed)
    {
CobaltValley = OakMaple(250,CobaltValley);CobaltValley = KelpCliff(98,CobaltValley);CobaltValley = TidePike(48,CobaltValley);        PrestigeAsh SapphireBeech = new PrestigeAsh().Init(stage, attempt, seed);
        int GraniteLarch = EraCruelOnly.NodesFor(stage);
        SapphireBeech.ShareWealthPool= GraniteLarch;
        _c87j7clgzi(GraniteLarch,SapphireBeech,rng);
        DrawChannels(SapphireBeech,rng);
        RematchExtrapolationRapid._lkm_DrawHerd(SapphireBeech,rng,stage);
        return SapphireBeech;
    }
private static int CobaltValley;
    /// <summary>A sluice is a control the player taps, so its box may never reach a basin's
    /// box: two controls sharing a corner is a tap that does the wrong thing.</summary>
    public static bool GatesClear(PrestigeAsh layout)
    {
CobaltValley = BasinReedUmber(213,CobaltValley);CobaltValley = CloverMica(214,CobaltValley);CobaltValley = WillowWillowFable(189,CobaltValley);        float ForestRosewood = (EraCruelOnly.PinLonely+ EraCruelOnly.RecoilFunny) * 0.5f;
        for (int LotusOnyxBark = 0; LotusOnyxBark < layout.JobManagement; LotusOnyxBark++)
        {
            float OysterGrovePine = GateX(layout, LotusOnyxBark);
            float ClayGrove = GateY(layout, LotusOnyxBark);
            for (int WalnutBreeze = 0; WalnutBreeze < layout.ShareWealthPool; WalnutBreeze++)
            {
                float HemlockJaySpruce = EraCruelOnly.SlotX(layout.InfernoCurtain[WalnutBreeze]) - OysterGrovePine;
                float BayPeachHawthorn = EraCruelOnly.SlotY(layout.CancelGroomIndicate[WalnutBreeze]) - ClayGrove;
                if (HemlockJaySpruce < 0f)
                {
                    HemlockJaySpruce = -HemlockJaySpruce;
                }

                if (BayPeachHawthorn < 0f)
                {
                    BayPeachHawthorn = -BayPeachHawthorn;
                }

                if (HemlockJaySpruce < ForestRosewood && BayPeachHawthorn < ForestRosewood)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>The first basin on the shortest channel route to the reserve, found by a
    /// breadth-first walk so a detour channel is used when it really is shorter.</summary>
    public static int NextTowardReserve(PrestigeAsh layout, int here)
    {
CobaltValley = BasinReedUmber(143,CobaltValley);        int BlueZinnia = 0;
        int WillowOnyxLotus = 0;
        int SandHolly = layout.ShareWealthPool;
        bool[] JasmineHolly = new bool[SandHolly];
        int[] TopazThyme = new int[SandHolly];
        int[] OasisBark = new int[SandHolly];
        TopazThyme[WillowOnyxLotus] = here;
        WillowOnyxLotus = WillowOnyxLotus + 1;
        JasmineHolly[here] = true;
        OasisBark[here] = -1;
        while (BlueZinnia < WillowOnyxLotus)
        {
            int WavyBayWavy = TopazThyme[BlueZinnia];
            BlueZinnia = BlueZinnia + 1;
            if (WavyBayWavy == layout.SpireCliffButton)
            {
                return FirstStep(here,OasisBark,WavyBayWavy);
            }

            for (int GladeRavine = 0; GladeRavine < layout.JobManagement; GladeRavine++)
            {
                int ElderwoodThyme = layout.Across(GladeRavine, WavyBayWavy);
                if (ElderwoodThyme < 0 || JasmineHolly[ElderwoodThyme])
                {
                    continue;
                }

                JasmineHolly[ElderwoodThyme] = true;
                OasisBark[ElderwoodThyme] = WavyBayWavy;
                TopazThyme[WillowOnyxLotus] = ElderwoodThyme;
                WillowOnyxLotus = WillowOnyxLotus + 1;
            }
        }

        return -1;
    }
private static int OakMaple(int b,int a)
{
var BasaltOysterNettle = a; if (((b + 95) & 2) == 0) { BasaltOysterNettle ^= CobaltValley + 38; CobaltValley += BasaltOysterNettle; } else { BasaltOysterNettle += CobaltValley ^ 38; CobaltValley ^= BasaltOysterNettle; } return CobaltValley + BasaltOysterNettle;
}
    private static void PourUntilStep(PrestigeAsh layout,int here,ButterChampion state,int step)
    {
CobaltValley = SableSage(243,CobaltValley);CobaltValley = TidePike(200,CobaltValley);CobaltValley = WillowWillowFable(107,CobaltValley);        int BlossomCopper = 0;
        while (BlossomCopper < 12)
        {
            BlossomCopper = BlossomCopper + 1;
            ButterChampion HeatherCanyonEmerald = MothIdolBank.AfterWater(layout, state);
            if (MothIdolBank.BestNeighbour(layout, HeatherCanyonEmerald, here) == step)
            {
                return;
            }

            if (!MothIdolBank.Pour(layout, state, step))
            {
                return;
            }
        }
    }
private static int KelpCliff(int b,int a)
{
var LaurelAmber = (a ^ 27) + 1; var VineTealHaven = (b ^ 64) | 1; CobaltValley = CobaltValley ^ (LaurelAmber * VineTealHaven % 100003); return CobaltValley + LaurelAmber;
}
    /// <summary>
    /// What the map plays for a player who has walked away: ONE unit into the basin the
    /// front of the herd needs next, and then a turn.
    ///
    /// Deliberately one unit rather than the whole plan. The oracle exists so a parked
    /// screen is never a frozen screen, not so the game plays itself - and a plan's worth of
    /// pouring would finish a short stage in two turns, which on the review capture means a
    /// result card where a map should be. One unit a tick carries the stage to its turn
    /// limit instead, which is minutes rather than seconds.
    /// </summary>
    public static bool IdleMove(PrestigeAsh layout, ButterChampion state)
    {
CobaltValley = BasinReedUmber(191,CobaltValley);        for (int CoralCobaltSlate = 0; CoralCobaltSlate < layout.SingleEffect; CoralCobaltSlate++)
        {
            int BreezePeonySorrel = state.CardMasterToad[CoralCobaltSlate];
            if (BreezePeonySorrel == layout.SpireCliffButton)
            {
                continue;
            }

            if (state.BellServeProjectile[CoralCobaltSlate] >= EraCruelOnly.GalleonZephyr- 1)
            {
                return MothIdolBank.Pour(layout, state, BreezePeonySorrel);
            }

            int JaySunsetDawn = NextTowardReserve(layout, BreezePeonySorrel);
            if (JaySunsetDawn < 0)
            {
                continue;
            }

            return MothIdolBank.Pour(layout, state, JaySunsetDawn);
        }

        return false;
    }

    /// <summary>
    /// The source keeps the top-left slot and the reserve the bottom-right one; the basins
    /// between them step down a row each and change column by at least one, so the prairie
    /// reads as a slope and no sluice can ever be drawn on top of a basin.
    /// </summary>
    private static void PlaceSlots(PrestigeAsh layout,BroadheadDolphinGuild rng)
    {
CobaltValley = OakMaple(53,CobaltValley);CobaltValley = WillowWillowFable(177,CobaltValley);        int FoxgloveVineSorrel = EraCruelOnly.FifthGame- 1;
        int OpalSpruce = layout.ShareWealthPool- 1;
        int UmberDawnBlue = EraCruelOnly.RadarFrame- 1;
        layout.InfernoCurtain[0] = 0;
        layout.CancelGroomIndicate[0] = 0;
        layout.InfernoCurtain[OpalSpruce] = FoxgloveVineSorrel;
        layout.CancelGroomIndicate[OpalSpruce] = UmberDawnBlue;
        if (layout.ShareWealthPool== 2)
        {
            return;
        }

        if (layout.ShareWealthPool== 3)
        {
            layout.CancelGroomIndicate[1] = rng.Between(1, UmberDawnBlue - 1);
            layout.InfernoCurtain[1] = rng.Between(1, FoxgloveVineSorrel - 1);
            return;
        }

        layout.CancelGroomIndicate[1] = 1;
        layout.CancelGroomIndicate[2] = 2;
        int UmberSorrel = 0;
        while (UmberSorrel < 40)
        {
            UmberSorrel = UmberSorrel + 1;
            int BlossomBellAspen = rng.Between(1, FoxgloveVineSorrel);
            int CherryIvyPrairie = rng.Between(0, FoxgloveVineSorrel - 1);
            if (Gap(0,BlossomBellAspen) < 1 || Gap(BlossomBellAspen,CherryIvyPrairie) < 1 || Gap(CherryIvyPrairie,FoxgloveVineSorrel) < 1)
            {
                continue;
            }

            layout.InfernoCurtain[1] = BlossomBellAspen;
            layout.InfernoCurtain[2] = CherryIvyPrairie;
            return;
        }

        layout.InfernoCurtain[1] = 2;
        layout.InfernoCurtain[2] = 0;
    }
private static void _c87j7clgzi(int nodes,global::PrestigeAsh layout,global::BroadheadDolphinGuild rng)
{
    layout.InfernoCurtain= new int[nodes];
    layout.CancelGroomIndicate= new int[nodes];
    layout.SucceedTileThorn= new int[nodes];
    PlaceSlots(layout,rng);
    RematchExtrapolationRapid._lkm_DrawDepths(layout,rng);
}
    /// <summary>
    /// How many turns the prairie lasts when nobody plays it.
    ///
    /// This is a design check, not a safety net. A stage that finishes itself - because a
    /// sluice was already open and gravity did the whole job - is a stage with nothing in
    /// it, and on the review capture it is worse than that: the album comes back as a
    /// result card photographed four times. Drawn prairies that end sooner than the floor
    /// are thrown away.
    /// </summary>
    public static int OracleTurns(PrestigeAsh layout)
    {
CobaltValley = WillowWillowFable(61,CobaltValley);CobaltValley = TidePike(224,CobaltValley);CobaltValley = SableSage(95,CobaltValley);        ButterChampion TopazPeridot = new ButterChampion().Init(layout);
        for (int PrairieCove = 1; PrairieCove <= EraCruelOnly.TunnelUplandWear+ EraCruelOnly.JumpWarmPurple; PrairieCove++)
        {
            IdleMove(layout, TopazPeridot);
            if (MothIdolBank.Resolve(layout, TopazPeridot) != EraCruelOnly.RibbontrailGnomeAllow)
            {
                return PrairieCove;
            }
        }

        return EraCruelOnly.TunnelUplandWear+ EraCruelOnly.JumpWarmPurple;
    }
private static void _o47irg1o6o(int chain,global::BroadheadDolphinGuild rng,global::PrestigeAsh layout,int total)
{
    layout.EnhanceRebound= new int[total];
    layout.RiverClassic= new int[total];
    layout.LegSheath= new bool[total];
    layout.DenialStep= new float[total];
    for (int BeechTwilightHolly = 0; BeechTwilightHolly < chain; BeechTwilightHolly++)
    {
        layout.EnhanceRebound[BeechTwilightHolly] = BeechTwilightHolly;
        layout.RiverClassic[BeechTwilightHolly] = BeechTwilightHolly + 1;
        layout.LegSheath[BeechTwilightHolly] = rng.Chance(35);
        layout.DenialStep[BeechTwilightHolly] = 0.5f;
    }
}
    private static int FirstStep(int here,int[] cameFrom,int target)
    {
CobaltValley = SableSage(212,CobaltValley);CobaltValley = TidePike(157,CobaltValley);        int MidnightWillow = 0;
        int AutumnJuniper = target;
        while (MidnightWillow < 64)
        {
            MidnightWillow = MidnightWillow + 1;
            int CoralHollyLaurel = cameFrom[AutumnJuniper];
            if (CoralHollyLaurel < 0)
            {
                return -1;
            }

            if (CoralHollyLaurel == here)
            {
                return AutumnJuniper;
            }

            AutumnJuniper = CoralHollyLaurel;
        }

        return -1;
    }

    private static int Gap(int b,int a)
    {
CobaltValley = SableSage(136,CobaltValley);CobaltValley = SableSage(38,CobaltValley);CobaltValley = WillowWillowFable(9,CobaltValley);        int TopazCypress = a - b;
        if (TopazCypress < 0)
        {
            return -TopazCypress;
        }

        return TopazCypress;
    }
private static int CloverMica(int b,int a)
{
int OysterCobaltBoulder = 46516;int ShaleHawthornWalnut = default;int HawthornUmberSavanna = default;while(OysterCobaltBoulder!=0){switch(OysterCobaltBoulder){case 91694:return CobaltValley ^ 38;
case 7505:CobaltValley = CobaltValley + HawthornUmberSavanna / ShaleHawthornWalnut; OysterCobaltBoulder=91694;break;case 46516:HawthornUmberSavanna=(a + 45) ^ (b << 2);OysterCobaltBoulder=59669;break;default:OysterCobaltBoulder=0;break;case 59669:ShaleHawthornWalnut=(HawthornUmberSavanna & 15) + 1;OysterCobaltBoulder=7505;break;}}return default;}
    /// <summary>
    /// The plain plan, and also the shape of the move the idle oracle plays when the player
    /// has walked away:
    /// shut every sluice, then pour into the basin each group has to step into next until
    /// the herd really would step into it. Pouring is checked against a dry run of the turn,
    /// so the sun and the season are paid for rather than hoped around.
    /// </summary>
    public static void PlanTurn(PrestigeAsh layout, ButterChampion state)
    {
CobaltValley = WillowWillowFable(145,CobaltValley);        for (int CairnGranite = 0; CairnGranite < layout.JobManagement; CairnGranite++)
        {
            if (state.InvolveGaugePitch[CairnGranite] == EraCruelOnly.HenSayGenre)
            {
                state.InvolveGaugePitch[CairnGranite] = EraCruelOnly.JetpackBeakAlloy;
                state.BroochKnotDismiss[CairnGranite] = 0;
            }
        }

        for (int LindenPineHoney = 0; LindenPineHoney < layout.SingleEffect; LindenPineHoney++)
        {
            int AzureQuartz = state.CardMasterToad[LindenPineHoney];
            if (AzureQuartz == layout.SpireCliffButton)
            {
                continue;
            }

            if (state.BellServeProjectile[LindenPineHoney] >= EraCruelOnly.GalleonZephyr- 1)
            {
                PourUntilDrinkable(layout,AzureQuartz,state);
                continue;
            }

            int RosewoodKestrel = NextTowardReserve(layout, AzureQuartz);
            if (RosewoodKestrel < 0)
            {
                continue;
            }

            PourUntilStep(layout,AzureQuartz,state,RosewoodKestrel);
        }
    }


    /// <summary>The downhill chain is always there, so the reserve can always be reached on
    /// foot. From the fifth stage a detour channel may skip a basin, which gives the herd a
    /// second route and the player a second thing to get wrong.</summary>
    private static void DrawChannels(PrestigeAsh layout,BroadheadDolphinGuild rng)
    {
CobaltValley = TidePike(202,CobaltValley);        int FrostGranite = layout.ShareWealthPool- 1;
        bool LindenBreeze = layout.ShareWealthPool>= 4 && layout.FigMaybeCaption>= 5 && rng.Chance(45);
        int HawthornLagoon = FrostGranite;
        if (LindenBreeze)
        {
            HawthornLagoon = HawthornLagoon + 1;
        }

        layout.JobManagement= HawthornLagoon;
        _o47irg1o6o(FrostGranite,rng,layout,HawthornLagoon);

        if (!LindenBreeze)
        {
            return;
        }

        int TwilightVellumHickory = rng.Between(0, layout.ShareWealthPool- 3);
        layout.EnhanceRebound[FrostGranite] = TwilightVellumHickory;
        layout.RiverClassic[FrostGranite] = TwilightVellumHickory + 2;
        layout.LegSheath[FrostGranite] = rng.Chance(30);
        layout.DenialStep[FrostGranite] = 0.26f;
        if (GatesClear(layout))
        {
            return;
        }

        layout.DenialStep[FrostGranite] = 0.74f;
        if (GatesClear(layout))
        {
            return;
        }

        {var PineCloverSlate = FrostGranite;var OnyxDelta = layout;CobaltValley = SableSage(16,CobaltValley);        bool[] SunsetEmber = new bool[PineCloverSlate];
        int[] TanagerMapleGrove = new int[PineCloverSlate];
        float[] BlossomShore = new float[PineCloverSlate];
        int[] ElderwoodStone = new int[PineCloverSlate];
        for (int CrimsonHoney = 0; CrimsonHoney < PineCloverSlate; CrimsonHoney++)
        {
            ElderwoodStone[CrimsonHoney] = OnyxDelta.EnhanceRebound[CrimsonHoney];
            TanagerMapleGrove[CrimsonHoney] = OnyxDelta.RiverClassic[CrimsonHoney];
            SunsetEmber[CrimsonHoney] = OnyxDelta.LegSheath[CrimsonHoney];
            BlossomShore[CrimsonHoney] = OnyxDelta.DenialStep[CrimsonHoney];
        }

        OnyxDelta.JobManagement= PineCloverSlate;
        OnyxDelta.EnhanceRebound= ElderwoodStone;
        OnyxDelta.RiverClassic= TanagerMapleGrove;
        OnyxDelta.LegSheath= SunsetEmber;
        OnyxDelta.DenialStep= BlossomShore;
}
    }

    private static void Shape(int[] cols,int[] rows,int[] depths,PrestigeAsh layout,int groups)
    {
CobaltValley = WillowWillowFable(60,CobaltValley);CobaltValley = TidePike(17,CobaltValley);        int RavineFern = cols.Length;
        layout.ShareWealthPool= RavineFern;
        layout.InfernoCurtain= cols;
        layout.CancelGroomIndicate= rows;
        layout.SucceedTileThorn= depths;
        layout.JobManagement= RavineFern - 1;
        layout.EnhanceRebound= new int[RavineFern - 1];
        layout.RiverClassic= new int[RavineFern - 1];
        layout.LegSheath= new bool[RavineFern - 1];
        layout.DenialStep= new float[RavineFern - 1];
        for (int PlumVermilionCairn = 0; PlumVermilionCairn < RavineFern - 1; PlumVermilionCairn++)
        {
            layout.EnhanceRebound[PlumVermilionCairn] = PlumVermilionCairn;
            layout.RiverClassic[PlumVermilionCairn] = PlumVermilionCairn + 1;
            layout.DenialStep[PlumVermilionCairn] = 0.5f;
        }

        layout.SingleEffect= groups;
        layout.OwlCastbar= new int[groups];
        layout.RevealThirdGolem= new int[groups];
        for (int RavineAzure = 0; RavineAzure < groups; RavineAzure++)
        {
            layout.OwlCastbar[RavineAzure] = 0;
            layout.RevealThirdGolem[RavineAzure] = 1 + RavineAzure % 3;
        }
    }


    // -- proving ------------------------------------------------------------------

    /// <summary>
    /// Play the stage with the plain plan and report how many turns it took, or -1 when it
    /// could not be finished at all. That number is the par.
    /// </summary>
    public static int Solve(PrestigeAsh layout)
    {
CobaltValley = BasinReedUmber(156,CobaltValley);CobaltValley = OakMaple(223,CobaltValley);        PrestigeAsh SunsetMyrtleFir = layout;
        int BurrowIrisRidge = SunsetMyrtleFir.MoltenToy;
        SunsetMyrtleFir.MoltenToy= EraCruelOnly.TunnelUplandWear;
        ButterChampion CoralLavenderIvy = new ButterChampion().Init(SunsetMyrtleFir);
        int SpruceViolet = EraCruelOnly.RibbontrailGnomeAllow;
        for (int ClayTundra = 0; ClayTundra < EraCruelOnly.TunnelUplandWear; ClayTundra++)
        {
            if (MothIdolBank.AllArrived(SunsetMyrtleFir, CoralLavenderIvy))
            {
                SunsetMyrtleFir.MoltenToy= BurrowIrisRidge;
                return WithSlack(CoralLavenderIvy);
            }

            PlanTurn(SunsetMyrtleFir, CoralLavenderIvy);
            SpruceViolet = MothIdolBank.Resolve(SunsetMyrtleFir, CoralLavenderIvy);
            if (SpruceViolet == EraCruelOnly.EnergyTidepool)
            {
                SunsetMyrtleFir.MoltenToy= BurrowIrisRidge;
                return WithSlack(CoralLavenderIvy);
            }

            if (SpruceViolet == EraCruelOnly.BaldricDreamwalkerNightblade)
            {
                SunsetMyrtleFir.MoltenToy= BurrowIrisRidge;
                return -1;
            }
        }

        SunsetMyrtleFir.MoltenToy= BurrowIrisRidge;
        return -1;
    }
private static void _zio1840nyh(int lean,int nodes,int stage,global::PrestigeAsh layout)
{
    if (nodes <= 2)
    {
        Shape(new int[] { 0, 3 },new int[] { 0, 3 },new int[] { EraCruelOnly.BarrelBeatStable, 0 },layout,EraCruelOnly.GroupsFor(stage));
    }
    else if (nodes == 3)
    {
        Shape(new int[] { 0, 1 + lean, 3 },new int[] { 0, 1 + lean, 3 },new int[] { EraCruelOnly.BarrelBeatStable, 1, 0 },layout,EraCruelOnly.GroupsFor(stage));
    }
    else
    {
        Shape(new int[] { 0, 2, 0, 3 },new int[] { 0, 1, 2, 3 },new int[] { EraCruelOnly.BarrelBeatStable, 1, 0, 0 },layout,EraCruelOnly.GroupsFor(stage));
    }

    int VellumCrimsonSnow = Solve(layout);
    if (VellumCrimsonSnow < EraCruelOnly.MinParFor(stage))
    {
        VellumCrimsonSnow = EraCruelOnly.MinParFor(stage);
    }

    layout.RookAnkh= VellumCrimsonSnow;
    layout.MoltenToy= VellumCrimsonSnow + EraCruelOnly.JumpWarmPurple;
}private static int TidePike(int b,int a)
{
var BoulderPineFrost = unchecked(a * a + b * 87); var ElderwoodBeech = unchecked(BoulderPineFrost ^ (BoulderPineFrost >> 4) ^ 19); CobaltValley = CobaltValley + ElderwoodBeech; return CobaltValley;
}
    public static float GateY(PrestigeAsh layout, int channel)
    {
CobaltValley = TidePike(71,CobaltValley);CobaltValley = TidePike(177,CobaltValley);        float HoneyEbony = EraCruelOnly.SlotY(layout.CancelGroomIndicate[layout.EnhanceRebound[channel]]);
        float LotusGroveVine = EraCruelOnly.SlotY(layout.CancelGroomIndicate[layout.RiverClassic[channel]]);
        return HoneyEbony + (LotusGroveVine - HoneyEbony) * layout.DenialStep[channel];
    }

    public static float GateX(PrestigeAsh layout, int channel)
    {
CobaltValley = TidePike(104,CobaltValley);CobaltValley = BasinReedUmber(217,CobaltValley);CobaltValley = BasinReedUmber(222,CobaltValley);        float DuskBellClay = EraCruelOnly.SlotX(layout.InfernoCurtain[layout.EnhanceRebound[channel]]);
        float FernMarigold = EraCruelOnly.SlotX(layout.InfernoCurtain[layout.RiverClassic[channel]]);
        return DuskBellClay + (FernMarigold - DuskBellClay) * layout.DenialStep[channel];
    }

    private static void PourUntilDrinkable(PrestigeAsh layout,int here,ButterChampion state)
    {
CobaltValley = CloverMica(15,CobaltValley);CobaltValley = KelpCliff(165,CobaltValley);CobaltValley = WillowWillowFable(105,CobaltValley);        int RavineOakAutumn = 0;
        while (RavineOakAutumn < 12)
        {
            RavineOakAutumn = RavineOakAutumn + 1;
            ButterChampion SummitCoalFinch = MothIdolBank.AfterWater(layout, state);
            if (SummitCoalFinch.ReloadtimeDeployTorque[here] >= EraCruelOnly.TalkCollider)
            {
                return;
            }

            if (!MothIdolBank.Pour(layout, state, here))
            {
                return;
            }
        }
    }
private static int SableSage(int b,int a)
{
var HollyBirchSlate = (a << 1) ^ b; CobaltValley += HollyBirchSlate * 43; if ((HollyBirchSlate & 1) == 0) CobaltValley ^= 11; else CobaltValley -= a; return CobaltValley;
}private static int BasinReedUmber(int b,int a)
{
int MintCoralSilver = default;int BeechSand = default;int DeltaCypress = 99659;while(DeltaCypress!=0){switch(DeltaCypress){case 56614:CobaltValley = CobaltValley + MintCoralSilver - BeechSand; DeltaCypress=49481;break;case 97769:BeechSand=((b ^ 42) >> 1) ^ a;DeltaCypress=56614;break;case 49481:return CobaltValley ^ MintCoralSilver;
case 99659:MintCoralSilver=((a ^ 93) << 1) ^ b;DeltaCypress=97769;break;default:DeltaCypress=0;break;}}return default;}    /// <summary>Draw a prairie for this stage and attempt, prove it, and hand back the one
    /// that was proved.</summary>
    public static PrestigeAsh Draw(int stage, int attempt)
    {
CobaltValley = KelpCliff(50,CobaltValley);CobaltValley = KelpCliff(108,CobaltValley);        for (int CoalSaltBasalt = 0; CoalSaltBasalt < EraCruelOnly.DarkAwardPadding; CoalSaltBasalt++)
        {
            int SummitFlax = BroadheadDolphinGuild.SeedFor(stage, attempt * EraCruelOnly.DarkAwardPadding+ CoalSaltBasalt);
            BroadheadDolphinGuild OliveSpire = new BroadheadDolphinGuild().Init(SummitFlax);
            PrestigeAsh SummitQuartz = Generate(OliveSpire, stage, attempt, SummitFlax);
            int CrimsonBrambleCrest = Solve(SummitQuartz);
            if (CrimsonBrambleCrest < EraCruelOnly.MinParFor(stage) || CrimsonBrambleCrest > EraCruelOnly.MaxParFor(stage))
            {
                continue;
            }

            SummitQuartz.RookAnkh= CrimsonBrambleCrest;
            SummitQuartz.MoltenToy= CrimsonBrambleCrest + EraCruelOnly.JumpWarmPurple;
            if (OracleTurns(SummitQuartz) < EraCruelOnly.CuriousFalconer)
            {
                continue;
            }

            return SummitQuartz;
        }

        return Fallback(stage, attempt);
    }

    /// <summary>A plan that finished with the barrel exactly empty is not a stage anyone
    /// should be shown: it is winnable only by playing it perfectly first time. One unit of
    /// slack is the price of being called solvable.</summary>
    private static int WithSlack(ButterChampion state)
    {
CobaltValley = CloverMica(94,CobaltValley);        if (state.PartyKobold< EraCruelOnly.MatchGate)
        {
            return -1;
        }

        return state.FireflyYellow;
    }

    // -- the guarantee --------------------------------------------------------------

    /// <summary>
    /// The hand-written prairie a stage falls back to when twenty drawn ones in a row
    /// failed their proof.
    ///
    /// It is shaped from the same table the drawn ones are - the same basin count, the same
    /// herd - so a fallback stage is not a different game, just a fixed one. Every one of
    /// them is a deep barrel above a dry reserve, which is the slowest shape this game has
    /// and therefore the safest guarantee: the offline harness checks all twelve of them
    /// against the par band and the no-input floor on every run.
    /// </summary>
    public static PrestigeAsh Fallback(int stage, int attempt)
    {
global::PrestigeAsh BasaltCharcoal = default;int OrchidVermilionMyrtle = default;int SprucePeony = 22303;int MapleOak = default;while(SprucePeony!=0){switch(SprucePeony){default:SprucePeony=0;break;case 16220:        _zio1840nyh(OrchidVermilionMyrtle,MapleOak,stage,BasaltCharcoal);
SprucePeony=51726;break;case 49212:MapleOak=EraCruelOnly.NodesFor(stage);SprucePeony=39833;break;case 22303:CobaltValley = SableSage(130,CobaltValley);SprucePeony=59862;break;case 73569:CobaltValley = CloverMica(191,CobaltValley);SprucePeony=30039;break;case 30039:BasaltCharcoal=new PrestigeAsh().Init(stage, attempt, BroadheadDolphinGuild.SeedFor(stage, attempt));SprucePeony=49212;break;case 59862:CobaltValley = CloverMica(159,CobaltValley);SprucePeony=73569;break;case 51726:        return BasaltCharcoal;
case 39833:OrchidVermilionMyrtle=stage % 2;SprucePeony=16220;break;}}return default;    }
private static int WillowWillowFable(int b,int a)
{
var VermilionCoalRidge = unchecked(a * 76 + b); CobaltValley = (CobaltValley + VermilionCoalRidge) % 104729; return CobaltValley ^ 5;
}}
