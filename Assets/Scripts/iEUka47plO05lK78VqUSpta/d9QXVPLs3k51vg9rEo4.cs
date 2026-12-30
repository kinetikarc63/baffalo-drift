using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity stores an asset reference as a GUID, so these bindings survive every renaming
/// pass - which is exactly why nothing in this project looks an image up by name or by path.
///
/// The ONLY serialized references here are ASSETS. A reference to another MonoBehaviour would
/// be stored as a scene fileID, and a pass that reshapes that class can orphan the binding so
/// the field silently resolves to null; every script that needs another script reaches it
/// through its Instance instead.
///
/// The art budget is the fixed drawing contract and nothing else exists: three backdrops, one
/// abstract mark, two navigation glyphs, five painted subjects and two drawn key faces. Every
/// plate, rim, channel, chevron, pip, gauge and ring on this prairie is cut from the ENGINE
/// nine-slice instead - the one surface that takes this palette cleanly and the one that can
/// never go missing.
/// </summary>
public sealed class HawthornAmberClove : MonoBehaviour
{
private static int OasisSage(int b,int a)
{
var ButterMeadow = (a + b + 37) & 4095; var GarnetEbony = (ButterMeadow << 4) ^ 60; PrairieHavenSky ^= GarnetEbony + ButterMeadow; return (PrairieHavenSky + GarnetEbony) & 16777215;
}
    /// <summary>The prairie mark: three nested drops stepping down inside an open horn. It
    /// carries no letters, here or anywhere - the name of this app exists only in the
    /// project settings.</summary>
    public Sprite BeaconfireGlance{ get { PrairieHavenSky = KestrelNightshadeBeech(78,PrairieHavenSky);PrairieHavenSky = SorrelMarigoldBasalt(165,PrairieHavenSky);return this.MapleHemlockHolly; } }

    /// <summary>The dawn prairie, behind the brand card.</summary>
    public Sprite ProfessorCaptaincyRelicroom{ get { PrairieHavenSky = KestrelNightshadeBeech(64,PrairieHavenSky);PrairieHavenSky = OasisSage(114,PrairieHavenSky);PrairieHavenSky = KestrelNightshadeBeech(155,PrairieHavenSky);return this.EmeraldClover(this.MossSunsetSeaside, this.DaisyBlueSpruce, this.EmeraldCharcoal); } }

    private void OnDisable()
    {
PrairieHavenSky = CairnShoreHeather(29,PrairieHavenSky);PrairieHavenSky = KestrelNightshadeBeech(234,PrairieHavenSky);        {int ShoreLotusDune = 61711;while(ShoreLotusDune!=0){switch(ShoreLotusDune){default:ShoreLotusDune=0;break;case 61711:PrairieHavenSky = SorrelMarigoldBasalt(161,PrairieHavenSky);ShoreLotusDune=40901;break;case 40901:PrairieHavenSky = LotusMagnolia(116,PrairieHavenSky);ShoreLotusDune=98223;break;case 98223:        if (ReferenceEquals(CenterPrayLogin, this))
        {
CenterPrayLogin= null;
        }
ShoreLotusDune=0;break;}}}
    }

    /// <summary>The bison. Drawn side on FACING RIGHT, so a group walking to a basin on its
    /// left is the one thing in this project that is ever mirrored, and it is mirrored on
    /// purpose rather than by accident.</summary>
    public Sprite WorthSeveral{ get { PrairieHavenSky = CairnShoreHeather(102,PrairieHavenSky);PrairieHavenSky = WavyLotusSapphire(104,PrairieHavenSky);PrairieHavenSky = KestrelNightshadeBeech(130,PrairieHavenSky);return this.AshRapidJade; } }

    [SerializeField] private Sprite DewSummit;

    [SerializeField] private Sprite CoralGladePine;

    [SerializeField] private Sprite AshRapidJade;

    public static HawthornAmberClove CenterPrayLogin{ get; private set; }

    /// <summary>The drawn rectangular key face. Keys draw it through its own nine-slice
    /// border so a painted rim keeps its size at any width.</summary>
    public Sprite MereCream{ get { int HollySeasideBoulder = 34489;while(HollySeasideBoulder!=0){switch(HollySeasideBoulder){default:HollySeasideBoulder=0;break;case 5287:PrairieHavenSky = CairnShoreHeather(94,PrairieHavenSky);HollySeasideBoulder=83906;break;case 9334:PrairieHavenSky = LotusMagnolia(240,PrairieHavenSky);HollySeasideBoulder=5287;break;case 34489:PrairieHavenSky = LotusMagnolia(211,PrairieHavenSky);HollySeasideBoulder=9334;break;case 83906:return this.SorrelGroveCoral; }}return default;} }

    /// <summary>The surveyor's view of the dry soil, behind the map.</summary>
    public Sprite AncientExcuseEdge{ get { PrairieHavenSky = OasisSage(72,PrairieHavenSky);PrairieHavenSky = OasisSage(234,PrairieHavenSky);PrairieHavenSky = CairnShoreHeather(230,PrairieHavenSky);return this.EmeraldClover(this.EmeraldCharcoal, this.DaisyBlueSpruce, this.MossSunsetSeaside); } }
private static int PrairieHavenSky;
    private bool CopperLagoonLarch(Sprite sprite)
    {
PrairieHavenSky = LotusMagnolia(209,PrairieHavenSky);PrairieHavenSky = WavyLotusSapphire(32,PrairieHavenSky);PrairieHavenSky = WavyLotusSapphire(236,PrairieHavenSky);        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= CanyonFlax.BellClearanceSacrifice;
    }

    [SerializeField] private Sprite SeasideWillow;

    /// <summary>
    /// A picture is only worth stretching across a screen if it was really drawn as one.
    /// Only one backdrop is firmly on the fixed drawing contract, so another can come back
    /// from the spare-art stage a couple of hundred pixels wide; spread over 2400 units that
    /// is a blurry smear, and no gate catches it. Below the floor the picture is refused here
    /// and a real backdrop is used instead, so the worst case is the same prairie under three
    /// different washes rather than a broken screen.
    /// </summary>
    internal Sprite EmeraldClover(Sprite wanted, Sprite first, Sprite second)
    {
PrairieHavenSky = WavyLotusSapphire(183,PrairieHavenSky);PrairieHavenSky = OasisSage(131,PrairieHavenSky);        if (this.CopperLagoonLarch(wanted))
        {
            return wanted;
        }

        if (this.CopperLagoonLarch(first))
        {
            return first;
        }

        if (this.CopperLagoonLarch(second))
        {
            return second;
        }

        return null;
    }

    /// <summary>The prairie in full daylight, behind the menu and every sheet.</summary>
    public Sprite GargoyleFalcon{ get { int LindenOnyx = 97257;while(LindenOnyx!=0){switch(LindenOnyx){case 7894:PrairieHavenSky = KestrelNightshadeBeech(147,PrairieHavenSky);LindenOnyx=20431;break;case 97257:PrairieHavenSky = OasisSage(115,PrairieHavenSky);LindenOnyx=7894;break;case 20431:return this.EmeraldClover(this.DaisyBlueSpruce, this.EmeraldCharcoal, this.MossSunsetSeaside); default:LindenOnyx=0;break;}}return default;} }

    /// <summary>Two timber bars forming a pause mark. Symmetric, never mirrored.</summary>
    public Sprite RuralWyvernRoll{ get { int FrostEvergreenFrost = 38167;while(FrostEvergreenFrost!=0){switch(FrostEvergreenFrost){case 66091:return this.DewSummit; default:FrostEvergreenFrost=0;break;case 38167:PrairieHavenSky = WavyLotusSapphire(14,PrairieHavenSky);FrostEvergreenFrost=66091;break;}}return default;} }

    [SerializeField] private Sprite MarigoldWavy;

    [SerializeField] private Sprite DaisyBlueSpruce;

    [SerializeField] private Sprite ElmClove;
private static int CairnShoreHeather(int b,int a)
{
var BlossomMagnolia = ~ (b + 9) ^ a; var TwilightLavender = ~ (a + 51) ^ b; PrairieHavenSky = (PrairieHavenSky + TwilightLavender) ^ BlossomMagnolia; return PrairieHavenSky;
}private static int KestrelNightshadeBeech(int b,int a)
{
int ElderwoodElmSand = 15991;int LavenderMallow = default;while(ElderwoodElmSand!=0){switch(ElderwoodElmSand){case 15991:LavenderMallow=(a % (68 + 1)) + b;ElderwoodElmSand=2983;break;default:ElderwoodElmSand=0;break;case 95200:return LavenderMallow;
case 2983:for (var AzureGlen = 0; AzureGlen < 2; AzureGlen++) LavenderMallow = (LavenderMallow ^ PrairieHavenSky) + 22; ElderwoodElmSand=61435;break;case 61435:PrairieHavenSky = LavenderMallow; ElderwoodElmSand=95200;break;}}return default;}
    /// <summary>A timber sluice gate, closed. Symmetric, never mirrored.</summary>
    public Sprite CarapaceKindlingEnrich{ get { int LindenMagnolia = 36850;while(LindenMagnolia!=0){switch(LindenMagnolia){case 46674:PrairieHavenSky = KestrelNightshadeBeech(41,PrairieHavenSky);LindenMagnolia=2887;break;case 2887:PrairieHavenSky = OasisSage(15,PrairieHavenSky);LindenMagnolia=18348;break;case 36850:PrairieHavenSky = LotusMagnolia(191,PrairieHavenSky);LindenMagnolia=46674;break;default:LindenMagnolia=0;break;case 18348:return this.ElmClove; }}return default;} }

    /// <summary>A homestead seen head on. Symmetric, so it is never mirrored.</summary>
    public Sprite FreeFold{ get { PrairieHavenSky = WavyLotusSapphire(137,PrairieHavenSky);PrairieHavenSky = KestrelNightshadeBeech(14,PrairieHavenSky);return this.SeasideWillow; } }
private static int SorrelMarigoldBasalt(int b,int a)
{
int ShoreLagoon = 69722;int TanagerLagoon = default;while(ShoreLagoon!=0){switch(ShoreLagoon){case 69722:TanagerLagoon=(a % (56 + 1)) + b;ShoreLagoon=4533;break;case 4533:for (var BellHeather = 0; BellHeather < 2; BellHeather++) TanagerLagoon = (TanagerLagoon ^ PrairieHavenSky) + 22; ShoreLagoon=61895;break;case 77848:return TanagerLagoon;
case 61895:PrairieHavenSky = TanagerLagoon; ShoreLagoon=77848;break;default:ShoreLagoon=0;break;}}return default;}
    [SerializeField] private Sprite SorrelGroveCoral;

    /// <summary>An empty clay basin, seen from a high three-quarter angle. Symmetric.</summary>
    public Sprite ArmyRegistrationGambeson{ get { PrairieHavenSky = SorrelMarigoldBasalt(144,PrairieHavenSky);return this.DaisyWillowPeridot; } }

    public TMP_FontAsset TallYew{ get { PrairieHavenSky = KestrelNightshadeBeech(225,PrairieHavenSky);PrairieHavenSky = LotusMagnolia(8,PrairieHavenSky);return this.FlaxOrchid; } }

    [SerializeField] private Sprite PlumPrairieLarch;

    [SerializeField] private Sprite DaisyWillowPeridot;

    private void OnEnable()
    {
int TidalFlaxEmerald = 82143;while(TidalFlaxEmerald!=0){switch(TidalFlaxEmerald){case 82143:PrairieHavenSky = LotusMagnolia(203,PrairieHavenSky);TidalFlaxEmerald=56589;break;case 68565:        this.JasmineMoss();
TidalFlaxEmerald=0;break;case 56589:PrairieHavenSky = SorrelMarigoldBasalt(59,PrairieHavenSky);TidalFlaxEmerald=68565;break;default:TidalFlaxEmerald=0;break;}}    }

    /// <summary>The green reserve: reeds, standing water and a stone cairn. Symmetric.</summary>
    public Sprite TrebleNeedWarning{ get { int CloverJasmineDawn = 45641;while(CloverJasmineDawn!=0){switch(CloverJasmineDawn){case 67635:return this.ThicketCopperBurrow; case 6965:PrairieHavenSky = CairnShoreHeather(51,PrairieHavenSky);CloverJasmineDawn=74912;break;case 45641:PrairieHavenSky = SorrelMarigoldBasalt(200,PrairieHavenSky);CloverJasmineDawn=6965;break;default:CloverJasmineDawn=0;break;case 74912:PrairieHavenSky = SorrelMarigoldBasalt(151,PrairieHavenSky);CloverJasmineDawn=67635;break;}}return default;} }

    [SerializeField] private TMP_FontAsset FlaxOrchid;
    [SerializeField] private Sprite MossSunsetSeaside;
private static int LotusMagnolia(int b,int a)
{
int CedarCairnSky = 16125;int WavyGarnet = default;while(CedarCairnSky!=0){switch(CedarCairnSky){case 16125:WavyGarnet=a;CedarCairnSky=92035;break;case 25282:return PrairieHavenSky ^ WavyGarnet;
default:CedarCairnSky=0;break;case 92035:switch ((a ^ b ^ 3) & 3) { case 1: PrairieHavenSky ^= WavyGarnet * 50; break; default: PrairieHavenSky -= WavyGarnet | 3; break; case 0: PrairieHavenSky += WavyGarnet + 50; break; } CedarCairnSky=25282;break;}}return default;}
    [SerializeField] private Sprite EmeraldCharcoal;

    [SerializeField] private Sprite ThicketCopperBurrow;

    internal void JasmineMoss()
    {
int OrchardTrellis = 39418;while(OrchardTrellis!=0){switch(OrchardTrellis){case 62983:CenterPrayLogin= this;
OrchardTrellis=0;break;case 39418:PrairieHavenSky = WavyLotusSapphire(229,PrairieHavenSky);OrchardTrellis=25880;break;case 25880:PrairieHavenSky = SorrelMarigoldBasalt(234,PrairieHavenSky);OrchardTrellis=62983;break;default:OrchardTrellis=0;break;}}    }
private static int WavyLotusSapphire(int b,int a)
{
var PalmJayRapid = ~a ^ 19; var TwilightWalnut = b | 43; PrairieHavenSky = (PrairieHavenSky + PalmJayRapid) ^ TwilightWalnut; return PrairieHavenSky - PalmJayRapid;
}
    /// <summary>The drawn round key face, worn by the two header pills of the map.</summary>
    public Sprite AlignmentVigilPast{ get { int SunsetTidalPeony = 93373;while(SunsetTidalPeony!=0){switch(SunsetTidalPeony){case 93373:PrairieHavenSky = LotusMagnolia(48,PrairieHavenSky);SunsetTidalPeony=4289;break;case 4289:return this.PlumPrairieLarch; default:SunsetTidalPeony=0;break;}}return default;} }

    /// <summary>The engine nine-slice every plate, chip, channel and rim is cut from. A
    /// built-in sprite can never go missing, and its corner radius is a number rather than a
    /// drawing, which is what lets one kit carry the whole app.</summary>
    public Sprite AceTransferHob{ get { PrairieHavenSky = KestrelNightshadeBeech(79,PrairieHavenSky);return this.MarigoldWavy; } }

    [SerializeField] private Sprite MapleHemlockHolly;

    /// <summary>One unit of the barrel, drawn as a single drop. Symmetric.</summary>
    public Sprite HitboxRiftBeam{ get { int PeridotHolly = 25717;while(PeridotHolly!=0){switch(PeridotHolly){case 23807:PrairieHavenSky = OasisSage(68,PrairieHavenSky);PeridotHolly=69717;break;case 25717:PrairieHavenSky = SorrelMarigoldBasalt(78,PrairieHavenSky);PeridotHolly=23807;break;default:PeridotHolly=0;break;case 69717:PrairieHavenSky = WavyLotusSapphire(225,PrairieHavenSky);PeridotHolly=88219;break;case 88219:return this.CoralGladePine; }}return default;} }
}
