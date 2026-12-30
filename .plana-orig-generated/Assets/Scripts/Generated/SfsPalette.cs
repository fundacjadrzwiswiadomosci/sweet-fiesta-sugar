using UnityEngine;

/// <summary>
/// The colour table of a candy garden: cream sugar, candy pink, grape and warm amber.
///
/// The palette is LIGHT, and that one fact decides how text works here. The whole app
/// shares ONE font material carrying ONE outline, and that outline is the near-white Sugar
/// below - so every word in the game is DARK and reads against it. There is deliberately no
/// light text colour in this file: a cream caption on a cream outline is a smudge no backing
/// can rescue, and the way never to ship one is not to have the colour.
///
/// Measured against the outline FFF6FB (WCAG, from the sRGB values below):
/// Ink 12.8:1, Plum 14.1:1, Grape 9.3:1, Slate 6.6:1, Berry 5.6:1, Danger 6.2:1,
/// Leaf 6.2:1. Cream, Surface, Alt, Tint, Pink, Amber, Mint, Locked and Edge are FILLS and
/// never sit under a glyph; the seven above are what sit on them.
///
/// Pink is the trap worth naming: as a plate it is the primary accent of the app, but a dark
/// caption measures only 4.4:1 against it, so a caption never sits on raw pink - the primary
/// key carries an inner Sugar plate and the words go on that.
/// </summary>
public static class SfsPalette
{
    // -- fills ---------------------------------------------------------------

    /// <summary>Cream sugar. The wash over every background picture.</summary>
    public static Color Cream { get; } = new Color(1f, 0.941176f, 0.960784f, 1f);

    /// <summary>Plain white icing. Card and tile bodies.</summary>
    public static Color Surface { get; } = new Color(1f, 1f, 1f, 1f);

    /// <summary>The fill layer: inactive plates, sunken wells, meter tracks.</summary>
    public static Color Alt { get; } = new Color(0.972549f, 0.909804f, 0.941176f, 1f);

    /// <summary>Card heads, cleared map nodes, the resting banner.</summary>
    public static Color Tint { get; } = new Color(1f, 0.878431f, 0.921569f, 1f);

    /// <summary>Candy pink. The primary key body and the selection ring.</summary>
    public static Color Pink { get; } = new Color(1f, 0.309804f, 0.603922f, 1f);

    /// <summary>The pink pressed into the sugar: the underside of a primary key.</summary>
    public static Color PinkDeep { get; } = new Color(0.878431f, 0.235294f, 0.517647f, 1f);

    /// <summary>Grape. The second accent: location headers and secondary rims.</summary>
    public static Color Grape { get; } = new Color(0.482353f, 0.247059f, 0.627451f, 1f);

    /// <summary>Warm amber. Syrup, stars and anything claimable.</summary>
    public static Color Amber { get; } = new Color(1f, 0.698039f, 0.309804f, 1f);

    /// <summary>Two layers of syrup: the same amber cooked down.</summary>
    public static Color AmberDeep { get; } = new Color(0.850980f, 0.541176f, 0.172549f, 1f);

    /// <summary>Garden mint. A finished requirement, a melted layer.</summary>
    public static Color Mint { get; } = new Color(0.607843f, 0.890196f, 0.721569f, 1f);

    /// <summary>A coral wash: a swap the tray will not take. It is darker than the
    /// other banner tints on purpose - the review capture deduplicates two frames on the
    /// mean grey of a thumbnail, so a banner that changes hue without changing weight
    /// would let two different events be thrown away as one picture.</summary>
    public static Color Blush { get; } = new Color(0.925490f, 0.470588f, 0.454902f, 1f);

    /// <summary>A grape wash: the resting banner, and the tray about to be stirred.</summary>
    public static Color Lilac { get; } = new Color(0.768627f, 0.650980f, 0.909804f, 1f);

    /// <summary>Locked plates and spent boosters.</summary>
    public static Color Locked { get; } = new Color(0.909804f, 0.811765f, 0.850980f, 1f);

    /// <summary>The clay drop shadow under every plate.</summary>
    public static Color Shadow { get; } = new Color(0.850980f, 0.450980f, 0.619608f, 1f);

    /// <summary>The soft rim every surface in this garden carries.</summary>
    public static Color Edge { get; } = new Color(1f, 0.760784f, 0.847059f, 1f);

    /// <summary>Sugar white: the brightest plate, and the colour of the shared text
    /// outline. A caption always has one of these under it.</summary>
    public static Color Sugar { get; } = new Color(1f, 0.964706f, 0.984314f, 1f);

    /// <summary>Dusk grape: the brand card only. It is the one dark fill in the app and it
    /// is what makes the brand card a different frame from the hub.</summary>
    public static Color Dusk { get; } = new Color(0.227451f, 0.082353f, 0.313725f, 1f);

    // -- the seven colours a glyph may ever be --------------------------------

    /// <summary>Plum ink. Headings, values, every caption with nowhere else to go.</summary>
    public static Color Ink { get; } = new Color(0.290196f, 0.117647f, 0.239216f, 1f);

    /// <summary>The deepest ink, for a heading that has to carry a card on its own.</summary>
    public static Color Plum { get; } = new Color(0.227451f, 0.082353f, 0.313725f, 1f);

    /// <summary>Grape as TEXT: location names and the second accent in words.</summary>
    public static Color GrapeText { get; } = new Color(0.368627f, 0.168627f, 0.501961f, 1f);

    /// <summary>Secondary captions and hints. The dimmest colour in the file and still
    /// clear of the contrast floor against the shared outline.</summary>
    public static Color Slate { get; } = new Color(0.478431f, 0.270588f, 0.400000f, 1f);

    /// <summary>Candy pink as TEXT. The plate colour itself is far too light for a glyph,
    /// so this is the only pink a caption is ever given.</summary>
    public static Color Berry { get; } = new Color(0.760784f, 0.090196f, 0.356863f, 1f);

    /// <summary>A recipe set aside, a move budget running out.</summary>
    public static Color Danger { get; } = new Color(0.701961f, 0.149020f, 0.117647f, 1f);

    /// <summary>A requirement met, a layer melted, a reward claimed.</summary>
    public static Color Leaf { get; } = new Color(0.105882f, 0.419608f, 0.227451f, 1f);

    public static Color WithAlpha(Color source, float alpha)
    {
        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>Pull a colour toward the cream. A garden piece nobody has earned is the same
    /// piece with the colour taken out of it, so the two read as one object in two states
    /// rather than as two unrelated cards.</summary>
    public static Color Faded(Color source, float amount)
    {
        float keep = Mathf.Clamp01(1f - amount);
        return new Color(source.r * keep + Locked.r * amount,
                         source.g * keep + Locked.g * amount,
                         source.b * keep + Locked.b * amount,
                         source.a);
    }

    public static Color Blend(Color from, Color to, float amount)
    {
        return Color.Lerp(from, to, Mathf.Clamp01(amount));
    }

    /// <summary>Pink above half the budget, amber under it, red in the last few moves. The
    /// move counter is read by colour long before anyone reads the number.</summary>
    public static Color MovesTint(int left, int budget)
    {
        float share = 0f;
        if (budget > 0)
        {
            share = (float)left / (float)budget;
        }

        if (share <= 0.16f)
        {
            return Danger;
        }

        if (share <= 0.4f)
        {
            return Berry;
        }

        return Ink;
    }

    /// <summary>The body of one lattice cell. A syrup cell is amber, and the rest alternate
    /// a shade apart so the lattice reads as a tray of sweets rather than as one block of
    /// colour. High contrast lifts the two shades further apart.</summary>
    public static Color CellFill(int row, int col, int syrup, bool highContrast)
    {
        if (syrup >= 2)
        {
            return AmberDeep;
        }

        if (syrup == 1)
        {
            return Amber;
        }

        bool even = (row + col) % 2 == 0;
        if (highContrast)
        {
            if (even)
            {
                return Surface;
            }

            return new Color(0.933333f, 0.827451f, 0.878431f, 1f);
        }

        if (even)
        {
            return Surface;
        }

        return Alt;
    }

    /// <summary>Each sweet carries its own accent as well as its own drawn shape, so a suit
    /// is never told by silhouette alone.</summary>
    public static Color SuitTint(int suit)
    {
        if (suit == 0)
        {
            return Berry;
        }

        if (suit == 1)
        {
            return GrapeText;
        }

        if (suit == 2)
        {
            return Leaf;
        }

        if (suit == 3)
        {
            return new Color(0.149020f, 0.282353f, 0.584314f, 1f);
        }

        return new Color(0.552941f, 0.388235f, 0.062745f, 1f);
    }
}
