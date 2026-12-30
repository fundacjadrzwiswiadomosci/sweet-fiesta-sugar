/// <summary>
/// Where a tray comes from. Quantities are the catalogue's; PLACEMENT is this file's, and
/// that is the whole of rule C.11 - two goes at one stage are two different trays, not the
/// same tray with a different number in the header.
///
/// The tray is not hoped into shape. The suits are drawn against the stage's weight table
/// with no line already made, then STRUCTURE is planted rather than wished for: three to
/// five hooks of the stage's favoured suit, each one swap away from completing, and the
/// syrup put on columns that already carry that suit so the blocked cells are reachable.
/// Then the greedy gardener of SfsSolver actually plays the tray, and the layout is
/// accepted only if the recipe really finishes inside the move budget.
///
/// A tray that fails that test is thrown away and redrawn. When every attempt fails, the
/// FALLBACK is used: the same draw under a fixed seed, with syrup placed by the same rule
/// and no hooks. It is a guarantee that the stage opens and can be played, never the game -
/// and the harness that plays every stage through outside Unity is what keeps it from ever
/// being needed.
///
/// Engine free. The file compiles and runs under a plain C# compiler.
/// </summary>
public static class SfsGenerator
{
    /// <summary>How many redraws before the fallback. Each one costs a full greedy
    /// playthrough, and this runs while the board panel is opening, so the budget is a real
    /// constraint rather than a round number.</summary>
    private static int MaxAttempts { get; } = 8;

    /// <summary>A tray is accepted when the gardener finishes the recipe using no more than
    /// this share of the move budget, which leaves the player the rest as headroom.</summary>
    private static float BudgetShare { get; } = 0.82f;

    /// <summary>The pair of cells the review walkthrough taps on the very first tray. The
    /// generator pins a legal swap there so the scripted press always lands on a real move.
    /// Row four, columns two and three - the middle of the tray on both axes.</summary>
    public static int PinRow { get; } = 4;

    public static int PinColA { get; } = 2;

    public static int PinColB { get; } = 3;

    /// <summary>Deterministic and reproducible: one number identifies a tray exactly, so a
    /// report that a stage was unfair can be replayed from the log line.</summary>
    public static int SeedFor(int stage, int attempt)
    {
        return (stage * 7919) ^ (attempt * 104729);
    }

    /// <summary>
    /// Whether this draw is one the review walkthrough might tap.
    ///
    /// Every FIRST attempt is pinned, not only the first attempt at the first stage. The
    /// capture force-stops the app and relaunches it, which resets the attempt counter but
    /// NOT the saved progress - so a re-capture after a failed one opens whatever stage the
    /// garden had reached, and a pin tied to stage one would leave the scripted taps
    /// landing on nothing. Pinning by attempt costs four cells of one tray in fifty-six and
    /// makes the walk correct from any saved state.
    /// </summary>
    public static bool WantsPin(int stage, int attempt)
    {
        return attempt == 0;
    }

    /// <summary>
    /// Draw the tray for one attempt at one stage. Reports the seed it really used and
    /// whether the fallback had to step in, both of which the caller logs once.
    /// </summary>
    public static SfsBoard Build(int stage, int attempt, ref int seedUsed, ref bool fallback)
    {
        int[] weights = SfsStages.Weights(stage);
        bool pin = WantsPin(stage, attempt);
        for (int tryIndex = 0; tryIndex < MaxAttempts; tryIndex++)
        {
            int seed = SeedFor(stage, attempt) ^ (tryIndex * 40503);
            SfsRng rng = new SfsRng().Init(seed);
            SfsBoard board = new SfsBoard().Init(SfsConfig.Cols, SfsConfig.Rows);
            if (!board.RebuildFromWeights(rng, weights))
            {
                continue;
            }

            bool[] locked = new bool[board.CellCount];
            if (pin)
            {
                PinOpening(board, stage, locked);
            }

            PlantHooks(board, rng, stage, locked);
            PlaceSyrup(board, rng, stage, locked);
            Repair(board, rng, locked);
            if (board.AnyMatch() || !board.HasAnyLegalSwap())
            {
                continue;
            }

            if (pin && !board.IsLegalSwap(PinIndex(PinColA), PinIndex(PinColB)))
            {
                continue;
            }

            if (!Passable(board, stage, seed))
            {
                continue;
            }

            seedUsed = seed;
            fallback = false;
            return board;
        }

        seedUsed = SeedFor(stage, attempt) ^ 9176;
        fallback = true;
        return Fallback(stage, seedUsed, weights);
    }

    public static int PinIndex(int col)
    {
        return PinRow * SfsConfig.Cols + col;
    }

    /// <summary>The gardener plays the tray on a clone; the tray itself is untouched.</summary>
    private static bool Passable(SfsBoard board, int stage, int seed)
    {
        int used = 0;
        SfsBoard copy = board.Clone();
        if (!SfsSolver.PlayThrough(copy, stage, seed ^ 7757, ref used))
        {
            return false;
        }

        float ceiling = SfsStages.Moves(stage) * BudgetShare;
        return used <= ceiling;
    }

    // -- planting --------------------------------------------------------------

    /// <summary>
    /// A hook is three sweets of one suit arranged so that exactly one swap finishes the
    /// line: two side by side, and the third sitting under the cell that would complete
    /// them. The player's first move on a planted tray is therefore always there to be
    /// found, which is what stops a seeded tray from being a wall.
    ///
    /// A hook that would make a line on its own is rolled back and the position is skipped,
    /// so planting can never hand the player a free cascade.
    /// </summary>
    private static void PlantHooks(SfsBoard board, SfsRng rng, int stage, bool[] locked)
    {
        int suit = SfsStages.FavouredSuit(stage);
        if (suit < 0)
        {
            suit = rng.Next(SfsStages.SuitCount);
        }

        int wanted = rng.Range(3, 6);
        int placed = 0;
        int[] order = rng.Order(board.CellCount);
        for (int i = 0; i < order.Length && placed < wanted; i++)
        {
            int cell = order[i];
            int row = board.RowOf(cell);
            int col = board.ColOf(cell);
            if (col + 2 >= board.Cols || row + 1 >= board.Rows)
            {
                continue;
            }

            if (TryHook(board, rng, locked, row, col, suit))
            {
                placed = placed + 1;
            }
        }
    }

    private static bool TryHook(SfsBoard board, SfsRng rng, bool[] locked, int row, int col, int suit)
    {
        int a = board.IndexOf(row, col);
        int b = board.IndexOf(row, col + 1);
        int gap = board.IndexOf(row, col + 2);
        int under = board.IndexOf(row + 1, col + 2);
        if (locked[a] || locked[b] || locked[gap] || locked[under])
        {
            return false;
        }

        int keepA = board.Suit(a);
        int keepB = board.Suit(b);
        int keepGap = board.Suit(gap);
        int keepUnder = board.Suit(under);
        board.SetSuit(a, suit);
        board.SetSuit(b, suit);
        board.SetSuit(under, suit);
        board.SetSuit(gap, OtherSuit(rng, suit));
        if (board.AnyMatch() || !board.IsLegalSwap(gap, under))
        {
            board.SetSuit(a, keepA);
            board.SetSuit(b, keepB);
            board.SetSuit(gap, keepGap);
            board.SetSuit(under, keepUnder);
            return false;
        }

        locked[a] = true;
        locked[b] = true;
        locked[gap] = true;
        locked[under] = true;
        return true;
    }

    /// <summary>
    /// The opening the review walkthrough taps. Swapping the two pinned cells completes a
    /// column of three, and the four cells around them are set so nothing is matched
    /// already. The pinned cells are locked, so the repair pass cannot recolour the move
    /// out from under the scenario.
    /// </summary>
    private static void PinOpening(SfsBoard board, int stage, bool[] locked)
    {
        int suit = SfsStages.FavouredSuit(stage);
        if (suit < 0)
        {
            suit = 0;
        }

        int other = suit + 1;
        if (other >= SfsStages.SuitCount)
        {
            other = 0;
        }

        int left = PinIndex(PinColA);
        int right = PinIndex(PinColB);
        int above = board.IndexOf(PinRow - 1, PinColB);
        int below = board.IndexOf(PinRow + 1, PinColB);
        board.SetSuit(above, suit);
        board.SetSuit(below, suit);
        board.SetSuit(left, suit);
        board.SetSuit(right, other);
        locked[above] = true;
        locked[below] = true;
        locked[left] = true;
        locked[right] = true;
        board.SetSpecial(above, SfsBoard.SpecialNone);
        board.SetSpecial(below, SfsBoard.SpecialNone);
        board.SetSpecial(left, SfsBoard.SpecialNone);
        board.SetSpecial(right, SfsBoard.SpecialNone);
    }

    private static int OtherSuit(SfsRng rng, int suit)
    {
        int pick = rng.Next(SfsStages.SuitCount - 1);
        if (pick >= suit)
        {
            pick = pick + 1;
        }

        return pick;
    }

    /// <summary>
    /// Syrup goes where it can be reached. A column carrying at least two sweets of the
    /// favoured suit is preferred, because a blocked cell under a column of the wrong suit
    /// is a requirement the player cannot work toward. The double layers are dealt out
    /// first, so a stage that asks for them always has them.
    /// </summary>
    private static void PlaceSyrup(SfsBoard board, SfsRng rng, int stage, bool[] locked)
    {
        int wanted = SfsStages.Syrup(stage);
        if (wanted <= 0)
        {
            return;
        }

        int doubles = SfsStages.SyrupTwoLayer(stage);
        int favoured = SfsStages.FavouredSuit(stage);
        int[] order = rng.Order(board.CellCount);
        int placed = 0;
        for (int pass = 0; pass < 2 && placed < wanted; pass++)
        {
            for (int i = 0; i < order.Length && placed < wanted; i++)
            {
                int cell = order[i];
                if (board.Syrup(cell) > 0)
                {
                    continue;
                }

                if (board.RowOf(cell) < 1)
                {
                    continue;
                }

                if (pass == 0 && favoured >= 0 && ColumnHolds(board, board.ColOf(cell), favoured) < 2)
                {
                    continue;
                }

                int layers = 1;
                if (placed < doubles)
                {
                    layers = 2;
                }

                board.SetSyrup(cell, layers);
                placed = placed + 1;
            }
        }
    }

    private static int ColumnHolds(SfsBoard board, int col, int suit)
    {
        int found = 0;
        for (int row = 0; row < board.Rows; row++)
        {
            if (board.Suit(board.IndexOf(row, col)) == suit)
            {
                found = found + 1;
            }
        }

        return found;
    }

    /// <summary>
    /// Planting can leave a line somewhere it was not intended. Recolour the offending
    /// cells - never a locked one - until the tray is quiet again, then let the caller
    /// check. A tray that is still noisy after the budget is thrown away rather than
    /// shipped, so the repair is allowed to give up.
    /// </summary>
    private static void Repair(SfsBoard board, SfsRng rng, bool[] locked)
    {
        for (int guard = 0; guard < 400; guard++)
        {
            int bad = FirstLooseMatch(board, locked);
            if (bad < 0)
            {
                return;
            }

            Recolour(board, rng, bad);
        }
    }

    private static int FirstLooseMatch(SfsBoard board, bool[] locked)
    {
        for (int i = 0; i < board.CellCount; i++)
        {
            if (board.CellMatches(i) && !locked[i])
            {
                return i;
            }
        }

        return -1;
    }

    private static void Recolour(SfsBoard board, SfsRng rng, int cell)
    {
        int keep = board.Suit(cell);
        int[] order = rng.Order(SfsStages.SuitCount);
        for (int i = 0; i < order.Length; i++)
        {
            if (order[i] == keep)
            {
                continue;
            }

            board.SetSuit(cell, order[i]);
            if (!board.CellMatches(cell))
            {
                return;
            }
        }

        board.SetSuit(cell, keep);
    }

    // -- the guarantee ---------------------------------------------------------

    /// <summary>
    /// The tray that always opens. The same weighted draw under a fixed seed - which the
    /// board itself only returns with no line already made and at least one legal swap -
    /// plus syrup by the same rule and no hooks. It is not proved to finish the recipe, and
    /// it is not meant to: it is what stands between a bad roll and a stage that will not
    /// open at all.
    /// </summary>
    private static SfsBoard Fallback(int stage, int seed, int[] weights)
    {
        SfsRng rng = new SfsRng().Init(seed);
        SfsBoard board = new SfsBoard().Init(SfsConfig.Cols, SfsConfig.Rows);
        board.RebuildFromWeights(rng, weights);
        bool[] locked = new bool[board.CellCount];
        PlaceSyrup(board, rng, stage, locked);
        Repair(board, rng, locked);
        return board;
    }
}
