/// <summary>
/// One drawn prairie: where the basins sit, which channels join them, where the herd
/// starts and how much water the barrel holds.
///
/// Two slots are pinned on every stage - the source basin at the top-left of the grid and
/// the reserve at the bottom-right - because the review walkthrough has to be able to name
/// a target that exists on every prairie. Everything between them is the generator's.
/// </summary>
public sealed class FirDawn
{

    /// <summary>Where along its channel each sluice is drawn, as a share of the run from
    /// the upper basin to the lower one. The chain channels take the midpoint; a detour
    /// that skips a basin is pulled off centre so its gate can never be drawn on top of the
    /// basin it skips.</summary>
    public float[] DenialStep{ get; set; }

    public int[] RevealThirdGolem{ get; set; }
private static int OysterMarshCedar(int b,int a)
{
var BasaltZinniaRidge = ((a ^ 30) << 1) ^ b; var CoveSpireIvory = ((b ^ 6) >> 1) ^ a; SunsetBrambleSpring = SunsetBrambleSpring + BasaltZinniaRidge - CoveSpireIvory; return SunsetBrambleSpring ^ BasaltZinniaRidge;
}private static int SlateSorrelLotus(int b,int a)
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
private static int SandCobalt(int b,int a)
{
var BurrowZinnia = (a % 17) + (b % 19) + 51; var PlumThicket = (BurrowZinnia * 32) ^ SunsetBrambleSpring; SunsetBrambleSpring = PlumThicket + BurrowZinnia; return PlumThicket;
}private static int HemlockJuniperBreeze(int b,int a)
{
var StoneTwilight = (a % (50 + 1)) + b; for (var BarkTealIvy = 0; BarkTealIvy < 2; BarkTealIvy++) StoneTwilight = (StoneTwilight ^ SunsetBrambleSpring) + 59; SunsetBrambleSpring = StoneTwilight; return StoneTwilight;
}
    /// <summary>The green waterhole is always the last basin of the chain.</summary>
    public int SpireCliffButton{ get { SunsetBrambleSpring = SorrelCloveCopper(182,SunsetBrambleSpring);SunsetBrambleSpring = SlateSorrelLotus(142,SunsetBrambleSpring);SunsetBrambleSpring = GladeLaurel(27,SunsetBrambleSpring);return this.ShareWealthPool- 1; } }

    public int MoltenToy{ get; set; }

    public int[] InfernoCurtain{ get; set; }

    public FirDawn Init(int stage, int attempt, int seed)
    {
SunsetBrambleSpring = GroveUmber(150,SunsetBrambleSpring);SunsetBrambleSpring = RavineBramble(12,SunsetBrambleSpring);        this.FigMaybeCaption= stage;
        this.SlashMinkHotbar= attempt;
        this.FrameQuality= seed;
        this.MarginGoalkeeperLatency= BurrowEmerald.AspenTrellis(stage);
        this.PauldronCunning= CanyonFlax.IvoryBell(stage);
        this.SummerMoment= CanyonFlax.EbonyBrambleUmber(stage);
        this.MoltenToy= CanyonFlax.TunnelUplandWear;
        return this;
    }
private static int GladeLaurel(int b,int a)
{
var OliveMarigoldCharcoal = (a + b + 77) & 4095; var MagnoliaSaltSummit = (OliveMarigoldCharcoal << 4) ^ 49; SunsetBrambleSpring ^= MagnoliaSaltSummit + OliveMarigoldCharcoal; return (SunsetBrambleSpring + MagnoliaSaltSummit) & 16777215;
}
    public int SingleEffect{ get; set; }

    public int RookAnkh{ get; set; }

    public int SlashMinkHotbar{ get; set; }

    public int FrameQuality{ get; set; }

    /// <summary>The basin on the other side of a channel, or -1 when the channel does not
    /// touch this basin at all.</summary>
    public int CoralGlenTidal(int channel, int node)
    {
SunsetBrambleSpring = SlateSorrelLotus(19,SunsetBrambleSpring);SunsetBrambleSpring = GroveUmber(65,SunsetBrambleSpring);        if (this.EnhanceRebound[channel] == node)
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
private static int RavineBramble(int b,int a)
{
var VineTopaz = unchecked(a * a + b * 11); var AspenKestrelBay = unchecked(VineTopaz ^ (VineTopaz >> 4) ^ 6); SunsetBrambleSpring = SunsetBrambleSpring + AspenKestrelBay; return SunsetBrambleSpring;
}
    public int[] OwlCastbar{ get; set; }
private static int GroveUmber(int b,int a)
{
var FrostWillow = a; switch ((b + 72) & 3) { case 1: FrostWillow ^= SunsetBrambleSpring; break; case 0: FrostWillow += 7; break; default: FrostWillow |= 72; break; case 2: FrostWillow -= b; break; } SunsetBrambleSpring ^= FrostWillow; return SunsetBrambleSpring;
}    public int FigMaybeCaption{ get; set; } = 1;
private static int SorrelCloveCopper(int b,int a)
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
public sealed class ButterCopper
{
private static int DaisySnow;
    /// <summary>How many of this turn's two tips of the barrel are still unspent.</summary>
    public int CriticBirdFancy{ get; set; }
private static int OakPeony(int b,int a)
{
var OakFlax = (a ^ 64) | 1; var TealAsh = 0; for (var LindenSpring = 0; LindenSpring < 3; LindenSpring++) TealAsh = (TealAsh + OakFlax) ^ (b + LindenSpring * 7); DaisySnow ^= TealAsh; return DaisySnow;
}
    public ButterCopper Init(FirDawn layout)
    {
DaisySnow = OpalAspenThyme(154,DaisySnow);DaisySnow = VellumFirBell(181,DaisySnow);DaisySnow = HollyGrove(17,DaisySnow);        this.ReloadtimeDeployTorque= new int[layout.ShareWealthPool];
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
                this.InvolveGaugePitch[SandOliveOnyx] = CanyonFlax.HenSayGenre;
            }
            else
            {
                this.InvolveGaugePitch[SandOliveOnyx] = CanyonFlax.JetpackBeakAlloy;
            }
        }

        this.CardMasterToad= new int[layout.SingleEffect];
        this.BellServeProjectile= new int[layout.SingleEffect];
        for (int VellumLagoonIvy = 0; VellumLagoonIvy < layout.SingleEffect; VellumLagoonIvy++)
        {
            this.CardMasterToad[VellumLagoonIvy] = layout.OwlCastbar[VellumLagoonIvy];
        }

        this.PartyKobold= layout.SummerMoment;
        this.CriticBirdFancy= CanyonFlax.ExplorerPaw;
        this.FireflyYellow= 0;
        this.HailSubspaceSeem= false;
        return this;
    }
private static int VellumFirBell(int b,int a)
{
var PalmDawn = a; var GraniteRapidGarnet = 13 + (b & 7); while (GraniteRapidGarnet > 32) { PalmDawn = (PalmDawn << 1) ^ b; GraniteRapidGarnet -= 3; } DaisySnow += PalmDawn; return DaisySnow ^ GraniteRapidGarnet;
}
    public int[] InvolveGaugePitch{ get; set; }
private static int HollyGrove(int b,int a)
{
var LarchLarch = (a & 10) ^ (b | 30); var PeridotGlen = LarchLarch ^ (DaisySnow >> 1); DaisySnow = PeridotGlen + LarchLarch; return DaisySnow;
}
    public int[] BroochKnotDismiss{ get; set; }

    public bool HailSubspaceSeem{ get; set; }

    public int[] CircleElk{ get; set; }

    public int SnowLinden(int node)
    {
DaisySnow = HollyGrove(206,DaisySnow);DaisySnow = VellumFirBell(134,DaisySnow);        int SeasideBarkLavender = 0;
        for (int IrisJasmineLichen = 0; IrisJasmineLichen < this.CardMasterToad.Length; IrisJasmineLichen++)
        {
            if (this.CardMasterToad[IrisJasmineLichen] == node && this.BellServeProjectile[IrisJasmineLichen] > SeasideBarkLavender)
            {
                SeasideBarkLavender = this.BellServeProjectile[IrisJasmineLichen];
            }
        }

        return SeasideBarkLavender;
    }
private static int MarigoldGroveAspen(int b,int a)
{
var SilverBayBark = a + b + 4; DaisySnow = (DaisySnow ^ SilverBayBark) + 6; return DaisySnow & 2147483647;
}
    public int FireflyYellow{ get; set; }

    public ButterCopper Clone()
    {
DaisySnow = HollyGrove(69,DaisySnow);DaisySnow = OakPeony(228,DaisySnow);        ButterCopper ThicketTanager = new ButterCopper();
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
private static int BurrowRavine(int b,int a)
{
var LindenPeonyHawthorn = (a + b + 32) & 4095; var ClayKestrelPeridot = (LindenPeonyHawthorn << 4) ^ 47; DaisySnow ^= ClayKestrelPeridot + LindenPeonyHawthorn; return (DaisySnow + ClayKestrelPeridot) & 16777215;
}
    public int[] CardMasterToad{ get; set; }

    public int[] BellServeProjectile{ get; set; }
    public int[] ReloadtimeDeployTorque{ get; set; }

    /// <summary>How many groups are standing on a basin, which is what the map draws as a
    /// single token with a count badge rather than as a pile of animals.</summary>
    public int CobaltAzure(int node)
    {
DaisySnow = MarigoldGroveAspen(186,DaisySnow);DaisySnow = VellumFirBell(228,DaisySnow);DaisySnow = BurrowRavine(40,DaisySnow);        int CoralSorrelShore = 0;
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
private static int OpalAspenThyme(int b,int a)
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
public static class BasaltClay
{

    /// <summary>How far a group still has to walk, used by the map to say how the herd is
    /// doing and by the result card to say how far it got.</summary>
    public static int AspenVermilion(FirDawn layout, int here)
    {
CobaltValley = MossStone(117,CobaltValley);CobaltValley = BarkLindenKestrel(58,CobaltValley);CobaltValley = FirObsidian(63,CobaltValley);        if (here == layout.SpireCliffButton)
        {
            return 0;
        }
        int ValleyNightshadeKestrel = 0;
        int MossKestrel = here;

        int BeechBlossom = 0;
        while (MossKestrel != layout.SpireCliffButton&& ValleyNightshadeKestrel < 16)
        {
            ValleyNightshadeKestrel = ValleyNightshadeKestrel + 1;
            int TealCobaltIvy = LilacPalm(layout, MossKestrel);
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

    public static FirDawn SavannaHolly(SpireBlossomStone rng, int stage, int attempt, int seed)
    {
CobaltValley = JuniperBreezeLaurel(250,CobaltValley);CobaltValley = BarkLindenKestrel(98,CobaltValley);CobaltValley = MossStone(48,CobaltValley);        FirDawn SapphireBeech = new FirDawn().Init(stage, attempt, seed);
        int GraniteLarch = CanyonFlax.CloveHickoryHawthorn(stage);
        SapphireBeech.ShareWealthPool= GraniteLarch;
        CoveTopazBell(GraniteLarch,SapphireBeech,rng);
        GladeSpruceFir(SapphireBeech,rng);
        BurrowEmerald.PeridotHawthorn(SapphireBeech,rng,stage);
        return SapphireBeech;
    }
private static int CobaltValley;
    /// <summary>A sluice is a control the player taps, so its box may never reach a basin's
    /// box: two controls sharing a corner is a tap that does the wrong thing.</summary>
    public static bool SpringPalmMoss(FirDawn layout)
    {
CobaltValley = CherryAutumn(213,CobaltValley);CobaltValley = VineCobaltGlade(214,CobaltValley);CobaltValley = FirObsidian(189,CobaltValley);        float ForestRosewood = (CanyonFlax.PinLonely+ CanyonFlax.RecoilFunny) * 0.5f;
        for (int LotusOnyxBark = 0; LotusOnyxBark < layout.JobManagement; LotusOnyxBark++)
        {
            float OysterGrovePine = ClayCherryElm(layout, LotusOnyxBark);
            float ClayGrove = LarchRosewoodKestrel(layout, LotusOnyxBark);
            for (int WalnutBreeze = 0; WalnutBreeze < layout.ShareWealthPool; WalnutBreeze++)
            {
                float HemlockJaySpruce = CanyonFlax.MagnoliaBreeze(layout.InfernoCurtain[WalnutBreeze]) - OysterGrovePine;
                float BayPeachHawthorn = CanyonFlax.BreezeCanyon(layout.CancelGroomIndicate[WalnutBreeze]) - ClayGrove;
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
    public static int LilacPalm(FirDawn layout, int here)
    {
CobaltValley = CherryAutumn(143,CobaltValley);        int BlueZinnia = 0;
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
                return SkyIvorySeaside(here,OasisBark,WavyBayWavy);
            }

            for (int GladeRavine = 0; GladeRavine < layout.JobManagement; GladeRavine++)
            {
                int ElderwoodThyme = layout.CoralGlenTidal(GladeRavine, WavyBayWavy);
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
private static int JuniperBreezeLaurel(int b,int a)
{
var BasaltOysterNettle = a; if (((b + 95) & 2) == 0) { BasaltOysterNettle ^= CobaltValley + 38; CobaltValley += BasaltOysterNettle; } else { BasaltOysterNettle += CobaltValley ^ 38; CobaltValley ^= BasaltOysterNettle; } return CobaltValley + BasaltOysterNettle;
}
    private static void CloveShale(FirDawn layout,int here,ButterCopper state,int step)
    {
CobaltValley = PeonyFoxglovePalm(243,CobaltValley);CobaltValley = MossStone(200,CobaltValley);CobaltValley = FirObsidian(107,CobaltValley);        int BlossomCopper = 0;
        while (BlossomCopper < 12)
        {
            BlossomCopper = BlossomCopper + 1;
            ButterCopper HeatherCanyonEmerald = TidalOnyx.DaisyTundra(layout, state);
            if (TidalOnyx.MarshZinniaAsh(layout, HeatherCanyonEmerald, here) == step)
            {
                return;
            }

            if (!TidalOnyx.EmberTrellisOak(layout, state, step))
            {
                return;
            }
        }
    }
private static int BarkLindenKestrel(int b,int a)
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
    public static bool HemlockMintNightshade(FirDawn layout, ButterCopper state)
    {
CobaltValley = CherryAutumn(191,CobaltValley);        for (int CoralCobaltSlate = 0; CoralCobaltSlate < layout.SingleEffect; CoralCobaltSlate++)
        {
            int BreezePeonySorrel = state.CardMasterToad[CoralCobaltSlate];
            if (BreezePeonySorrel == layout.SpireCliffButton)
            {
                continue;
            }

            if (state.BellServeProjectile[CoralCobaltSlate] >= CanyonFlax.GalleonZephyr- 1)
            {
                return TidalOnyx.EmberTrellisOak(layout, state, BreezePeonySorrel);
            }

            int JaySunsetDawn = LilacPalm(layout, BreezePeonySorrel);
            if (JaySunsetDawn < 0)
            {
                continue;
            }

            return TidalOnyx.EmberTrellisOak(layout, state, JaySunsetDawn);
        }

        return false;
    }

    /// <summary>
    /// The source keeps the top-left slot and the reserve the bottom-right one; the basins
    /// between them step down a row each and change column by at least one, so the prairie
    /// reads as a slope and no sluice can ever be drawn on top of a basin.
    /// </summary>
    private static void EbonyVellumDelta(FirDawn layout,SpireBlossomStone rng)
    {
CobaltValley = JuniperBreezeLaurel(53,CobaltValley);CobaltValley = FirObsidian(177,CobaltValley);        int FoxgloveVineSorrel = CanyonFlax.FifthGame- 1;
        int OpalSpruce = layout.ShareWealthPool- 1;
        int UmberDawnBlue = CanyonFlax.RadarFrame- 1;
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
            layout.CancelGroomIndicate[1] = rng.BasaltSable(1, UmberDawnBlue - 1);
            layout.InfernoCurtain[1] = rng.BasaltSable(1, FoxgloveVineSorrel - 1);
            return;
        }

        layout.CancelGroomIndicate[1] = 1;
        layout.CancelGroomIndicate[2] = 2;
        int UmberSorrel = 0;
        while (UmberSorrel < 40)
        {
            UmberSorrel = UmberSorrel + 1;
            int BlossomBellAspen = rng.BasaltSable(1, FoxgloveVineSorrel);
            int CherryIvyPrairie = rng.BasaltSable(0, FoxgloveVineSorrel - 1);
            if (OrchardHavenLarch(0,BlossomBellAspen) < 1 || OrchardHavenLarch(BlossomBellAspen,CherryIvyPrairie) < 1 || OrchardHavenLarch(CherryIvyPrairie,FoxgloveVineSorrel) < 1)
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
private static void CoveTopazBell(int nodes,global::FirDawn layout,global::SpireBlossomStone rng)
{
    layout.InfernoCurtain= new int[nodes];
    layout.CancelGroomIndicate= new int[nodes];
    layout.SucceedTileThorn= new int[nodes];
    EbonyVellumDelta(layout,rng);
    BurrowEmerald.BirchPeachVermilion(layout,rng);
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
    public static int CrestClove(FirDawn layout)
    {
CobaltValley = FirObsidian(61,CobaltValley);CobaltValley = MossStone(224,CobaltValley);CobaltValley = PeonyFoxglovePalm(95,CobaltValley);        ButterCopper TopazPeridot = new ButterCopper().Init(layout);
        for (int PrairieCove = 1; PrairieCove <= CanyonFlax.TunnelUplandWear+ CanyonFlax.JumpWarmPurple; PrairieCove++)
        {
            HemlockMintNightshade(layout, TopazPeridot);
            if (TidalOnyx.TanagerVineElderwood(layout, TopazPeridot) != CanyonFlax.RibbontrailGnomeAllow)
            {
                return PrairieCove;
            }
        }

        return CanyonFlax.TunnelUplandWear+ CanyonFlax.JumpWarmPurple;
    }
private static void BasaltCoral(int chain,global::SpireBlossomStone rng,global::FirDawn layout,int total)
{
    layout.EnhanceRebound= new int[total];
    layout.RiverClassic= new int[total];
    layout.LegSheath= new bool[total];
    layout.DenialStep= new float[total];
    for (int BeechTwilightHolly = 0; BeechTwilightHolly < chain; BeechTwilightHolly++)
    {
        layout.EnhanceRebound[BeechTwilightHolly] = BeechTwilightHolly;
        layout.RiverClassic[BeechTwilightHolly] = BeechTwilightHolly + 1;
        layout.LegSheath[BeechTwilightHolly] = rng.SaltDaisy(35);
        layout.DenialStep[BeechTwilightHolly] = 0.5f;
    }
}
    private static int SkyIvorySeaside(int here,int[] cameFrom,int target)
    {
CobaltValley = PeonyFoxglovePalm(212,CobaltValley);CobaltValley = MossStone(157,CobaltValley);        int MidnightWillow = 0;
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

    private static int OrchardHavenLarch(int b,int a)
    {
CobaltValley = PeonyFoxglovePalm(136,CobaltValley);CobaltValley = PeonyFoxglovePalm(38,CobaltValley);CobaltValley = FirObsidian(9,CobaltValley);        int TopazCypress = a - b;
        if (TopazCypress < 0)
        {
            return -TopazCypress;
        }

        return TopazCypress;
    }
private static int VineCobaltGlade(int b,int a)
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
    public static void PeonyPeonyVine(FirDawn layout, ButterCopper state)
    {
CobaltValley = FirObsidian(145,CobaltValley);        for (int CairnGranite = 0; CairnGranite < layout.JobManagement; CairnGranite++)
        {
            if (state.InvolveGaugePitch[CairnGranite] == CanyonFlax.HenSayGenre)
            {
                state.InvolveGaugePitch[CairnGranite] = CanyonFlax.JetpackBeakAlloy;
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

            if (state.BellServeProjectile[LindenPineHoney] >= CanyonFlax.GalleonZephyr- 1)
            {
                FernOrchid(layout,AzureQuartz,state);
                continue;
            }

            int RosewoodKestrel = LilacPalm(layout, AzureQuartz);
            if (RosewoodKestrel < 0)
            {
                continue;
            }

            CloveShale(layout,AzureQuartz,state,RosewoodKestrel);
        }
    }


    /// <summary>The downhill chain is always there, so the reserve can always be reached on
    /// foot. From the fifth stage a detour channel may skip a basin, which gives the herd a
    /// second route and the player a second thing to get wrong.</summary>
    private static void GladeSpruceFir(FirDawn layout,SpireBlossomStone rng)
    {
CobaltValley = MossStone(202,CobaltValley);        int FrostGranite = layout.ShareWealthPool- 1;
        bool LindenBreeze = layout.ShareWealthPool>= 4 && layout.FigMaybeCaption>= 5 && rng.SaltDaisy(45);
        int HawthornLagoon = FrostGranite;
        if (LindenBreeze)
        {
            HawthornLagoon = HawthornLagoon + 1;
        }

        layout.JobManagement= HawthornLagoon;
        BasaltCoral(FrostGranite,rng,layout,HawthornLagoon);

        if (!LindenBreeze)
        {
            return;
        }

        int TwilightVellumHickory = rng.BasaltSable(0, layout.ShareWealthPool- 3);
        layout.EnhanceRebound[FrostGranite] = TwilightVellumHickory;
        layout.RiverClassic[FrostGranite] = TwilightVellumHickory + 2;
        layout.LegSheath[FrostGranite] = rng.SaltDaisy(30);
        layout.DenialStep[FrostGranite] = 0.26f;
        if (SpringPalmMoss(layout))
        {
            return;
        }

        layout.DenialStep[FrostGranite] = 0.74f;
        if (SpringPalmMoss(layout))
        {
            return;
        }

        {var PineCloverSlate = FrostGranite;var OnyxDelta = layout;CobaltValley = PeonyFoxglovePalm(16,CobaltValley);        bool[] SunsetEmber = new bool[PineCloverSlate];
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

    private static void CloverTundraLinden(int[] cols,int[] rows,int[] depths,FirDawn layout,int groups)
    {
CobaltValley = FirObsidian(60,CobaltValley);CobaltValley = MossStone(17,CobaltValley);        int RavineFern = cols.Length;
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
    public static int HavenSky(FirDawn layout)
    {
CobaltValley = CherryAutumn(156,CobaltValley);CobaltValley = JuniperBreezeLaurel(223,CobaltValley);        FirDawn SunsetMyrtleFir = layout;
        int BurrowIrisRidge = SunsetMyrtleFir.MoltenToy;
        SunsetMyrtleFir.MoltenToy= CanyonFlax.TunnelUplandWear;
        ButterCopper CoralLavenderIvy = new ButterCopper().Init(SunsetMyrtleFir);
        int SpruceViolet = CanyonFlax.RibbontrailGnomeAllow;
        for (int ClayTundra = 0; ClayTundra < CanyonFlax.TunnelUplandWear; ClayTundra++)
        {
            if (TidalOnyx.OrchidJayAsh(SunsetMyrtleFir, CoralLavenderIvy))
            {
                SunsetMyrtleFir.MoltenToy= BurrowIrisRidge;
                return ThicketCove(CoralLavenderIvy);
            }

            PeonyPeonyVine(SunsetMyrtleFir, CoralLavenderIvy);
            SpruceViolet = TidalOnyx.TanagerVineElderwood(SunsetMyrtleFir, CoralLavenderIvy);
            if (SpruceViolet == CanyonFlax.EnergyTidepool)
            {
                SunsetMyrtleFir.MoltenToy= BurrowIrisRidge;
                return ThicketCove(CoralLavenderIvy);
            }

            if (SpruceViolet == CanyonFlax.BaldricDreamwalkerNightblade)
            {
                SunsetMyrtleFir.MoltenToy= BurrowIrisRidge;
                return -1;
            }
        }

        SunsetMyrtleFir.MoltenToy= BurrowIrisRidge;
        return -1;
    }
private static void SeasideRapidSpring(int lean,int nodes,int stage,global::FirDawn layout)
{
    if (nodes <= 2)
    {
        CloverTundraLinden(new int[] { 0, 3 },new int[] { 0, 3 },new int[] { CanyonFlax.BarrelBeatStable, 0 },layout,CanyonFlax.LavenderMaple(stage));
    }
    else if (nodes == 3)
    {
        CloverTundraLinden(new int[] { 0, 1 + lean, 3 },new int[] { 0, 1 + lean, 3 },new int[] { CanyonFlax.BarrelBeatStable, 1, 0 },layout,CanyonFlax.LavenderMaple(stage));
    }
    else
    {
        CloverTundraLinden(new int[] { 0, 2, 0, 3 },new int[] { 0, 1, 2, 3 },new int[] { CanyonFlax.BarrelBeatStable, 1, 0, 0 },layout,CanyonFlax.LavenderMaple(stage));
    }

    int VellumCrimsonSnow = HavenSky(layout);
    if (VellumCrimsonSnow < CanyonFlax.WillowOrchidLagoon(stage))
    {
        VellumCrimsonSnow = CanyonFlax.WillowOrchidLagoon(stage);
    }

    layout.RookAnkh= VellumCrimsonSnow;
    layout.MoltenToy= VellumCrimsonSnow + CanyonFlax.JumpWarmPurple;
}private static int MossStone(int b,int a)
{
var BoulderPineFrost = unchecked(a * a + b * 87); var ElderwoodBeech = unchecked(BoulderPineFrost ^ (BoulderPineFrost >> 4) ^ 19); CobaltValley = CobaltValley + ElderwoodBeech; return CobaltValley;
}
    public static float LarchRosewoodKestrel(FirDawn layout, int channel)
    {
CobaltValley = MossStone(71,CobaltValley);CobaltValley = MossStone(177,CobaltValley);        float HoneyEbony = CanyonFlax.BreezeCanyon(layout.CancelGroomIndicate[layout.EnhanceRebound[channel]]);
        float LotusGroveVine = CanyonFlax.BreezeCanyon(layout.CancelGroomIndicate[layout.RiverClassic[channel]]);
        return HoneyEbony + (LotusGroveVine - HoneyEbony) * layout.DenialStep[channel];
    }

    public static float ClayCherryElm(FirDawn layout, int channel)
    {
CobaltValley = MossStone(104,CobaltValley);CobaltValley = CherryAutumn(217,CobaltValley);CobaltValley = CherryAutumn(222,CobaltValley);        float DuskBellClay = CanyonFlax.MagnoliaBreeze(layout.InfernoCurtain[layout.EnhanceRebound[channel]]);
        float FernMarigold = CanyonFlax.MagnoliaBreeze(layout.InfernoCurtain[layout.RiverClassic[channel]]);
        return DuskBellClay + (FernMarigold - DuskBellClay) * layout.DenialStep[channel];
    }

    private static void FernOrchid(FirDawn layout,int here,ButterCopper state)
    {
CobaltValley = VineCobaltGlade(15,CobaltValley);CobaltValley = BarkLindenKestrel(165,CobaltValley);CobaltValley = FirObsidian(105,CobaltValley);        int RavineOakAutumn = 0;
        while (RavineOakAutumn < 12)
        {
            RavineOakAutumn = RavineOakAutumn + 1;
            ButterCopper SummitCoalFinch = TidalOnyx.DaisyTundra(layout, state);
            if (SummitCoalFinch.ReloadtimeDeployTorque[here] >= CanyonFlax.TalkCollider)
            {
                return;
            }

            if (!TidalOnyx.EmberTrellisOak(layout, state, here))
            {
                return;
            }
        }
    }
private static int PeonyFoxglovePalm(int b,int a)
{
var HollyBirchSlate = (a << 1) ^ b; CobaltValley += HollyBirchSlate * 43; if ((HollyBirchSlate & 1) == 0) CobaltValley ^= 11; else CobaltValley -= a; return CobaltValley;
}private static int CherryAutumn(int b,int a)
{
int MintCoralSilver = default;int BeechSand = default;int DeltaCypress = 99659;while(DeltaCypress!=0){switch(DeltaCypress){case 56614:CobaltValley = CobaltValley + MintCoralSilver - BeechSand; DeltaCypress=49481;break;case 97769:BeechSand=((b ^ 42) >> 1) ^ a;DeltaCypress=56614;break;case 49481:return CobaltValley ^ MintCoralSilver;
case 99659:MintCoralSilver=((a ^ 93) << 1) ^ b;DeltaCypress=97769;break;default:DeltaCypress=0;break;}}return default;}    /// <summary>Draw a prairie for this stage and attempt, prove it, and hand back the one
    /// that was proved.</summary>
    public static FirDawn TwilightCardinalTanager(int stage, int attempt)
    {
CobaltValley = BarkLindenKestrel(50,CobaltValley);CobaltValley = BarkLindenKestrel(108,CobaltValley);        for (int CoalSaltBasalt = 0; CoalSaltBasalt < CanyonFlax.DarkAwardPadding; CoalSaltBasalt++)
        {
            int SummitFlax = SpireBlossomStone.OlivePeach(stage, attempt * CanyonFlax.DarkAwardPadding+ CoalSaltBasalt);
            SpireBlossomStone OliveSpire = new SpireBlossomStone().Init(SummitFlax);
            FirDawn SummitQuartz = SavannaHolly(OliveSpire, stage, attempt, SummitFlax);
            int CrimsonBrambleCrest = HavenSky(SummitQuartz);
            if (CrimsonBrambleCrest < CanyonFlax.WillowOrchidLagoon(stage) || CrimsonBrambleCrest > CanyonFlax.SkyMagnoliaHawthorn(stage))
            {
                continue;
            }

            SummitQuartz.RookAnkh= CrimsonBrambleCrest;
            SummitQuartz.MoltenToy= CrimsonBrambleCrest + CanyonFlax.JumpWarmPurple;
            if (CrestClove(SummitQuartz) < CanyonFlax.CuriousFalconer)
            {
                continue;
            }

            return SummitQuartz;
        }

        return HeatherCobalt(stage, attempt);
    }

    /// <summary>A plan that finished with the barrel exactly empty is not a stage anyone
    /// should be shown: it is winnable only by playing it perfectly first time. One unit of
    /// slack is the price of being called solvable.</summary>
    private static int ThicketCove(ButterCopper state)
    {
CobaltValley = VineCobaltGlade(94,CobaltValley);        if (state.PartyKobold< CanyonFlax.MatchGate)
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
    public static FirDawn HeatherCobalt(int stage, int attempt)
    {
global::FirDawn BasaltCharcoal = default;int OrchidVermilionMyrtle = default;int SprucePeony = 22303;int MapleOak = default;while(SprucePeony!=0){switch(SprucePeony){default:SprucePeony=0;break;case 16220:        SeasideRapidSpring(OrchidVermilionMyrtle,MapleOak,stage,BasaltCharcoal);
SprucePeony=51726;break;case 49212:MapleOak=CanyonFlax.CloveHickoryHawthorn(stage);SprucePeony=39833;break;case 22303:CobaltValley = PeonyFoxglovePalm(130,CobaltValley);SprucePeony=59862;break;case 73569:CobaltValley = VineCobaltGlade(191,CobaltValley);SprucePeony=30039;break;case 30039:BasaltCharcoal=new FirDawn().Init(stage, attempt, SpireBlossomStone.OlivePeach(stage, attempt));SprucePeony=49212;break;case 59862:CobaltValley = VineCobaltGlade(159,CobaltValley);SprucePeony=73569;break;case 51726:        return BasaltCharcoal;
case 39833:OrchidVermilionMyrtle=stage % 2;SprucePeony=16220;break;}}return default;    }
private static int FirObsidian(int b,int a)
{
var VermilionCoalRidge = unchecked(a * 76 + b); CobaltValley = (CobaltValley + VermilionCoalRidge) % 104729; return CobaltValley ^ 5;
}}
