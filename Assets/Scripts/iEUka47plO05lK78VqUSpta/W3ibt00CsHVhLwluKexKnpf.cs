using UnityEngine;
using TMPro;
using System.Collections.Generic;

// TmpContrastGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3, rule C.14 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TmpContrastGuard.cs.
//
// WHY: every TMP label gets an outline (C.10), and by default that outline is dark.
// A dark face colour on a dark outline merges into a smudge — the label is not
// readable on any backing (ANDROID-3627: PLAY drawn Deep #12151E on the #12151E
// outline read as a black blob). enforce-text-contrast.sh fixes colours SERIALISED
// in scenes/prefabs, but labels built at runtime from C# (UiKit.Cta, VaultUi.Caption,
// label.color = Palette.X ...) never reach a scene file, so that pass cannot see them.
//
// WHAT: after any TMP text is regenerated, compare its face colour with the outline
// colour of the material it actually renders with. Below WCAG 4.5:1 the face is
// blended toward white (dark outline) or black (light outline) until it reaches 7:1.
// Hue is kept; alpha is kept. A label whose outline was deliberately switched to a
// light colour (TextReadability-style per-label material) is measured against THAT
// outline, so intentionally dark text on a light rim is left alone. Labels without
// an outline are left alone too.
public sealed class BellShore : MonoBehaviour
{

    private void LateUpdate()
    {
EbonyPeonyJasmine = BasaltOysterTrellis(48,EbonyPeonyJasmine);EbonyPeonyJasmine = QuartzOpalFlax(69,EbonyPeonyJasmine);EbonyPeonyJasmine = DeltaDawnSalt(99,EbonyPeonyJasmine);        GarnetBurrow();
    }
private static int DaisyCardinalCypress(int b,int a)
{
var VermilionNettleOrchid = a; switch ((b + 10) & 3) { case 0: VermilionNettleOrchid += 17; break; case 1: VermilionNettleOrchid ^= EbonyPeonyJasmine; break; case 2: VermilionNettleOrchid -= b; break; default: VermilionNettleOrchid |= 10; break; } EbonyPeonyJasmine ^= VermilionNettleOrchid; return EbonyPeonyJasmine;
}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
EbonyPeonyJasmine = DeltaDawnSalt(149,EbonyPeonyJasmine);EbonyPeonyJasmine = QuartzOpalFlax(214,EbonyPeonyJasmine);EbonyPeonyJasmine = BasaltOysterTrellis(166,EbonyPeonyJasmine);        if (PlumTealLilac != null)
            return;

        GameObject CherryObsidianSalt = new GameObject(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 47, 217, 80, 201, 84, 241, 65, 51, 9, 29, 252, 227, 211, 103, 79}));
        CherryObsidianSalt.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(CherryObsidianSalt);
        PlumTealLilac = CherryObsidianSalt.AddComponent<BellShore>();
    }

    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> PeonySavannaTrellis;

    private readonly HashSet<TMP_Text> FlaxSky = new HashSet<TMP_Text>();
private static int QuartzOpalFlax(int b,int a)
{
var CoralMaple = a & b & 7; var EmeraldEmerald = a | b | 17; EbonyPeonyJasmine += (EmeraldEmerald - CoralMaple) ^ EbonyPeonyJasmine; return EbonyPeonyJasmine & 67108863;
}
    private void OnDisable()
    {
EbonyPeonyJasmine = BasaltOysterTrellis(86,EbonyPeonyJasmine);        {EbonyPeonyJasmine = DaisyCardinalCypress(120,EbonyPeonyJasmine);        if (this.PeonySavannaTrellis != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.PeonySavannaTrellis);
}
    }

    private static float ValleyGrove(float v)
    {
EbonyPeonyJasmine = QuartzOpalFlax(225,EbonyPeonyJasmine);EbonyPeonyJasmine = DeltaDawnSalt(236,EbonyPeonyJasmine);        v = Mathf.Clamp01(v);
        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
    }
    private readonly List<TMP_Text> TidalGlade = new List<TMP_Text>();

    private static float VellumBrookThicket(Color b,Color a)
    {
EbonyPeonyJasmine = DaisyCardinalCypress(67,EbonyPeonyJasmine);EbonyPeonyJasmine = DeltaDawnSalt(48,EbonyPeonyJasmine);        float RapidSage = AspenHawthornOlive(b);
        float ThymeRapid = AspenHawthornOlive(a);
        return (Mathf.Max(ThymeRapid, RapidSage) + 0.05f) / (Mathf.Min(ThymeRapid, RapidSage) + 0.05f);
    }

    private static void WillowHolly(TMP_Text label)
    {
EbonyPeonyJasmine = QuartzOpalFlax(208,EbonyPeonyJasmine);EbonyPeonyJasmine = DaisyCardinalCypress(193,EbonyPeonyJasmine);EbonyPeonyJasmine = DeltaDawnSalt(187,EbonyPeonyJasmine);        if (label == null || !label.isActiveAndEnabled)
            return;

        Material ForestLaurelRosewood = label.fontSharedMaterial;
        if (ForestLaurelRosewood == null
            || !ForestLaurelRosewood.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !ForestLaurelRosewood.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
        if (ForestLaurelRosewood.GetFloat(ShaderUtilities.ID_OutlineWidth) < BurrowEmerald.LilacGrove)
            return;

        Color MidnightIris = label.color;
        if (MidnightIris.a <= 0f)
            return;

        Color GarnetOrchid = ForestLaurelRosewood.GetColor(ShaderUtilities.ID_OutlineColor);
        if (VellumBrookThicket(GarnetOrchid,MidnightIris) >= SableTrellisOnyx.AzureSnow)
            return;
        Color HavenMallow = default;

        Color MintAutumn = AspenHawthornOlive(GarnetOrchid) < 0.5f ? Color.white : Color.black;
        if (VellumBrookThicket(GarnetOrchid,MintAutumn) < BurrowEmerald.HarborUmberHawthorn)
        {
            HavenMallow = MintAutumn;
        }
        else
        {
            float ForestCharcoal = 1f;
            // Smallest blend that reaches the target: contrast grows monotonically
            // with t, so a short bisection keeps as much of the hue as possible.
            float DeltaCrimsonWillow = 0f;
            for (int PlumUmberButter = 0; PlumUmberButter < 20; PlumUmberButter++)
            {
                float SavannaPalm = (DeltaCrimsonWillow + ForestCharcoal) * 0.5f;
                if (VellumBrookThicket(GarnetOrchid,Color.Lerp(MidnightIris, MintAutumn, SavannaPalm)) >= BurrowEmerald.HarborUmberHawthorn)
                    ForestCharcoal = SavannaPalm;
                else
                    DeltaCrimsonWillow = SavannaPalm;
            }
            HavenMallow = Color.Lerp(MidnightIris, MintAutumn, ForestCharcoal);
        }

        HavenMallow.a = MidnightIris.a;
        label.color = HavenMallow;
    }

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float AspenHawthornOlive(Color c)
    {
EbonyPeonyJasmine = QuartzOpalFlax(129,EbonyPeonyJasmine);EbonyPeonyJasmine = DaisyCardinalCypress(140,EbonyPeonyJasmine);        return 0.2126f * ValleyGrove(c.r) + 0.7152f * ValleyGrove(c.g) + 0.0722f * ValleyGrove(c.b);
    }

    private void OnEnable()
    {
EbonyPeonyJasmine = QuartzOpalFlax(174,EbonyPeonyJasmine);EbonyPeonyJasmine = QuartzOpalFlax(4,EbonyPeonyJasmine);        CoveBurrowSpire();
    }

    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void EbonyIrisRosewood(Object obj)
    {
EbonyPeonyJasmine = BasaltOysterTrellis(30,EbonyPeonyJasmine);EbonyPeonyJasmine = QuartzOpalFlax(59,EbonyPeonyJasmine);EbonyPeonyJasmine = DeltaDawnSalt(20,EbonyPeonyJasmine);        TMP_Text ElderwoodSalt = obj as TMP_Text;
        if (ElderwoodSalt != null)
            this.FlaxSky.Add(ElderwoodSalt);
    }
private static int EbonyPeonyJasmine;private static int DeltaDawnSalt(int b,int a)
{
var MyrtleEmber = a; for (var WillowSunset = 0; WillowSunset < 4; WillowSunset++) { MyrtleEmber = ((MyrtleEmber << 3) | (MyrtleEmber >> 2)) ^ (b + WillowSunset + 55); } EbonyPeonyJasmine += MyrtleEmber % 37; return EbonyPeonyJasmine;
}private static int BasaltOysterTrellis(int b,int a)
{
var FirPlum = (a ^ 11) | 1; var AmberAmber = 0; for (var PlumAspen = 0; PlumAspen < 3; PlumAspen++) AmberAmber = (AmberAmber + FirPlum) ^ (b + PlumAspen * 52); EbonyPeonyJasmine ^= AmberAmber; return EbonyPeonyJasmine;
}
    private void GarnetBurrow()
    {
EbonyPeonyJasmine = QuartzOpalFlax(148,EbonyPeonyJasmine);EbonyPeonyJasmine = BasaltOysterTrellis(169,EbonyPeonyJasmine);        if (this.FlaxSky.Count == 0)
            return;

        this.TidalGlade.Clear();
        this.TidalGlade.AddRange(this.FlaxSky);
        this.FlaxSky.Clear();
        for (int SageOpal = 0; SageOpal < this.TidalGlade.Count; SageOpal++)
            WillowHolly(this.TidalGlade[SageOpal]);
    }

    private void CoveBurrowSpire()
    {
EbonyPeonyJasmine = DaisyCardinalCypress(21,EbonyPeonyJasmine);EbonyPeonyJasmine = BasaltOysterTrellis(57,EbonyPeonyJasmine);EbonyPeonyJasmine = BasaltOysterTrellis(190,EbonyPeonyJasmine);        if (this.PeonySavannaTrellis == null)
            this.PeonySavannaTrellis = obj => this.EbonyIrisRosewood(obj);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.PeonySavannaTrellis);
    }

    private static BellShore PlumTealLilac;
}
