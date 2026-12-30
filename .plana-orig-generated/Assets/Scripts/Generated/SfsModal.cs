using UnityEngine;

/// <summary>
/// The card that covers the tray: the recipe finished, the recipe set aside, the garden at
/// rest, and the one confirmation in the app that throws progress away.
///
/// A card is built into its own host, which the owner clears when it closes, and every
/// control on it is registered on the CARD layer. That is the whole of modality here: the
/// scrim registers a catcher on the same layer so every point on the screen is covered, and
/// nothing underneath can be reached while the card is up. There is no "a card is open"
/// flag for some path to forget to clear, and no way for a tap to swap two sweets through a
/// result card that is still on screen.
///
/// Every card says what happened in this garden's own words and offers at least one way on
/// and one way back, so no ending is ever a dead end.
/// </summary>
public static class SfsModal
{
    private static float StarY { get; } = 104f;

    private static float HeaderY { get; } = 216f;

    private static float BodyY { get; } = 316f;

    private static float ExtraY { get; } = 396f;

    private static float FirstKeyY { get; } = 500f;

    private static float KeyStep { get; } = 168f;

    /// <summary>
    /// Build a card into <paramref name="host"/>. A key with an empty caption is not drawn,
    /// so one call serves a two-key result card and the four-key pause card alike. A star
    /// count below zero means the card has no star row.
    /// </summary>
    public static void Build(Transform host, Color accent, int stars, string header, string body, string extra,
                             string firstWord, System.Action first,
                             string secondWord, System.Action second,
                             string thirdWord, System.Action third,
                             string fourthWord, System.Action fourth)
    {
        RectTransform frame = SfsWidgets.Scrim(host);
        int keys = CountKeys(firstWord, secondWord, thirdWord, fourthWord);
        float height = FirstKeyY + KeyStep * keys + 48f;
        RectTransform card = SfsWidgets.Sheet(frame, "Card", SfsConfig.CanvasHalf,
                                              SfsConfig.CardY, SfsConfig.CardWidth, height, 0.99f);
        float half = height * 0.5f;

        RectTransform crown = SfsUi.Local(card, "Crown", 0f, -half + 30f, SfsConfig.CardWidth - 120f, 14f);
        SfsUi.Plate(crown, Slice(), accent, 7f);
        if (stars >= 0)
        {
            SfsWidgets.LocalStarRow(card, "CardStar", 0f, -half + StarY + 20f, 76f, 108f, stars);
        }

        SfsWidgets.LocalNote(card, "Header", 0f, -half + HeaderY, SfsConfig.CardWidth - 90f,
                             header, SfsConfig.TitleSize, SfsPalette.Plum);
        SfsWidgets.LocalNote(card, "Body", 0f, -half + BodyY, SfsConfig.CardWidth - 90f,
                             body, SfsConfig.BodySize, SfsPalette.Ink);
        if (extra.Length > 0)
        {
            SfsWidgets.LocalNote(card, "Extra", 0f, -half + ExtraY, SfsConfig.CardWidth - 90f,
                                 extra, SfsConfig.BodySize, SfsPalette.Berry);
        }

        int placed = 0;
        placed = PlaceKey(card, half, placed, "KeyOne", firstWord, SfsPalette.Tint, SfsPalette.Berry, first);
        placed = PlaceKey(card, half, placed, "KeyTwo", secondWord, SfsPalette.Sugar, SfsPalette.Ink, second);
        placed = PlaceKey(card, half, placed, "KeyThree", thirdWord, SfsPalette.Sugar, SfsPalette.Ink, third);
        PlaceKey(card, half, placed, "KeyFour", fourthWord, SfsPalette.Sugar, SfsPalette.Ink, fourth);
    }

    private static Sprite Slice()
    {
        SfsArt art = SfsArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Slice;
    }

    private static int CountKeys(string first, string second, string third, string fourth)
    {
        int keys = 0;
        if (first.Length > 0)
        {
            keys = keys + 1;
        }

        if (second.Length > 0)
        {
            keys = keys + 1;
        }

        if (third.Length > 0)
        {
            keys = keys + 1;
        }

        if (fourth.Length > 0)
        {
            keys = keys + 1;
        }

        return keys;
    }

    private static int PlaceKey(RectTransform card, float half, int placed, string name,
                                string caption, Color face, Color ink, System.Action action)
    {
        if (caption.Length == 0)
        {
            return placed;
        }

        SfsWidgets.LocalKey(card, name, 0f, -half + FirstKeyY + KeyStep * placed,
                            SfsConfig.CardKeyWidth, SfsConfig.CardKeyHeight, caption,
                            face, ink, SfsWidgets.LayerCard, action);
        return placed + 1;
    }
}
