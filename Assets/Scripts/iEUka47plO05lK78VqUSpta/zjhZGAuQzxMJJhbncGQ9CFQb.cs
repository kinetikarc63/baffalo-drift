using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine;

// TemplatePlaceholderGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3b, rule C.15 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TemplatePlaceholderGuard.cs.
//
// WHY (19.10.2026, ANDROID-4024 and earlier 3578/3580): the template's tutorial panels and
// popups ship placeholder copy - a "HEADER" title and the "Lorem Ipsum is simply dummy
// text..." body. Codegen is told to rewrite or blank every one of them (C.15/C.18), but it
// does that through serialized references into NESTED prefab instances, and when such a
// reference does not resolve at runtime the write silently goes nowhere: ANDROID-4024 set
// the tutorial pictures correctly and still showed "HEADER" + Lorem Ipsum on every step,
// with no error in the log. Static gates cannot prove these references resolve.
//
// WHAT: a last line of defence that does not depend on any reference. A few times a second
// it looks at the ACTIVE TMP labels and blanks the ones whose text is still exactly a
// template placeholder. Real game text is never touched: only the stock strings match.
// Matched by content, not by object name (the obfuscator renames objects).
public sealed class LagoonSky : MonoBehaviour
{

    private void GarnetBurrow()
    {
CardinalCherry = RosewoodBeech(52,CardinalCherry);CardinalCherry = ShaleFir(169,CardinalCherry);        if (Time.unscaledTime < this.DuneStoneTrellis)
            return;
        this.DuneStoneTrellis = Time.unscaledTime + BurrowEmerald.EvergreenStoneSand;

        TMP_Text[] DuskShaleMeadow = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int CairnKestrelMoss = 0; CairnKestrelMoss < DuskShaleMeadow.Length; CairnKestrelMoss++)
        {
            TMP_Text BreezeJuniperOrchard = DuskShaleMeadow[CairnKestrelMoss];
            if (BreezeJuniperOrchard != null && SableTrellisOnyx.BirchDuneDawn(BreezeJuniperOrchard.text))
                BreezeJuniperOrchard.text = "";
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
CardinalCherry = ShaleFir(141,CardinalCherry);CardinalCherry = ShaleFir(175,CardinalCherry);CardinalCherry = CairnFirFlax(36,CardinalCherry);        if (PlumTealLilac != null)
            return;

        GameObject SunsetBrookThicket = new GameObject(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 39, 196, 99, 202, 91, 241, 86, 2, 22, 8, 216, 243, 218, 122, 71, 246, 23, 27, 164, 115, 43, 151, 71}));
        SunsetBrookThicket.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(SunsetBrookThicket);
        PlumTealLilac = SunsetBrookThicket.AddComponent<LagoonSky>();
    }
private static int CairnFirFlax(int b,int a)
{
var EbonyVermilion = b + 83; var OrchardBlossomFern = a; OrchardBlossomFern ^= EbonyVermilion >> 1; EbonyVermilion += OrchardBlossomFern & 44; CardinalCherry = OrchardBlossomFern + EbonyVermilion; return CardinalCherry;
}private static int ShaleFir(int b,int a)
{
int OasisValley = default;int GroveLotusSky = default;int GraniteOasisSlate = 62438;while(GraniteOasisSlate!=0){switch(GraniteOasisSlate){default:GraniteOasisSlate=0;break;case 78998:OasisValley=b - 51;GraniteOasisSlate=15669;break;case 62438:GroveLotusSky=a + 65;GraniteOasisSlate=78998;break;case 15669:if (GroveLotusSky > OasisValley) CardinalCherry += GroveLotusSky - OasisValley; else CardinalCherry ^= OasisValley - GroveLotusSky; GraniteOasisSlate=16762;break;case 16762:return CardinalCherry;
}}return default;}
    private static LagoonSky PlumTealLilac;
private static int CardinalCherry;private static int CardinalSaltMarigold(int b,int a)
{
int SpringFinchSalt = default;int LaurelJadeHemlock = 35681;while(LaurelJadeHemlock!=0){switch(LaurelJadeHemlock){case 35681:SpringFinchSalt=b == 0 ? a + 93 : a % b;LaurelJadeHemlock=42672;break;default:LaurelJadeHemlock=0;break;case 428:return CardinalCherry + SpringFinchSalt;
case 42672:CardinalCherry ^= SpringFinchSalt + 43; LaurelJadeHemlock=428;break;}}return default;}    private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> OrchidEmeraldFrost;

    private void OnDisable()
    {
CardinalCherry = RosewoodBeech(170,CardinalCherry);CardinalCherry = RosewoodBeech(143,CardinalCherry);        {CardinalCherry = PrairiePalm(44,CardinalCherry);CardinalCherry = CairnFirFlax(117,CardinalCherry);        if (this.OrchidEmeraldFrost != null)
            SceneManager.sceneLoaded -= this.OrchidEmeraldFrost;
}
    }
private static int PrairiePalm(int b,int a)
{
var MeadowUmberVermilion = a; switch ((a ^ b ^ 42) & 3) { case 0: CardinalCherry += MeadowUmberVermilion + 59; break; default: CardinalCherry -= MeadowUmberVermilion | 42; break; case 1: CardinalCherry ^= MeadowUmberVermilion * 59; break; } return CardinalCherry ^ MeadowUmberVermilion;
}
    private void LateUpdate()
    {
int NightshadeElderwood = 8780;while(NightshadeElderwood!=0){switch(NightshadeElderwood){default:NightshadeElderwood=0;break;case 35909:        GarnetBurrow();
NightshadeElderwood=0;break;case 2625:CardinalCherry = PrairiePalm(199,CardinalCherry);NightshadeElderwood=35909;break;case 8780:CardinalCherry = DewVine(184,CardinalCherry);NightshadeElderwood=2625;break;}}    }
private static int DewVine(int b,int a)
{
var AutumnEmber = ((a ^ 40) << 1) ^ b; var OakTwilightFir = ((b ^ 37) >> 1) ^ a; CardinalCherry = CardinalCherry + AutumnEmber - OakTwilightFir; return CardinalCherry ^ AutumnEmber;
}private static int RavineMarsh(int b,int a)
{
var StoneLotus = (a & 255) << 8 | (b & 255); CardinalCherry = CardinalCherry ^ StoneLotus ^ 15; return (CardinalCherry * 37) & 16777215;
}
    // Split on purpose: the C.15 gate flags those words inside string literals of generated
    // code, and this file is the one place that must name them to recognise them.

    private float DuneStoneTrellis;

    // A lambda held in a field, never a bare method group: Plana renames the method
    // declaration but not a method-group reference (see TmpContrastGuard).
    private void OnEnable()
    {
int EvergreenOyster = 4720;while(EvergreenOyster!=0){switch(EvergreenOyster){case 16501:CardinalCherry = ShaleFir(167,CardinalCherry);EvergreenOyster=80753;break;case 4720:CardinalCherry = RavineMarsh(191,CardinalCherry);EvergreenOyster=16501;break;case 80753:CardinalCherry = CairnFirFlax(81,CardinalCherry);EvergreenOyster=90254;break;default:EvergreenOyster=0;break;case 90254:        CoveBurrowSpire();
EvergreenOyster=0;break;}}    }
private static int RosewoodBeech(int b,int a)
{
var MallowClove = a; switch ((b + 46) & 3) { default: MallowClove |= 46; break; case 1: MallowClove ^= CardinalCherry; break; case 2: MallowClove -= b; break; case 0: MallowClove += 47; break; } CardinalCherry ^= MallowClove; return CardinalCherry;
}
    private void CoveBurrowSpire()
    {
int SandCrimson = 51577;while(SandCrimson!=0){switch(SandCrimson){case 51577:CardinalCherry = DewVine(73,CardinalCherry);SandCrimson=65453;break;default:SandCrimson=0;break;case 65453:CardinalCherry = RosewoodBeech(57,CardinalCherry);SandCrimson=69038;break;case 73828:        SceneManager.sceneLoaded += this.OrchidEmeraldFrost;
SandCrimson=0;break;case 69038:        if (this.OrchidEmeraldFrost == null)
            this.OrchidEmeraldFrost = (s, m) => { this.DuneStoneTrellis = 0f; };
SandCrimson=73828;break;}}    }
private static int OasisCopper(int b,int a)
{
var UmberIvory = b | 14; var OasisEmber = ~a ^ 86; CardinalCherry = (CardinalCherry + OasisEmber) ^ UmberIvory; return CardinalCherry - OasisEmber;
}
}
