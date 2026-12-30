using TMPro;
using UnityEngine.UI;
using UnityEngine;

/// <summary>
/// The parts every screen of this prairie is assembled from: keys, sheets, cards, chips,
/// gauges, pips, empty states and the header each sheet opens with.
///
/// Keeping them here is what makes the app read as one thing. A card on the stage list and a
/// card in the rules are the same object with different words in it, and a change to the
/// tooled rule or the corner radius moves every screen at once.
///
/// Registration with the pointer router happens INSIDE the key calls. A key a view forgot to
/// register would look perfect in a screenshot and do nothing at all, so there is no way to
/// build one without it.
/// </summary>
public static class FinchSable
{

    internal static Sprite PlumJuniperHoney()
    {
int MidnightZinniaOyster = 29747;global::HawthornAmberClove LavenderCopperSpruce = default;while(MidnightZinniaOyster!=0){switch(MidnightZinniaOyster){case 29747:TanagerPeridotLarch = BoulderMyrtleTwilight(9,TanagerPeridotLarch);MidnightZinniaOyster=5591;break;case 25877:LavenderCopperSpruce=HawthornAmberClove.CenterPrayLogin;MidnightZinniaOyster=64147;break;case 64147:        if (LavenderCopperSpruce == null)
        {
            return null;
        }
MidnightZinniaOyster=79353;break;case 79353:
        return LavenderCopperSpruce.AceTransferHob;
case 5591:TanagerPeridotLarch = HavenWavyFern(102,TanagerPeridotLarch);MidnightZinniaOyster=25877;break;default:MidnightZinniaOyster=0;break;}}return default;    }
private static void OrchidMarbleJay(global::UnityEngine.Color face,global::HawthornAmberClove art,float width,float height,global::UnityEngine.RectTransform rect)
{
    JadeFern.IvyCharcoalMallow(rect, PlumJuniperHoney(), face, CanyonFlax.GhostwalkTerrorLawsuit);
    RectTransform SunsetIvory = JadeFern.HollyCopperHoney(rect, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[] { 116, 35, 202, 118 }), 0f, 0f, width, height);
    JadeFern.CanyonNightshadeFir(SunsetIvory, art == null ? null : art.MereCream, SandCherry.HarborDew(Color.white, 0.5f));
}    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public static int CarveHammer{ get; } = 0;

    /// <summary>The header board every sheet opens with. It runs the full width so it sits
    /// under the status bar, and its content starts low enough to clear it.</summary>
    public static void GraniteTrellisOlive(Transform parent, string title)
    {
global::UnityEngine.RectTransform BeechDune = default;int DuneGranite = 6964;global::UnityEngine.RectTransform VineBark = default;while(DuneGranite!=0){switch(DuneGranite){case 36686:        JadeFern.GraniteMyrtleLichen(BeechDune, Font(), title, CanyonFlax.TracerNarrator, SandCherry.DriftwoodHazard);
DuneGranite=0;break;case 36695:        JadeFern.MallowDawn(VineBark, SandCherry.HarborDew(SandCherry.GuildhallEarlyIntel, 0.65f), 4f);
DuneGranite=17064;break;case 6458:        JadeFern.IvyCharcoalMallow(VineBark, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.RookQuestline, 0.95f), 2f);
DuneGranite=36695;break;case 47276:VineBark=JadeFern.MyrtleBoulderShore(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 39, 200, 119, 195, 72, 199, 92, 51, 8, 13}), CanyonFlax.WarrantPanelPrimer,
                                     CanyonFlax.PearlBassTiebreaker* 0.5f,
                                     CanyonFlax.IndeedDanceKiss, CanyonFlax.PearlBassTiebreaker);DuneGranite=6458;break;default:DuneGranite=0;break;case 17064:BeechDune=JadeFern.MyrtleBoulderShore(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 39, 200, 119, 195, 72, 209, 90, 38, 22, 12}), CanyonFlax.FlintOdysseyPullback,
                                         CanyonFlax.FatigueArcane, CanyonFlax.FightIndustryHarvest, 92f);DuneGranite=36686;break;case 6964:LichenVermilion();DuneGranite=47276;break;}}    }
private static int HavenWavyFern(int b,int a)
{
var SnowHickory = a; switch ((b + 45) & 3) { default: SnowHickory |= 45; break; case 0: SnowHickory += 15; break; case 1: SnowHickory ^= TanagerPeridotLarch; break; case 2: SnowHickory -= b; break; } TanagerPeridotLarch ^= SnowHickory; return TanagerPeridotLarch;
}
    /// <summary>The dim behind a card, with a catcher registered on the card layer so a stray
    /// tap outside the card reaches nothing underneath. It has no handler of its own: a
    /// mis-tap does nothing rather than closing the card by accident.</summary>
    public static RectTransform CopperBlue(Transform parent)
    {
TanagerPeridotLarch = HavenWavyFern(189,TanagerPeridotLarch);TanagerPeridotLarch = HavenWavyFern(23,TanagerPeridotLarch);        RectTransform MeadowLarch = JadeFern.SkyPeach(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 33, 219, 122, 203}), 0f);
        JadeFern.BayThyme(MeadowLarch, SandCherry.HarborDew(SandCherry.PlugParchmentHauberk, 0.82f));
        CrimsonSage(MeadowLarch);
        return JadeFern.EmeraldGranite(parent);
    }

    /// <summary>Re-tint the face of a key built by <see cref="Slab"/>, from the caption it
    /// handed back. The caption is a child of the key rect and the key rect carries the face
    /// plate, so this needs no lookup by name and no second reference kept alive.</summary>
    public static void LagoonSapphire(TextMeshProUGUI caption, Color face)
    {
TanagerPeridotLarch = CrimsonCoralBlue(191,TanagerPeridotLarch);        if (caption == null || caption.transform.parent == null)
        {
            return;
        }

        Image RosewoodMidnightCypress = caption.transform.parent.GetComponent<Image>();
        if (RosewoodMidnightCypress == null)
        {
            return;
        }

        RosewoodMidnightCypress.color = face;
    }

    /// <summary>The sheet header plus its own way back to the menu, which every added screen
    /// needs and none of them may be without.</summary>
    public static void SandRavineHawthorn(Transform parent, string title, System.Action onBack)
    {
TanagerPeridotLarch = BoulderMyrtleTwilight(230,TanagerPeridotLarch);TanagerPeridotLarch = CrimsonCoralBlue(71,TanagerPeridotLarch);        GraniteTrellisOlive(parent, title);
        OrchardJay(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 35, 202, 120, 237, 95, 252}), CanyonFlax.ElmButte, CanyonFlax.FatigueArcane,
            CanyonFlax.SockScepter, CanyonFlax.TreeCobraTiebreaker, CanyonFlax.CreamClock,
            SandCherry.RiftBlessedShallow, SandCherry.MaizeGranite, CarveHammer, onBack);
    }
private static int CrimsonCoralBlue(int b,int a)
{
var CanyonCardinalNightshade = a ^ b ^ 94; for (var OasisPeonyRapid = 1; OasisPeonyRapid <= 3; OasisPeonyRapid++) CanyonCardinalNightshade += (CanyonCardinalNightshade % (OasisPeonyRapid + 39)) ^ TanagerPeridotLarch; TanagerPeridotLarch = CanyonCardinalNightshade; return CanyonCardinalNightshade;
}private static int LindenCoral(int b,int a)
{
var HollyForest = a; for (var SavannaElderwood = 0; SavannaElderwood < 2; SavannaElderwood++) { var EmberSpringLinden = HollyForest; HollyForest = b ^ 13 ^ TanagerPeridotLarch; b = EmberSpringLinden + 36; } TanagerPeridotLarch = HollyForest + b; return TanagerPeridotLarch;
}private static void MarshBlueSeaside(global::UnityEngine.Transform parent)
{
    TanagerPeridotLarch = LotusHarborEmber(234,TanagerPeridotLarch);
    TanagerPeridotLarch = BoulderMyrtleTwilight(139,TanagerPeridotLarch);
    RectTransform SableEmerald = JadeFern.MyrtleBoulderShore(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[] { 96, 35, 192, 127, 246, 86, 228, 71, 55 }), CanyonFlax.WarrantPanelPrimer, CanyonFlax.OasisThiefJunk, CanyonFlax.IndeedDanceKiss, CanyonFlax.DpsGreatswordSociety+ 36f);
    JadeFern.IvyCharcoalMallow(SableEmerald, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.RookQuestline, 0.94f), 2f);
    JadeFern.LagoonAspenPine(SableEmerald, SandCherry.HarborDew(SandCherry.GuildhallEarlyIntel, 0.55f), 3f);
}private static int BoulderMyrtleTwilight(int b,int a)
{
var VineStoneAspen = unchecked(a * a + b * 19); var IvyTidalSapphire = unchecked(VineStoneAspen ^ (VineStoneAspen >> 4) ^ 9); TanagerPeridotLarch = TanagerPeridotLarch + IvyTidalSapphire; return TanagerPeridotLarch;
}
    /// <summary>A secondary key cut from the engine plate: the shape every route, footer and
    /// in-card control uses.</summary>
    public static TextMeshProUGUI OrchardJay(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, string caption, Color face, Color ink,
                                      int layer, System.Action action)
    {
TanagerPeridotLarch = BoulderMyrtleTwilight(227,TanagerPeridotLarch);TanagerPeridotLarch = LotusHarborEmber(10,TanagerPeridotLarch);TanagerPeridotLarch = LindenCoral(233,TanagerPeridotLarch);        JadeFern.CedarMidnightWavy(parent, name + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 42, 200, 119, 201, 77}), centreX, centreY, width, height, PlumJuniperHoney(), CanyonFlax.GhostwalkTerrorLawsuit);
        RectTransform SableSage = JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, width, height);
        JadeFern.JadeCoal(SableSage, PlumJuniperHoney(), face, CanyonFlax.GhostwalkTerrorLawsuit, SandCherry.GuildhallEarlyIntel, CanyonFlax.PerkHull);
        Button AspenSlateCobalt = BurrowEmerald.TidalCloveHaven(SableSage);
        TextMeshProUGUI HarborNettleZinnia = JadeFern.ObsidianAsh(SableSage, Font(), caption, CanyonFlax.FormatCaptainAuthority, ink,
                                              width - 44f, height - 36f);
        AspenSlateCobalt.onClick.AddListener(() => action());
        AutumnSkyPlum(AspenSlateCobalt,SableSage,layer);
        return HarborNettleZinnia;
    }

    private static void AutumnSkyPlum(Button button,RectTransform rect,int layer)
    {
TanagerPeridotLarch = BoulderMyrtleTwilight(134,TanagerPeridotLarch);        TwilightSable CoralMoss = TwilightSable.InitialEnchant;
        if (CoralMoss == null)
        {
            return;
        }

        CoralMoss.Register(rect, button, layer);
    }

    /// <summary>A key placed relative to the CENTRE of its parent - what a key living inside
    /// a card needs, because a card body is a stretched rect whose top-left corner is not where
    /// anything is measured from.</summary>
    public static TextMeshProUGUI QuartzFrostStone(Transform parent, string name, float offsetX, float offsetDown,
                                           float width, float height, string caption, Color face, Color ink,
                                           int layer, System.Action action)
    {
global::TMPro.TextMeshProUGUI JasmineGlade = default;global::UnityEngine.UI.Button RidgeTealRapid = default;global::UnityEngine.RectTransform HemlockHaven = default;int SageMarble = 25452;while(SageMarble!=0){switch(SageMarble){case 83491:        AutumnSkyPlum(RidgeTealRapid,HemlockHaven,layer);
SageMarble=62018;break;case 25452:TanagerPeridotLarch = BoulderMyrtleTwilight(72,TanagerPeridotLarch);SageMarble=27317;break;case 62018:        return JasmineGlade;
case 41326:JasmineGlade=JadeFern.ObsidianAsh(HemlockHaven, Font(), caption, CanyonFlax.FormatCaptainAuthority, ink,
                                              width - 36f, height - 30f);SageMarble=49281;break;case 49281:RidgeTealRapid=BurrowEmerald.TidalCloveHaven(HemlockHaven);SageMarble=29210;break;case 27317:HemlockHaven=JadeFern.HollyCopperHoney(parent, name, offsetX, offsetDown, width, height);SageMarble=91107;break;case 29210:        RidgeTealRapid.onClick.AddListener(() => action());
SageMarble=83491;break;case 91107:        JadeFern.JadeCoal(HemlockHaven, PlumJuniperHoney(), face, CanyonFlax.GhostwalkTerrorLawsuit, SandCherry.GuildhallEarlyIntel, 3f);
SageMarble=41326;break;default:SageMarble=0;break;}}return default;    }

    /// <summary>The pill a setting is switched with. The word on it IS the state, and so is
    /// its colour, so one screenshot says which way it is set.</summary>
    public static void BarkBlossom(Transform parent, string name, float centreX, float centreY,
                              float width, float height, bool on, System.Action action)
    {
TanagerPeridotLarch = LindenCoral(214,TanagerPeridotLarch);        Color TundraSunsetCobalt = SandCherry.CopperveinBarnAlliance;
        RectTransform DewHollyMeadow = JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, width, height);
        Color OasisIvy = SandCherry.HarborDew(SandCherry.RiftBlessedShallow, 0.95f);
        if (on)
        {
            OasisIvy = SandCherry.MaleDialogue;
            TundraSunsetCobalt = SandCherry.DriftwoodHazard;
        }

        JadeFern.JadeCoal(DewHollyMeadow, PlumJuniperHoney(), OasisIvy, height * 0.5f, SandCherry.GuildhallEarlyIntel, 3f);
        RectTransform BreezeJayIris = JadeFern.HollyCopperHoney(DewHollyMeadow, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{121, 44, 198, 113}), (width * 0.5f - height * 0.5f) * DuskSorrelValley(on),
                                         0f, height - 26f, height - 26f);
        JadeFern.IvyCharcoalMallow(BreezeJayIris, PlumJuniperHoney(), SandCherry.DriftwoodHazard, (height - 26f) * 0.5f);
        RectTransform OrchidSorrelPalm = JadeFern.HollyCopperHoney(DewHollyMeadow, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 54, 200, 103, 195}), -height * 0.4f * DuskSorrelValley(on), 0f,
                                         width - height - 10f, height - 30f);
        JadeFern.GraniteMyrtleLichen(OrchidSorrelPalm, Font(), VineMint.BarkBlossom(on), CanyonFlax.BarMillFixture, TundraSunsetCobalt);
        Button CherryCoalIris = BurrowEmerald.TidalCloveHaven(DewHollyMeadow);
        CherryCoalIris.onClick.AddListener(() => action());
        AutumnSkyPlum(CherryCoalIris,DewHollyMeadow,CarveHammer);
    }
private static int TanagerPeridotLarch;
    private static void DeltaPalm(System.Action action,int index,int active,Transform parent,string caption)
    {
TanagerPeridotLarch = LindenCoral(145,TanagerPeridotLarch);TanagerPeridotLarch = LindenCoral(115,TanagerPeridotLarch);TanagerPeridotLarch = LotusHarborEmber(134,TanagerPeridotLarch);        float BreezeLaurelIvy = CanyonFlax.DewIvoryAutumn(index);
        if (index == active)
        {
            RectTransform ElderwoodQuartzJade = JadeFern.MyrtleBoulderShore(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 35, 203}) + index.ToString(), BreezeLaurelIvy, CanyonFlax.OasisThiefJunk,
                                          CanyonFlax.ThumbShrink, CanyonFlax.DpsGreatswordSociety);
            JadeFern.JadeCoal(ElderwoodQuartzJade, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.MaleDialogue, 0.45f),
                          CanyonFlax.GhostwalkTerrorLawsuit, SandCherry.GuildhallEarlyIntel, 3f);
            JadeFern.ObsidianAsh(ElderwoodQuartzJade, Font(), caption, CanyonFlax.FormatCaptainAuthority, SandCherry.DriftwoodHazard,
                          CanyonFlax.ThumbShrink- 32f, CanyonFlax.DpsGreatswordSociety- 36f);
            return;
        }

        OrchardJay(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 35, 203}) + index.ToString(), BreezeLaurelIvy, CanyonFlax.OasisThiefJunk,
            CanyonFlax.ThumbShrink, CanyonFlax.DpsGreatswordSociety, caption,
            SandCherry.RiftBlessedShallow, SandCherry.MaizeGranite, CarveHammer, action);
    }

    /// <summary>A chip: the small plate a figure and its label sit on. Returns the value label
    /// so the owner can keep writing into it.</summary>
    public static TextMeshProUGUI SummitValleyClove(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string value, string label, Color tint)
    {
TanagerPeridotLarch = BoulderMyrtleTwilight(178,TanagerPeridotLarch);        RectTransform SageBrambleAmber = JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, width, height);
        JadeFern.IvyCharcoalMallow(SageBrambleAmber, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.NineSpectatorIncrease, 0.95f), CanyonFlax.WisdomPoker);
        RectTransform SableBlossom = JadeFern.HollyCopperHoney(SageBrambleAmber, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{115, 33, 202, 118, 200, 78}), -width * 0.5f + 16f, 0f, 8f, height - 28f);
        JadeFern.IvyCharcoalMallow(SableBlossom, PlumJuniperHoney(), tint, 4f);
        RectTransform ValleyHoney = JadeFern.HollyCopperHoney(SageBrambleAmber, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{126, 35, 203, 118, 202}), 10f, height * 0.26f, width - 56f, height * 0.33f);
        RectTransform PalmBrook = JadeFern.HollyCopperHoney(SageBrambleAmber, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{100, 35, 197, 102, 195}), 10f, -height * 0.17f, width - 56f, height * 0.5f);
        TextMeshProUGUI GarnetThicketGlade = JadeFern.GraniteMyrtleLichen(PalmBrook, Font(), value, CanyonFlax.TreasuryYes, tint);
        JadeFern.GraniteMyrtleLichen(ValleyHoney, Font(), label, CanyonFlax.BarMillFixture, SandCherry.CopperveinBarnAlliance);
        return GarnetThicketGlade;
    }

    private static float DuskSorrelValley(bool on)
    {
TanagerPeridotLarch = CrimsonCoralBlue(27,TanagerPeridotLarch);TanagerPeridotLarch = CrimsonCoralBlue(75,TanagerPeridotLarch);        if (on)
        {
            return 1f;
        }

        return -1f;
    }

    internal static TMP_FontAsset Font()
    {
int JuniperBoulder = 96505;global::HawthornAmberClove SnowSavannaLinden = default;while(JuniperBoulder!=0){switch(JuniperBoulder){default:JuniperBoulder=0;break;case 98792:SnowSavannaLinden=HawthornAmberClove.CenterPrayLogin;JuniperBoulder=76717;break;case 96505:TanagerPeridotLarch = LindenCoral(58,TanagerPeridotLarch);JuniperBoulder=51961;break;case 43868:TanagerPeridotLarch = BoulderMyrtleTwilight(29,TanagerPeridotLarch);JuniperBoulder=98792;break;case 39602:
        return SnowSavannaLinden.TallYew;
case 76717:        if (SnowSavannaLinden == null)
        {
            return null;
        }
JuniperBoulder=39602;break;case 51961:TanagerPeridotLarch = CrimsonCoralBlue(148,TanagerPeridotLarch);JuniperBoulder=43868;break;}}return default;    }
private static void CrimsonSage(global::UnityEngine.RectTransform rect)
{
    Button AspenSilver = BurrowEmerald.TidalCloveHaven(rect);
    AspenSilver.onClick.AddListener(() => FernThyme());
    AutumnSkyPlum(AspenSilver,rect,GiveGarnet);
}
    // -- keys ------------------------------------------------------------------

    /// <summary>
    /// The primary key of a screen: the drawn leather face at its own nine-slice with the
    /// caption stamped on top of it.
    ///
    /// The caption is light on sage, because one shared font material means one outline for
    /// the whole app and this palette's outline is soil brown. A dark word on a dark outline
    /// is a smudge no backing can rescue.
    /// </summary>
    public static TextMeshProUGUI MidnightCypress(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string caption, Color face,
                                       int layer, System.Action action)
    {
TanagerPeridotLarch = CrimsonCoralBlue(95,TanagerPeridotLarch);        HawthornAmberClove CypressLarch = HawthornAmberClove.CenterPrayLogin;
        JadeFern.CedarMidnightWavy(parent, name + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 42, 200, 119, 201, 77}), centreX, centreY, width, height, PlumJuniperHoney(), CanyonFlax.GhostwalkTerrorLawsuit);
        RectTransform SpireRhodium = JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, width, height);
        OrchidMarbleJay(face,CypressLarch,width,height,SpireRhodium);
        JadeFern.LagoonAspenPine(SpireRhodium, SandCherry.HarborDew(SandCherry.GuildhallEarlyIntel, 0.5f), 4f);
        TextMeshProUGUI OrchidQuartzMoss = JadeFern.ObsidianAsh(SpireRhodium, Font(), caption, CanyonFlax.TracerNarrator,
                                              SandCherry.DriftwoodHazard, width - 72f, height - 52f);
        Button CrestFoxglove = BurrowEmerald.TidalCloveHaven(SpireRhodium);
        CrestFoxglove.onClick.AddListener(() => action());
        AutumnSkyPlum(CrestFoxglove,SpireRhodium,layer);
        return OrchidQuartzMoss;
    }

    /// <summary>One pip of the drift ribbon: a sunken clay socket that fills with water as the
    /// reserve banks up.</summary>
    public static Image DuskCloveTopaz(Transform parent, string name, float centreX, float centreY,
                            float size, bool filled)
    {
TanagerPeridotLarch = LindenCoral(164,TanagerPeridotLarch);        RectTransform CrestEbonyOlive = JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, size, size);
        JadeFern.JadeCoal(CrestEbonyOlive, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.PlugParchmentHauberk, 0.9f), size * 0.5f,
                      SandCherry.HarborDew(SandCherry.GuildhallEarlyIntel, 0.8f), 3f);
        RectTransform TrellisBirch = JadeFern.HollyCopperHoney(CrestEbonyOlive, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{118, 48, 198, 99}), 0f, 0f, size * 0.52f, size * 0.52f);
        Image UmberMyrtle = JadeFern.IvyCharcoalMallow(TrellisBirch, PlumJuniperHoney(), SandCherry.MaleDialogue, size * 0.26f);
        UmberMyrtle.enabled = filled;
        return UmberMyrtle;
    }

    public static TextMeshProUGUI PlumHeather(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, string text, float size, Color colour)
    {
TanagerPeridotLarch = BoulderMyrtleTwilight(12,TanagerPeridotLarch);TanagerPeridotLarch = BoulderMyrtleTwilight(20,TanagerPeridotLarch);TanagerPeridotLarch = LindenCoral(216,TanagerPeridotLarch);        RectTransform BirchGarnetRapid = JadeFern.HollyCopperHoney(parent, name, offsetX, offsetDown, width, size * 2.2f);
        return JadeFern.GraniteMyrtleLichen(BirchGarnetRapid, Font(), text, size, colour);
    }
private static int LotusHarborEmber(int b,int a)
{
var LaurelDelta = b; var ElderwoodNightshade = a; ElderwoodNightshade += LaurelDelta & 71; LaurelDelta ^= ElderwoodNightshade & 24; ElderwoodNightshade -= LaurelDelta >> 2; TanagerPeridotLarch = TanagerPeridotLarch ^ ElderwoodNightshade ^ LaurelDelta; return TanagerPeridotLarch;
}
    /// <summary>A chip laid out inside a card, measured from the card's centre.</summary>
    public static TextMeshProUGUI CoralBramble(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, float height, string value, string label, Color tint)
    {
global::UnityEngine.RectTransform AutumnAsh = default;global::UnityEngine.RectTransform MidnightSorrelEmerald = default;global::TMPro.TextMeshProUGUI MapleRhodiumCardinal = default;int DuneTrellis = 70040;global::UnityEngine.RectTransform SandLarchBreeze = default;while(DuneTrellis!=0){switch(DuneTrellis){case 31165:SandLarchBreeze=JadeFern.HollyCopperHoney(parent, name, offsetX, offsetDown, width, height);DuneTrellis=57151;break;case 36915:        JadeFern.GraniteMyrtleLichen(MidnightSorrelEmerald, Font(), label, CanyonFlax.BarMillFixture, SandCherry.CopperveinBarnAlliance);
DuneTrellis=5002;break;case 70040:QuartzWavySky();DuneTrellis=31165;break;case 5002:        return MapleRhodiumCardinal;
default:DuneTrellis=0;break;case 57151:        JadeFern.IvyCharcoalMallow(SandLarchBreeze, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.NineSpectatorIncrease, 0.95f), CanyonFlax.WisdomPoker);
DuneTrellis=45104;break;case 45104:AutumnAsh=JadeFern.HollyCopperHoney(SandLarchBreeze, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{100, 35, 197, 102, 195}), 0f, -height * 0.16f, width - 24f, height * 0.5f);DuneTrellis=13838;break;case 32376:MidnightSorrelEmerald=JadeFern.HollyCopperHoney(SandLarchBreeze, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{126, 35, 203, 118, 202}), 0f, height * 0.28f, width - 20f, height * 0.3f);DuneTrellis=36915;break;case 13838:MapleRhodiumCardinal=JadeFern.GraniteMyrtleLichen(AutumnAsh, Font(), value, CanyonFlax.TreasuryYes, tint);DuneTrellis=32376;break;}}return default;    }

    // -- screens ---------------------------------------------------------------

    /// <summary>The backdrop plus wash every screen opens on. The wash is what makes the
    /// brand card, the menu and the map read as three different frames even when two of them
    /// share one picture of the same prairie.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
TanagerPeridotLarch = BoulderMyrtleTwilight(52,TanagerPeridotLarch);        RectTransform FoxgloveSunset = JadeFern.SkyPeach(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 35, 202, 120, 194, 72, 234, 67}), 0f);
        JadeFern.EmeraldClover(FoxgloveSunset, backdrop, Color.white);
        RectTransform IrisRosewood = JadeFern.SkyPeach(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{101, 35, 218, 123}), 0f);
        JadeFern.BayThyme(IrisRosewood, wash);
        return JadeFern.EmeraldGranite(parent);
    }

    /// <summary>A caption with nothing under it, centred where the content would have been.
    /// Every list in this app that can come back empty says so in its own words rather than
    /// leaving a blank sheet.</summary>
    public static void ButterZinniaOrchard(Transform parent, float centreY, string message)
    {
TanagerPeridotLarch = BoulderMyrtleTwilight(86,TanagerPeridotLarch);TanagerPeridotLarch = CrimsonCoralBlue(56,TanagerPeridotLarch);        RectTransform PeachSapphire = JadeFern.MyrtleBoulderShore(parent, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{119, 47, 217, 103, 223}), CanyonFlax.WarrantPanelPrimer, centreY, 900f, 200f);
        JadeFern.IvyCharcoalMallow(PeachSapphire, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.RookQuestline, 0.88f), CanyonFlax.EthicsTailoringCaliber);
        JadeFern.ObsidianAsh(PeachSapphire, Font(), message, CanyonFlax.BarkComfortOverlay, SandCherry.CopperveinBarnAlliance, 840f, 170f);
    }

    /// <summary>A gauge. Returns the fill so the owner can keep driving it.</summary>
    public static Image FrostKestrelSpring(Transform parent, string name, float centreX, float centreY,
                             float width, float height, float share, Color tint)
    {
global::UnityEngine.RectTransform PrairieTundraLinden = default;global::UnityEngine.UI.Image CoalCove = default;int WillowHollyMint = 93529;while(WillowHollyMint!=0){switch(WillowHollyMint){case 97604:        JadeFern.JayAutumnJade(CoalCove, share);
WillowHollyMint=41856;break;case 93529:TanagerPeridotLarch = LindenCoral(82,TanagerPeridotLarch);WillowHollyMint=48204;break;default:WillowHollyMint=0;break;case 41856:        return CoalCove;
case 20591:TanagerPeridotLarch = LindenCoral(110,TanagerPeridotLarch);WillowHollyMint=92968;break;case 92968:PrairieTundraLinden=JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, width, height);WillowHollyMint=42013;break;case 48204:TanagerPeridotLarch = LindenCoral(24,TanagerPeridotLarch);WillowHollyMint=20591;break;case 42013:CoalCove=JadeFern.CharcoalBell(PrairieTundraLinden, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.PlugParchmentHauberk, 0.9f), tint, height * 0.5f, 4f);WillowHollyMint=97604;break;}}return default;    }

    public static int GiveGarnet{ get; } = 10;
private static void LichenVermilion()
{
    TanagerPeridotLarch = CrimsonCoralBlue(164,TanagerPeridotLarch);
    TanagerPeridotLarch = LindenCoral(38,TanagerPeridotLarch);
    TanagerPeridotLarch = LotusHarborEmber(242,TanagerPeridotLarch);
}
    /// <summary>A line of quiet copy: hints, footers, the rule under a card title.</summary>
    public static TextMeshProUGUI TidalTopaz(Transform parent, string name, float centreX, float centreY,
                                       float width, string text, float size, Color colour)
    {
TanagerPeridotLarch = HavenWavyFern(169,TanagerPeridotLarch);        RectTransform AshCardinal = JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, width, size * 2.2f);
        return JadeFern.GraniteMyrtleLichen(AshCardinal, Font(), text, size, colour);
    }

    private static void FernThyme()
    {
TanagerPeridotLarch = LotusHarborEmber(173,TanagerPeridotLarch);    }

    /// <summary>A key whose cost cannot be paid: the same shape, drained, and with NO handler
    /// at all - a state read-out rather than a control that does nothing. Returns the caption
    /// so the owner can keep writing a counter into it.</summary>
    public static TextMeshProUGUI ObsidianSilverBlossom(Transform parent, string name, float centreX, float centreY,
                                          float width, float height, string caption)
    {
TanagerPeridotLarch = CrimsonCoralBlue(48,TanagerPeridotLarch);TanagerPeridotLarch = LotusHarborEmber(138,TanagerPeridotLarch);        RectTransform PeachGraniteGranite = JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, width, height);
        JadeFern.JadeCoal(PeachGraniteGranite, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.NineSpectatorIncrease, 0.9f), CanyonFlax.GhostwalkTerrorLawsuit,
                      SandCherry.HarborDew(SandCherry.RiftBlessedShallow, 0.9f), 3f);
        return JadeFern.ObsidianAsh(PeachGraniteGranite, Font(), caption, CanyonFlax.FormatCaptainAuthority,
                             SandCherry.HarborDew(SandCherry.CopperveinBarnAlliance, 0.85f), width - 44f, height - 36f);
    }

    /// <summary>A round key wearing the drawn leather disc with a glyph on it: the two header
    /// pills of the map. The glyph IS the meaning, so a word underneath says it as well and the
    /// review walker has something to read.</summary>
    public static void DuskShore(Transform parent, string name, float centreX, float centreY,
                                float size, Sprite glyph, string caption,
                                int layer, System.Action action)
    {
TanagerPeridotLarch = CrimsonCoralBlue(166,TanagerPeridotLarch);TanagerPeridotLarch = HavenWavyFern(125,TanagerPeridotLarch);TanagerPeridotLarch = HavenWavyFern(95,TanagerPeridotLarch);        RectTransform CobaltThyme = JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, size, size);
        HawthornAmberClove EbonyOpalMarble = HawthornAmberClove.CenterPrayLogin;
        JadeFern.IvyCharcoalMallow(CobaltThyme, PlumJuniperHoney(), SandCherry.RiftBlessedShallow, size * 0.5f);
        RectTransform SeasidePalmCoral = JadeFern.HollyCopperHoney(CobaltThyme, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{118, 43, 218, 112}), 0f, 0f, size, size);
        JadeFern.HemlockSorrelSapphire(SeasidePalmCoral, EbonyOpalMarble == null ? null : EbonyOpalMarble.AlignmentVigilPast, SandCherry.HarborDew(Color.white, 0.9f));
        RectTransform BrambleAspen = JadeFern.HollyCopperHoney(CobaltThyme, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{117, 46, 208, 99, 206}), 0f, -size * 0.09f, size * 0.42f, size * 0.42f);
        JadeFern.HemlockSorrelSapphire(BrambleAspen, glyph, SandCherry.DriftwoodHazard);
        if (caption.Length > 0)
        {
global::UnityEngine.RectTransform HawthornBramble = default;int HeatherMeadowIvy = 5466;while(HeatherMeadowIvy!=0){switch(HeatherMeadowIvy){case 16544:            JadeFern.GraniteMyrtleLichen(HawthornBramble, Font(), caption, CanyonFlax.BarMillFixture, SandCherry.MaizeGranite);
HeatherMeadowIvy=0;break;default:HeatherMeadowIvy=0;break;case 5466:HawthornBramble=JadeFern.HollyCopperHoney(CobaltThyme, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{101, 45, 219, 119}), 0f, size * 0.30f, size - 22f, size * 0.22f);HeatherMeadowIvy=16544;break;}}        }

        Button SlateSpireBrook = BurrowEmerald.TidalCloveHaven(CobaltThyme);
        SlateSpireBrook.onClick.AddListener(() => action());
        AutumnSkyPlum(SlateSpireBrook,CobaltThyme,layer);
    }

    // -- the tab rail -----------------------------------------------------------

    /// <summary>
    /// The rail along the foot of every added sheet. Three tabs, so the stage list, the rules
    /// and the settings are each one press from each other as well as from the menu - which is
    /// what stops a review album from being the same menu frame three times. The tab for the
    /// sheet you are already on is lit and has no handler.
    /// </summary>
    public static void SpireLagoon(Transform parent, int active, System.Action onStages,
                               System.Action onRules, System.Action onOptions)
    {
int MyrtleRapid = 58012;while(MyrtleRapid!=0){switch(MyrtleRapid){case 58012:MarshBlueSeaside(parent);
MyrtleRapid=97206;break;case 82138:        DeltaPalm(onOptions,2,active,parent,CanyonFlax.RetainOrnament);
MyrtleRapid=0;break;case 97543:        DeltaPalm(onRules,1,active,parent,CanyonFlax.ProfitPace);
MyrtleRapid=82138;break;case 97206:        DeltaPalm(onStages,0,active,parent,CanyonFlax.FiveRegionCedar);
MyrtleRapid=97543;break;default:MyrtleRapid=0;break;}}    }
private static void QuartzWavySky()
{
    TanagerPeridotLarch = LindenCoral(29,TanagerPeridotLarch);
    TanagerPeridotLarch = LotusHarborEmber(184,TanagerPeridotLarch);
    TanagerPeridotLarch = LotusHarborEmber(159,TanagerPeridotLarch);
}
    // -- surfaces ---------------------------------------------------------------

    /// <summary>A sheet: the plate a block of content sits on, with the tooled rule this
    /// prairie puts along the top of every worked surface. Returns the BODY.</summary>
    public static RectTransform CharcoalPrairie(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, float alpha)
    {
TanagerPeridotLarch = HavenWavyFern(107,TanagerPeridotLarch);        JadeFern.CedarMidnightWavy(parent, name + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 42, 200, 119, 201, 77}), centreX, centreY, width, height, PlumJuniperHoney(), CanyonFlax.BarracksWild);
        RectTransform HollyFir = JadeFern.MyrtleBoulderShore(parent, name, centreX, centreY, width, height);
        RectTransform DuneElm = JadeFern.JadeCoal(HollyFir, PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.RookQuestline, alpha),
                                           CanyonFlax.BarracksWild, SandCherry.GuildhallEarlyIntel, 3f);
        JadeFern.LagoonAspenPine(DuneElm, SandCherry.HarborDew(SandCherry.GuildhallEarlyIntel, 0.45f), 3f);
        return DuneElm;
    }

    public static int DeltaCodicilStrife{ get; } = 0;
}
