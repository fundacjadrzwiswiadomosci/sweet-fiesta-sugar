/// <summary>
/// The player this garden keeps in a drawer: a greedy gardener that plays a tray through
/// by always taking the swap with the best immediate yield toward the recipe.
///
/// It earns its keep twice. The generator will not show a tray this gardener cannot finish
/// inside the move budget, which is the whole of rule C.11's "verify it is passable, THEN
/// show it" - a tray that happens to come out unwinnable is never seen. And the HINT
/// booster is the same search with one move taken off, so a hint is always a move the
/// gardener itself would play.
///
/// Engine free, like the board it reads, so a harness can play thousands of trays through
/// it outside Unity and measure what no pipeline gate can see: how often a stage needs the
/// fallback, how much of the budget a finish really costs, and whether a tray can dead-end.
///
/// SCORING IS ONE STEP DEEP ON PURPOSE. Ranking candidate swaps by a full cascade
/// simulation would be more accurate and about forty times slower, and this runs inside the
/// generator loop on the device while a panel is opening. The chosen move IS resolved in
/// full; only the ranking is shallow.
/// </summary>
public static class SfsSolver
{
    /// <summary>A requirement the gardener still owes counts for this much per sweet; a
    /// requirement already met counts for nothing, so it stops chasing it.</summary>
    private static int ObjectiveWeight { get; } = 40;

    /// <summary>Syrup is worth more per layer than a sweet, because a syrup stage is lost
    /// by ignoring the blocked cells, never by ignoring the loose ones.</summary>
    private static int SyrupWeight { get; } = 70;

    /// <summary>Anything cleared is worth a little, so the gardener still plays sensibly on
    /// a step where nothing advances the recipe.</summary>
    private static int LooseWeight { get; } = 3;

    /// <summary>A long line is worth chasing for the special it leaves behind.</summary>
    private static int SpecialWeight { get; } = 90;

    public static int[] FreshProgress()
    {
        return new int[3];
    }

    /// <summary>Whether every requirement of the stage has been met.</summary>
    public static bool Complete(int stage, int[] progress)
    {
        for (int slot = 0; slot < 3; slot++)
        {
            if (SfsStages.RequirementKind(stage, slot) < 0)
            {
                continue;
            }

            if (progress[slot] < SfsStages.RequirementTarget(stage, slot))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Fold what one resolved swap cleared into the recipe card.</summary>
    public static void Credit(int stage, int[] progress, SfsBoard board, int syrupMelted)
    {
        for (int slot = 0; slot < 3; slot++)
        {
            int kind = SfsStages.RequirementKind(stage, slot);
            if (kind < 0)
            {
                continue;
            }

            if (kind == SfsStages.KindSyrup)
            {
                progress[slot] = progress[slot] + syrupMelted;
                continue;
            }

            progress[slot] = progress[slot] + board.SuitTally(SfsStages.RequirementSuit(stage, slot));
        }
    }

    /// <summary>
    /// Resolve one swap completely: clear, melt, fall, refill, and keep going for as long
    /// as the tray keeps clearing. Returns how many cascade steps it took, which is also the
    /// multiplier ladder the score is paid on. The tallies left on the board are everything
    /// the whole chain cleared.
    /// </summary>
    public static int ResolveSwap(SfsBoard board, SfsRng rng, int[] weights, int first, int second)
    {
        board.ClearTallies();
        board.ApplySwap(first, second);
        board.PlantSpecialForSwap(first, second);
        int steps = 0;
        if (!board.MarkMatches())
        {
            if (!board.MarkSpecialAt(first) && !board.MarkSpecialAt(second))
            {
                board.ApplySwap(first, second);
                return 0;
            }
        }

        while (true)
        {
            steps = steps + 1;
            board.ClearMarked();
            board.ApplyGravity();
            board.Refill(rng, weights);
            if (steps >= 24)
            {
                break;
            }

            if (!board.MarkMatches())
            {
                break;
            }
        }

        return steps;
    }

    /// <summary>
    /// Rank one candidate swap by what it clears on its FIRST step, measured against the
    /// requirements still outstanding. The board is restored before returning, so the
    /// caller can rank every candidate against the same tray.
    /// </summary>
    public static int Score(SfsBoard board, int stage, int[] progress, int first, int second)
    {
        board.ClearTallies();
        board.ApplySwap(first, second);
        board.PlantSpecialForSwap(first, second);
        int special = board.LastSpecialKind;
        bool marked = board.MarkMatches();
        if (!marked)
        {
            marked = board.MarkSpecialAt(first);
        }

        if (!marked)
        {
            marked = board.MarkSpecialAt(second);
        }

        if (!marked)
        {
            board.ApplySwap(first, second);
            return 0;
        }

        int value = Tally(board, stage, progress);
        if (special != SfsBoard.SpecialNone)
        {
            value = value + SpecialWeight;
        }

        board.ApplySwap(first, second);
        return value;
    }

    private static int Tally(SfsBoard board, int stage, int[] progress)
    {
        int value = board.Cleared.Count * LooseWeight;
        for (int i = 0; i < board.Cleared.Count; i++)
        {
            int cell = board.Cleared[i];
            int suit = board.Suit(cell);
            if (board.Syrup(cell) > 0 && Owes(stage, progress, SfsStages.KindSyrup, 0))
            {
                value = value + SyrupWeight;
            }

            if (Owes(stage, progress, SfsStages.KindCollect, suit))
            {
                value = value + ObjectiveWeight;
            }
        }

        return value;
    }

    private static bool Owes(int stage, int[] progress, int kind, int suit)
    {
        for (int slot = 0; slot < 3; slot++)
        {
            if (SfsStages.RequirementKind(stage, slot) != kind)
            {
                continue;
            }

            if (kind == SfsStages.KindCollect && SfsStages.RequirementSuit(stage, slot) != suit)
            {
                continue;
            }

            if (progress[slot] < SfsStages.RequirementTarget(stage, slot))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The best swap on the tray, by the shallow score above. Falls back to the first legal
    /// swap when nothing scores, so the hint and the idle gardener always have an answer as
    /// long as the tray has a move at all.
    /// </summary>
    public static bool BestSwap(SfsBoard board, int stage, int[] progress, ref int first, ref int second)
    {
        int bestValue = -1;
        int bestFirst = -1;
        int bestSecond = -1;
        for (int row = 0; row < board.Rows; row++)
        {
            for (int col = 0; col < board.Cols; col++)
            {
                int cell = board.IndexOf(row, col);
                if (col + 1 < board.Cols)
                {
                    bestValue = Consider(board, stage, progress, cell, cell + 1, bestValue, ref bestFirst, ref bestSecond);
                }

                if (row + 1 < board.Rows)
                {
                    bestValue = Consider(board, stage, progress, cell, cell + board.Cols, bestValue, ref bestFirst, ref bestSecond);
                }
            }
        }

        if (bestFirst < 0)
        {
            return board.FindLegalSwap(ref first, ref second);
        }

        first = bestFirst;
        second = bestSecond;
        return true;
    }

    private static int Consider(SfsBoard board, int stage, int[] progress, int a, int b,
                                int bestValue, ref int bestFirst, ref int bestSecond)
    {
        if (!board.IsLegalSwap(a, b))
        {
            return bestValue;
        }

        int value = Score(board, stage, progress, a, b);
        if (value <= bestValue)
        {
            return bestValue;
        }

        bestFirst = a;
        bestSecond = b;
        return value;
    }

    /// <summary>
    /// Play the tray through as the greedy gardener and report whether the recipe was
    /// finished, and in how many moves. The tray handed in is MUTATED, so callers hand in a
    /// clone. A dead end costs no move and is stirred exactly as the shipped game stirs it,
    /// so a tray that only passes because the solver may scramble and the player may not is
    /// impossible.
    /// </summary>
    public static bool PlayThrough(SfsBoard board, int stage, int seed, ref int movesUsed)
    {
        SfsRng rng = new SfsRng().Init(seed);
        int[] weights = SfsStages.Weights(stage);
        int[] progress = FreshProgress();
        int budget = SfsStages.Moves(stage);
        movesUsed = 0;
        for (int move = 0; move < budget; move++)
        {
            if (Complete(stage, progress))
            {
                return true;
            }

            int first = -1;
            int second = -1;
            if (!BestSwap(board, stage, progress, ref first, ref second))
            {
                if (!board.Scramble(rng, weights))
                {
                    return false;
                }

                continue;
            }

            ResolveSwap(board, rng, weights, first, second);
            Credit(stage, progress, board, board.LastSyrupMelted);
            movesUsed = movesUsed + 1;
        }

        return Complete(stage, progress);
    }
}
