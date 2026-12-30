using TMPro;
using UnityEngine;

/// <summary>
/// The one place a label on this prairie is configured, and the one place its wording is
/// written.
///
/// Word wrap is OFF so the engine never decides where a line ends, breaks are placed by
/// hand in the string, autosize is ALWAYS on, and the minimum is held at the readability
/// floor. The minimum is the size that actually ships, because autosize shrinks a line that
/// does not fit down to exactly it - a low minimum turns "too long" into "unreadable in
/// release". A line that will not fit at the floor gets a hand-placed break instead. This
/// holds for counters and gauges too: predictable layout is worth more than the handful of
/// frames an always-on autosize costs.
///
/// Nothing here reads fontMaterial. On a label whose first frame has not run that THROWS
/// rather than returning null, and it is not needed: the shared material carries a soil
/// brown outline and every text colour in this project is light, so each one reads against
/// it without an instance of its own.
///
/// Every string the game shows is ASCII. The generated atlas carries nothing else, so a
/// typographic arrow, a chevron or a middle dot would arrive as an empty box.
/// </summary>
public static class BfdText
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
        label.fontSizeMin = BfdConfig.FontMin;
        label.fontSizeMax = Mathf.Max(BfdConfig.FontMin, size);
        label.fontSize = Mathf.Max(BfdConfig.FontMin, size);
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
        return first + BfdConfig.Br + second;
    }

    /// <summary>Parts of one line, joined by the single separator this app uses.</summary>
    public static string Join(string first, string second)
    {
        return first + BfdConfig.Sep + second;
    }

    public static string Number(int value)
    {
        return value.ToString();
    }

    /// <summary>A count against a total, the way every gauge and track says it.</summary>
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

    public static string Stage(int index)
    {
        return "STAGE " + index.ToString();
    }

    public static string Turn(int turn, int limit)
    {
        return "TURN " + OutOf(turn, limit);
    }

    public static string WaterLine(int left, int total)
    {
        return "WATER " + OutOf(left, total);
    }

    public static string PourLine(int left, int total)
    {
        return "POURS " + OutOf(left, total);
    }

    public static string DepthLine(int depth)
    {
        return "DEPTH " + depth.ToString();
    }

    /// <summary>The depth read-out in pips, which is the colour-blind-safe form of the same
    /// figure: full marks for the water that is there, empty ones for the room left.</summary>
    public static string Pips(int depth)
    {
        string marks = "";
        for (int i = 0; i < BfdConfig.MaxDepth; i++)
        {
            if (i < depth)
            {
                marks = marks + "*";
                continue;
            }

            marks = marks + ".";
        }

        return marks;
    }

    public static string DriftLine(int drift)
    {
        return "DRIFT RESERVE " + OutOf(drift, BfdConfig.DriftCap);
    }

    public static string RainCallLine(int drift)
    {
        if (drift >= BfdConfig.DriftCap)
        {
            return BfdConfig.RainCall;
        }

        return BfdConfig.RainCall + BfdConfig.Br + OutOf(drift, BfdConfig.DriftCap);
    }

    public static string HerdLine(int arrived, int total)
    {
        return "HERD " + OutOf(arrived, total);
    }

    public static string SavedLine(int saved)
    {
        return "WATER SAVED " + saved.ToString();
    }

    public static string GateWord(int gate)
    {
        if (gate == BfdConfig.GateOpen)
        {
            return "OPEN";
        }

        if (gate == BfdConfig.GateSilted)
        {
            return "SILTED";
        }

        return "SHUT";
    }

    /// <summary>The badge on a herd token when more than one group shares a basin.</summary>
    public static string Badge(int count)
    {
        return "x" + count.ToString();
    }
}
