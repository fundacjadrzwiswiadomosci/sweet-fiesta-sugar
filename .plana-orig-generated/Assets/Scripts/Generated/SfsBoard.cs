using System.Collections.Generic;

/// <summary>
/// The tray and every rule that governs it: what counts as a match, which swaps are legal,
/// what a special sweet does when it goes off, how syrup melts, how sweets fall and how the
/// gaps are refilled.
///
/// There is no engine type in this file. That is deliberate and it is what makes the game
/// provable: the same class compiles under a plain C# compiler, so a harness can play
/// thousands of trays through it and measure whether a recipe is reachable, whether a tray
/// can dead-end and how long a run with no successful swap lasts - none of which any gate
/// in the pipeline can see.
///
/// The model is a STEP MACHINE rather than a function that resolves a whole cascade at
/// once. The view has to animate each step, so each step leaves its outcome in the Last*
/// properties and the caller decides when to take the next one.
/// </summary>
public sealed class SfsBoard
{
    public static int SpecialNone { get; } = 0;

    /// <summary>A fizz fuse laid along the row: going off clears its whole row.</summary>
    public static int SpecialRow { get; } = 1;

    /// <summary>A fizz fuse laid up the column: going off clears its whole column.</summary>
    public static int SpecialCol { get; } = 2;

    /// <summary>A blossom: going off clears every sweet of one suit.</summary>
    public static int SpecialBlossom { get; } = 3;

    public static int Empty { get; } = -1;

    private int[] _tiles;

    private int[] _syrup;

    private int[] _special;

    private int[] _suitCounts;

    private readonly List<int> _cleared = new List<int>();

    private readonly List<int> _fallFrom = new List<int>();

    private readonly List<int> _fallTo = new List<int>();

    private readonly List<int> _spawned = new List<int>();

    public int Cols { get; private set; }

    public int Rows { get; private set; }

    /// <summary>How many syrup layers the last clear melted.</summary>
    public int LastSyrupMelted { get; private set; }

    /// <summary>The cell a special was created on by the last marked clear, or -1.</summary>
    public int LastSpecialCell { get; private set; }

    public int LastSpecialKind { get; private set; }

    /// <summary>The suit of the line that earned the pending special, so the sweet planted
    /// back afterwards is the one the player actually lined up.</summary>
    private int _specialSuit = -1;

    public List<int> Cleared { get { return this._cleared; } }

    public List<int> FallFrom { get { return this._fallFrom; } }

    public List<int> FallTo { get { return this._fallTo; } }

    public List<int> Spawned { get { return this._spawned; } }

    public SfsBoard Init(int cols, int rows)
    {
        this.Cols = cols;
        this.Rows = rows;
        this._tiles = new int[cols * rows];
        this._syrup = new int[cols * rows];
        this._special = new int[cols * rows];
        this._suitCounts = new int[SfsStages.SuitCount];
        this.LastSpecialCell = -1;
        return this;
    }

    // -- geometry --------------------------------------------------------------

    public int CellCount { get { return this.Cols * this.Rows; } }

    public int IndexOf(int row, int col)
    {
        return row * this.Cols + col;
    }

    public int RowOf(int cell)
    {
        return cell / this.Cols;
    }

    public int ColOf(int cell)
    {
        return cell % this.Cols;
    }

    public bool Adjacent(int a, int b)
    {
        int dr = this.RowOf(a) - this.RowOf(b);
        int dc = this.ColOf(a) - this.ColOf(b);
        if (dr < 0)
        {
            dr = -dr;
        }

        if (dc < 0)
        {
            dc = -dc;
        }

        return dr + dc == 1;
    }

    // -- reading ---------------------------------------------------------------

    public int Suit(int cell)
    {
        return this._tiles[cell];
    }

    public int Syrup(int cell)
    {
        return this._syrup[cell];
    }

    public int Special(int cell)
    {
        return this._special[cell];
    }

    public int SuitTally(int suit)
    {
        return this._suitCounts[suit];
    }

    public void SetSuit(int cell, int suit)
    {
        this._tiles[cell] = suit;
    }

    public void SetSyrup(int cell, int layers)
    {
        this._syrup[cell] = layers;
    }

    public void SetSpecial(int cell, int kind)
    {
        this._special[cell] = kind;
    }

    public int SyrupLeft()
    {
        int total = 0;
        for (int i = 0; i < this._syrup.Length; i++)
        {
            total = total + this._syrup[i];
        }

        return total;
    }

    public void ClearTallies()
    {
        for (int i = 0; i < this._suitCounts.Length; i++)
        {
            this._suitCounts[i] = 0;
        }

        this.LastSyrupMelted = 0;
    }

    // -- matches ---------------------------------------------------------------

    /// <summary>How long the unbroken run of one suit through this cell is, along the
    /// given step. Counts the cell itself once.</summary>
    public int RunLength(int cell, int stepRow, int stepCol)
    {
        int suit = this._tiles[cell];
        if (suit == Empty)
        {
            return 0;
        }

        int row = this.RowOf(cell);
        int col = this.ColOf(cell);
        int found = 1;
        found = found + this.Walk(row, col, stepRow, stepCol, suit);
        found = found + this.Walk(row, col, -stepRow, -stepCol, suit);
        return found;
    }

    private int Walk(int row, int col, int stepRow, int stepCol, int suit)
    {
        int steps = 0;
        int r = row + stepRow;
        int c = col + stepCol;
        while (r >= 0 && r < this.Rows && c >= 0 && c < this.Cols)
        {
            if (this._tiles[this.IndexOf(r, c)] != suit)
            {
                break;
            }

            steps = steps + 1;
            r = r + stepRow;
            c = c + stepCol;
        }

        return steps;
    }

    public bool CellMatches(int cell)
    {
        if (this._tiles[cell] == Empty)
        {
            return false;
        }

        if (this.RunLength(cell, 0, 1) >= 3)
        {
            return true;
        }

        return this.RunLength(cell, 1, 0) >= 3;
    }

    public bool AnyMatch()
    {
        for (int i = 0; i < this._tiles.Length; i++)
        {
            if (this.CellMatches(i))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Exchange two sweets, carrying their specials with them.</summary>
    public void ApplySwap(int a, int b)
    {
        int suit = this._tiles[a];
        this._tiles[a] = this._tiles[b];
        this._tiles[b] = suit;
        int kind = this._special[a];
        this._special[a] = this._special[b];
        this._special[b] = kind;
    }

    /// <summary>A swap is legal when the two sweets touch and the exchange makes a line of
    /// three. A special sweet may also be swapped into any neighbour to set it off, which
    /// is what makes a fuse worth aiming.</summary>
    public bool IsLegalSwap(int a, int b)
    {
        if (a < 0 || b < 0 || a >= this.CellCount || b >= this.CellCount)
        {
            return false;
        }

        if (!this.Adjacent(a, b))
        {
            return false;
        }

        if (this._tiles[a] == Empty || this._tiles[b] == Empty)
        {
            return false;
        }

        if (this._special[a] != SpecialNone || this._special[b] != SpecialNone)
        {
            return true;
        }

        this.ApplySwap(a, b);
        bool made = this.CellMatches(a) || this.CellMatches(b);
        this.ApplySwap(a, b);
        return made;
    }

    public bool HasAnyLegalSwap()
    {
        int a = -1;
        int b = -1;
        return this.FindLegalSwap(ref a, ref b);
    }

    /// <summary>The first legal swap found, scanning right then down. Used by the hint, by
    /// the idle gardener and by the dead-end check.</summary>
    public bool FindLegalSwap(ref int first, ref int second)
    {
        for (int row = 0; row < this.Rows; row++)
        {
            for (int col = 0; col < this.Cols; col++)
            {
                int cell = this.IndexOf(row, col);
                if (col + 1 < this.Cols && this.IsLegalSwap(cell, cell + 1))
                {
                    first = cell;
                    second = cell + 1;
                    return true;
                }

                if (row + 1 < this.Rows && this.IsLegalSwap(cell, cell + this.Cols))
                {
                    first = cell;
                    second = cell + this.Cols;
                    return true;
                }
            }
        }

        return false;
    }

    // -- resolving -------------------------------------------------------------

    /// <summary>
    /// Gather everything the current tray clears: every line of three or more, plus the
    /// full effect of any special caught in one of those lines. A special set off by a line
    /// can catch another special, so the sweep repeats until nothing new is added - bounded
    /// by the cell count, because every pass adds at least one cell or stops.
    /// </summary>
    public bool MarkMatches()
    {
        this._cleared.Clear();
        bool[] mark = new bool[this.CellCount];
        bool any = false;
        for (int i = 0; i < this.CellCount; i++)
        {
            if (this.CellMatches(i))
            {
                mark[i] = true;
                any = true;
            }
        }

        if (!any)
        {
            return false;
        }

        this.ExpandSpecials(mark);
        for (int i = 0; i < this.CellCount; i++)
        {
            if (mark[i])
            {
                this._cleared.Add(i);
            }
        }

        return true;
    }

    /// <summary>Mark a single cell and let its special take everything with it. This is how
    /// a fuse swapped into a neighbour goes off without a line of three.</summary>
    public bool MarkSpecialAt(int cell)
    {
        this._cleared.Clear();
        if (this._special[cell] == SpecialNone)
        {
            return false;
        }

        bool[] mark = new bool[this.CellCount];
        mark[cell] = true;
        this.ExpandSpecials(mark);
        for (int i = 0; i < this.CellCount; i++)
        {
            if (mark[i])
            {
                this._cleared.Add(i);
            }
        }

        return this._cleared.Count > 0;
    }

    private void ExpandSpecials(bool[] mark)
    {
        bool grew = true;
        int guard = 0;
        while (grew && guard < this.CellCount)
        {
            guard = guard + 1;
            grew = false;
            for (int i = 0; i < this.CellCount; i++)
            {
                if (!mark[i] || this._special[i] == SpecialNone)
                {
                    continue;
                }

                int kind = this._special[i];
                this._special[i] = SpecialNone;
                if (this.Detonate(i, kind, mark))
                {
                    grew = true;
                }
            }
        }
    }

    private bool Detonate(int cell, int kind, bool[] mark)
    {
        bool grew = false;
        if (kind == SpecialRow)
        {
            int row = this.RowOf(cell);
            for (int col = 0; col < this.Cols; col++)
            {
                grew = this.Touch(this.IndexOf(row, col), mark) || grew;
            }

            return grew;
        }

        if (kind == SpecialCol)
        {
            int col = this.ColOf(cell);
            for (int row = 0; row < this.Rows; row++)
            {
                grew = this.Touch(this.IndexOf(row, col), mark) || grew;
            }

            return grew;
        }

        int suit = this._tiles[cell];
        if (suit == Empty)
        {
            return false;
        }

        for (int i = 0; i < this.CellCount; i++)
        {
            if (this._tiles[i] == suit)
            {
                grew = this.Touch(i, mark) || grew;
            }
        }

        return grew;
    }

    private bool Touch(int cell, bool[] mark)
    {
        if (mark[cell] || this._tiles[cell] == Empty)
        {
            return false;
        }

        mark[cell] = true;
        return true;
    }

    /// <summary>
    /// Create the special a long line has earned, on the cell the player actually swapped -
    /// never on a random cell, so a fuse can be aimed. Five or more makes a blossom; exactly
    /// four makes a fuse along the axis of the long line.
    /// </summary>
    /// <summary>A swap touches two cells and either of them may have earned the special.
    /// The better of the two wins - a blossom over a fuse, a fuse over nothing - and the
    /// sweet the player moved keeps it.</summary>
    public void PlantSpecialForSwap(int first, int second)
    {
        this.PlantSpecial(first);
        int keptKind = this.LastSpecialKind;
        int keptCell = this.LastSpecialCell;
        int keptSuit = this._specialSuit;
        this.PlantSpecial(second);
        if (Rank(this.LastSpecialKind) >= Rank(keptKind))
        {
            return;
        }

        this.LastSpecialKind = keptKind;
        this.LastSpecialCell = keptCell;
        this._specialSuit = keptSuit;
    }

    private static int Rank(int kind)
    {
        if (kind == SpecialBlossom)
        {
            return 2;
        }

        if (kind == SpecialNone)
        {
            return 0;
        }

        return 1;
    }

    public void PlantSpecial(int cell)
    {
        this.LastSpecialCell = -1;
        this.LastSpecialKind = SpecialNone;
        this._specialSuit = -1;
        if (this._tiles[cell] == Empty)
        {
            return;
        }

        int across = this.RunLength(cell, 0, 1);
        int down = this.RunLength(cell, 1, 0);
        int longest = across;
        if (down > longest)
        {
            longest = down;
        }

        if (longest < 4)
        {
            return;
        }

        this._specialSuit = this._tiles[cell];
        if (longest >= 5)
        {
            this.LastSpecialCell = cell;
            this.LastSpecialKind = SpecialBlossom;
            return;
        }

        this.LastSpecialCell = cell;
        if (across >= 4)
        {
            this.LastSpecialKind = SpecialRow;
            return;
        }

        this.LastSpecialKind = SpecialCol;
    }

    /// <summary>
    /// Take the marked sweets off the tray, tallying what was collected and melting one
    /// syrup layer under every cleared cell. A special earned on this step is planted back
    /// afterwards, so the sweet that made it survives its own line.
    /// </summary>
    public void ClearMarked()
    {
        for (int i = 0; i < this._cleared.Count; i++)
        {
            int cell = this._cleared[i];
            int suit = this._tiles[cell];
            if (suit >= 0 && suit < this._suitCounts.Length)
            {
                this._suitCounts[suit] = this._suitCounts[suit] + 1;
            }

            if (this._syrup[cell] > 0)
            {
                this._syrup[cell] = this._syrup[cell] - 1;
                this.LastSyrupMelted = this.LastSyrupMelted + 1;
            }

            this._tiles[cell] = Empty;
            this._special[cell] = SpecialNone;
        }

        if (this.LastSpecialCell < 0)
        {
            return;
        }

        this.ReplantSpecial();
    }

    private void ReplantSpecial()
    {
        int cell = this.LastSpecialCell;
        int kind = this.LastSpecialKind;
        int suit = this._specialSuit;
        this.LastSpecialCell = -1;
        this.LastSpecialKind = SpecialNone;
        this._specialSuit = -1;
        if (suit == Empty)
        {
            return;
        }

        this._tiles[cell] = suit;
        this._special[cell] = kind;
    }

    /// <summary>
    /// Let the tray settle. Syrup does not move and does not fall - it is stuck to the cell
    /// - so a sweet falls straight down through whatever is under it until it meets another
    /// sweet or the bottom of its column.
    /// </summary>
    public void ApplyGravity()
    {
        this._fallFrom.Clear();
        this._fallTo.Clear();
        for (int col = 0; col < this.Cols; col++)
        {
            int write = this.Rows - 1;
            for (int row = this.Rows - 1; row >= 0; row--)
            {
                int from = this.IndexOf(row, col);
                if (this._tiles[from] == Empty)
                {
                    continue;
                }

                int to = this.IndexOf(write, col);
                if (to != from)
                {
                    this._tiles[to] = this._tiles[from];
                    this._special[to] = this._special[from];
                    this._tiles[from] = Empty;
                    this._special[from] = SpecialNone;
                    this._fallFrom.Add(from);
                    this._fallTo.Add(to);
                }

                write = write - 1;
            }
        }
    }

    /// <summary>Fill the gaps from the top of each column. A fresh sweet is drawn against
    /// the stage's weight table and is never allowed to arrive already matched, so a refill
    /// cannot hand the player a cascade nobody played for.</summary>
    public void Refill(SfsRng rng, int[] weights)
    {
        this._spawned.Clear();
        for (int col = 0; col < this.Cols; col++)
        {
            for (int row = 0; row < this.Rows; row++)
            {
                int cell = this.IndexOf(row, col);
                if (this._tiles[cell] != Empty)
                {
                    continue;
                }

                this._tiles[cell] = this.DrawSafeSuit(cell, rng, weights);
                this._special[cell] = SpecialNone;
                this._spawned.Add(cell);
            }
        }
    }

    private int DrawSafeSuit(int cell, SfsRng rng, int[] weights)
    {
        for (int attempt = 0; attempt < 12; attempt++)
        {
            int suit = rng.Weighted(weights);
            this._tiles[cell] = suit;
            if (!this.CellMatches(cell))
            {
                this._tiles[cell] = Empty;
                return suit;
            }
        }

        int fallback = this.FirstQuietSuit(cell);
        this._tiles[cell] = Empty;
        return fallback;
    }

    private int FirstQuietSuit(int cell)
    {
        for (int suit = 0; suit < SfsStages.SuitCount; suit++)
        {
            this._tiles[cell] = suit;
            if (!this.CellMatches(cell))
            {
                return suit;
            }
        }

        return 0;
    }

    /// <summary>
    /// Stir the tray: the same sweets, rearranged. Used by the booster and by the dead-end
    /// rescue, so it has to come back with at least one legal swap and no line already
    /// made. Up to a bounded number of tries, then the tray is rebuilt from the weight
    /// table instead - which always succeeds because a fresh fill is checked the same way.
    /// </summary>
    public bool Scramble(SfsRng rng, int[] weights)
    {
        int[] bag = new int[this.CellCount];
        for (int i = 0; i < this.CellCount; i++)
        {
            bag[i] = this._tiles[i];
        }

        for (int attempt = 0; attempt < 40; attempt++)
        {
            rng.Shuffle(bag);
            for (int i = 0; i < this.CellCount; i++)
            {
                this._tiles[i] = bag[i];
                this._special[i] = SpecialNone;
            }

            if (!this.AnyMatch() && this.HasAnyLegalSwap())
            {
                return true;
            }
        }

        return this.RebuildFromWeights(rng, weights);
    }

    /// <summary>A whole fresh tray from the weight table, with no line already made and at
    /// least one legal swap. This is the guarantee the stir and the generator both lean
    /// on.</summary>
    public bool RebuildFromWeights(SfsRng rng, int[] weights)
    {
        for (int attempt = 0; attempt < 60; attempt++)
        {
            for (int i = 0; i < this.CellCount; i++)
            {
                this._tiles[i] = Empty;
                this._special[i] = SpecialNone;
            }

            for (int col = 0; col < this.Cols; col++)
            {
                for (int row = 0; row < this.Rows; row++)
                {
                    int cell = this.IndexOf(row, col);
                    this._tiles[cell] = this.DrawSafeSuit(cell, rng, weights);
                }
            }

            if (this.HasAnyLegalSwap())
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>A working copy, so a solver can play a tray through without touching the
    /// one on screen.</summary>
    public SfsBoard Clone()
    {
        SfsBoard copy = new SfsBoard().Init(this.Cols, this.Rows);
        for (int i = 0; i < this.CellCount; i++)
        {
            copy._tiles[i] = this._tiles[i];
            copy._syrup[i] = this._syrup[i];
            copy._special[i] = this._special[i];
        }

        return copy;
    }
}
