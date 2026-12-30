/// <summary>
/// The twelve stages, the eight recipes and the twelve garden pieces - the whole catalogue
/// of what a player can be working toward, with no engine type anywhere in the file so the
/// rules layer can be played through headlessly.
///
/// A requirement is three numbers: a KIND (collect a suit, or melt syrup), the suit it
/// names, and how many. Three slots per stage, a count of zero meaning the slot is unused.
/// Flat parallel tables rather than objects, because a table is what this is, and because
/// the obfuscation pass that redistributes shared constants can take a table whole.
///
/// Nothing in here decides WHERE anything sits on the tray. Quantities come from this
/// catalogue and placement comes from the generator - that is the whole of rule C.11, and
/// it is why two attempts at one stage are two different boards.
/// </summary>
public static class SfsStages
{
    public static int Count { get; } = 12;

    public static int SuitCount { get; } = 5;

    public static int RecipeCount { get; } = 8;

    public static int DecorCount { get; } = 12;

    public static int GardenCount { get; } = 4;

    /// <summary>Collect N sweets of one suit.</summary>
    public static int KindCollect { get; } = 0;

    /// <summary>Melt N layers of syrup.</summary>
    public static int KindSyrup { get; } = 1;

    // -- gardens -------------------------------------------------------------

    private static string[] GardenNames { get; } = new string[]
    {
        "CANDY PATIO",
        "BERRY HOLLOW",
        "CITRUS TERRACE",
        "COCOA GREENHOUSE"
    };

    /// <summary>Stars needed before a garden opens. The first is always open; the rest are
    /// reachable at an average of two stars a stage, so there is no grind wall.</summary>
    private static int[] GardenGate { get; } = new int[] { 0, 5, 12, 21 };

    public static string GardenName(int garden)
    {
        if (garden < 0 || garden >= GardenNames.Length)
        {
            return GardenNames[0];
        }

        return GardenNames[garden];
    }

    public static int GardenStars(int garden)
    {
        if (garden < 0 || garden >= GardenGate.Length)
        {
            return 0;
        }

        return GardenGate[garden];
    }

    /// <summary>Three stages to a garden, in order.</summary>
    public static int GardenOf(int stage)
    {
        int index = Clamp(stage) - 1;
        return index / 3;
    }

    public static int FirstStageOf(int garden)
    {
        return garden * 3 + 1;
    }

    // -- stages --------------------------------------------------------------

    private static int[] MoveBudget { get; } = new int[]
    {
        26, 26, 24, 26, 24, 24, 26, 24, 24, 26, 24, 24
    };

    /// <summary>How many cells of the tray start under syrup.</summary>
    /// <summary>
    /// How many cells of the tray start under syrup. Always MORE layers than the stage
    /// asks the player to melt: a target equal to every layer on the tray means the recipe
    /// is only finishable by clearing all of them, and the harness that plays every stage
    /// through measured exactly that as the one thing that makes a stage unwinnable
    /// (stages six and ten failed four runs in ten before the slack was added).
    /// </summary>
    private static int[] SyrupCells { get; } = new int[]
    {
        0, 0, 8, 8, 4, 11, 6, 8, 8, 14, 8, 10
    };

    /// <summary>How many of those cells carry two layers rather than one.</summary>
    private static int[] SyrupDouble { get; } = new int[]
    {
        0, 0, 0, 0, 0, 3, 0, 2, 0, 6, 2, 3
    };

    private static int[] ReqKind { get; } = new int[]
    {
        0, -1, -1,
        0,  0, -1,
        1, -1, -1,
        0,  1, -1,
        0,  0, -1,
        1, -1, -1,
        0,  0, -1,
        0,  1, -1,
        0,  0,  1,
        1, -1, -1,
        0,  1, -1,
        0,  0,  1
    };

    private static int[] ReqSuit { get; } = new int[]
    {
        0, 0, 0,
        0, 4, 0,
        0, 0, 0,
        1, 0, 0,
        3, 1, 0,
        0, 0, 0,
        2, 4, 0,
        4, 0, 0,
        2, 1, 0,
        0, 0, 0,
        0, 0, 0,
        3, 2, 0
    };

    private static int[] ReqCount { get; } = new int[]
    {
        10, 0, 0,
        10, 8, 0,
         6, 0, 0,
        12, 6, 0,
        10, 10, 0,
        10, 0, 0,
        12, 10, 0,
        12, 8, 0,
        10, 10, 6,
        14, 0, 0,
        14, 8, 0,
        10, 10, 10
    };

    public static int Clamp(int stage)
    {
        if (stage < 1)
        {
            return 1;
        }

        if (stage > Count)
        {
            return Count;
        }

        return stage;
    }

    public static int Moves(int stage)
    {
        return MoveBudget[Clamp(stage) - 1];
    }

    public static int Syrup(int stage)
    {
        return SyrupCells[Clamp(stage) - 1];
    }

    public static int SyrupTwoLayer(int stage)
    {
        return SyrupDouble[Clamp(stage) - 1];
    }

    /// <summary>The kind of requirement slot <paramref name="slot"/>, or -1 when the stage
    /// does not use that slot.</summary>
    public static int RequirementKind(int stage, int slot)
    {
        if (slot < 0 || slot > 2)
        {
            return -1;
        }

        return ReqKind[(Clamp(stage) - 1) * 3 + slot];
    }

    public static int RequirementSuit(int stage, int slot)
    {
        if (slot < 0 || slot > 2)
        {
            return 0;
        }

        return ReqSuit[(Clamp(stage) - 1) * 3 + slot];
    }

    public static int RequirementTarget(int stage, int slot)
    {
        if (slot < 0 || slot > 2)
        {
            return 0;
        }

        return ReqCount[(Clamp(stage) - 1) * 3 + slot];
    }

    public static int RequirementCount(int stage)
    {
        int found = 0;
        for (int i = 0; i < 3; i++)
        {
            if (RequirementKind(stage, i) >= 0)
            {
                found = found + 1;
            }
        }

        return found;
    }

    /// <summary>The suit the generator plants extra of, so the recipe stays reachable. The
    /// first collect requirement names it; a pure syrup stage has none.</summary>
    public static int FavouredSuit(int stage)
    {
        for (int i = 0; i < 3; i++)
        {
            if (RequirementKind(stage, i) == KindCollect)
            {
                return RequirementSuit(stage, i);
            }
        }

        return -1;
    }

    /// <summary>The weight table a tray is filled from. The favoured suit is lifted a
    /// little and the rest share what is left, so a recipe is reachable without the tray
    /// turning into one colour.</summary>
    public static int[] Weights(int stage)
    {
        int[] weights = new int[SuitCount];
        int favoured = FavouredSuit(stage);
        for (int i = 0; i < SuitCount; i++)
        {
            weights[i] = 185;
        }

        if (favoured >= 0)
        {
            weights[favoured] = 260;
        }
        else
        {
            for (int i = 0; i < SuitCount; i++)
            {
                weights[i] = 200;
            }
        }

        return weights;
    }

    /// <summary>How the header and the result cards name a stage.</summary>
    public static string StageLabel(int stage)
    {
        return GardenName(GardenOf(stage)) + SfsConfig.Sep + SfsText.StageWord(Clamp(stage));
    }

    /// <summary>The stage goal in one line, for the resting banner and the map node.</summary>
    public static string GoalLine(int stage)
    {
        string line = "";
        for (int i = 0; i < 3; i++)
        {
            int kind = RequirementKind(stage, i);
            if (kind < 0)
            {
                continue;
            }

            if (line.Length > 0)
            {
                line = line + "  +  ";
            }

            line = line + RequirementWords(stage, i);
        }

        if (line.Length == 0)
        {
            return "CLEAR THE TRAY";
        }

        return line;
    }

    public static string RequirementWords(int stage, int slot)
    {
        int kind = RequirementKind(stage, slot);
        int target = RequirementTarget(stage, slot);
        if (kind == KindSyrup)
        {
            return "MELT " + target.ToString() + " SYRUP";
        }

        return target.ToString() + " " + SfsText.SuitName(RequirementSuit(stage, slot));
    }

    /// <summary>The short label a chip in the objective bar carries under its count.</summary>
    public static string RequirementChip(int stage, int slot)
    {
        if (RequirementKind(stage, slot) == KindSyrup)
        {
            return "SYRUP";
        }

        return SfsText.SuitShort(RequirementSuit(stage, slot));
    }

    /// <summary>Stars earned for finishing with this many moves still in hand.</summary>
    public static int StarsFor(int movesLeft)
    {
        if (movesLeft >= 4)
        {
            return 3;
        }

        if (movesLeft >= 1)
        {
            return 2;
        }

        return 1;
    }

    public static int MaxStars()
    {
        return Count * 3;
    }

    // -- recipes -------------------------------------------------------------

    private static string[] RecipeNames { get; } = new string[]
    {
        "STRAWBERRY FIZZ TART",
        "GRAPE RIBBON ROLL",
        "APPLE CRUMBLE TRAY",
        "BLUEBERRY ICING DOME",
        "BANANA TAFFY BRAID",
        "GARDEN FRUIT BASKET",
        "SYRUP SWIRL GATEAU",
        "GOLDEN CROWN CAKE"
    };

    /// <summary>Three thumbnails per card, as suit indices.</summary>
    private static int[] RecipeSuits { get; } = new int[]
    {
        0, 0, 2,
        1, 1, 4,
        2, 2, 0,
        3, 3, 1,
        4, 4, 2,
        0, 2, 4,
        1, 3, 0,
        2, 4, 3
    };

    /// <summary>Which suit's lifetime tally unlocks the card, or -1 for a card unlocked by
    /// the total across every suit.</summary>
    private static int[] RecipeGateSuit { get; } = new int[]
    {
        0, 1, 2, 3, 4, -1, -1, -1
    };

    private static int[] RecipeGateCount { get; } = new int[]
    {
        24, 24, 24, 24, 24, 60, 120, 200
    };

    public static string RecipeName(int recipe)
    {
        if (recipe < 0 || recipe >= RecipeNames.Length)
        {
            return RecipeNames[0];
        }

        return RecipeNames[recipe];
    }

    public static int RecipeSuit(int recipe, int slot)
    {
        if (recipe < 0 || recipe >= RecipeCount || slot < 0 || slot > 2)
        {
            return 0;
        }

        return RecipeSuits[recipe * 3 + slot];
    }

    public static int RecipeGate(int recipe)
    {
        if (recipe < 0 || recipe >= RecipeGateCount.Length)
        {
            return 0;
        }

        return RecipeGateCount[recipe];
    }

    /// <summary>The hint on a card nobody has unlocked yet, in the same words the tally is
    /// counted in.</summary>
    public static string RecipeHint(int recipe)
    {
        int suit = RecipeGateSuit[recipe];
        int need = RecipeGate(recipe);
        if (suit < 0)
        {
            return "COLLECT " + need.ToString() + " SWEETS IN ALL";
        }

        return "COLLECT " + need.ToString() + " " + SfsText.SuitName(suit);
    }

    /// <summary>How far along the player is toward a card, given the lifetime tallies.</summary>
    public static int RecipeProgress(int recipe, int[] tallies)
    {
        int suit = RecipeGateSuit[recipe];
        if (suit >= 0)
        {
            return tallies[suit];
        }

        int total = 0;
        for (int i = 0; i < SuitCount; i++)
        {
            total = total + tallies[i];
        }

        return total;
    }

    // -- garden pieces -------------------------------------------------------

    private static string[] DecorNames { get; } = new string[]
    {
        "CANDY BENCH",
        "LOLLIPOP ARCH",
        "BERRY LANTERN",
        "COCOA FOUNTAIN",
        "JELLY POND",
        "MINT GATE",
        "WAFFLE PATH",
        "CANDYFLOSS TREE",
        "SYRUP WELL",
        "ICING FENCE",
        "FRUIT CART",
        "CANDY SWING"
    };

    /// <summary>0 - clear a stage, 1 - discover recipes, 2 - win daily challenges.</summary>
    private static int[] DecorKind { get; } = new int[]
    {
        0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 2, 2
    };

    private static int[] DecorNeed { get; } = new int[]
    {
        1, 3, 5, 7, 9, 11, 12, 1, 3, 6, 1, 2
    };

    public static string DecorName(int piece)
    {
        if (piece < 0 || piece >= DecorNames.Length)
        {
            return DecorNames[0];
        }

        return DecorNames[piece];
    }

    public static string DecorHint(int piece)
    {
        int kind = DecorKind[piece];
        int need = DecorNeed[piece];
        if (kind == 0)
        {
            return "CLEAR " + SfsText.StageWord(need);
        }

        if (kind == 1)
        {
            if (need == 1)
            {
                return "DISCOVER 1 RECIPE";
            }

            return "DISCOVER " + need.ToString() + " RECIPES";
        }

        if (need == 1)
        {
            return "WIN 1 DAILY CHALLENGE";
        }

        return "WIN " + need.ToString() + " DAILY CHALLENGES";
    }

    /// <summary>Whether a piece has been earned, from the three tallies that gate them.</summary>
    public static bool DecorEarned(int piece, int stagesCleared, int recipesFound, int dailyWins)
    {
        int kind = DecorKind[piece];
        int need = DecorNeed[piece];
        if (kind == 0)
        {
            return stagesCleared >= need;
        }

        if (kind == 1)
        {
            return recipesFound >= need;
        }

        return dailyWins >= need;
    }

    /// <summary>One of the five drawn sweets stands in for a garden piece, so a decor card
    /// carries a picture without inventing an asset the art contract never draws.</summary>
    public static int DecorSuit(int piece)
    {
        return piece % SuitCount;
    }
}
