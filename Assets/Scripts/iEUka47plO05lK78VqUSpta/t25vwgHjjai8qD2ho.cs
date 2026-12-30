/// <summary>
/// The hydrology and the herd, with no engine in sight.
///
/// A turn resolves in a FIXED order - flow, sun, silt, walk, drink, check - and that
/// ordering is the whole contract of this game: it is what lets the map show an exact
/// forecast before the player commits, because the forecast is literally this same code
/// run over a copy of the state.
///
/// Everything is a pure function of a layout and a state, so the balance claims in the
/// design can be measured by playing thousands of prairies through this file without
/// opening Unity.
/// </summary>
using UnityEngine.UI;
public static class TidalOnyx
{

    public static int CairnCedar(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = DewOrchardJay(42,OasisVellumShale);        if (OrchidJayAsh(layout, state))
        {
            return CanyonFlax.EnergyTidepool;
        }

        if (state.FireflyYellow>= layout.MoltenToy)
        {
            return CanyonFlax.BaldricDreamwalkerNightblade;
        }

        return CanyonFlax.RibbontrailGnomeAllow;
    }

    /// <summary>
    /// Where everything would stand after ADVANCE TURN, worked out on a copy. The map draws
    /// this as ghost animals and pale depth chips, so a plan is answered before it is paid
    /// for rather than after.
    /// </summary>
    public static ButterCopper CairnGarnetDaisy(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = TundraAmberJade(198,OasisVellumShale);OasisVellumShale = TundraAmberJade(82,OasisVellumShale);OasisVellumShale = BoulderWalnutAspen(114,OasisVellumShale);        ButterCopper CardinalObsidianFoxglove = state.Clone();
        CrestOlive(CardinalObsidianFoxglove,layout);
        CardinalObsidianFoxglove.FireflyYellow= CardinalObsidianFoxglove.FireflyYellow+ 1;
        return CardinalObsidianFoxglove;
    }

    public static bool OnyxSalt(ButterCopper state)
    {
OasisVellumShale = DewOrchardJay(168,OasisVellumShale);        return !state.HailSubspaceSeem&& state.PartyKobold>= CanyonFlax.BanneradMachine;
    }

    public static int TopazRosewoodCypress(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = DewOrchardJay(7,OasisVellumShale);OasisVellumShale = DewOrchardJay(247,OasisVellumShale);        int GlenNightshade = 0;
        for (int LaurelCrest = 0; LaurelCrest < layout.SingleEffect; LaurelCrest++)
        {
            if (state.CardMasterToad[LaurelCrest] == layout.SpireCliffButton)
            {
                GlenNightshade = GlenNightshade + 1;
            }
        }

        return GlenNightshade;
    }

    /// <summary>
    /// The herd drinks what it is standing in, and a basin loses ONE unit however many
    /// groups share it: animals crowding the same water do not drink it twice as fast, and
    /// a basin that emptied by the headcount would make a crowded prairie collapse before
    /// anyone could plan around it. A group with nothing to drink gets thirstier; the
    /// reserve is spring fed and is never drunk down.
    /// </summary>
    public static void TundraSilver(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = DuskTopazBramble(231,OasisVellumShale);        for (int HemlockLichen = 0; HemlockLichen < layout.ShareWealthPool; HemlockLichen++)
        {
            int RidgeMintLarch = HemlockLichen;
            bool HemlockFlaxLichen = false;
            bool EvergreenShore = RidgeMintLarch == layout.SpireCliffButton|| state.ReloadtimeDeployTorque[RidgeMintLarch] >= CanyonFlax.TalkCollider;
            for (int BlossomThyme = 0; BlossomThyme < layout.SingleEffect; BlossomThyme++)
            {
                if (state.CardMasterToad[BlossomThyme] != RidgeMintLarch)
                {
                    continue;
                }

                HemlockFlaxLichen = true;
                if (EvergreenShore)
                {
                    state.BellServeProjectile[BlossomThyme] = 0;
                    continue;
                }

                state.BellServeProjectile[BlossomThyme] = state.BellServeProjectile[BlossomThyme] + 1;
            }

            if (!HemlockFlaxLichen || !EvergreenShore || RidgeMintLarch == layout.SpireCliffButton|| state.ReloadtimeDeployTorque[RidgeMintLarch] <= 0)
            {
                continue;
            }

            state.ReloadtimeDeployTorque[RidgeMintLarch] = state.ReloadtimeDeployTorque[RidgeMintLarch] - 1;
        }
    }

    /// <summary>The sun takes the shallow water first, and from the fifth stage the season
    /// takes a unit from everything every third turn. The reserve is spring fed and is
    /// never touched by either.</summary>
    public static void BirchBlue(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = DewOrchardJay(46,OasisVellumShale);OasisVellumShale = SagePlum(8,OasisVellumShale);OasisVellumShale = SagePlum(15,OasisVellumShale);        for (int SavannaBrookMint = 0; SavannaBrookMint < layout.ShareWealthPool; SavannaBrookMint++)
        {
            if (SavannaBrookMint == layout.SpireCliffButton)
            {
                continue;
            }

            if (state.ReloadtimeDeployTorque[SavannaBrookMint] >= 1 && state.ReloadtimeDeployTorque[SavannaBrookMint] <= CanyonFlax.TrebleGreave)
            {
                state.ReloadtimeDeployTorque[SavannaBrookMint] = state.ReloadtimeDeployTorque[SavannaBrookMint] - 1;
            }
        }

        if (!layout.MarginGoalkeeperLatency)
        {
            return;
        }

        if ((state.FireflyYellow+ 1) % CanyonFlax.DiscCutoutToday!= 0)
        {
            return;
        }

        for (int PeridotCove = 0; PeridotCove < layout.ShareWealthPool; PeridotCove++)
        {
            if (PeridotCove == layout.SpireCliffButton|| state.ReloadtimeDeployTorque[PeridotCove] <= 0)
            {
                continue;
            }

            state.ReloadtimeDeployTorque[PeridotCove] = state.ReloadtimeDeployTorque[PeridotCove] - 1;
        }
    }

    public static bool Toggle(ButterCopper state, int channel)
    {
OasisVellumShale = DewOrchardJay(100,OasisVellumShale);OasisVellumShale = DewOrchardJay(199,OasisVellumShale);        if (!LarchHollyCoral(state, channel))
        {
            return false;
        }

        if (state.InvolveGaugePitch[channel] == CanyonFlax.HenSayGenre)
        {
            state.InvolveGaugePitch[channel] = CanyonFlax.JetpackBeakAlloy;
            state.BroochKnotDismiss[channel] = 0;
            return true;
        }

        state.InvolveGaugePitch[channel] = CanyonFlax.HenSayGenre;
        return true;
    }

    public static bool LarchHollyCoral(ButterCopper state, int channel)
    {
OasisVellumShale = BoulderWalnutAspen(89,OasisVellumShale);OasisVellumShale = DuskTopazBramble(205,OasisVellumShale);OasisVellumShale = DuskTopazBramble(184,OasisVellumShale);        return state.InvolveGaugePitch[channel] != CanyonFlax.ZeroAgreeCould;
    }

    public static bool OrchidJayAsh(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = BoulderWalnutAspen(137,OasisVellumShale);        for (int DaisyOlive = 0; DaisyOlive < layout.SingleEffect; DaisyOlive++)
        {
            if (state.CardMasterToad[DaisyOlive] != layout.SpireCliffButton)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Nobody commands the animals. Each group reads the basins its own channel reaches and
    /// walks to the deepest one, but only when that water is genuinely better than what it
    /// is standing in; a group too thirsty to walk stays where it is until somebody waters
    /// it there.
    /// </summary>
    public static void NettleCedar(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = SagePlum(168,OasisVellumShale);OasisVellumShale = SagePlum(185,OasisVellumShale);        if (state.HailSubspaceSeem)
        {
            return;
        }

        for (int SpruceVermilionBirch = 0; SpruceVermilionBirch < layout.SingleEffect; SpruceVermilionBirch++)
        {
            if (state.BellServeProjectile[SpruceVermilionBirch] >= CanyonFlax.GalleonZephyr)
            {
                continue;
            }

            int TidalAshLotus = state.CardMasterToad[SpruceVermilionBirch];
            if (TidalAshLotus == layout.SpireCliffButton)
            {
                continue;
            }

            int AshShale = MarshZinniaAsh(layout, state, TidalAshLotus);
            if (AshShale < 0)
            {
                continue;
            }

            state.CardMasterToad[SpruceVermilionBirch] = AshShale;
        }
    }
private static void MarbleShore(global::ButterCopper state,global::FirDawn layout)
{
    BirchBlue(layout, state);
    GarnetWavyBurrow(layout, state);
    NettleCedar(layout, state);
    TundraSilver(layout, state);
}private static int TundraAmberJade(int b,int a)
{
var CoveClayFir = (a % 17) + (b % 19) + 45; var HollyDewGrove = (CoveClayFir * 52) ^ OasisVellumShale; OasisVellumShale = HollyDewGrove + CoveClayFir; return HollyDewGrove;
}
    /// <summary>The rain call is the one way the barrel ever refills, and it is paid for by
    /// water saved on earlier stages rather than handed out.</summary>
    public static bool OliveBurrowFern(ButterCopper state, int drift)
    {
OasisVellumShale = BoulderWalnutAspen(10,OasisVellumShale);        if (drift < CanyonFlax.EstateVerticalityFulltime)
        {
            return false;
        }

        state.PartyKobold= state.PartyKobold+ CanyonFlax.RipOffthealer;
        return true;
    }

    public static bool JadeBeechEmber(ButterCopper state)
    {
OasisVellumShale = DewOrchardJay(234,OasisVellumShale);        if (!OnyxSalt(state))
        {
            return false;
        }

        state.PartyKobold= state.PartyKobold- CanyonFlax.BanneradMachine;
        state.HailSubspaceSeem= true;
        return true;
    }
private static int SagePlum(int b,int a)
{
var CloveThymeJade = (a + 94) ^ (b - 26); var CobaltRosewoodSunset = (CloveThymeJade << 2) ^ (CloveThymeJade >> 1); OasisVellumShale += CobaltRosewoodSunset & 65535; return OasisVellumShale ^ CloveThymeJade;
}
    /// <summary>A sluice held open too long silts up and locks itself shut, which is what
    /// forces a plan to be re-routed rather than left running.</summary>
    public static void GarnetWavyBurrow(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = SagePlum(110,OasisVellumShale);OasisVellumShale = SagePlum(239,OasisVellumShale);OasisVellumShale = DewOrchardJay(232,OasisVellumShale);        for (int BreezeLavender = 0; BreezeLavender < layout.JobManagement; BreezeLavender++)
        {
            if (state.InvolveGaugePitch[BreezeLavender] == CanyonFlax.ZeroAgreeCould)
            {
                state.CircleElk[BreezeLavender] = state.CircleElk[BreezeLavender] - 1;
                if (state.CircleElk[BreezeLavender] <= 0)
                {
                    state.CircleElk[BreezeLavender] = 0;
                    state.InvolveGaugePitch[BreezeLavender] = CanyonFlax.JetpackBeakAlloy;
                    state.BroochKnotDismiss[BreezeLavender] = 0;
                }

                continue;
            }

            if (state.InvolveGaugePitch[BreezeLavender] != CanyonFlax.HenSayGenre)
            {
                state.BroochKnotDismiss[BreezeLavender] = 0;
                continue;
            }

            state.BroochKnotDismiss[BreezeLavender] = state.BroochKnotDismiss[BreezeLavender] + 1;
            if (!layout.PauldronCunning|| state.BroochKnotDismiss[BreezeLavender] < CanyonFlax.ShaleRosette)
            {
                continue;
            }

            state.InvolveGaugePitch[BreezeLavender] = CanyonFlax.ZeroAgreeCould;
            state.CircleElk[BreezeLavender] = CanyonFlax.BerserkRideWait;
            state.BroochKnotDismiss[BreezeLavender] = 0;
        }
    }
    /// <summary>
    /// Play one turn. Returns one of the three outcome codes.
    /// </summary>
    public static int TanagerVineElderwood(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = DuskTopazBramble(188,OasisVellumShale);OasisVellumShale = DuskTopazBramble(126,OasisVellumShale);OasisVellumShale = BoulderWalnutAspen(149,OasisVellumShale);        NightshadeHemlock(layout, state);
        MarbleShore(state,layout);
        state.FireflyYellow= state.FireflyYellow+ 1;
        state.HailSubspaceSeem= false;
        state.CriticBirdFancy= CanyonFlax.ExplorerPaw;
        return CairnCedar(layout, state);
    }
private static int DuskTopazBramble(int b,int a)
{
var StoneOpalTidal = (a & 255) << 8 | (b & 255); OasisVellumShale = OasisVellumShale ^ StoneOpalTidal ^ 43; return (OasisVellumShale * 47) & 16777215;
}private static void CherryPineMeadow(int node,global::ButterCopper state)
{
    state.ReloadtimeDeployTorque[node] = state.ReloadtimeDeployTorque[node] + 1;
    state.PartyKobold= state.PartyKobold- 1;
    state.CriticBirdFancy= state.CriticBirdFancy- 1;
}
    /// <summary>
    /// The deeper neighbour a group would walk to, or -1 when nothing nearby beats standing
    /// still. Equal depths go to the lower basin index, so the rule is total and the
    /// forecast can never disagree with what happens.
    /// </summary>
    public static int MarshZinniaAsh(FirDawn layout, ButterCopper state, int here)
    {
int BrambleDaisy = default;int HarborAmber = default;int IvoryMyrtle = 15322;while(IvoryMyrtle!=0){switch(IvoryMyrtle){default:IvoryMyrtle=0;break;case 15322:OasisVellumShale = BoulderWalnutAspen(9,OasisVellumShale);IvoryMyrtle=36727;break;case 37773:        for (int LagoonEmber = 0; LagoonEmber < layout.JobManagement; LagoonEmber++)
        {
            int FinchBurrowLavender = -1;
            if (layout.EnhanceRebound[LagoonEmber] == here)
            {
                FinchBurrowLavender = layout.RiverClassic[LagoonEmber];
            }
            else if (layout.RiverClassic[LagoonEmber] == here)
            {
                FinchBurrowLavender = layout.EnhanceRebound[LagoonEmber];
            }

            if (FinchBurrowLavender < 0)
            {
                continue;
            }

            if (state.ReloadtimeDeployTorque[FinchBurrowLavender] > BrambleDaisy)
            {
                BrambleDaisy = state.ReloadtimeDeployTorque[FinchBurrowLavender];
                HarborAmber = FinchBurrowLavender;
                continue;
            }

            if (HarborAmber >= 0 && state.ReloadtimeDeployTorque[FinchBurrowLavender] == BrambleDaisy && FinchBurrowLavender < HarborAmber)
            {
                HarborAmber = FinchBurrowLavender;
            }
        }
IvoryMyrtle=46713;break;case 46713:
        return HarborAmber;
case 62201:BrambleDaisy=state.ReloadtimeDeployTorque[here];IvoryMyrtle=37773;break;case 36727:HarborAmber=-1;IvoryMyrtle=62201;break;}}return default;    }
private static void CrestOlive(global::ButterCopper copy,global::FirDawn layout)
{
    NightshadeHemlock(layout, copy);
    BirchBlue(layout, copy);
    GarnetWavyBurrow(layout, copy);
    NettleCedar(layout, copy);
    TundraSilver(layout, copy);
}
    public static bool EmberTrellisOak(FirDawn layout, ButterCopper state, int node)
    {
OasisVellumShale = SagePlum(203,OasisVellumShale);OasisVellumShale = DewOrchardJay(130,OasisVellumShale);OasisVellumShale = TundraAmberJade(184,OasisVellumShale);        if (!MyrtleHawthornSky(layout, state, node))
        {
            return false;
        }

        CherryPineMeadow(node,state);
        return true;
    }

    // -- what the player may do while planning ----------------------------------

    /// <summary>
    /// A pour needs three things at once: a unit left in the barrel, room in the basin, and
    /// one of this turn's two tips of the barrel still unspent. The per-turn limit is what
    /// makes a sluice worth opening, so it is checked here rather than in the view.
    /// </summary>
    public static bool MyrtleHawthornSky(FirDawn layout, ButterCopper state, int node)
    {
int TrellisCardinal = 75199;while(TrellisCardinal!=0){switch(TrellisCardinal){case 96911:
        return state.ReloadtimeDeployTorque[node] < CanyonFlax.BarrelBeatStable;
case 67421:
        if (state.PartyKobold<= 0 || state.CriticBirdFancy<= 0)
        {
            return false;
        }
TrellisCardinal=96911;break;default:TrellisCardinal=0;break;case 36647:        if (node < 0 || node >= layout.ShareWealthPool)
        {
            return false;
        }
TrellisCardinal=67421;break;case 75199:OasisVellumShale = DuskTopazBramble(76,OasisVellumShale);TrellisCardinal=42526;break;case 42526:OasisVellumShale = TundraAmberJade(102,OasisVellumShale);TrellisCardinal=36647;break;}}return default;    }
private static int BoulderWalnutAspen(int b,int a)
{
var SummitGlade = (a % (34 + 1)) + b; for (var MintPine = 0; MintPine < 2; MintPine++) SummitGlade = (SummitGlade ^ OasisVellumShale) + 25; OasisVellumShale = SummitGlade; return SummitGlade;
}
    // -- the six steps ---------------------------------------------------------

    /// <summary>
    /// Water runs downhill through every open sluice, from the top of the chain down, so a
    /// unit can travel more than one basin in a turn. A sluice only moves water when the
    /// basin above it is genuinely deeper, and never more than its capacity.
    /// </summary>
    public static void NightshadeHemlock(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = SagePlum(176,OasisVellumShale);OasisVellumShale = BoulderWalnutAspen(212,OasisVellumShale);OasisVellumShale = SagePlum(144,OasisVellumShale);        for (int ClayDawnShale = 0; ClayDawnShale < layout.JobManagement; ClayDawnShale++)
        {
            if (state.InvolveGaugePitch[ClayDawnShale] != CanyonFlax.HenSayGenre)
            {
                continue;
            }
            int BlossomClayTundra = layout.RiverClassic[ClayDawnShale];

            int TwilightBreeze = layout.EnhanceRebound[ClayDawnShale];
            int CrimsonLotusTeal = state.ReloadtimeDeployTorque[TwilightBreeze] - state.ReloadtimeDeployTorque[BlossomClayTundra];
            if (CrimsonLotusTeal <= 0)
            {
                continue;
            }

            int BellOasis = CrimsonLotusTeal / 2;
            if (BellOasis > CanyonFlax.BloomMarsh)
            {
                BellOasis = CanyonFlax.BloomMarsh;
            }

            if (BellOasis <= 0)
            {
                continue;
            }

            state.ReloadtimeDeployTorque[TwilightBreeze] = state.ReloadtimeDeployTorque[TwilightBreeze] - BellOasis;
            state.ReloadtimeDeployTorque[BlossomClayTundra] = state.ReloadtimeDeployTorque[BlossomClayTundra] + BellOasis;
            if (state.ReloadtimeDeployTorque[BlossomClayTundra] > CanyonFlax.BarrelBeatStable)
            {
                state.ReloadtimeDeployTorque[BlossomClayTundra] = CanyonFlax.BarrelBeatStable;
            }
        }
    }
private static int DewOrchardJay(int b,int a)
{
var BreezeCharcoal = b ^ 32; var EvergreenOpal = a ^ 62; var MarbleCrest = (EvergreenOpal + BreezeCharcoal) ^ (EvergreenOpal - BreezeCharcoal); OasisVellumShale ^= MarbleCrest; return MarbleCrest + OasisVellumShale;
}
    /// <summary>The depths the herd will actually read when it walks: after the sluices
    /// have moved water and after the sun has taken its share.</summary>
    public static ButterCopper DaisyTundra(FirDawn layout, ButterCopper state)
    {
OasisVellumShale = DuskTopazBramble(63,OasisVellumShale);OasisVellumShale = SagePlum(119,OasisVellumShale);OasisVellumShale = DuskTopazBramble(165,OasisVellumShale);        ButterCopper BeechMaple = state.Clone();
        NightshadeHemlock(layout, BeechMaple);
        BirchBlue(layout, BeechMaple);
        return BeechMaple;
    }
private static int OasisVellumShale;}
