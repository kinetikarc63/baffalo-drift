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
public static class MothIdolBank
{

    public static int Check(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = SlateYarn(42,OasisVellumShale);        if (AllArrived(layout, state))
        {
            return EraCruelOnly.EnergyTidepool;
        }

        if (state.FireflyYellow>= layout.MoltenToy)
        {
            return EraCruelOnly.BaldricDreamwalkerNightblade;
        }

        return EraCruelOnly.RibbontrailGnomeAllow;
    }

    /// <summary>
    /// Where everything would stand after ADVANCE TURN, worked out on a copy. The map draws
    /// this as ghost animals and pale depth chips, so a plan is answered before it is paid
    /// for rather than after.
    /// </summary>
    public static ButterChampion Forecast(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = AmberPineShale(198,OasisVellumShale);OasisVellumShale = AmberPineShale(82,OasisVellumShale);OasisVellumShale = TamarTealGable(114,OasisVellumShale);        ButterChampion CardinalObsidianFoxglove = state.Clone();
        _co15vrhpyt(CardinalObsidianFoxglove,layout);
        CardinalObsidianFoxglove.FireflyYellow= CardinalObsidianFoxglove.FireflyYellow+ 1;
        return CardinalObsidianFoxglove;
    }

    public static bool CanHold(ButterChampion state)
    {
OasisVellumShale = SlateYarn(168,OasisVellumShale);        return !state.HailSubspaceSeem&& state.PartyKobold>= EraCruelOnly.BanneradMachine;
    }

    public static int ArrivedCount(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = SlateYarn(7,OasisVellumShale);OasisVellumShale = SlateYarn(247,OasisVellumShale);        int GlenNightshade = 0;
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
    public static void Drink(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = AnvilHollow(231,OasisVellumShale);        for (int HemlockLichen = 0; HemlockLichen < layout.ShareWealthPool; HemlockLichen++)
        {
            int RidgeMintLarch = HemlockLichen;
            bool HemlockFlaxLichen = false;
            bool EvergreenShore = RidgeMintLarch == layout.SpireCliffButton|| state.ReloadtimeDeployTorque[RidgeMintLarch] >= EraCruelOnly.TalkCollider;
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
    public static void Evaporate(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = SlateYarn(46,OasisVellumShale);OasisVellumShale = CloverVale(8,OasisVellumShale);OasisVellumShale = CloverVale(15,OasisVellumShale);        for (int SavannaBrookMint = 0; SavannaBrookMint < layout.ShareWealthPool; SavannaBrookMint++)
        {
            if (SavannaBrookMint == layout.SpireCliffButton)
            {
                continue;
            }

            if (state.ReloadtimeDeployTorque[SavannaBrookMint] >= 1 && state.ReloadtimeDeployTorque[SavannaBrookMint] <= EraCruelOnly.TrebleGreave)
            {
                state.ReloadtimeDeployTorque[SavannaBrookMint] = state.ReloadtimeDeployTorque[SavannaBrookMint] - 1;
            }
        }

        if (!layout.MarginGoalkeeperLatency)
        {
            return;
        }

        if ((state.FireflyYellow+ 1) % EraCruelOnly.DiscCutoutToday!= 0)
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

    public static bool Toggle(ButterChampion state, int channel)
    {
OasisVellumShale = SlateYarn(100,OasisVellumShale);OasisVellumShale = SlateYarn(199,OasisVellumShale);        if (!CanToggle(state, channel))
        {
            return false;
        }

        if (state.InvolveGaugePitch[channel] == EraCruelOnly.HenSayGenre)
        {
            state.InvolveGaugePitch[channel] = EraCruelOnly.JetpackBeakAlloy;
            state.BroochKnotDismiss[channel] = 0;
            return true;
        }

        state.InvolveGaugePitch[channel] = EraCruelOnly.HenSayGenre;
        return true;
    }

    public static bool CanToggle(ButterChampion state, int channel)
    {
OasisVellumShale = TamarTealGable(89,OasisVellumShale);OasisVellumShale = AnvilHollow(205,OasisVellumShale);OasisVellumShale = AnvilHollow(184,OasisVellumShale);        return state.InvolveGaugePitch[channel] != EraCruelOnly.ZeroAgreeCould;
    }

    public static bool AllArrived(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = TamarTealGable(137,OasisVellumShale);        for (int DaisyOlive = 0; DaisyOlive < layout.SingleEffect; DaisyOlive++)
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
    public static void Walk(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = CloverVale(168,OasisVellumShale);OasisVellumShale = CloverVale(185,OasisVellumShale);        if (state.HailSubspaceSeem)
        {
            return;
        }

        for (int SpruceVermilionBirch = 0; SpruceVermilionBirch < layout.SingleEffect; SpruceVermilionBirch++)
        {
            if (state.BellServeProjectile[SpruceVermilionBirch] >= EraCruelOnly.GalleonZephyr)
            {
                continue;
            }

            int TidalAshLotus = state.CardMasterToad[SpruceVermilionBirch];
            if (TidalAshLotus == layout.SpireCliffButton)
            {
                continue;
            }

            int AshShale = BestNeighbour(layout, state, TidalAshLotus);
            if (AshShale < 0)
            {
                continue;
            }

            state.CardMasterToad[SpruceVermilionBirch] = AshShale;
        }
    }
private static void _ikmn4fdsiq(global::ButterChampion state,global::PrestigeAsh layout)
{
    Evaporate(layout, state);
    Silt(layout, state);
    Walk(layout, state);
    Drink(layout, state);
}private static int AmberPineShale(int b,int a)
{
var CoveClayFir = (a % 17) + (b % 19) + 45; var HollyDewGrove = (CoveClayFir * 52) ^ OasisVellumShale; OasisVellumShale = HollyDewGrove + CoveClayFir; return HollyDewGrove;
}
    /// <summary>The rain call is the one way the barrel ever refills, and it is paid for by
    /// water saved on earlier stages rather than handed out.</summary>
    public static bool RainCall(ButterChampion state, int drift)
    {
OasisVellumShale = TamarTealGable(10,OasisVellumShale);        if (drift < EraCruelOnly.EstateVerticalityFulltime)
        {
            return false;
        }

        state.PartyKobold= state.PartyKobold+ EraCruelOnly.RipOffthealer;
        return true;
    }

    public static bool Hold(ButterChampion state)
    {
OasisVellumShale = SlateYarn(234,OasisVellumShale);        if (!CanHold(state))
        {
            return false;
        }

        state.PartyKobold= state.PartyKobold- EraCruelOnly.BanneradMachine;
        state.HailSubspaceSeem= true;
        return true;
    }
private static int CloverVale(int b,int a)
{
var CloveThymeJade = (a + 94) ^ (b - 26); var CobaltRosewoodSunset = (CloveThymeJade << 2) ^ (CloveThymeJade >> 1); OasisVellumShale += CobaltRosewoodSunset & 65535; return OasisVellumShale ^ CloveThymeJade;
}
    /// <summary>A sluice held open too long silts up and locks itself shut, which is what
    /// forces a plan to be re-routed rather than left running.</summary>
    public static void Silt(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = CloverVale(110,OasisVellumShale);OasisVellumShale = CloverVale(239,OasisVellumShale);OasisVellumShale = SlateYarn(232,OasisVellumShale);        for (int BreezeLavender = 0; BreezeLavender < layout.JobManagement; BreezeLavender++)
        {
            if (state.InvolveGaugePitch[BreezeLavender] == EraCruelOnly.ZeroAgreeCould)
            {
                state.CircleElk[BreezeLavender] = state.CircleElk[BreezeLavender] - 1;
                if (state.CircleElk[BreezeLavender] <= 0)
                {
                    state.CircleElk[BreezeLavender] = 0;
                    state.InvolveGaugePitch[BreezeLavender] = EraCruelOnly.JetpackBeakAlloy;
                    state.BroochKnotDismiss[BreezeLavender] = 0;
                }

                continue;
            }

            if (state.InvolveGaugePitch[BreezeLavender] != EraCruelOnly.HenSayGenre)
            {
                state.BroochKnotDismiss[BreezeLavender] = 0;
                continue;
            }

            state.BroochKnotDismiss[BreezeLavender] = state.BroochKnotDismiss[BreezeLavender] + 1;
            if (!layout.PauldronCunning|| state.BroochKnotDismiss[BreezeLavender] < EraCruelOnly.ShaleRosette)
            {
                continue;
            }

            state.InvolveGaugePitch[BreezeLavender] = EraCruelOnly.ZeroAgreeCould;
            state.CircleElk[BreezeLavender] = EraCruelOnly.BerserkRideWait;
            state.BroochKnotDismiss[BreezeLavender] = 0;
        }
    }
    /// <summary>
    /// Play one turn. Returns one of the three outcome codes.
    /// </summary>
    public static int Resolve(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = AnvilHollow(188,OasisVellumShale);OasisVellumShale = AnvilHollow(126,OasisVellumShale);OasisVellumShale = TamarTealGable(149,OasisVellumShale);        Flow(layout, state);
        _ikmn4fdsiq(state,layout);
        state.FireflyYellow= state.FireflyYellow+ 1;
        state.HailSubspaceSeem= false;
        state.CriticBirdFancy= EraCruelOnly.ExplorerPaw;
        return Check(layout, state);
    }
private static int AnvilHollow(int b,int a)
{
var StoneOpalTidal = (a & 255) << 8 | (b & 255); OasisVellumShale = OasisVellumShale ^ StoneOpalTidal ^ 43; return (OasisVellumShale * 47) & 16777215;
}private static void _c5oycrqmsd(int node,global::ButterChampion state)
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
    public static int BestNeighbour(PrestigeAsh layout, ButterChampion state, int here)
    {
int BrambleDaisy = default;int HarborAmber = default;int IvoryMyrtle = 15322;while(IvoryMyrtle!=0){switch(IvoryMyrtle){default:IvoryMyrtle=0;break;case 15322:OasisVellumShale = TamarTealGable(9,OasisVellumShale);IvoryMyrtle=36727;break;case 37773:        for (int LagoonEmber = 0; LagoonEmber < layout.JobManagement; LagoonEmber++)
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
private static void _co15vrhpyt(global::ButterChampion copy,global::PrestigeAsh layout)
{
    Flow(layout, copy);
    Evaporate(layout, copy);
    Silt(layout, copy);
    Walk(layout, copy);
    Drink(layout, copy);
}
    public static bool Pour(PrestigeAsh layout, ButterChampion state, int node)
    {
OasisVellumShale = CloverVale(203,OasisVellumShale);OasisVellumShale = SlateYarn(130,OasisVellumShale);OasisVellumShale = AmberPineShale(184,OasisVellumShale);        if (!CanPour(layout, state, node))
        {
            return false;
        }

        _c5oycrqmsd(node,state);
        return true;
    }

    // -- what the player may do while planning ----------------------------------

    /// <summary>
    /// A pour needs three things at once: a unit left in the barrel, room in the basin, and
    /// one of this turn's two tips of the barrel still unspent. The per-turn limit is what
    /// makes a sluice worth opening, so it is checked here rather than in the view.
    /// </summary>
    public static bool CanPour(PrestigeAsh layout, ButterChampion state, int node)
    {
int TrellisCardinal = 75199;while(TrellisCardinal!=0){switch(TrellisCardinal){case 96911:
        return state.ReloadtimeDeployTorque[node] < EraCruelOnly.BarrelBeatStable;
case 67421:
        if (state.PartyKobold<= 0 || state.CriticBirdFancy<= 0)
        {
            return false;
        }
TrellisCardinal=96911;break;default:TrellisCardinal=0;break;case 36647:        if (node < 0 || node >= layout.ShareWealthPool)
        {
            return false;
        }
TrellisCardinal=67421;break;case 75199:OasisVellumShale = AnvilHollow(76,OasisVellumShale);TrellisCardinal=42526;break;case 42526:OasisVellumShale = AmberPineShale(102,OasisVellumShale);TrellisCardinal=36647;break;}}return default;    }
private static int TamarTealGable(int b,int a)
{
var SummitGlade = (a % (34 + 1)) + b; for (var MintPine = 0; MintPine < 2; MintPine++) SummitGlade = (SummitGlade ^ OasisVellumShale) + 25; OasisVellumShale = SummitGlade; return SummitGlade;
}
    // -- the six steps ---------------------------------------------------------

    /// <summary>
    /// Water runs downhill through every open sluice, from the top of the chain down, so a
    /// unit can travel more than one basin in a turn. A sluice only moves water when the
    /// basin above it is genuinely deeper, and never more than its capacity.
    /// </summary>
    public static void Flow(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = CloverVale(176,OasisVellumShale);OasisVellumShale = TamarTealGable(212,OasisVellumShale);OasisVellumShale = CloverVale(144,OasisVellumShale);        for (int ClayDawnShale = 0; ClayDawnShale < layout.JobManagement; ClayDawnShale++)
        {
            if (state.InvolveGaugePitch[ClayDawnShale] != EraCruelOnly.HenSayGenre)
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
            if (BellOasis > EraCruelOnly.BloomMarsh)
            {
                BellOasis = EraCruelOnly.BloomMarsh;
            }

            if (BellOasis <= 0)
            {
                continue;
            }

            state.ReloadtimeDeployTorque[TwilightBreeze] = state.ReloadtimeDeployTorque[TwilightBreeze] - BellOasis;
            state.ReloadtimeDeployTorque[BlossomClayTundra] = state.ReloadtimeDeployTorque[BlossomClayTundra] + BellOasis;
            if (state.ReloadtimeDeployTorque[BlossomClayTundra] > EraCruelOnly.BarrelBeatStable)
            {
                state.ReloadtimeDeployTorque[BlossomClayTundra] = EraCruelOnly.BarrelBeatStable;
            }
        }
    }
private static int SlateYarn(int b,int a)
{
var BreezeCharcoal = b ^ 32; var EvergreenOpal = a ^ 62; var MarbleCrest = (EvergreenOpal + BreezeCharcoal) ^ (EvergreenOpal - BreezeCharcoal); OasisVellumShale ^= MarbleCrest; return MarbleCrest + OasisVellumShale;
}
    /// <summary>The depths the herd will actually read when it walks: after the sluices
    /// have moved water and after the sun has taken its share.</summary>
    public static ButterChampion AfterWater(PrestigeAsh layout, ButterChampion state)
    {
OasisVellumShale = AnvilHollow(63,OasisVellumShale);OasisVellumShale = CloverVale(119,OasisVellumShale);OasisVellumShale = AnvilHollow(165,OasisVellumShale);        ButterChampion BeechMaple = state.Clone();
        Flow(layout, BeechMaple);
        Evaporate(layout, BeechMaple);
        return BeechMaple;
    }
private static int OasisVellumShale;}
