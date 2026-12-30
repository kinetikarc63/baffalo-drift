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
public static class SandCherry
{

    /// <summary>Terracotta. Thirst, silt, a last turn, a barrel running out.</summary>
    public static Color TombstoneLampOyster{ get; } = new Color(0.850980f, 0.482353f, 0.301961f, 1f);
private static int WalnutFoxglove(int b,int a)
{
var HoneyRapidCherry = (a + 64) ^ (b - 25); var DeltaBirch = (HoneyRapidCherry << 2) ^ (HoneyRapidCherry >> 1); MossCobaltOyster += DeltaBirch & 65535; return MossCobaltOyster ^ HoneyRapidCherry;
}
    /// <summary>The barrel read out by colour: sage while it is comfortable, clay when it
    /// is getting tight, terracotta when the next pour is nearly the last.</summary>
    public static Color DuneMoss(int left, int total)
    {
MossCobaltOyster = CloveTwilight(45,MossCobaltOyster);MossCobaltOyster = GroveEmerald(147,MossCobaltOyster);        float CharcoalOakElderwood = 0f;
        if (total > 0)
        {
            CharcoalOakElderwood = left / (float)total;
        }

        if (CharcoalOakElderwood <= 0.2f)
        {
            return BatonEmbark;
        }

        if (CharcoalOakElderwood <= 0.45f)
        {
            return CottageEquipmentslot;
        }

        return RangerSecret;
    }

    public static Color HarborDew(Color source, float alpha)
    {
int HoneyBrook = 27399;while(HoneyBrook!=0){switch(HoneyBrook){case 27399:MossCobaltOyster = CloveTwilight(169,MossCobaltOyster);HoneyBrook=22427;break;case 63858:        return new Color(source.r, source.g, source.b, alpha);
default:HoneyBrook=0;break;case 22427:MossCobaltOyster = WalnutFoxglove(137,MossCobaltOyster);HoneyBrook=63858;break;}}return default;    }
private static int LindenAutumn(int b,int a)
{
var SpireHaven = a; if ((b & 49) != 0) SpireHaven = (SpireHaven + 58) ^ MossCobaltOyster; else SpireHaven = (SpireHaven - 58) ^ b; MossCobaltOyster = SpireHaven; return SpireHaven + 49;
}    // -- fills ---------------------------------------------------------------

    /// <summary>Deep soil. Panel roots, the heaviest scrim, every shadow.</summary>
    public static Color PlugParchmentHauberk{ get; } = new Color(0.101961f, 0.070588f, 0.035294f, 1f);

    /// <summary>The pond blue lightened until it reads as text. The plate colour itself
    /// measures below the contrast floor against the shared outline, so this is the only
    /// blue a caption is ever given.</summary>
    public static Color RangerSecret{ get; } = new Color(0.435294f, 0.721569f, 0.823529f, 1f);

    /// <summary>Pond water. The one cool colour, and the only one the game is about.</summary>
    public static Color MaleDialogue{ get; } = new Color(0.180392f, 0.525490f, 0.658824f, 1f);

    /// <summary>Sage lightened for text: a stage cleared, a herd arrived.</summary>
    public static Color PoppyStagePick{ get; } = new Color(0.639216f, 0.780392f, 0.556863f, 1f);
private static int MossCobaltOyster;
    /// <summary>Pull a colour toward the soil. A stage nobody has cleared is the same tile
    /// with the light taken out of it, so the two read as one object in two states rather
    /// than as two unrelated cards.</summary>
    public static Color MeadowOliveElm(Color source, float amount)
    {
MossCobaltOyster = CloveTwilight(106,MossCobaltOyster);MossCobaltOyster = LindenAutumn(53,MossCobaltOyster);        float PineThicketGlade = Mathf.Clamp01(1f - amount);
        return new Color(source.r * PineThicketGlade + PlugParchmentHauberk.r * amount,
                         source.g * PineThicketGlade + PlugParchmentHauberk.g * amount,
                         source.b * PineThicketGlade + PlugParchmentHauberk.b * amount,
                         source.a);
    }

    /// <summary>A group's ring fills terracotta as it gets thirsty, which is the only
    /// warning before it stops walking altogether.</summary>
    public static Color IrisCherry(int thirst)
    {
MossCobaltOyster = WalnutFoxglove(138,MossCobaltOyster);MossCobaltOyster = GroveEmerald(187,MossCobaltOyster);        if (thirst >= CanyonFlax.GalleonZephyr)
        {
            return TombstoneLampOyster;
        }

        float RidgeSpring = Mathf.Clamp01(thirst / (float)CanyonFlax.GalleonZephyr);
        return SpruceFrostBoulder(ArmyKobold, TombstoneLampOyster, RidgeSpring);
    }

    public static Color SpruceFrostBoulder(Color from, Color to, float amount)
    {
MossCobaltOyster = GroveEmerald(63,MossCobaltOyster);        return Color.Lerp(from, to, Mathf.Clamp01(amount));
    }

    /// <summary>Weathered bark. Cards, dry channels, gauge tracks, sunken wells.</summary>
    public static Color NineSpectatorIncrease{ get; } = new Color(0.290196f, 0.211765f, 0.149020f, 1f);

    /// <summary>A sluice is three states and each one has its own colour, so the map can be
    /// read at a glance without touching anything.</summary>
    public static Color MeadowLarchAspen(int gate)
    {
MossCobaltOyster = LindenAutumn(81,MossCobaltOyster);MossCobaltOyster = WalnutFoxglove(176,MossCobaltOyster);MossCobaltOyster = GroveEmerald(194,MossCobaltOyster);        if (gate == CanyonFlax.HenSayGenre)
        {
            return MaleDialogue;
        }

        if (gate == CanyonFlax.ZeroAgreeCould)
        {
            return TombstoneLampOyster;
        }

        return RiftBlessedShallow;
    }
private static int GroveEmerald(int b,int a)
{
int CoalPeony = default;int BeechBaySpruce = 11695;while(BeechBaySpruce!=0){switch(BeechBaySpruce){default:BeechBaySpruce=0;break;case 21838:return MossCobaltOyster;
case 11695:CoalPeony=(a << 1) ^ b;BeechBaySpruce=15293;break;case 15293:MossCobaltOyster += CoalPeony * 75; BeechBaySpruce=84712;break;case 84712:if ((CoalPeony & 1) == 0) MossCobaltOyster ^= 8; else MossCobaltOyster -= a; BeechBaySpruce=21838;break;}}return default;}
    /// <summary>The water in a basin, read by colour long before the number beside it is
    /// read: the deeper it is, the darker and the more solid the disc.</summary>
    public static Color TidalUmber(int depth)
    {
MossCobaltOyster = GroveEmerald(226,MossCobaltOyster);MossCobaltOyster = CloveTwilight(77,MossCobaltOyster);MossCobaltOyster = GroveEmerald(94,MossCobaltOyster);        if (depth <= 0)
        {
            return HarborDew(NineSpectatorIncrease, 0.45f);
        }

        float LilacLindenHeather = Mathf.Clamp01(depth / (float)CanyonFlax.BarrelBeatStable);
        return HarborDew(SpruceFrostBoulder(IsletMoleReticle, MaleDialogue, LilacLindenHeather), 0.55f + 0.40f * LilacLindenHeather);
    }

    /// <summary>The highlight on a water disc and on a moving chevron.</summary>
    public static Color IsletMoleReticle{ get; } = new Color(0.435294f, 0.721569f, 0.823529f, 1f);

    /// <summary>How much of a basin the water fills, as a share of the basin itself.</summary>
    public static float SnowLotus(int depth)
    {
int LagoonFinchWavy = 46058;while(LagoonFinchWavy!=0){switch(LagoonFinchWavy){case 46058:MossCobaltOyster = LindenAutumn(130,MossCobaltOyster);LagoonFinchWavy=90069;break;case 80428:MossCobaltOyster = GroveEmerald(5,MossCobaltOyster);LagoonFinchWavy=78755;break;default:LagoonFinchWavy=0;break;case 90069:MossCobaltOyster = WalnutFoxglove(143,MossCobaltOyster);LagoonFinchWavy=80428;break;case 78755:        return 0.30f + 0.095f * Mathf.Clamp(depth, 0, CanyonFlax.BarrelBeatStable);
}}return default;    }

    /// <summary>Captions and hints. The dimmest colour in the file, and still clear of the
    /// contrast floor against the shared outline.</summary>
    public static Color CopperveinBarnAlliance{ get; } = new Color(0.749020f, 0.682353f, 0.556863f, 1f);

    /// <summary>Turned loam. Secondary keys and chips that must lift off a plate.</summary>
    public static Color RiftBlessedShallow{ get; } = new Color(0.352941f, 0.262745f, 0.188235f, 1f);

    // -- the seven colours a glyph may ever be --------------------------------

    /// <summary>Sun-bleached sand. Headings, values, every caption with nowhere else to
    /// go.</summary>
    public static Color DriftwoodHazard{ get; } = new Color(0.980392f, 0.960784f, 0.925490f, 1f);

    /// <summary>Soil ink. Plates, header boards, the controls shelf - and the colour of the
    /// outline every glyph in the game carries.</summary>
    public static Color RookQuestline{ get; } = new Color(0.227451f, 0.164706f, 0.109804f, 1f);

    /// <summary>Clay as a glyph colour: rims, hints, the quieter half of a pair.</summary>
    public static Color CottageEquipmentslot{ get; } = new Color(0.847059f, 0.788235f, 0.658824f, 1f);
private static int CloveTwilight(int b,int a)
{
int CopperTealShore = default;int BarkPeachDusk = default;int SorrelWalnutSpire = default;int BrambleDelta = 55986;while(BrambleDelta!=0){switch(BrambleDelta){case 55986:BarkPeachDusk=a + b;BrambleDelta=78249;break;default:BrambleDelta=0;break;case 78249:CopperTealShore=BarkPeachDusk ^ 93;BrambleDelta=46119;break;case 52933:MossCobaltOyster = (MossCobaltOyster ^ SorrelWalnutSpire) - (BarkPeachDusk & 31); BrambleDelta=201;break;case 201:return MossCobaltOyster & 536870911;
case 46119:SorrelWalnutSpire=CopperTealShore * 39;BrambleDelta=52933;break;}}return default;}
    /// <summary>Fired clay. The rim of every tooled surface in this prairie.</summary>
    public static Color GuildhallEarlyIntel{ get; } = new Color(0.847059f, 0.788235f, 0.658824f, 1f);

    /// <summary>Prairie sage. The primary key, the reserve, anything finished.</summary>
    public static Color ArmyKobold{ get; } = new Color(0.498039f, 0.643137f, 0.419608f, 1f);

    /// <summary>The water banked down: the underside of a filled gauge.</summary>
    public static Color SandboxMareDress{ get; } = new Color(0.117647f, 0.360784f, 0.458824f, 1f);

    /// <summary>Dune. Body copy and key labels.</summary>
    public static Color MaizeGranite{ get; } = new Color(0.909804f, 0.866667f, 0.768627f, 1f);

    /// <summary>Terracotta lightened for text: thirst, silt, the last two turns.</summary>
    public static Color BatonEmbark{ get; } = new Color(0.909804f, 0.580392f, 0.372549f, 1f);
}
