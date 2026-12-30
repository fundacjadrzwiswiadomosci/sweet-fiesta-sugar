/// <summary>
/// The one random source a tray is drawn from.
///
/// It wraps a LOCAL System.Random rather than the engine's global generator: two systems
/// pulling on one global stream start affecting each other, and "the same seed" quietly
/// stops meaning the same board. Everything in this file is engine free, so the rules layer
/// of this game compiles and can be played through without Unity.
///
/// There is no constructor anywhere in this project - a data object is built with field
/// initialisers and an Init that returns it.
/// </summary>
public sealed class SfsRng
{
    private System.Random _source;

    public int Seed { get; private set; }

    public SfsRng Init(int seed)
    {
        this.Seed = seed;
        this._source = new System.Random(seed);
        return this;
    }

    /// <summary>A whole number in [0, bound).</summary>
    public int Next(int bound)
    {
        if (bound <= 1)
        {
            return 0;
        }

        return this._source.Next(bound);
    }

    /// <summary>A whole number in [low, high).</summary>
    public int Range(int low, int high)
    {
        if (high <= low + 1)
        {
            return low;
        }

        return low + this._source.Next(high - low);
    }

    public bool Chance(int percent)
    {
        return this._source.Next(100) < percent;
    }

    /// <summary>A Fisher-Yates shuffle in place, so a draw order is a permutation rather
    /// than a sequence of guesses that may repeat.</summary>
    public void Shuffle(int[] values)
    {
        if (values == null)
        {
            return;
        }

        for (int i = values.Length - 1; i > 0; i--)
        {
            int j = this._source.Next(i + 1);
            int keep = values[i];
            values[i] = values[j];
            values[j] = keep;
        }
    }

    /// <summary>The whole numbers 0 .. count-1 in a shuffled order.</summary>
    public int[] Order(int count)
    {
        int[] values = new int[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = i;
        }

        this.Shuffle(values);
        return values;
    }

    /// <summary>
    /// A suit drawn against a weight table. The stage's objective suit is weighted up a
    /// little so the recipe stays reachable; everything else shares the rest evenly.
    /// </summary>
    public int Weighted(int[] weights)
    {
        int total = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            total = total + weights[i];
        }

        if (total <= 0)
        {
            return 0;
        }

        int roll = this._source.Next(total);
        for (int i = 0; i < weights.Length; i++)
        {
            roll = roll - weights[i];
            if (roll < 0)
            {
                return i;
            }
        }

        return weights.Length - 1;
    }
}
