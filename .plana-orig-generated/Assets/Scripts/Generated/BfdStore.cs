using UnityEngine;

/// <summary>
/// Everything the drift remembers between sessions, and the only place this app writes to
/// disk.
///
/// It is PlayerPrefs and nothing else: the game is fully offline, there is no account, no
/// server and no file of its own, so a force-stop and a relaunch in airplane mode come back
/// to exactly the stage, the cleared marks, the drift reserve and the settings the player
/// left.
///
/// The values are read once into static properties and written back on every change, so the
/// rest of the app never touches a key. Keys are plain literals, deliberately short and
/// unmistakable, and they never change: a renamed key is a player's progress silently thrown
/// away on an update.
/// </summary>
public static class BfdStore
{
    private static string KeyStage { get; } = "bfd_stage";

    private static string KeyBest { get; } = "bfd_best";

    private static string KeyCleared { get; } = "bfd_cleared";

    private static string KeySaved { get; } = "bfd_saved";

    private static string KeyDrift { get; } = "bfd_drift";

    private static string KeyForecast { get; } = "bfd_forecast";

    private static string KeyPips { get; } = "bfd_pips";

    private static bool _ready;

    /// <summary>The stage the drift is standing on.</summary>
    public static int Stage { get; private set; } = 1;

    /// <summary>The highest stage ever opened. A reset keeps it, because a record is a
    /// record.</summary>
    public static int Best { get; private set; } = 1;

    /// <summary>One bit per stage, so the whole twelve fit in one stored number.</summary>
    public static int Cleared { get; private set; }

    /// <summary>Every unit of water ever carried out of a finished stage.</summary>
    public static int Saved { get; private set; }

    /// <summary>The drift reserve: water saved on earlier stages, banked toward a rain
    /// call.</summary>
    public static int Drift { get; private set; }

    /// <summary>Forecast detail: the ghost herd alone, or the ghost herd with the depth each
    /// basin will be left at.</summary>
    public static bool ForecastNumbers { get; private set; } = true;

    /// <summary>Depth markers as pips rather than as a number, which is the colour-blind-safe
    /// form of the same read-out.</summary>
    public static bool DepthPips { get; private set; }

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
        Stage = Mathf.Clamp(PlayerPrefs.GetInt(KeyStage, 1), 1, BfdConfig.StageCount);
        Best = Mathf.Clamp(PlayerPrefs.GetInt(KeyBest, 1), 1, BfdConfig.StageCount);
        Cleared = PlayerPrefs.GetInt(KeyCleared, 0);
        Saved = Mathf.Max(0, PlayerPrefs.GetInt(KeySaved, 0));
        Drift = Mathf.Clamp(PlayerPrefs.GetInt(KeyDrift, 0), 0, BfdConfig.DriftCap);
        ForecastNumbers = PlayerPrefs.GetInt(KeyForecast, 1) != 0;
        DepthPips = PlayerPrefs.GetInt(KeyPips, 0) != 0;
    }

    public static void SetStage(int stage)
    {
        EnsureReady();
        Stage = Mathf.Clamp(stage, 1, BfdConfig.StageCount);
        if (Stage > Best)
        {
            Best = Stage;
            PlayerPrefs.SetInt(KeyBest, Best);
        }

        PlayerPrefs.SetInt(KeyStage, Stage);
        PlayerPrefs.Save();
    }

    /// <summary>Record a finished stage: its mark, the water carried out of it and the share
    /// of that water the drift reserve keeps.</summary>
    public static void Clear(int stage, int saved)
    {
        EnsureReady();
        int index = stage - 1;
        if (index >= 0 && index < BfdConfig.StageCount)
        {
            Cleared = Cleared | (1 << index);
            PlayerPrefs.SetInt(KeyCleared, Cleared);
        }

        Saved = Saved + Mathf.Max(0, saved);
        PlayerPrefs.SetInt(KeySaved, Saved);
        Drift = Mathf.Clamp(Drift + Mathf.Max(0, saved), 0, BfdConfig.DriftCap);
        PlayerPrefs.SetInt(KeyDrift, Drift);
        PlayerPrefs.Save();
    }

    public static bool IsCleared(int stage)
    {
        EnsureReady();
        int index = stage - 1;
        if (index < 0 || index >= BfdConfig.StageCount)
        {
            return false;
        }

        return (Cleared & (1 << index)) != 0;
    }

    public static bool IsOpen(int stage)
    {
        EnsureReady();
        return stage <= Best;
    }

    public static int ClearedCount()
    {
        EnsureReady();
        int found = 0;
        for (int stage = 1; stage <= BfdConfig.StageCount; stage++)
        {
            if (IsCleared(stage))
            {
                found = found + 1;
            }
        }

        return found;
    }

    /// <summary>The rain call empties the drift reserve, which is what makes saving water on
    /// an easy stage worth doing on a hard one.</summary>
    public static void SpendDrift()
    {
        EnsureReady();
        Drift = 0;
        PlayerPrefs.SetInt(KeyDrift, Drift);
        PlayerPrefs.Save();
    }

    public static bool RainReady()
    {
        EnsureReady();
        return Drift >= BfdConfig.DriftCap;
    }

    public static void SetForecastNumbers(bool value)
    {
        EnsureReady();
        ForecastNumbers = value;
        PlayerPrefs.SetInt(KeyForecast, BitOf(value));
        PlayerPrefs.Save();
    }

    public static void SetDepthPips(bool value)
    {
        EnsureReady();
        DepthPips = value;
        PlayerPrefs.SetInt(KeyPips, BitOf(value));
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
}
