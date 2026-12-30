/// <summary>
/// The one random source a stage is drawn from.
///
/// It wraps a LOCAL System.Random rather than the engine's global generator: two systems
/// pulling on one global stream start affecting each other, and "the same seed" quietly
/// stops meaning the same prairie. Nothing in this file touches the engine, so the rules
/// layer of this game can be compiled and played through without Unity.
///
/// There is no constructor anywhere in this project - a data object is built with field
/// initialisers and an Init that returns it.
/// </summary>
public sealed class BfdRng
{
    private System.Random _source;

    public int Seed { get; private set; }

    public BfdRng Init(int seed)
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

    /// <summary>A whole number in [low, high].</summary>
    public int Between(int low, int high)
    {
        if (high <= low)
        {
            return low;
        }

        return low + this._source.Next(high - low + 1);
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

    /// <summary>One seed per attempt, so a report that a stage was unfair is reproducible
    /// from a single number.</summary>
    public static int SeedFor(int stage, int attempt)
    {
        return (stage * 7919) ^ (attempt * 104729);
    }
}
