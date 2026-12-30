using UnityEngine;

/// <summary>
/// The card that covers the map: the herd arrived, the herd stalled, and the prairie at
/// rest.
///
/// A card is built into its own host, which the owner clears when it closes, and every
/// control on it is registered on the CARD layer. That is the whole of modality here: the
/// scrim registers a catcher on the same layer so every point on the screen is covered, and
/// nothing underneath can be reached while the card is up. There is no "a card is open" flag
/// for some path to forget to clear, and no way for a tap to pour water through a result card
/// that is still on screen.
///
/// Every card says what happened in this prairie's own words and offers at least one way on
/// and one way back, so no ending is ever a dead end.
/// </summary>
public static class BfdModal
{
    private static float HeaderY { get; } = 96f;

    private static float BodyY { get; } = 200f;

    private static float ExtraY { get; } = 282f;

    private static float FirstKeyY { get; } = 400f;

    private static float KeyStep { get; } = 166f;

    /// <summary>
    /// Build a card into <paramref name="host"/>. A key with an empty caption is not drawn, so
    /// one call serves the two-key result cards and the three-key pause card alike.
    /// </summary>
    public static void Build(Transform host, Color accent, string header, string body, string extra,
                             string firstWord, System.Action first,
                             string secondWord, System.Action second,
                             string thirdWord, System.Action third)
    {
        RectTransform frame = BfdWidgets.Scrim(host);
        int keys = CountKeys(firstWord, secondWord, thirdWord);
        float height = FirstKeyY + KeyStep * keys + 40f;
        RectTransform card = BfdWidgets.Sheet(frame, "Card", BfdConfig.CanvasHalf,
                                              BfdConfig.CardY, BfdConfig.CardWidth, height, 0.98f);
        float half = height * 0.5f;

        RectTransform crown = BfdUi.Local(card, "Crown", 0f, -half + 26f, BfdConfig.CardWidth - 90f, 8f);
        BfdUi.Plate(crown, Slice(), accent, 4f);

        BfdWidgets.LocalNote(card, "Header", 0f, -half + HeaderY, BfdConfig.CardWidth - 90f,
                             header, BfdConfig.HeroSize, BfdPalette.Sand);
        BfdWidgets.LocalNote(card, "Body", 0f, -half + BodyY, BfdConfig.CardWidth - 90f,
                             body, BfdConfig.BodySize, BfdPalette.Dune);
        if (extra.Length > 0)
        {
            BfdWidgets.LocalNote(card, "Extra", 0f, -half + ExtraY, BfdConfig.CardWidth - 90f,
                                 extra, BfdConfig.BodySize, BfdPalette.WaterText);
        }

        int placed = 0;
        placed = PlaceKey(card, half, placed, "KeyOne", firstWord, accent, BfdPalette.Sand, first);
        placed = PlaceKey(card, half, placed, "KeyTwo", secondWord, BfdPalette.Loam, BfdPalette.Dune, second);
        PlaceKey(card, half, placed, "KeyThree", thirdWord, BfdPalette.Loam, BfdPalette.Dune, third);
    }

    private static Sprite Slice()
    {
        BfdArt art = BfdArt.Instance;
        if (art == null)
        {
            return null;
        }

        return art.Slice;
    }

    private static int CountKeys(string first, string second, string third)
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

        return keys;
    }

    private static int PlaceKey(RectTransform card, float half, int placed, string name,
                                string caption, Color face, Color ink, System.Action action)
    {
        if (caption.Length == 0)
        {
            return placed;
        }

        BfdWidgets.LocalKey(card, name, 0f, -half + FirstKeyY + KeyStep * placed,
                            BfdConfig.CardKeyWidth, BfdConfig.CardKeyHeight, caption,
                            face, ink, BfdWidgets.LayerCard, action);
        return placed + 1;
    }
}
