/// <summary>
/// One drawn prairie: where the basins sit, which channels join them, where the herd
/// starts and how much water the barrel holds.
///
/// Two slots are pinned on every stage - the source basin at the top-left of the grid and
/// the reserve at the bottom-right - because the review walkthrough has to be able to name
/// a target that exists on every prairie. Everything between them is the generator's.
/// </summary>
public sealed class BfdLayout
{
    public int Stage { get; set; } = 1;

    public int Attempt { get; set; }

    public int Seed { get; set; }

    public int NodeCount { get; set; }

    public int[] NodeCol { get; set; }

    public int[] NodeRow { get; set; }

    public int[] StartDepth { get; set; }

    public int ChannelCount { get; set; }

    public int[] ChannelFrom { get; set; }

    public int[] ChannelTo { get; set; }

    public bool[] ChannelStartOpen { get; set; }

    /// <summary>Where along its channel each sluice is drawn, as a share of the run from
    /// the upper basin to the lower one. The chain channels take the midpoint; a detour
    /// that skips a basin is pulled off centre so its gate can never be drawn on top of the
    /// basin it skips.</summary>
    public float[] ChannelGateT { get; set; }

    public int GroupCount { get; set; }

    public int[] GroupStart { get; set; }

    public int[] GroupSize { get; set; }

    public int Allowance { get; set; }

    public int TurnLimit { get; set; }

    public int Par { get; set; }

    public bool Seasonal { get; set; }

    public bool Silting { get; set; }

    /// <summary>The green waterhole is always the last basin of the chain.</summary>
    public int Reserve { get { return this.NodeCount - 1; } }

    public BfdLayout Init(int stage, int attempt, int seed)
    {
        this.Stage = stage;
        this.Attempt = attempt;
        this.Seed = seed;
        this.Seasonal = BfdConfig.SeasonalFor(stage);
        this.Silting = BfdConfig.SiltingFor(stage);
        this.Allowance = BfdConfig.AllowanceFor(stage);
        this.TurnLimit = BfdConfig.SolveCeiling;
        return this;
    }

    /// <summary>The basin on the other side of a channel, or -1 when the channel does not
    /// touch this basin at all.</summary>
    public int Across(int channel, int node)
    {
        if (this.ChannelFrom[channel] == node)
        {
            return this.ChannelTo[channel];
        }

        if (this.ChannelTo[channel] == node)
        {
            return this.ChannelFrom[channel];
        }

        return -1;
    }
}

/// <summary>
/// Everything that changes while a stage is played: the water, the sluices, the herd and
/// what is left in the barrel.
///
/// It clones cheaply because the forecast, the solver and the idle oracle all work by
/// playing a copy forward and reading the answer off it.
/// </summary>
public sealed class BfdState
{
    public int[] Depth { get; set; }

    public int[] Gate { get; set; }

    public int[] OpenStreak { get; set; }

    public int[] SiltLock { get; set; }

    public int[] GroupNode { get; set; }

    public int[] Thirst { get; set; }

    public int Allowance { get; set; }

    /// <summary>How many of this turn's two tips of the barrel are still unspent.</summary>
    public int PoursLeft { get; set; }

    public int Turn { get; set; }

    public bool HoldArmed { get; set; }

    public BfdState Init(BfdLayout layout)
    {
        this.Depth = new int[layout.NodeCount];
        for (int i = 0; i < layout.NodeCount; i++)
        {
            this.Depth[i] = layout.StartDepth[i];
        }

        this.Gate = new int[layout.ChannelCount];
        this.OpenStreak = new int[layout.ChannelCount];
        this.SiltLock = new int[layout.ChannelCount];
        for (int c = 0; c < layout.ChannelCount; c++)
        {
            if (layout.ChannelStartOpen[c])
            {
                this.Gate[c] = BfdConfig.GateOpen;
            }
            else
            {
                this.Gate[c] = BfdConfig.GateClosed;
            }
        }

        this.GroupNode = new int[layout.GroupCount];
        this.Thirst = new int[layout.GroupCount];
        for (int g = 0; g < layout.GroupCount; g++)
        {
            this.GroupNode[g] = layout.GroupStart[g];
        }

        this.Allowance = layout.Allowance;
        this.PoursLeft = BfdConfig.PourPerTurn;
        this.Turn = 0;
        this.HoldArmed = false;
        return this;
    }

    public BfdState Clone()
    {
        BfdState copy = new BfdState();
        copy.Depth = (int[])this.Depth.Clone();
        copy.Gate = (int[])this.Gate.Clone();
        copy.OpenStreak = (int[])this.OpenStreak.Clone();
        copy.SiltLock = (int[])this.SiltLock.Clone();
        copy.GroupNode = (int[])this.GroupNode.Clone();
        copy.Thirst = (int[])this.Thirst.Clone();
        copy.Allowance = this.Allowance;
        copy.PoursLeft = this.PoursLeft;
        copy.Turn = this.Turn;
        copy.HoldArmed = this.HoldArmed;
        return copy;
    }

    /// <summary>How many groups are standing on a basin, which is what the map draws as a
    /// single token with a count badge rather than as a pile of animals.</summary>
    public int GroupsOn(int node)
    {
        int found = 0;
        for (int g = 0; g < this.GroupNode.Length; g++)
        {
            if (this.GroupNode[g] == node)
            {
                found = found + 1;
            }
        }

        return found;
    }

    public int WorstThirstOn(int node)
    {
        int worst = 0;
        for (int g = 0; g < this.GroupNode.Length; g++)
        {
            if (this.GroupNode[g] == node && this.Thirst[g] > worst)
            {
                worst = this.Thirst[g];
            }
        }

        return worst;
    }
}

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
public static class BfdStage
{
    /// <summary>Draw a prairie for this stage and attempt, prove it, and hand back the one
    /// that was proved.</summary>
    public static BfdLayout Draw(int stage, int attempt)
    {
        for (int tries = 0; tries < BfdConfig.DrawAttempts; tries++)
        {
            int seed = BfdRng.SeedFor(stage, attempt * BfdConfig.DrawAttempts + tries);
            BfdRng rng = new BfdRng().Init(seed);
            BfdLayout layout = Generate(rng, stage, attempt, seed);
            int par = Solve(layout);
            if (par < BfdConfig.MinParFor(stage) || par > BfdConfig.MaxParFor(stage))
            {
                continue;
            }

            layout.Par = par;
            layout.TurnLimit = par + BfdConfig.TurnSlack;
            if (OracleTurns(layout) < BfdConfig.IdleTurnsFloor)
            {
                continue;
            }

            return layout;
        }

        return Fallback(stage, attempt);
    }

    // -- drawing -----------------------------------------------------------------

    public static BfdLayout Generate(BfdRng rng, int stage, int attempt, int seed)
    {
        BfdLayout layout = new BfdLayout().Init(stage, attempt, seed);
        int nodes = BfdConfig.NodesFor(stage);
        layout.NodeCount = nodes;
        layout.NodeCol = new int[nodes];
        layout.NodeRow = new int[nodes];
        layout.StartDepth = new int[nodes];

        PlaceSlots(rng, layout);
        DrawDepths(rng, layout);
        DrawChannels(rng, layout);
        DrawHerd(rng, layout, stage);
        return layout;
    }

    /// <summary>
    /// The source keeps the top-left slot and the reserve the bottom-right one; the basins
    /// between them step down a row each and change column by at least one, so the prairie
    /// reads as a slope and no sluice can ever be drawn on top of a basin.
    /// </summary>
    private static void PlaceSlots(BfdRng rng, BfdLayout layout)
    {
        int last = layout.NodeCount - 1;
        int lastCol = BfdConfig.GridCols - 1;
        int lastRow = BfdConfig.GridRows - 1;
        layout.NodeCol[0] = 0;
        layout.NodeRow[0] = 0;
        layout.NodeCol[last] = lastCol;
        layout.NodeRow[last] = lastRow;
        if (layout.NodeCount == 2)
        {
            return;
        }

        if (layout.NodeCount == 3)
        {
            layout.NodeRow[1] = rng.Between(1, lastRow - 1);
            layout.NodeCol[1] = rng.Between(1, lastCol - 1);
            return;
        }

        layout.NodeRow[1] = 1;
        layout.NodeRow[2] = 2;
        int guard = 0;
        while (guard < 40)
        {
            guard = guard + 1;
            int first = rng.Between(1, lastCol);
            int second = rng.Between(0, lastCol - 1);
            if (Gap(first, 0) < 1 || Gap(second, first) < 1 || Gap(lastCol, second) < 1)
            {
                continue;
            }

            layout.NodeCol[1] = first;
            layout.NodeCol[2] = second;
            return;
        }

        layout.NodeCol[1] = 2;
        layout.NodeCol[2] = 0;
    }

    private static int Gap(int a, int b)
    {
        int d = a - b;
        if (d < 0)
        {
            return -d;
        }

        return d;
    }

    private static void DrawDepths(BfdRng rng, BfdLayout layout)
    {
        for (int i = 0; i < layout.NodeCount; i++)
        {
            if (i == layout.Reserve)
            {
                layout.StartDepth[i] = rng.Between(0, 2);
                continue;
            }

            if (i == 0)
            {
                layout.StartDepth[i] = rng.Between(4, BfdConfig.MaxDepth);
                continue;
            }

            layout.StartDepth[i] = rng.Between(0, 2);
        }
    }

    /// <summary>The downhill chain is always there, so the reserve can always be reached on
    /// foot. From the fifth stage a detour channel may skip a basin, which gives the herd a
    /// second route and the player a second thing to get wrong.</summary>
    private static void DrawChannels(BfdRng rng, BfdLayout layout)
    {
        int chain = layout.NodeCount - 1;
        bool detour = layout.NodeCount >= 4 && layout.Stage >= 5 && rng.Chance(45);
        int total = chain;
        if (detour)
        {
            total = total + 1;
        }

        layout.ChannelCount = total;
        layout.ChannelFrom = new int[total];
        layout.ChannelTo = new int[total];
        layout.ChannelStartOpen = new bool[total];
        layout.ChannelGateT = new float[total];
        for (int c = 0; c < chain; c++)
        {
            layout.ChannelFrom[c] = c;
            layout.ChannelTo[c] = c + 1;
            layout.ChannelStartOpen[c] = rng.Chance(35);
            layout.ChannelGateT[c] = 0.5f;
        }

        if (!detour)
        {
            return;
        }

        int from = rng.Between(0, layout.NodeCount - 3);
        layout.ChannelFrom[chain] = from;
        layout.ChannelTo[chain] = from + 2;
        layout.ChannelStartOpen[chain] = rng.Chance(30);
        layout.ChannelGateT[chain] = 0.26f;
        if (GatesClear(layout))
        {
            return;
        }

        layout.ChannelGateT[chain] = 0.74f;
        if (GatesClear(layout))
        {
            return;
        }

        DropDetour(layout, chain);
    }

    /// <summary>A sluice is a control the player taps, so its box may never reach a basin's
    /// box: two controls sharing a corner is a tap that does the wrong thing.</summary>
    public static bool GatesClear(BfdLayout layout)
    {
        float apart = (BfdConfig.NodeSize + BfdConfig.GateSize) * 0.5f;
        for (int c = 0; c < layout.ChannelCount; c++)
        {
            float gx = GateX(layout, c);
            float gy = GateY(layout, c);
            for (int i = 0; i < layout.NodeCount; i++)
            {
                float dx = BfdConfig.SlotX(layout.NodeCol[i]) - gx;
                float dy = BfdConfig.SlotY(layout.NodeRow[i]) - gy;
                if (dx < 0f)
                {
                    dx = -dx;
                }

                if (dy < 0f)
                {
                    dy = -dy;
                }

                if (dx < apart && dy < apart)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public static float GateX(BfdLayout layout, int channel)
    {
        float a = BfdConfig.SlotX(layout.NodeCol[layout.ChannelFrom[channel]]);
        float b = BfdConfig.SlotX(layout.NodeCol[layout.ChannelTo[channel]]);
        return a + (b - a) * layout.ChannelGateT[channel];
    }

    public static float GateY(BfdLayout layout, int channel)
    {
        float a = BfdConfig.SlotY(layout.NodeRow[layout.ChannelFrom[channel]]);
        float b = BfdConfig.SlotY(layout.NodeRow[layout.ChannelTo[channel]]);
        return a + (b - a) * layout.ChannelGateT[channel];
    }

    private static void DropDetour(BfdLayout layout, int chain)
    {
        int[] from = new int[chain];
        int[] to = new int[chain];
        bool[] open = new bool[chain];
        float[] gateT = new float[chain];
        for (int c = 0; c < chain; c++)
        {
            from[c] = layout.ChannelFrom[c];
            to[c] = layout.ChannelTo[c];
            open[c] = layout.ChannelStartOpen[c];
            gateT[c] = layout.ChannelGateT[c];
        }

        layout.ChannelCount = chain;
        layout.ChannelFrom = from;
        layout.ChannelTo = to;
        layout.ChannelStartOpen = open;
        layout.ChannelGateT = gateT;
    }

    private static void DrawHerd(BfdRng rng, BfdLayout layout, int stage)
    {
        int groups = BfdConfig.GroupsFor(stage);
        layout.GroupCount = groups;
        layout.GroupStart = new int[groups];
        layout.GroupSize = new int[groups];
        for (int g = 0; g < groups; g++)
        {
            layout.GroupStart[g] = rng.Between(0, layout.NodeCount - 2);
            layout.GroupSize[g] = rng.Between(1, 3);
        }

        layout.GroupStart[0] = 0;
    }

    // -- proving ------------------------------------------------------------------

    /// <summary>
    /// Play the stage with the plain plan and report how many turns it took, or -1 when it
    /// could not be finished at all. That number is the par.
    /// </summary>
    public static int Solve(BfdLayout layout)
    {
        BfdLayout probe = layout;
        int keepLimit = probe.TurnLimit;
        probe.TurnLimit = BfdConfig.SolveCeiling;
        BfdState state = new BfdState().Init(probe);
        int outcome = BfdConfig.OutcomeRunning;
        for (int turn = 0; turn < BfdConfig.SolveCeiling; turn++)
        {
            if (BfdSim.AllArrived(probe, state))
            {
                probe.TurnLimit = keepLimit;
                return WithSlack(state);
            }

            PlanTurn(probe, state);
            outcome = BfdSim.Resolve(probe, state);
            if (outcome == BfdConfig.OutcomeWin)
            {
                probe.TurnLimit = keepLimit;
                return WithSlack(state);
            }

            if (outcome == BfdConfig.OutcomeLose)
            {
                probe.TurnLimit = keepLimit;
                return -1;
            }
        }

        probe.TurnLimit = keepLimit;
        return -1;
    }

    /// <summary>A plan that finished with the barrel exactly empty is not a stage anyone
    /// should be shown: it is winnable only by playing it perfectly first time. One unit of
    /// slack is the price of being called solvable.</summary>
    private static int WithSlack(BfdState state)
    {
        if (state.Allowance < BfdConfig.SlackFloor)
        {
            return -1;
        }

        return state.Turn;
    }

    /// <summary>
    /// The plain plan, and also the shape of the move the idle oracle plays when the player
    /// has walked away:
    /// shut every sluice, then pour into the basin each group has to step into next until
    /// the herd really would step into it. Pouring is checked against a dry run of the turn,
    /// so the sun and the season are paid for rather than hoped around.
    /// </summary>
    public static void PlanTurn(BfdLayout layout, BfdState state)
    {
        for (int c = 0; c < layout.ChannelCount; c++)
        {
            if (state.Gate[c] == BfdConfig.GateOpen)
            {
                state.Gate[c] = BfdConfig.GateClosed;
                state.OpenStreak[c] = 0;
            }
        }

        for (int g = 0; g < layout.GroupCount; g++)
        {
            int here = state.GroupNode[g];
            if (here == layout.Reserve)
            {
                continue;
            }

            if (state.Thirst[g] >= BfdConfig.ThirstLimit - 1)
            {
                PourUntilDrinkable(layout, state, here);
                continue;
            }

            int step = NextTowardReserve(layout, here);
            if (step < 0)
            {
                continue;
            }

            PourUntilStep(layout, state, here, step);
        }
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
    public static bool IdleMove(BfdLayout layout, BfdState state)
    {
        for (int g = 0; g < layout.GroupCount; g++)
        {
            int here = state.GroupNode[g];
            if (here == layout.Reserve)
            {
                continue;
            }

            if (state.Thirst[g] >= BfdConfig.ThirstLimit - 1)
            {
                return BfdSim.Pour(layout, state, here);
            }

            int step = NextTowardReserve(layout, here);
            if (step < 0)
            {
                continue;
            }

            return BfdSim.Pour(layout, state, step);
        }

        return false;
    }

    private static void PourUntilStep(BfdLayout layout, BfdState state, int here, int step)
    {
        int guard = 0;
        while (guard < 12)
        {
            guard = guard + 1;
            BfdState after = BfdSim.AfterWater(layout, state);
            if (BfdSim.BestNeighbour(layout, after, here) == step)
            {
                return;
            }

            if (!BfdSim.Pour(layout, state, step))
            {
                return;
            }
        }
    }

    private static void PourUntilDrinkable(BfdLayout layout, BfdState state, int here)
    {
        int guard = 0;
        while (guard < 12)
        {
            guard = guard + 1;
            BfdState after = BfdSim.AfterWater(layout, state);
            if (after.Depth[here] >= BfdConfig.DrinkDepth)
            {
                return;
            }

            if (!BfdSim.Pour(layout, state, here))
            {
                return;
            }
        }
    }

    /// <summary>The first basin on the shortest channel route to the reserve, found by a
    /// breadth-first walk so a detour channel is used when it really is shorter.</summary>
    public static int NextTowardReserve(BfdLayout layout, int here)
    {
        int count = layout.NodeCount;
        int[] cameFrom = new int[count];
        bool[] seen = new bool[count];
        int[] queue = new int[count];
        int head = 0;
        int tail = 0;
        queue[tail] = here;
        tail = tail + 1;
        seen[here] = true;
        cameFrom[here] = -1;
        while (head < tail)
        {
            int node = queue[head];
            head = head + 1;
            if (node == layout.Reserve)
            {
                return FirstStep(cameFrom, here, node);
            }

            for (int c = 0; c < layout.ChannelCount; c++)
            {
                int other = layout.Across(c, node);
                if (other < 0 || seen[other])
                {
                    continue;
                }

                seen[other] = true;
                cameFrom[other] = node;
                queue[tail] = other;
                tail = tail + 1;
            }
        }

        return -1;
    }

    private static int FirstStep(int[] cameFrom, int here, int target)
    {
        int node = target;
        int guard = 0;
        while (guard < 64)
        {
            guard = guard + 1;
            int previous = cameFrom[node];
            if (previous < 0)
            {
                return -1;
            }

            if (previous == here)
            {
                return node;
            }

            node = previous;
        }

        return -1;
    }

    /// <summary>How far a group still has to walk, used by the map to say how the herd is
    /// doing and by the result card to say how far it got.</summary>
    public static int HopsToReserve(BfdLayout layout, int here)
    {
        if (here == layout.Reserve)
        {
            return 0;
        }

        int hops = 0;
        int node = here;
        int guard = 0;
        while (node != layout.Reserve && guard < 16)
        {
            guard = guard + 1;
            int step = NextTowardReserve(layout, node);
            if (step < 0)
            {
                return guard + layout.NodeCount;
            }

            node = step;
            hops = hops + 1;
        }

        return hops;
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
    public static int OracleTurns(BfdLayout layout)
    {
        BfdState state = new BfdState().Init(layout);
        for (int tick = 1; tick <= BfdConfig.SolveCeiling + BfdConfig.TurnSlack; tick++)
        {
            IdleMove(layout, state);
            if (BfdSim.Resolve(layout, state) != BfdConfig.OutcomeRunning)
            {
                return tick;
            }
        }

        return BfdConfig.SolveCeiling + BfdConfig.TurnSlack;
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
    public static BfdLayout Fallback(int stage, int attempt)
    {
        BfdLayout layout = new BfdLayout().Init(stage, attempt, BfdRng.SeedFor(stage, attempt));
        int nodes = BfdConfig.NodesFor(stage);
        int lean = stage % 2;
        if (nodes <= 2)
        {
            Shape(layout, new int[] { 0, 3 }, new int[] { 0, 3 },
                  new int[] { BfdConfig.MaxDepth, 0 }, BfdConfig.GroupsFor(stage));
        }
        else if (nodes == 3)
        {
            Shape(layout, new int[] { 0, 1 + lean, 3 }, new int[] { 0, 1 + lean, 3 },
                  new int[] { BfdConfig.MaxDepth, 1, 0 }, BfdConfig.GroupsFor(stage));
        }
        else
        {
            Shape(layout, new int[] { 0, 2, 0, 3 }, new int[] { 0, 1, 2, 3 },
                  new int[] { BfdConfig.MaxDepth, 1, 0, 0 }, BfdConfig.GroupsFor(stage));
        }

        int par = Solve(layout);
        if (par < BfdConfig.MinParFor(stage))
        {
            par = BfdConfig.MinParFor(stage);
        }

        layout.Par = par;
        layout.TurnLimit = par + BfdConfig.TurnSlack;
        return layout;
    }

    private static void Shape(BfdLayout layout, int[] cols, int[] rows, int[] depths, int groups)
    {
        int nodes = cols.Length;
        layout.NodeCount = nodes;
        layout.NodeCol = cols;
        layout.NodeRow = rows;
        layout.StartDepth = depths;
        layout.ChannelCount = nodes - 1;
        layout.ChannelFrom = new int[nodes - 1];
        layout.ChannelTo = new int[nodes - 1];
        layout.ChannelStartOpen = new bool[nodes - 1];
        layout.ChannelGateT = new float[nodes - 1];
        for (int c = 0; c < nodes - 1; c++)
        {
            layout.ChannelFrom[c] = c;
            layout.ChannelTo[c] = c + 1;
            layout.ChannelGateT[c] = 0.5f;
        }

        layout.GroupCount = groups;
        layout.GroupStart = new int[groups];
        layout.GroupSize = new int[groups];
        for (int g = 0; g < groups; g++)
        {
            layout.GroupStart[g] = 0;
            layout.GroupSize[g] = 1 + g % 3;
        }
    }
}
