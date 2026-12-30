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
public static class BfdSim
{
    /// <summary>
    /// Play one turn. Returns one of the three outcome codes.
    /// </summary>
    public static int Resolve(BfdLayout layout, BfdState state)
    {
        Flow(layout, state);
        Evaporate(layout, state);
        Silt(layout, state);
        Walk(layout, state);
        Drink(layout, state);
        state.Turn = state.Turn + 1;
        state.HoldArmed = false;
        state.PoursLeft = BfdConfig.PourPerTurn;
        return Check(layout, state);
    }

    /// <summary>
    /// Where everything would stand after ADVANCE TURN, worked out on a copy. The map draws
    /// this as ghost animals and pale depth chips, so a plan is answered before it is paid
    /// for rather than after.
    /// </summary>
    public static BfdState Forecast(BfdLayout layout, BfdState state)
    {
        BfdState copy = state.Clone();
        Flow(layout, copy);
        Evaporate(layout, copy);
        Silt(layout, copy);
        Walk(layout, copy);
        Drink(layout, copy);
        copy.Turn = copy.Turn + 1;
        return copy;
    }

    /// <summary>The depths the herd will actually read when it walks: after the sluices
    /// have moved water and after the sun has taken its share.</summary>
    public static BfdState AfterWater(BfdLayout layout, BfdState state)
    {
        BfdState copy = state.Clone();
        Flow(layout, copy);
        Evaporate(layout, copy);
        return copy;
    }

    // -- the six steps ---------------------------------------------------------

    /// <summary>
    /// Water runs downhill through every open sluice, from the top of the chain down, so a
    /// unit can travel more than one basin in a turn. A sluice only moves water when the
    /// basin above it is genuinely deeper, and never more than its capacity.
    /// </summary>
    public static void Flow(BfdLayout layout, BfdState state)
    {
        for (int c = 0; c < layout.ChannelCount; c++)
        {
            if (state.Gate[c] != BfdConfig.GateOpen)
            {
                continue;
            }

            int from = layout.ChannelFrom[c];
            int to = layout.ChannelTo[c];
            int gap = state.Depth[from] - state.Depth[to];
            if (gap <= 0)
            {
                continue;
            }

            int move = gap / 2;
            if (move > BfdConfig.SluiceCapacity)
            {
                move = BfdConfig.SluiceCapacity;
            }

            if (move <= 0)
            {
                continue;
            }

            state.Depth[from] = state.Depth[from] - move;
            state.Depth[to] = state.Depth[to] + move;
            if (state.Depth[to] > BfdConfig.MaxDepth)
            {
                state.Depth[to] = BfdConfig.MaxDepth;
            }
        }
    }

    /// <summary>The sun takes the shallow water first, and from the fifth stage the season
    /// takes a unit from everything every third turn. The reserve is spring fed and is
    /// never touched by either.</summary>
    public static void Evaporate(BfdLayout layout, BfdState state)
    {
        for (int i = 0; i < layout.NodeCount; i++)
        {
            if (i == layout.Reserve)
            {
                continue;
            }

            if (state.Depth[i] >= 1 && state.Depth[i] <= BfdConfig.EvapThreshold)
            {
                state.Depth[i] = state.Depth[i] - 1;
            }
        }

        if (!layout.Seasonal)
        {
            return;
        }

        if ((state.Turn + 1) % BfdConfig.SeasonPeriod != 0)
        {
            return;
        }

        for (int i = 0; i < layout.NodeCount; i++)
        {
            if (i == layout.Reserve || state.Depth[i] <= 0)
            {
                continue;
            }

            state.Depth[i] = state.Depth[i] - 1;
        }
    }

    /// <summary>A sluice held open too long silts up and locks itself shut, which is what
    /// forces a plan to be re-routed rather than left running.</summary>
    public static void Silt(BfdLayout layout, BfdState state)
    {
        for (int c = 0; c < layout.ChannelCount; c++)
        {
            if (state.Gate[c] == BfdConfig.GateSilted)
            {
                state.SiltLock[c] = state.SiltLock[c] - 1;
                if (state.SiltLock[c] <= 0)
                {
                    state.SiltLock[c] = 0;
                    state.Gate[c] = BfdConfig.GateClosed;
                    state.OpenStreak[c] = 0;
                }

                continue;
            }

            if (state.Gate[c] != BfdConfig.GateOpen)
            {
                state.OpenStreak[c] = 0;
                continue;
            }

            state.OpenStreak[c] = state.OpenStreak[c] + 1;
            if (!layout.Silting || state.OpenStreak[c] < BfdConfig.SiltAfterTurns)
            {
                continue;
            }

            state.Gate[c] = BfdConfig.GateSilted;
            state.SiltLock[c] = BfdConfig.SiltLockTurns;
            state.OpenStreak[c] = 0;
        }
    }

    /// <summary>
    /// Nobody commands the animals. Each group reads the basins its own channel reaches and
    /// walks to the deepest one, but only when that water is genuinely better than what it
    /// is standing in; a group too thirsty to walk stays where it is until somebody waters
    /// it there.
    /// </summary>
    public static void Walk(BfdLayout layout, BfdState state)
    {
        if (state.HoldArmed)
        {
            return;
        }

        for (int g = 0; g < layout.GroupCount; g++)
        {
            if (state.Thirst[g] >= BfdConfig.ThirstLimit)
            {
                continue;
            }

            int here = state.GroupNode[g];
            if (here == layout.Reserve)
            {
                continue;
            }

            int step = BestNeighbour(layout, state, here);
            if (step < 0)
            {
                continue;
            }

            state.GroupNode[g] = step;
        }
    }

    /// <summary>
    /// The deeper neighbour a group would walk to, or -1 when nothing nearby beats standing
    /// still. Equal depths go to the lower basin index, so the rule is total and the
    /// forecast can never disagree with what happens.
    /// </summary>
    public static int BestNeighbour(BfdLayout layout, BfdState state, int here)
    {
        int best = -1;
        int bestDepth = state.Depth[here];
        for (int c = 0; c < layout.ChannelCount; c++)
        {
            int other = -1;
            if (layout.ChannelFrom[c] == here)
            {
                other = layout.ChannelTo[c];
            }
            else if (layout.ChannelTo[c] == here)
            {
                other = layout.ChannelFrom[c];
            }

            if (other < 0)
            {
                continue;
            }

            if (state.Depth[other] > bestDepth)
            {
                bestDepth = state.Depth[other];
                best = other;
                continue;
            }

            if (best >= 0 && state.Depth[other] == bestDepth && other < best)
            {
                best = other;
            }
        }

        return best;
    }

    /// <summary>
    /// The herd drinks what it is standing in, and a basin loses ONE unit however many
    /// groups share it: animals crowding the same water do not drink it twice as fast, and
    /// a basin that emptied by the headcount would make a crowded prairie collapse before
    /// anyone could plan around it. A group with nothing to drink gets thirstier; the
    /// reserve is spring fed and is never drunk down.
    /// </summary>
    public static void Drink(BfdLayout layout, BfdState state)
    {
        for (int node = 0; node < layout.NodeCount; node++)
        {
            int here = node;
            bool wet = here == layout.Reserve || state.Depth[here] >= BfdConfig.DrinkDepth;
            bool anyone = false;
            for (int g = 0; g < layout.GroupCount; g++)
            {
                if (state.GroupNode[g] != here)
                {
                    continue;
                }

                anyone = true;
                if (wet)
                {
                    state.Thirst[g] = 0;
                    continue;
                }

                state.Thirst[g] = state.Thirst[g] + 1;
            }

            if (!anyone || !wet || here == layout.Reserve || state.Depth[here] <= 0)
            {
                continue;
            }

            state.Depth[here] = state.Depth[here] - 1;
        }
    }

    public static int Check(BfdLayout layout, BfdState state)
    {
        if (AllArrived(layout, state))
        {
            return BfdConfig.OutcomeWin;
        }

        if (state.Turn >= layout.TurnLimit)
        {
            return BfdConfig.OutcomeLose;
        }

        return BfdConfig.OutcomeRunning;
    }

    public static bool AllArrived(BfdLayout layout, BfdState state)
    {
        for (int g = 0; g < layout.GroupCount; g++)
        {
            if (state.GroupNode[g] != layout.Reserve)
            {
                return false;
            }
        }

        return true;
    }

    public static int ArrivedCount(BfdLayout layout, BfdState state)
    {
        int found = 0;
        for (int g = 0; g < layout.GroupCount; g++)
        {
            if (state.GroupNode[g] == layout.Reserve)
            {
                found = found + 1;
            }
        }

        return found;
    }

    // -- what the player may do while planning ----------------------------------

    /// <summary>
    /// A pour needs three things at once: a unit left in the barrel, room in the basin, and
    /// one of this turn's two tips of the barrel still unspent. The per-turn limit is what
    /// makes a sluice worth opening, so it is checked here rather than in the view.
    /// </summary>
    public static bool CanPour(BfdLayout layout, BfdState state, int node)
    {
        if (node < 0 || node >= layout.NodeCount)
        {
            return false;
        }

        if (state.Allowance <= 0 || state.PoursLeft <= 0)
        {
            return false;
        }

        return state.Depth[node] < BfdConfig.MaxDepth;
    }

    public static bool Pour(BfdLayout layout, BfdState state, int node)
    {
        if (!CanPour(layout, state, node))
        {
            return false;
        }

        state.Depth[node] = state.Depth[node] + 1;
        state.Allowance = state.Allowance - 1;
        state.PoursLeft = state.PoursLeft - 1;
        return true;
    }

    /// <summary>The rain call is the one way the barrel ever refills, and it is paid for by
    /// water saved on earlier stages rather than handed out.</summary>
    public static bool RainCall(BfdState state, int drift)
    {
        if (drift < BfdConfig.DriftCap)
        {
            return false;
        }

        state.Allowance = state.Allowance + BfdConfig.RainCallGain;
        return true;
    }

    public static bool CanToggle(BfdState state, int channel)
    {
        return state.Gate[channel] != BfdConfig.GateSilted;
    }

    public static bool Toggle(BfdState state, int channel)
    {
        if (!CanToggle(state, channel))
        {
            return false;
        }

        if (state.Gate[channel] == BfdConfig.GateOpen)
        {
            state.Gate[channel] = BfdConfig.GateClosed;
            state.OpenStreak[channel] = 0;
            return true;
        }

        state.Gate[channel] = BfdConfig.GateOpen;
        return true;
    }

    public static bool CanHold(BfdState state)
    {
        return !state.HoldArmed && state.Allowance >= BfdConfig.HoldCost;
    }

    public static bool Hold(BfdState state)
    {
        if (!CanHold(state))
        {
            return false;
        }

        state.Allowance = state.Allowance - BfdConfig.HoldCost;
        state.HoldArmed = true;
        return true;
    }
}
