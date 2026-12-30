using UnityEngine;

/// <summary>
/// Everything the garden remembers between sessions, and the only place this app writes to
/// disk.
///
/// It is PlayerPrefs and nothing else: the game is fully offline, there is no account, no
/// server and no file of its own, so a force-stop and a relaunch in airplane mode come back
/// to exactly the stage, stars, recipes, garden pieces, basket and options the player left.
///
/// The values are read once into static properties and written back on every change, so the
/// rest of the app never touches a key. Keys are plain literals, deliberately short and
/// unmistakable, and they never change: a renamed key is a player's progress silently thrown
/// away on an update.
///
/// Stars live two bits per stage inside one number and the discovered recipes and claimed
/// garden pieces one bit each, because a dozen separate keys is a dozen chances for a
/// partial write to leave the garden in a state that never existed.
/// </summary>
public static class SfsStore
{
    private static string KeyStage { get; } = "sfs_stage";

    private static string KeyStars { get; } = "sfs_stars";

    private static string KeyRecipes { get; } = "sfs_recipes";

    private static string KeyClaimed { get; } = "sfs_claimed";

    private static string KeyBasket { get; } = "sfs_basket";

    private static string KeyDailyDay { get; } = "sfs_dailyday";

    private static string KeyDailyWins { get; } = "sfs_dailywins";

    private static string KeyShapes { get; } = "sfs_shapes";

    private static string KeyCalm { get; } = "sfs_calm";

    private static string KeyTimed { get; } = "sfs_timed";

    private static string KeyTutorial { get; } = "sfs_tutorial";

    private static string KeyIngredient { get; } = "sfs_ing";

    private static bool _ready;

    private static int[] _tallies = new int[SfsStages.SuitCount];

    /// <summary>The stage the garden is standing on - the one the hub's PLAY opens.</summary>
    public static int Stage { get; private set; } = 1;

    /// <summary>Two bits per stage: how many stars it was finished with, zero for a stage
    /// nobody has cleared.</summary>
    public static int StarBits { get; private set; }

    /// <summary>One bit per recipe card discovered.</summary>
    public static int RecipeBits { get; private set; }

    /// <summary>One bit per garden piece the player has actually claimed. A piece can be
    /// EARNED without being claimed - that is what the rewards sheet is for.</summary>
    public static int ClaimedBits { get; private set; }

    /// <summary>Ingredients in the basket. A full basket buys a free stir.</summary>
    public static int Basket { get; private set; }

    /// <summary>The calendar day the daily challenge was last attempted, as yyyyMMdd.</summary>
    public static int DailyDay { get; private set; }

    public static int DailyWins { get; private set; }

    /// <summary>Clear shapes: an ink pip cluster on every sweet, so the five suits are
    /// readable without relying on colour.</summary>
    public static bool ClearShapes { get; private set; }

    /// <summary>Calm motion: every cascade, fall and pop runs shorter and the idle loops
    /// stop.</summary>
    public static bool CalmMotion { get; private set; }

    /// <summary>Timed recipes: a clock replaces the move counter on a normal stage.</summary>
    public static bool TimedRecipes { get; private set; }

    public static bool TutorialSeen { get; private set; }

    /// <summary>Read once, lazily, so no load happens before the template has finished its
    /// own start-up. Every reader calls this rather than relying on an order of Start
    /// calls.</summary>
    public static void EnsureReady()
    {
        if (_ready)
        {
            return;
        }

        _ready = true;
        Stage = SfsStages.Clamp(PlayerPrefs.GetInt(KeyStage, 1));
        StarBits = PlayerPrefs.GetInt(KeyStars, 0);
        RecipeBits = PlayerPrefs.GetInt(KeyRecipes, 0);
        ClaimedBits = PlayerPrefs.GetInt(KeyClaimed, 0);
        Basket = Mathf.Clamp(PlayerPrefs.GetInt(KeyBasket, 0), 0, SfsConfig.BasketCap);
        DailyDay = PlayerPrefs.GetInt(KeyDailyDay, 0);
        DailyWins = PlayerPrefs.GetInt(KeyDailyWins, 0);
        ClearShapes = PlayerPrefs.GetInt(KeyShapes, 0) != 0;
        CalmMotion = PlayerPrefs.GetInt(KeyCalm, 0) != 0;
        TimedRecipes = PlayerPrefs.GetInt(KeyTimed, 0) != 0;
        TutorialSeen = PlayerPrefs.GetInt(KeyTutorial, 0) != 0;
        LoadTallies();
    }

    private static void LoadTallies()
    {
        for (int i = 0; i < _tallies.Length; i++)
        {
            _tallies[i] = PlayerPrefs.GetInt(KeyIngredient + i.ToString(), 0);
        }
    }

    // -- stars and stages ------------------------------------------------------

    public static int StarsOf(int stage)
    {
        EnsureReady();
        int index = SfsStages.Clamp(stage) - 1;
        return (StarBits >> (index * 2)) & 3;
    }

    public static int TotalStars()
    {
        EnsureReady();
        int total = 0;
        for (int i = 1; i <= SfsStages.Count; i++)
        {
            total = total + StarsOf(i);
        }

        return total;
    }

    public static int StagesCleared()
    {
        EnsureReady();
        int found = 0;
        for (int i = 1; i <= SfsStages.Count; i++)
        {
            if (StarsOf(i) > 0)
            {
                found = found + 1;
            }
        }

        return found;
    }

    /// <summary>The highest stage the player may open: one past the last cleared one, held
    /// back when the garden it belongs to still wants stars.</summary>
    public static bool StageOpen(int stage)
    {
        EnsureReady();
        int wanted = SfsStages.Clamp(stage);
        if (TotalStars() < SfsStages.GardenStars(SfsStages.GardenOf(wanted)))
        {
            return false;
        }

        if (wanted == 1)
        {
            return true;
        }

        return StarsOf(wanted - 1) > 0;
    }

    public static bool GardenOpen(int garden)
    {
        EnsureReady();
        return TotalStars() >= SfsStages.GardenStars(garden);
    }

    /// <summary>Record a finish. Stars only ever go UP - replaying a stage for a better
    /// result is encouraged, and losing the old result for trying would not be.</summary>
    public static void RecordStars(int stage, int stars)
    {
        EnsureReady();
        int index = SfsStages.Clamp(stage) - 1;
        int held = StarsOf(stage);
        if (stars <= held)
        {
            return;
        }

        StarBits = StarBits & ~(3 << (index * 2));
        StarBits = StarBits | ((stars & 3) << (index * 2));
        PlayerPrefs.SetInt(KeyStars, StarBits);
        PlayerPrefs.Save();
    }

    public static void SetStage(int stage)
    {
        EnsureReady();
        Stage = SfsStages.Clamp(stage);
        PlayerPrefs.SetInt(KeyStage, Stage);
        PlayerPrefs.Save();
    }

    /// <summary>The stage the hub offers next: the first one that is open and unfinished,
    /// or the last one once the garden is complete.</summary>
    public static int NextStage()
    {
        EnsureReady();
        for (int i = 1; i <= SfsStages.Count; i++)
        {
            if (StageOpen(i) && StarsOf(i) == 0)
            {
                return i;
            }
        }

        for (int i = SfsStages.Count; i >= 1; i--)
        {
            if (StageOpen(i))
            {
                return i;
            }
        }

        return 1;
    }

    // -- ingredients, recipes and the basket -----------------------------------

    public static int Tally(int suit)
    {
        EnsureReady();
        if (suit < 0 || suit >= _tallies.Length)
        {
            return 0;
        }

        return _tallies[suit];
    }

    public static int[] Tallies()
    {
        EnsureReady();
        return _tallies;
    }

    public static void AddTally(int suit, int count)
    {
        EnsureReady();
        if (suit < 0 || suit >= _tallies.Length || count <= 0)
        {
            return;
        }

        _tallies[suit] = _tallies[suit] + count;
        PlayerPrefs.SetInt(KeyIngredient + suit.ToString(), _tallies[suit]);
        PlayerPrefs.Save();
    }

    public static void SetBasket(int value)
    {
        EnsureReady();
        Basket = Mathf.Clamp(value, 0, SfsConfig.BasketCap);
        PlayerPrefs.SetInt(KeyBasket, Basket);
        PlayerPrefs.Save();
    }

    public static bool RecipeFound(int recipe)
    {
        EnsureReady();
        if (recipe < 0 || recipe >= SfsStages.RecipeCount)
        {
            return false;
        }

        return (RecipeBits & (1 << recipe)) != 0;
    }

    public static int RecipesFound()
    {
        EnsureReady();
        int found = 0;
        for (int i = 0; i < SfsStages.RecipeCount; i++)
        {
            if (RecipeFound(i))
            {
                found = found + 1;
            }
        }

        return found;
    }

    /// <summary>Discover every recipe the lifetime tallies have now earned, and report how
    /// many turned up so the win card can name the find.</summary>
    public static int DiscoverRecipes()
    {
        EnsureReady();
        int found = 0;
        for (int i = 0; i < SfsStages.RecipeCount; i++)
        {
            if (RecipeFound(i))
            {
                continue;
            }

            if (SfsStages.RecipeProgress(i, _tallies) < SfsStages.RecipeGate(i))
            {
                continue;
            }

            RecipeBits = RecipeBits | (1 << i);
            found = found + 1;
        }

        if (found > 0)
        {
            PlayerPrefs.SetInt(KeyRecipes, RecipeBits);
            PlayerPrefs.Save();
        }

        return found;
    }

    // -- garden pieces ---------------------------------------------------------

    public static bool DecorEarned(int piece)
    {
        EnsureReady();
        return SfsStages.DecorEarned(piece, StagesCleared(), RecipesFound(), DailyWins);
    }

    public static bool DecorClaimed(int piece)
    {
        EnsureReady();
        return (ClaimedBits & (1 << piece)) != 0;
    }

    /// <summary>A piece that has been earned and not yet claimed is a row on the rewards
    /// sheet and a dot on the hub tile.</summary>
    public static bool DecorPending(int piece)
    {
        return DecorEarned(piece) && !DecorClaimed(piece);
    }

    public static int PendingCount()
    {
        EnsureReady();
        int found = 0;
        for (int i = 0; i < SfsStages.DecorCount; i++)
        {
            if (DecorPending(i))
            {
                found = found + 1;
            }
        }

        return found;
    }

    public static int ClaimedCount()
    {
        EnsureReady();
        int found = 0;
        for (int i = 0; i < SfsStages.DecorCount; i++)
        {
            if (DecorClaimed(i))
            {
                found = found + 1;
            }
        }

        return found;
    }

    public static void ClaimDecor(int piece)
    {
        EnsureReady();
        if (piece < 0 || piece >= SfsStages.DecorCount)
        {
            return;
        }

        ClaimedBits = ClaimedBits | (1 << piece);
        PlayerPrefs.SetInt(KeyClaimed, ClaimedBits);
        PlayerPrefs.Save();
    }

    // -- the daily challenge ---------------------------------------------------

    /// <summary>Today as yyyyMMdd, which is also the number the daily tray is seeded
    /// from.</summary>
    public static int Today()
    {
        System.DateTime now = System.DateTime.Now;
        return now.Year * 10000 + now.Month * 100 + now.Day;
    }

    public static bool DailySpent()
    {
        EnsureReady();
        return DailyDay == Today();
    }

    public static void SpendDaily(bool won)
    {
        EnsureReady();
        DailyDay = Today();
        PlayerPrefs.SetInt(KeyDailyDay, DailyDay);
        if (won)
        {
            DailyWins = DailyWins + 1;
            PlayerPrefs.SetInt(KeyDailyWins, DailyWins);
        }

        PlayerPrefs.Save();
    }

    // -- options ---------------------------------------------------------------

    public static void SetClearShapes(bool value)
    {
        EnsureReady();
        ClearShapes = value;
        PlayerPrefs.SetInt(KeyShapes, BitOf(value));
        PlayerPrefs.Save();
    }

    public static void SetCalmMotion(bool value)
    {
        EnsureReady();
        CalmMotion = value;
        PlayerPrefs.SetInt(KeyCalm, BitOf(value));
        PlayerPrefs.Save();
    }

    public static void SetTimedRecipes(bool value)
    {
        EnsureReady();
        TimedRecipes = value;
        PlayerPrefs.SetInt(KeyTimed, BitOf(value));
        PlayerPrefs.Save();
    }

    public static void SetTutorialSeen(bool value)
    {
        EnsureReady();
        TutorialSeen = value;
        PlayerPrefs.SetInt(KeyTutorial, BitOf(value));
        PlayerPrefs.Save();
    }

    private static int BitOf(bool value)
    {
        if (value)
        {
            return 1;
        }

        return 0;
    }

    /// <summary>How long a tween should really run, with calm motion folded in. Every
    /// animation in the game asks this rather than using its own constant, which is what
    /// makes the option a real setting instead of a label.</summary>
    public static float Beat(float seconds)
    {
        EnsureReady();
        if (CalmMotion)
        {
            return seconds * SfsConfig.CalmFactor;
        }

        return seconds;
    }

    /// <summary>
    /// Start the garden over. This wipes the progression - stage, stars, recipes, garden
    /// pieces, basket and the daily record - and deliberately KEEPS the four options, which
    /// are preferences rather than progress: a player who needs clear shapes still needs
    /// them on a fresh garden.
    /// </summary>
    public static void ResetGarden()
    {
        EnsureReady();
        Stage = 1;
        StarBits = 0;
        RecipeBits = 0;
        ClaimedBits = 0;
        Basket = 0;
        DailyDay = 0;
        DailyWins = 0;
        for (int i = 0; i < _tallies.Length; i++)
        {
            _tallies[i] = 0;
            PlayerPrefs.SetInt(KeyIngredient + i.ToString(), 0);
        }

        PlayerPrefs.SetInt(KeyStage, Stage);
        PlayerPrefs.SetInt(KeyStars, 0);
        PlayerPrefs.SetInt(KeyRecipes, 0);
        PlayerPrefs.SetInt(KeyClaimed, 0);
        PlayerPrefs.SetInt(KeyBasket, 0);
        PlayerPrefs.SetInt(KeyDailyDay, 0);
        PlayerPrefs.SetInt(KeyDailyWins, 0);
        PlayerPrefs.Save();
    }
}
