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
public static class VineMint
{

    /// <summary>The depth read-out in pips, which is the colour-blind-safe form of the same
    /// figure: full marks for the water that is there, empty ones for the room left.</summary>
    public static string PeachTundraBasalt(int depth)
    {
int CobaltDewOasis = 76052;string PeridotEmber = default;while(CobaltDewOasis!=0){switch(CobaltDewOasis){case 24866:
        return PeridotEmber;
default:CobaltDewOasis=0;break;case 66674:        for (int BarkSunsetOnyx = 0; BarkSunsetOnyx < CanyonFlax.BarrelBeatStable; BarkSunsetOnyx++)
        {
            if (BarkSunsetOnyx < depth)
            {
                PeridotEmber = PeridotEmber + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{24});
                continue;
            }

            PeridotEmber = PeridotEmber + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{28});
        }
CobaltDewOasis=24866;break;case 17066:PeridotEmber="";CobaltDewOasis=66674;break;case 76052:VioletRapid = SaltSapphireSeaside(117,VioletRapid);CobaltDewOasis=17066;break;}}return default;    }

    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string KestrelGraniteLavender(string first, string second)
    {
int MallowAsh = 49021;while(MallowAsh!=0){switch(MallowAsh){case 29639:        return first + CanyonFlax.ManaAmbient+ second;
case 49021:VioletRapid = EbonyFirIris(136,VioletRapid);MallowAsh=29639;break;default:MallowAsh=0;break;}}return default;    }

    /// <summary>The badge on a herd token when more than one group shares a basin.</summary>
    public static string LichenClay(int count)
    {
VioletRapid = FoxgloveJasmine(157,VioletRapid);        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{74}) + count.ToString();
    }

    /// <summary>Parts of one line, joined by the single separator this app uses.</summary>
    public static string Join(string first, string second)
    {
int SnowLilacVermilion = 73574;while(SnowLilacVermilion!=0){switch(SnowLilacVermilion){case 73574:VioletRapid = FoxgloveJasmine(103,VioletRapid);SnowLilacVermilion=27313;break;case 27313:        return first + CanyonFlax.OvertimeWildcardWraith+ second;
default:SnowLilacVermilion=0;break;}}return default;    }
private static int SaltSapphireSeaside(int b,int a)
{
int WavyBellBramble = default;int LaurelBellSunset = 24473;int RavineFlaxHickory = default;while(LaurelBellSunset!=0){switch(LaurelBellSunset){case 66368:VioletRapid = WavyBellBramble + RavineFlaxHickory; LaurelBellSunset=42173;break;default:LaurelBellSunset=0;break;case 42173:return VioletRapid;
case 67194:WavyBellBramble=RavineFlaxHickory ^ (VioletRapid >> 1);LaurelBellSunset=66368;break;case 24473:RavineFlaxHickory=(a & 30) ^ (b | 57);LaurelBellSunset=67194;break;}}return default;}
    public static void MintEvergreenCypress(TextMeshProUGUI label, Color colour)
    {
VioletRapid = SprucePeach(220,VioletRapid);VioletRapid = SaltSapphireSeaside(86,VioletRapid);        if (label == null)
        {
            return;
        }

        label.color = colour;
    }
private static int FoxgloveJasmine(int b,int a)
{
var CharcoalPrairieBoulder = a ^ b ^ 73; for (var SapphireQuartz = 1; SapphireQuartz <= 3; SapphireQuartz++) CharcoalPrairieBoulder += (CharcoalPrairieBoulder % (SapphireQuartz + 22)) ^ VioletRapid; VioletRapid = CharcoalPrairieBoulder; return CharcoalPrairieBoulder;
}private static int EbonyFirIris(int b,int a)
{
var SavannaFirJay = a & 1023; var FlaxHolly = b & 1023; var MagnoliaEmerald = (SavannaFirJay * 44) ^ (FlaxHolly * 44); VioletRapid += MagnoliaEmerald >> 2; return VioletRapid ^ MagnoliaEmerald;
}
    public static string ForestCedar(int drift)
    {
VioletRapid = SprucePeach(43,VioletRapid);VioletRapid = FoxgloveJasmine(205,VioletRapid);        if (drift >= CanyonFlax.EstateVerticalityFulltime)
        {
            return CanyonFlax.OccurFix;
        }

        return CanyonFlax.OccurFix+ CanyonFlax.ManaAmbient+ ThymeLichen(drift, CanyonFlax.EstateVerticalityFulltime);
    }

    public static string DuneSpire(int left, int total)
    {
VioletRapid = FoxgloveJasmine(198,VioletRapid);VioletRapid = SaltSapphireSeaside(108,VioletRapid);        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{101, 3, 253, 86, 244, 26}) + ThymeLichen(left, total);
    }

    public static string BirchOyster(int saved)
    {
int VellumTanager = 24712;while(VellumTanager!=0){switch(VellumTanager){case 37638:        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{101, 3, 253, 86, 244, 26, 214, 114, 4, 63, 45, 155}) + saved.ToString();
case 38399:VioletRapid = SprucePeach(76,VioletRapid);VellumTanager=37638;break;default:VellumTanager=0;break;case 24712:VioletRapid = FoxgloveJasmine(200,VioletRapid);VellumTanager=38399;break;}}return default;    }

    public static string SorrelSpruceOrchard(int drift)
    {
VioletRapid = FoxgloveJasmine(65,VioletRapid);VioletRapid = SprucePeach(91,VioletRapid);        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{118, 16, 224, 85, 242, 26, 215, 118, 1, 63, 59, 237, 211, 146}) + ThymeLichen(drift, CanyonFlax.EstateVerticalityFulltime);
    }
private static void CoveLagoonPine(global::TMPro.TextMeshProUGUI label,global::UnityEngine.Color colour,float size)
{
    label.fontSizeMax = Mathf.Max(CanyonFlax.AstrolabeDeepFoyer, size);
    label.fontSize = Mathf.Max(CanyonFlax.AstrolabeDeepFoyer, size);
    label.color = colour;
    label.alignment = TextAlignmentOptions.Center;
    label.raycastTarget = false;
}    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
VioletRapid = SprucePeach(83,VioletRapid);VioletRapid = EbonyFirIris(185,VioletRapid);        if (label == null)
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
        label.fontSizeMin = CanyonFlax.AstrolabeDeepFoyer;
        CoveLagoonPine(label,colour,size);
        label.richText = false;
    }

    public static string BarkBlossom(bool on)
    {
int SilverDawn = 29562;while(SilverDawn!=0){switch(SilverDawn){case 8961:
        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{125, 4, 239});
case 43865:VioletRapid = SprucePeach(230,VioletRapid);SilverDawn=95054;break;case 45541:        if (on)
        {
            return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{125, 12});
        }
SilverDawn=8961;break;default:SilverDawn=0;break;case 29562:VioletRapid = FoxgloveJasmine(130,VioletRapid);SilverDawn=43865;break;case 95054:VioletRapid = SprucePeach(115,VioletRapid);SilverDawn=45541;break;}}return default;    }
private static int SprucePeach(int b,int a)
{
var MapleCanyonSnow = a + 47; var CairnIris = b - 22; if (MapleCanyonSnow > CairnIris) VioletRapid += MapleCanyonSnow - CairnIris; else VioletRapid ^= CairnIris - MapleCanyonSnow; return VioletRapid;
}
    public static string SkyPlum(int depth)
    {
int MossEbonyMagnolia = 87041;while(MossEbonyMagnolia!=0){switch(MossEbonyMagnolia){default:MossEbonyMagnolia=0;break;case 2229:        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{118, 7, 249, 71, 238, 26}) + depth.ToString();
case 87041:VioletRapid = EbonyFirIris(84,VioletRapid);MossEbonyMagnolia=2229;break;}}return default;    }

    public static void ButterPineTwilight(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
VioletRapid = FoxgloveJasmine(22,VioletRapid);VioletRapid = SaltSapphireSeaside(70,VioletRapid);VioletRapid = EbonyFirIris(82,VioletRapid);        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }

    public static string VellumJay(int turn, int limit)
    {
VioletRapid = EbonyFirIris(29,VioletRapid);VioletRapid = FoxgloveJasmine(88,VioletRapid);        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 23, 251, 93, 134}) + ThymeLichen(turn, limit);
    }

    public static string MagnoliaThymeLavender(int index)
    {
int HawthornBarkGlade = 62888;while(HawthornBarkGlade!=0){switch(HawthornBarkGlade){case 16727:        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 22, 232, 84, 227, 26}) + index.ToString();
case 62888:VioletRapid = SaltSapphireSeaside(106,VioletRapid);HawthornBarkGlade=19000;break;default:HawthornBarkGlade=0;break;case 19000:VioletRapid = SprucePeach(189,VioletRapid);HawthornBarkGlade=16727;break;}}return default;    }

    /// <summary>A count against a total, the way every gauge and track says it.</summary>
    public static string ThymeLichen(int value, int total)
    {
VioletRapid = EbonyFirIris(158,VioletRapid);        return value.ToString() + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{18, 109, 137}) + total.ToString();
    }

    public static string HickoryAutumnVine(int left, int total)
    {
VioletRapid = FoxgloveJasmine(225,VioletRapid);        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{98, 13, 252, 65, 245, 26}) + ThymeLichen(left, total);
    }

    public static string BurrowQuartz(int arrived, int total)
    {
VioletRapid = SaltSapphireSeaside(160,VioletRapid);        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 7, 251, 87, 134}) + ThymeLichen(arrived, total);
    }

    public static string BreezeSnowTrellis(int gate)
    {
VioletRapid = EbonyFirIris(197,VioletRapid);        if (gate == CanyonFlax.HenSayGenre)
        {
            return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{125, 18, 236, 93});
        }

        if (gate == CanyonFlax.ZeroAgreeCould)
        {
            return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 11, 229, 71, 227, 126});
        }

        return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 10, 252, 71});
    }

    public static string SnowOrchid(int value)
    {
VioletRapid = SaltSapphireSeaside(109,VioletRapid);        return value.ToString();
    }
private static int VioletRapid;
    public static void Set(TextMeshProUGUI label, string value)
    {
int ZinniaHickory = 95227;while(ZinniaHickory!=0){switch(ZinniaHickory){default:ZinniaHickory=0;break;case 95227:VioletRapid = SaltSapphireSeaside(223,VioletRapid);ZinniaHickory=3943;break;case 48416:
        label.text = value;
ZinniaHickory=0;break;case 3943:        if (label == null)
        {
            return;
        }
ZinniaHickory=48416;break;}}    }
}
