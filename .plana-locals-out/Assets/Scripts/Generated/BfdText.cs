using UnityEngine;
using TMPro;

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
public static class BootConstellation
{

    /// <summary>The depth read-out in pips, which is the colour-blind-safe form of the same
    /// figure: full marks for the water that is there, empty ones for the room left.</summary>
    public static string Pips(int depth)
    {
int CobaltDewOasis = 76052;string PeridotEmber = default;while(CobaltDewOasis!=0){switch(CobaltDewOasis){case 24866:
        return PeridotEmber;
default:CobaltDewOasis=0;break;case 66674:        for (int BarkSunsetOnyx = 0; BarkSunsetOnyx < EraCruelOnly.BarrelBeatStable; BarkSunsetOnyx++)
        {
            if (BarkSunsetOnyx < depth)
            {
                PeridotEmber = PeridotEmber + global::FactorSilence.DcxP(new byte[]{24});
                continue;
            }

            PeridotEmber = PeridotEmber + global::FactorSilence.DcxP(new byte[]{28});
        }
CobaltDewOasis=24866;break;case 17066:PeridotEmber="";CobaltDewOasis=66674;break;case 76052:VioletRapid = UmberFern(117,VioletRapid);CobaltDewOasis=17066;break;}}return default;    }

    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string Lines(string first, string second)
    {
int MallowAsh = 49021;while(MallowAsh!=0){switch(MallowAsh){case 29639:        return first + EraCruelOnly.ManaAmbient+ second;
case 49021:VioletRapid = LumenDuneGlen(136,VioletRapid);MallowAsh=29639;break;default:MallowAsh=0;break;}}return default;    }

    /// <summary>The badge on a herd token when more than one group shares a basin.</summary>
    public static string Badge(int count)
    {
VioletRapid = YarnRiverBirch(157,VioletRapid);        return global::FactorSilence.DcxP(new byte[]{74}) + count.ToString();
    }

    /// <summary>Parts of one line, joined by the single separator this app uses.</summary>
    public static string Join(string first, string second)
    {
int SnowLilacVermilion = 73574;while(SnowLilacVermilion!=0){switch(SnowLilacVermilion){case 73574:VioletRapid = YarnRiverBirch(103,VioletRapid);SnowLilacVermilion=27313;break;case 27313:        return first + EraCruelOnly.OvertimeWildcardWraith+ second;
default:SnowLilacVermilion=0;break;}}return default;    }
private static int UmberFern(int b,int a)
{
int WavyBellBramble = default;int LaurelBellSunset = 24473;int RavineFlaxHickory = default;while(LaurelBellSunset!=0){switch(LaurelBellSunset){case 66368:VioletRapid = WavyBellBramble + RavineFlaxHickory; LaurelBellSunset=42173;break;default:LaurelBellSunset=0;break;case 42173:return VioletRapid;
case 67194:WavyBellBramble=RavineFlaxHickory ^ (VioletRapid >> 1);LaurelBellSunset=66368;break;case 24473:RavineFlaxHickory=(a & 30) ^ (b | 57);LaurelBellSunset=67194;break;}}return default;}
    public static void Tint(TextMeshProUGUI label, Color colour)
    {
VioletRapid = HazeMica(220,VioletRapid);VioletRapid = UmberFern(86,VioletRapid);        if (label == null)
        {
            return;
        }

        label.color = colour;
    }
private static int YarnRiverBirch(int b,int a)
{
var CharcoalPrairieBoulder = a ^ b ^ 73; for (var SapphireQuartz = 1; SapphireQuartz <= 3; SapphireQuartz++) CharcoalPrairieBoulder += (CharcoalPrairieBoulder % (SapphireQuartz + 22)) ^ VioletRapid; VioletRapid = CharcoalPrairieBoulder; return CharcoalPrairieBoulder;
}private static int LumenDuneGlen(int b,int a)
{
var SavannaFirJay = a & 1023; var FlaxHolly = b & 1023; var MagnoliaEmerald = (SavannaFirJay * 44) ^ (FlaxHolly * 44); VioletRapid += MagnoliaEmerald >> 2; return VioletRapid ^ MagnoliaEmerald;
}
    public static string RainCallLine(int drift)
    {
VioletRapid = HazeMica(43,VioletRapid);VioletRapid = YarnRiverBirch(205,VioletRapid);        if (drift >= EraCruelOnly.EstateVerticalityFulltime)
        {
            return EraCruelOnly.OccurFix;
        }

        return EraCruelOnly.OccurFix+ EraCruelOnly.ManaAmbient+ OutOf(drift, EraCruelOnly.EstateVerticalityFulltime);
    }

    public static string WaterLine(int left, int total)
    {
VioletRapid = YarnRiverBirch(198,VioletRapid);VioletRapid = UmberFern(108,VioletRapid);        return global::FactorSilence.DcxP(new byte[]{101, 3, 253, 86, 244, 26}) + OutOf(left, total);
    }

    public static string SavedLine(int saved)
    {
int VellumTanager = 24712;while(VellumTanager!=0){switch(VellumTanager){case 37638:        return global::FactorSilence.DcxP(new byte[]{101, 3, 253, 86, 244, 26, 214, 114, 4, 63, 45, 155}) + saved.ToString();
case 38399:VioletRapid = HazeMica(76,VioletRapid);VellumTanager=37638;break;default:VellumTanager=0;break;case 24712:VioletRapid = YarnRiverBirch(200,VioletRapid);VellumTanager=38399;break;}}return default;    }

    public static string DriftLine(int drift)
    {
VioletRapid = YarnRiverBirch(65,VioletRapid);VioletRapid = HazeMica(91,VioletRapid);        return global::FactorSilence.DcxP(new byte[]{118, 16, 224, 85, 242, 26, 215, 118, 1, 63, 59, 237, 211, 146}) + OutOf(drift, EraCruelOnly.EstateVerticalityFulltime);
    }
private static void _b1d408c8t2(global::TMPro.TextMeshProUGUI label,global::UnityEngine.Color colour,float size)
{
    label.fontSizeMax = Mathf.Max(EraCruelOnly.AstrolabeDeepFoyer, size);
    label.fontSize = Mathf.Max(EraCruelOnly.AstrolabeDeepFoyer, size);
    label.color = colour;
    label.alignment = TextAlignmentOptions.Center;
    label.raycastTarget = false;
}    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
VioletRapid = HazeMica(83,VioletRapid);VioletRapid = LumenDuneGlen(185,VioletRapid);        if (label == null)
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
        label.fontSizeMin = EraCruelOnly.AstrolabeDeepFoyer;
        _b1d408c8t2(label,colour,size);
        label.richText = false;
    }

    public static string Switch(bool on)
    {
int SilverDawn = 29562;while(SilverDawn!=0){switch(SilverDawn){case 8961:
        return global::FactorSilence.DcxP(new byte[]{125, 4, 239});
case 43865:VioletRapid = HazeMica(230,VioletRapid);SilverDawn=95054;break;case 45541:        if (on)
        {
            return global::FactorSilence.DcxP(new byte[]{125, 12});
        }
SilverDawn=8961;break;default:SilverDawn=0;break;case 29562:VioletRapid = YarnRiverBirch(130,VioletRapid);SilverDawn=43865;break;case 95054:VioletRapid = HazeMica(115,VioletRapid);SilverDawn=45541;break;}}return default;    }
private static int HazeMica(int b,int a)
{
var MapleCanyonSnow = a + 47; var CairnIris = b - 22; if (MapleCanyonSnow > CairnIris) VioletRapid += MapleCanyonSnow - CairnIris; else VioletRapid ^= CairnIris - MapleCanyonSnow; return VioletRapid;
}
    public static string DepthLine(int depth)
    {
int MossEbonyMagnolia = 87041;while(MossEbonyMagnolia!=0){switch(MossEbonyMagnolia){default:MossEbonyMagnolia=0;break;case 2229:        return global::FactorSilence.DcxP(new byte[]{118, 7, 249, 71, 238, 26}) + depth.ToString();
case 87041:VioletRapid = LumenDuneGlen(84,VioletRapid);MossEbonyMagnolia=2229;break;}}return default;    }

    public static void Align(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
VioletRapid = YarnRiverBirch(22,VioletRapid);VioletRapid = UmberFern(70,VioletRapid);VioletRapid = LumenDuneGlen(82,VioletRapid);        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }

    public static string Turn(int turn, int limit)
    {
VioletRapid = LumenDuneGlen(29,VioletRapid);VioletRapid = YarnRiverBirch(88,VioletRapid);        return global::FactorSilence.DcxP(new byte[]{102, 23, 251, 93, 134}) + OutOf(turn, limit);
    }

    public static string Stage(int index)
    {
int HawthornBarkGlade = 62888;while(HawthornBarkGlade!=0){switch(HawthornBarkGlade){case 16727:        return global::FactorSilence.DcxP(new byte[]{97, 22, 232, 84, 227, 26}) + index.ToString();
case 62888:VioletRapid = UmberFern(106,VioletRapid);HawthornBarkGlade=19000;break;default:HawthornBarkGlade=0;break;case 19000:VioletRapid = HazeMica(189,VioletRapid);HawthornBarkGlade=16727;break;}}return default;    }

    /// <summary>A count against a total, the way every gauge and track says it.</summary>
    public static string OutOf(int value, int total)
    {
VioletRapid = LumenDuneGlen(158,VioletRapid);        return value.ToString() + global::FactorSilence.DcxP(new byte[]{18, 109, 137}) + total.ToString();
    }

    public static string PourLine(int left, int total)
    {
VioletRapid = YarnRiverBirch(225,VioletRapid);        return global::FactorSilence.DcxP(new byte[]{98, 13, 252, 65, 245, 26}) + OutOf(left, total);
    }

    public static string HerdLine(int arrived, int total)
    {
VioletRapid = UmberFern(160,VioletRapid);        return global::FactorSilence.DcxP(new byte[]{122, 7, 251, 87, 134}) + OutOf(arrived, total);
    }

    public static string GateWord(int gate)
    {
VioletRapid = LumenDuneGlen(197,VioletRapid);        if (gate == EraCruelOnly.HenSayGenre)
        {
            return global::FactorSilence.DcxP(new byte[]{125, 18, 236, 93});
        }

        if (gate == EraCruelOnly.ZeroAgreeCould)
        {
            return global::FactorSilence.DcxP(new byte[]{97, 11, 229, 71, 227, 126});
        }

        return global::FactorSilence.DcxP(new byte[]{97, 10, 252, 71});
    }

    public static string Number(int value)
    {
VioletRapid = UmberFern(109,VioletRapid);        return value.ToString();
    }
private static int VioletRapid;
    public static void Set(TextMeshProUGUI label, string value)
    {
int ZinniaHickory = 95227;while(ZinniaHickory!=0){switch(ZinniaHickory){default:ZinniaHickory=0;break;case 95227:VioletRapid = UmberFern(223,VioletRapid);ZinniaHickory=3943;break;case 48416:
        label.text = value;
ZinniaHickory=0;break;case 3943:        if (label == null)
        {
            return;
        }
ZinniaHickory=48416;break;}}    }
}
