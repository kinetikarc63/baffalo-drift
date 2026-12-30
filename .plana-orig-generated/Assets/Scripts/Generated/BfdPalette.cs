using UnityEngine;

/// <summary>
/// The colour table of a high prairie in a dry season: tooled leather and fired clay for
/// everything built, sun-bleached sand for everything written, and pond blue for the one
/// thing the whole game is about.
///
/// The palette is DARK, and that one fact decides how text works here. The whole app shares
/// ONE font material carrying ONE outline, and that outline is the soil brown Ink below - so
/// every word in the game is LIGHT and reads against it. There is deliberately no dark text
/// colour in this file: a soil-brown caption on a soil-brown outline is a smudge no backing
/// can rescue, and the way never to ship one is not to have the colour.
///
/// Measured against the outline 3A2A1C (WCAG, from the sRGB values below):
/// Sand 12.6:1, Dune 10.2:1, Clay 8.4:1, SageText 7.3:1, Muted 6.2:1, WaterText 6.2:1,
/// AlarmText 5.8:1. Deep, Ink, Bark, Loam, Water, Sage and Terracotta are FILLS and never
/// sit under a glyph; the seven above are what sit on them.
///
/// Water is the trap worth naming: as a plate it is the subject of the game, but as TEXT it
/// measures 3.3:1 against the shared outline, below the 4.5 floor. WaterText is the
/// lightened form, and the only blue a caption may ever be. Terracotta is the same story at
/// 4.5:1 - AlarmText is its readable form.
/// </summary>
public static class BfdPalette
{
    // -- fills ---------------------------------------------------------------

    /// <summary>Deep soil. Panel roots, the heaviest scrim, every shadow.</summary>
    public static Color Deep { get; } = new Color(0.101961f, 0.070588f, 0.035294f, 1f);

    /// <summary>Soil ink. Plates, header boards, the controls shelf - and the colour of the
    /// outline every glyph in the game carries.</summary>
    public static Color Ink { get; } = new Color(0.227451f, 0.164706f, 0.109804f, 1f);

    /// <summary>Weathered bark. Cards, dry channels, gauge tracks, sunken wells.</summary>
    public static Color Bark { get; } = new Color(0.290196f, 0.211765f, 0.149020f, 1f);

    /// <summary>Turned loam. Secondary keys and chips that must lift off a plate.</summary>
    public static Color Loam { get; } = new Color(0.352941f, 0.262745f, 0.188235f, 1f);

    /// <summary>Fired clay. The rim of every tooled surface in this prairie.</summary>
    public static Color Clay { get; } = new Color(0.847059f, 0.788235f, 0.658824f, 1f);

    /// <summary>Pond water. The one cool colour, and the only one the game is about.</summary>
    public static Color Water { get; } = new Color(0.180392f, 0.525490f, 0.658824f, 1f);

    /// <summary>The water banked down: the underside of a filled gauge.</summary>
    public static Color WaterDeep { get; } = new Color(0.117647f, 0.360784f, 0.458824f, 1f);

    /// <summary>Prairie sage. The primary key, the reserve, anything finished.</summary>
    public static Color Sage { get; } = new Color(0.498039f, 0.643137f, 0.419608f, 1f);

    /// <summary>Terracotta. Thirst, silt, a last turn, a barrel running out.</summary>
    public static Color Terracotta { get; } = new Color(0.850980f, 0.482353f, 0.301961f, 1f);

    // -- the seven colours a glyph may ever be --------------------------------

    /// <summary>Sun-bleached sand. Headings, values, every caption with nowhere else to
    /// go.</summary>
    public static Color Sand { get; } = new Color(0.980392f, 0.960784f, 0.925490f, 1f);

    /// <summary>Dune. Body copy and key labels.</summary>
    public static Color Dune { get; } = new Color(0.909804f, 0.866667f, 0.768627f, 1f);

    /// <summary>Clay as a glyph colour: rims, hints, the quieter half of a pair.</summary>
    public static Color ClayText { get; } = new Color(0.847059f, 0.788235f, 0.658824f, 1f);

    /// <summary>The pond blue lightened until it reads as text. The plate colour itself
    /// measures below the contrast floor against the shared outline, so this is the only
    /// blue a caption is ever given.</summary>
    public static Color WaterText { get; } = new Color(0.435294f, 0.721569f, 0.823529f, 1f);

    /// <summary>Sage lightened for text: a stage cleared, a herd arrived.</summary>
    public static Color SageText { get; } = new Color(0.639216f, 0.780392f, 0.556863f, 1f);

    /// <summary>Terracotta lightened for text: thirst, silt, the last two turns.</summary>
    public static Color AlarmText { get; } = new Color(0.909804f, 0.580392f, 0.372549f, 1f);

    /// <summary>Captions and hints. The dimmest colour in the file, and still clear of the
    /// contrast floor against the shared outline.</summary>
    public static Color Muted { get; } = new Color(0.749020f, 0.682353f, 0.556863f, 1f);

    public static Color WithAlpha(Color source, float alpha)
    {
        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>Pull a colour toward the soil. A stage nobody has cleared is the same tile
    /// with the light taken out of it, so the two read as one object in two states rather
    /// than as two unrelated cards.</summary>
    public static Color Shaded(Color source, float amount)
    {
        float keep = Mathf.Clamp01(1f - amount);
        return new Color(source.r * keep + Deep.r * amount,
                         source.g * keep + Deep.g * amount,
                         source.b * keep + Deep.b * amount,
                         source.a);
    }

    public static Color Blend(Color from, Color to, float amount)
    {
        return Color.Lerp(from, to, Mathf.Clamp01(amount));
    }

    /// <summary>The water in a basin, read by colour long before the number beside it is
    /// read: the deeper it is, the darker and the more solid the disc.</summary>
    public static Color DepthTint(int depth)
    {
        if (depth <= 0)
        {
            return WithAlpha(Bark, 0.45f);
        }

        float share = Mathf.Clamp01(depth / (float)BfdConfig.MaxDepth);
        return WithAlpha(Blend(WaterLight, Water, share), 0.55f + 0.40f * share);
    }

    /// <summary>The highlight on a water disc and on a moving chevron.</summary>
    public static Color WaterLight { get; } = new Color(0.435294f, 0.721569f, 0.823529f, 1f);

    /// <summary>How much of a basin the water fills, as a share of the basin itself.</summary>
    public static float DepthScale(int depth)
    {
        return 0.30f + 0.095f * Mathf.Clamp(depth, 0, BfdConfig.MaxDepth);
    }

    /// <summary>The barrel read out by colour: sage while it is comfortable, clay when it
    /// is getting tight, terracotta when the next pour is nearly the last.</summary>
    public static Color AllowanceTint(int left, int total)
    {
        float share = 0f;
        if (total > 0)
        {
            share = left / (float)total;
        }

        if (share <= 0.2f)
        {
            return AlarmText;
        }

        if (share <= 0.45f)
        {
            return ClayText;
        }

        return WaterText;
    }

    /// <summary>A sluice is three states and each one has its own colour, so the map can be
    /// read at a glance without touching anything.</summary>
    public static Color GateTint(int gate)
    {
        if (gate == BfdConfig.GateOpen)
        {
            return Water;
        }

        if (gate == BfdConfig.GateSilted)
        {
            return Terracotta;
        }

        return Loam;
    }

    /// <summary>A group's ring fills terracotta as it gets thirsty, which is the only
    /// warning before it stops walking altogether.</summary>
    public static Color ThirstTint(int thirst)
    {
        if (thirst >= BfdConfig.ThirstLimit)
        {
            return Terracotta;
        }

        float share = Mathf.Clamp01(thirst / (float)BfdConfig.ThirstLimit);
        return Blend(Sage, Terracotta, share);
    }
}
