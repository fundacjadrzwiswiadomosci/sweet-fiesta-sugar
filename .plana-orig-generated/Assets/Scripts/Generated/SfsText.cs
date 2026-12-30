using TMPro;
using UnityEngine;

/// <summary>
/// The one place a label in this garden is configured: word wrap OFF so the engine never
/// decides where a line ends, breaks placed by hand in the string, autosize ALWAYS on, and
/// the minimum held at the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does
/// not fit down to exactly it - a low minimum turns "too long" into "unreadable in
/// release". A line that will not fit at the floor gets a hand-placed break instead. This
/// holds for counters and gauges too: predictable layout is worth more than the handful of
/// frames an always-on autosize costs.
///
/// Nothing here reads fontMaterial. On a label whose first frame has not run that THROWS
/// rather than returning null, and it is not needed: the shared material carries a
/// near-white outline and every text colour in this project is dark, so each one reads
/// against it without an instance of its own.
///
/// Every string the game shows is ASCII. The generated atlas carries nothing else, so a
/// typographic arrow, a chevron, a star or a middle dot would arrive as an empty box - a
/// star is drawn out of two rotated plates instead, and a separator is a hyphen.
/// </summary>
public static class SfsText
{
    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
        if (label == null)
        {
            return;
        }

        if (font != null)
        {
            label.font = font;
        }

        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Overflow;
        label.enableAutoSizing = true;
        label.fontSizeMin = SfsConfig.FontMin;
        label.fontSizeMax = Mathf.Max(SfsConfig.FontMin, size);
        label.fontSize = Mathf.Max(SfsConfig.FontMin, size);
        label.color = colour;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.richText = false;
    }

    public static void Set(TextMeshProUGUI label, string value)
    {
        if (label == null)
        {
            return;
        }

        label.text = value;
    }

    public static void Tint(TextMeshProUGUI label, Color colour)
    {
        if (label == null)
        {
            return;
        }

        label.color = colour;
    }

    public static void Align(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }

    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string Lines(string first, string second)
    {
        return first + SfsConfig.Br + second;
    }

    /// <summary>Parts of one line, joined by the single separator this app uses.</summary>
    public static string Join(string first, string second)
    {
        return first + SfsConfig.Sep + second;
    }

    public static string Number(int value)
    {
        return value.ToString();
    }

    /// <summary>A count against a total, the way every track and meter says it.</summary>
    public static string OutOf(int value, int total)
    {
        return value.ToString() + " / " + total.ToString();
    }

    public static string Switch(bool on)
    {
        if (on)
        {
            return "ON";
        }

        return "OFF";
    }

    /// <summary>How the hub and the board header both name the live stage.</summary>
    public static string StageWord(int stage)
    {
        return SfsConfig.Stage + " " + stage.ToString();
    }

    public static string StarLine(int stars, int total)
    {
        return SfsConfig.Stars + " " + OutOf(stars, total);
    }

    public static string BasketLine(int held, int cap)
    {
        return SfsConfig.Basket + " " + OutOf(held, cap);
    }

    /// <summary>Minutes and seconds for the optional clock. The format string is a plain
    /// literal handed to ToString, which is how a number is formatted here - never an
    /// interpolated or composite string.</summary>
    public static string Clock(float seconds)
    {
        int whole = Mathf.Max(0, Mathf.CeilToInt(seconds));
        int mins = whole / 60;
        int secs = whole % 60;
        return mins.ToString() + ":" + secs.ToString("00");
    }

    /// <summary>The name of one sweet. Used by the recipe chips, the recipe book and the
    /// high-contrast badge, so a suit is readable in words as well as in colour.</summary>
    public static string SuitName(int suit)
    {
        if (suit == 0)
        {
            return "STRAWBERRY";
        }

        if (suit == 1)
        {
            return "GRAPE";
        }

        if (suit == 2)
        {
            return "APPLE";
        }

        if (suit == 3)
        {
            return "BLUEBERRY";
        }

        return "BANANA";
    }

    /// <summary>The short form, for a chip that has a number beside it.</summary>
    public static string SuitShort(int suit)
    {
        if (suit == 0)
        {
            return "BERRY";
        }

        if (suit == 1)
        {
            return "GRAPE";
        }

        if (suit == 2)
        {
            return "APPLE";
        }

        if (suit == 3)
        {
            return "BLUE";
        }

        return "BANANA";
    }

    /// <summary>The ASCII pip cluster the high-contrast option stamps on every sweet. A
    /// repeated letter rather than a symbol on purpose: the atlas is ASCII only, and three
    /// or more emoji in a set render as one fallback box on this Android version.</summary>
    public static string SuitPips(int suit)
    {
        if (suit == 0)
        {
            return "o";
        }

        if (suit == 1)
        {
            return "oo";
        }

        if (suit == 2)
        {
            return "ooo";
        }

        if (suit == 3)
        {
            return "oooo";
        }

        return "ooooo";
    }

    /// <summary>What a special sweet is called, so the banner can name it.</summary>
    public static string SpecialName(int special)
    {
        if (special == SfsBoard.SpecialRow)
        {
            return "FIZZ FUSE";
        }

        if (special == SfsBoard.SpecialCol)
        {
            return "FIZZ FUSE";
        }

        return "SUGAR BLOSSOM";
    }

    /// <summary>The multiplier badge of a cascade step, as plain text.</summary>
    public static string Multiplier(float value)
    {
        return "x" + value.ToString("0.0");
    }
}
