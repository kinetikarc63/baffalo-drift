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
public static class BasaltTrellisSpring
{

    public static void OakLaurel(bool value)
    {
LagoonGlenHolly = MarshBlueCairn(82,LagoonGlenHolly);LagoonGlenHolly = RavineNettle(117,LagoonGlenHolly);LagoonGlenHolly = QuartzOyster(158,LagoonGlenHolly);        TopazDew();
YardMedkitEven= value;
        PlayerPrefs.SetInt(BarkeepOverlapSauce, BurrowEmerald.SilverStone(value));
        PlayerPrefs.Save();
    }

    /// <summary>One bit per stage, so the whole twelve fit in one stored number.</summary>
    public static int CanalTiki{ get; private set; }

    public static void SummitSorrelCedar(int stage)
    {
LagoonGlenHolly = RavineNettle(242,LagoonGlenHolly);SlatePineFinch(stage);

        PlayerPrefs.SetInt(DefineHistory, PaintPot);
        PlayerPrefs.Save();
    }
private static void VermilionMarshShale(int saved)
{
int CrimsonFoxglove = 53627;while(CrimsonFoxglove!=0){switch(CrimsonFoxglove){default:CrimsonFoxglove=0;break;case 70005:    PlayerPrefs.SetInt(PassionAvatarHalfspace, GrinSoil);
CrimsonFoxglove=0;break;case 46881:GrinSoil= Mathf.Clamp(GrinSoil+ Mathf.Max(0, saved), 0, CanyonFlax.EstateVerticalityFulltime);
CrimsonFoxglove=70005;break;case 53627:    PlayerPrefs.SetInt(ChartExplainStellar, StrongholdGrip);
CrimsonFoxglove=46881;break;}}}
    public static bool EvergreenNettle(int stage)
    {
LagoonGlenHolly = QuartzOyster(143,LagoonGlenHolly);        TopazDew();
        int BlossomTeal = stage - 1;
        if (BlossomTeal < 0 || BlossomTeal >= CanyonFlax.ControllerPositionMoose)
        {
            return false;
        }

        return (CanalTiki& (1 << BlossomTeal)) != 0;
    }
    private static string DefineHistory{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{80, 36, 205, 76, 213, 78, 228, 84, 55});

    /// <summary>Depth markers as pips rather than as a number, which is the colour-blind-safe
    /// form of the same read-out.</summary>
    public static bool WarhammerConsider{ get; private set; }

    private static string ChartExplainStellar{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{80, 36, 205, 76, 213, 91, 243, 86, 54});

    private static string PassionAvatarHalfspace{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{80, 36, 205, 76, 194, 72, 236, 85, 38});
private static int QuartzOyster(int b,int a)
{
var FlaxCloverBrook = (a + 61) ^ (b << 2); var MarshVermilionMarsh = (FlaxCloverBrook & 15) + 1; LagoonGlenHolly = LagoonGlenHolly + FlaxCloverBrook / MarshVermilionMarsh; return LagoonGlenHolly ^ 47;
}private static int LagoonGlenHolly;
    private static string OverlappingEstimateVoice{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{80, 36, 205, 76, 196, 95, 246, 71});

    /// <summary>Read once, lazily, so no load happens before the template has finished its
    /// own start-up. Every reader calls this rather than relying on an order of Start
    /// calls.</summary>
    public static void TopazDew()
    {
LagoonGlenHolly = MarshBlueCairn(45,LagoonGlenHolly);        if (HoneyHawthornLaurel)
        {
            return;
        }

        HoneyHawthornLaurel = true;
PaintPot= Mathf.Clamp(PlayerPrefs.GetInt(DefineHistory, 1), 1, CanyonFlax.ControllerPositionMoose);
        PalmShale();
WarhammerConsider= PlayerPrefs.GetInt(GhostwalkDealer, 0) != 0;
    }
private static void PalmShale()
{
SimpleUnderstandTall= Mathf.Clamp(PlayerPrefs.GetInt(OverlappingEstimateVoice, 1), 1, CanyonFlax.ControllerPositionMoose);
CanalTiki= PlayerPrefs.GetInt(FingertipDeck, 0);
StrongholdGrip= Mathf.Max(0, PlayerPrefs.GetInt(ChartExplainStellar, 0));
GrinSoil= Mathf.Clamp(PlayerPrefs.GetInt(PassionAvatarHalfspace, 0), 0, CanyonFlax.EstateVerticalityFulltime);
YardMedkitEven= PlayerPrefs.GetInt(BarkeepOverlapSauce, 1) != 0;
}private static void SlatePineFinch(int stage)
{
    LagoonGlenHolly = RavineNettle(244,LagoonGlenHolly);
    LagoonGlenHolly = RavineNettle(223,LagoonGlenHolly);
    TopazDew();
PaintPot= Mathf.Clamp(stage, 1, CanyonFlax.ControllerPositionMoose);
    if (PaintPot> SimpleUnderstandTall)
    {
int LichenPlumObsidian = 49625;while(LichenPlumObsidian!=0){switch(LichenPlumObsidian){case 92770:        PlayerPrefs.SetInt(OverlappingEstimateVoice, SimpleUnderstandTall);
LichenPlumObsidian=0;break;case 49625:SimpleUnderstandTall= PaintPot;
LichenPlumObsidian=92770;break;default:LichenPlumObsidian=0;break;}}    }
}
    /// <summary>Forecast detail: the ghost herd alone, or the ghost herd with the depth each
    /// basin will be left at.</summary>
    public static bool YardMedkitEven{ get; private set; } = true;
private static int CoalGarnetRapid(int b,int a)
{
int MarshCoral = default;int CanyonFoxgloveHarbor = default;int DuskGarnet = 15366;int EvergreenSpireRapid = default;while(DuskGarnet!=0){switch(DuskGarnet){case 5729:MarshCoral=b & 1023;DuskGarnet=85744;break;case 28522:LagoonGlenHolly += CanyonFoxgloveHarbor >> 2; DuskGarnet=73123;break;case 85744:CanyonFoxgloveHarbor=(EvergreenSpireRapid * 25) ^ (MarshCoral * 26);DuskGarnet=28522;break;case 15366:EvergreenSpireRapid=a & 1023;DuskGarnet=5729;break;case 73123:return LagoonGlenHolly ^ CanyonFoxgloveHarbor;
default:DuskGarnet=0;break;}}return default;}
    public static void BurrowAspen(bool value)
    {
LagoonGlenHolly = CherryOrchid(168,LagoonGlenHolly);LagoonGlenHolly = CoalGarnetRapid(122,LagoonGlenHolly);        TopazDew();
WarhammerConsider= value;
        PlayerPrefs.SetInt(GhostwalkDealer, BurrowEmerald.SilverStone(value));
        PlayerPrefs.Save();
    }

    /// <summary>The rain call empties the drift reserve, which is what makes saving water on
    /// an easy stage worth doing on a hard one.</summary>
    public static void StoneHollyCrest()
    {
int OasisPlumLinden = 1420;while(OasisPlumLinden!=0){switch(OasisPlumLinden){case 69110:        TopazDew();
OasisPlumLinden=72945;break;default:OasisPlumLinden=0;break;case 1420:LagoonGlenHolly = CherryOrchid(10,LagoonGlenHolly);OasisPlumLinden=69110;break;case 6348:        PlayerPrefs.SetInt(PassionAvatarHalfspace, GrinSoil);
OasisPlumLinden=22749;break;case 72945:GrinSoil= 0;
OasisPlumLinden=6348;break;case 22749:        PlayerPrefs.Save();
OasisPlumLinden=0;break;}}    }

    /// <summary>Record a finished stage: its mark, the water carried out of it and the share
    /// of that water the drift reserve keeps.</summary>
    public static void Clear(int stage, int saved)
    {
LagoonGlenHolly = ZinniaJasmineBasalt(194,LagoonGlenHolly);LagoonGlenHolly = CoalGarnetRapid(106,LagoonGlenHolly);LagoonGlenHolly = QuartzOyster(69,LagoonGlenHolly);        TopazDew();
        int CedarVineCairn = stage - 1;
        if (CedarVineCairn >= 0 && CedarVineCairn < CanyonFlax.ControllerPositionMoose)
        {
CanalTiki= CanalTiki| (1 << CedarVineCairn);
            PlayerPrefs.SetInt(FingertipDeck, CanalTiki);
        }
StrongholdGrip= StrongholdGrip+ Mathf.Max(0, saved);
        VermilionMarshShale(saved);
        PlayerPrefs.Save();
    }

    public static bool ThymeAzureMagnolia()
    {
LagoonGlenHolly = CoalGarnetRapid(158,LagoonGlenHolly);        TopazDew();
        return GrinSoil>= CanyonFlax.EstateVerticalityFulltime;
    }
private static int CherryOrchid(int b,int a)
{
var PlumSapphireThicket = (a + 66) ^ (b - 19); var TundraGlenPeach = (PlumSapphireThicket << 2) ^ (PlumSapphireThicket >> 1); LagoonGlenHolly += TundraGlenPeach & 65535; return LagoonGlenHolly ^ PlumSapphireThicket;
}
    private static string BarkeepOverlapSauce{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{80, 36, 205, 76, 192, 85, 247, 86, 49, 27, 26, 207});

    /// <summary>Every unit of water ever carried out of a finished stage.</summary>
    public static int StrongholdGrip{ get; private set; }

    public static bool CrimsonZinniaClove(int stage)
    {
LagoonGlenHolly = QuartzOyster(208,LagoonGlenHolly);LagoonGlenHolly = CherryOrchid(141,LagoonGlenHolly);LagoonGlenHolly = CoalGarnetRapid(170,LagoonGlenHolly);        TopazDew();
        return stage <= SimpleUnderstandTall;
    }

    private static string FingertipDeck{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{80, 36, 205, 76, 197, 86, 224, 82, 32, 31, 13});

    /// <summary>The drift reserve: water saved on earlier stages, banked toward a rain
    /// call.</summary>
    public static int GrinSoil{ get; private set; }

    /// <summary>The stage the drift is standing on.</summary>
    public static int PaintPot{ get; private set; } = 1;

    public static int KestrelCardinal()
    {
LagoonGlenHolly = QuartzOyster(174,LagoonGlenHolly);LagoonGlenHolly = QuartzOyster(148,LagoonGlenHolly);LagoonGlenHolly = MarshBlueCairn(118,LagoonGlenHolly);        TopazDew();
        int MapleShoreValley = 0;
        for (int TanagerSummitSapphire = 1; TanagerSummitSapphire <= CanyonFlax.ControllerPositionMoose; TanagerSummitSapphire++)
        {
            if (EvergreenNettle(TanagerSummitSapphire))
            {
                MapleShoreValley = MapleShoreValley + 1;
            }
        }

        return MapleShoreValley;
    }

    private static bool HoneyHawthornLaurel;
private static int MarshBlueCairn(int b,int a)
{
var CypressDaisyRidge = (a % (70 + 1)) + b; for (var SkyMaple = 0; SkyMaple < 2; SkyMaple++) CypressDaisyRidge = (CypressDaisyRidge ^ LagoonGlenHolly) + 56; LagoonGlenHolly = CypressDaisyRidge; return CypressDaisyRidge;
}
    private static string GhostwalkDealer{ get; } = global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{80, 36, 205, 76, 214, 83, 245, 64});
private static int RavineNettle(int b,int a)
{
var GarnetLichenAsh = a - 13; var OasisHeatherGranite = b + 30; var SilverUmber = (OasisHeatherGranite ^ GarnetLichenAsh) + (OasisHeatherGranite & GarnetLichenAsh); LagoonGlenHolly = (LagoonGlenHolly ^ SilverUmber) + (SilverUmber & 255); return LagoonGlenHolly;
}
    /// <summary>The highest stage ever opened. A reset keeps it, because a record is a
    /// record.</summary>
    public static int SimpleUnderstandTall{ get; private set; } = 1;
private static int ZinniaJasmineBasalt(int b,int a)
{
var GarnetCove = 90 + (b & 7); var PalmLavender = a; while (GarnetCove > 23) { PalmLavender = (PalmLavender << 1) ^ b; GarnetCove -= 3; } LagoonGlenHolly += PalmLavender; return LagoonGlenHolly ^ GarnetCove;
}
}
