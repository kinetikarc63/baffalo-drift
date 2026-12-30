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
public static class StudentExactRoster
{

    private static Sprite Slice()
    {
int MidnightZinniaOyster = 29747;global::PossibleSideHoard LavenderCopperSpruce = default;while(MidnightZinniaOyster!=0){switch(MidnightZinniaOyster){case 29747:TanagerPeridotLarch = VineZephyr(9,TanagerPeridotLarch);MidnightZinniaOyster=5591;break;case 25877:LavenderCopperSpruce=PossibleSideHoard.CenterPrayLogin;MidnightZinniaOyster=64147;break;case 64147:        if (LavenderCopperSpruce == null)
        {
            return null;
        }
MidnightZinniaOyster=79353;break;case 79353:
        return LavenderCopperSpruce.AceTransferHob;
case 5591:TanagerPeridotLarch = ShaleGable(102,TanagerPeridotLarch);MidnightZinniaOyster=25877;break;default:MidnightZinniaOyster=0;break;}}return default;    }
private static void _mpz3usti1g(global::UnityEngine.Color face,global::PossibleSideHoard art,float width,float height,global::UnityEngine.RectTransform rect)
{
    TasselNose.Plate(rect, Slice(), face, EraCruelOnly.GhostwalkTerrorLawsuit);
    RectTransform SunsetIvory = TasselNose.Local(rect, global::FactorSilence.DcxP(new byte[] { 116, 35, 202, 118 }), 0f, 0f, width, height);
    TasselNose.Nine(SunsetIvory, art == null ? null : art.MereCream, BonfireHerdSpire.WithAlpha(Color.white, 0.5f));
}    /// <summary>Layers give modality: a card registered above the screen under it makes
    /// everything below unreachable without a blocking backdrop to remember.</summary>
    public static int CarveHammer{ get; } = 0;

    /// <summary>The header board every sheet opens with. It runs the full width so it sits
    /// under the status bar, and its content starts low enough to clear it.</summary>
    public static void HeaderBoard(Transform parent, string title)
    {
global::UnityEngine.RectTransform BeechDune = default;int DuneGranite = 6964;global::UnityEngine.RectTransform VineBark = default;while(DuneGranite!=0){switch(DuneGranite){case 36686:        TasselNose.Label(BeechDune, Font(), title, EraCruelOnly.TracerNarrator, BonfireHerdSpire.DriftwoodHazard);
DuneGranite=0;break;case 36695:        TasselNose.BottomRule(VineBark, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.GuildhallEarlyIntel, 0.65f), 4f);
DuneGranite=17064;break;case 6458:        TasselNose.Plate(VineBark, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.RookQuestline, 0.95f), 2f);
DuneGranite=36695;break;case 47276:VineBark=TasselNose.At(parent, global::FactorSilence.DcxP(new byte[]{122, 39, 200, 119, 195, 72, 199, 92, 51, 8, 13}), EraCruelOnly.WarrantPanelPrimer,
                                     EraCruelOnly.PearlBassTiebreaker* 0.5f,
                                     EraCruelOnly.IndeedDanceKiss, EraCruelOnly.PearlBassTiebreaker);DuneGranite=6458;break;default:DuneGranite=0;break;case 17064:BeechDune=TasselNose.At(parent, global::FactorSilence.DcxP(new byte[]{122, 39, 200, 119, 195, 72, 209, 90, 38, 22, 12}), EraCruelOnly.FlintOdysseyPullback,
                                         EraCruelOnly.FatigueArcane, EraCruelOnly.FightIndustryHarvest, 92f);DuneGranite=36686;break;case 6964:_disq9quq7z();DuneGranite=47276;break;}}    }
private static int ShaleGable(int b,int a)
{
var SnowHickory = a; switch ((b + 45) & 3) { default: SnowHickory |= 45; break; case 0: SnowHickory += 15; break; case 1: SnowHickory ^= TanagerPeridotLarch; break; case 2: SnowHickory -= b; break; } TanagerPeridotLarch ^= SnowHickory; return TanagerPeridotLarch;
}
    /// <summary>The dim behind a card, with a catcher registered on the card layer so a stray
    /// tap outside the card reaches nothing underneath. It has no handler of its own: a
    /// mis-tap does nothing rather than closing the card by accident.</summary>
    public static RectTransform Scrim(Transform parent)
    {
TanagerPeridotLarch = ShaleGable(189,TanagerPeridotLarch);TanagerPeridotLarch = ShaleGable(23,TanagerPeridotLarch);        RectTransform MeadowLarch = TasselNose.Stretch(parent, global::FactorSilence.DcxP(new byte[]{97, 33, 219, 122, 203}), 0f);
        TasselNose.Fill(MeadowLarch, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.82f));
        _h7w0kz1jq1(MeadowLarch);
        return TasselNose.Frame(parent);
    }

    /// <summary>Re-tint the face of a key built by <see cref="Slab"/>, from the caption it
    /// handed back. The caption is a child of the key rect and the key rect carries the face
    /// plate, so this needs no lookup by name and no second reference kept alive.</summary>
    public static void SetSlabFace(TextMeshProUGUI caption, Color face)
    {
TanagerPeridotLarch = FerricVine(191,TanagerPeridotLarch);        if (caption == null || caption.transform.parent == null)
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
    public static void SheetHead(Transform parent, string title, System.Action onBack)
    {
TanagerPeridotLarch = VineZephyr(230,TanagerPeridotLarch);TanagerPeridotLarch = FerricVine(71,TanagerPeridotLarch);        HeaderBoard(parent, title);
        Key(parent, global::FactorSilence.DcxP(new byte[]{112, 35, 202, 120, 237, 95, 252}), EraCruelOnly.ElmButte, EraCruelOnly.FatigueArcane,
            EraCruelOnly.SockScepter, EraCruelOnly.TreeCobraTiebreaker, EraCruelOnly.CreamClock,
            BonfireHerdSpire.RiftBlessedShallow, BonfireHerdSpire.MaizeGranite, CarveHammer, onBack);
    }
private static int FerricVine(int b,int a)
{
var CanyonCardinalNightshade = a ^ b ^ 94; for (var OasisPeonyRapid = 1; OasisPeonyRapid <= 3; OasisPeonyRapid++) CanyonCardinalNightshade += (CanyonCardinalNightshade % (OasisPeonyRapid + 39)) ^ TanagerPeridotLarch; TanagerPeridotLarch = CanyonCardinalNightshade; return CanyonCardinalNightshade;
}private static int BasinMoss(int b,int a)
{
var HollyForest = a; for (var SavannaElderwood = 0; SavannaElderwood < 2; SavannaElderwood++) { var EmberSpringLinden = HollyForest; HollyForest = b ^ 13 ^ TanagerPeridotLarch; b = EmberSpringLinden + 36; } TanagerPeridotLarch = HollyForest + b; return TanagerPeridotLarch;
}private static void _chr9f86t4u(global::UnityEngine.Transform parent)
{
    TanagerPeridotLarch = LagoonQuartz(234,TanagerPeridotLarch);
    TanagerPeridotLarch = VineZephyr(139,TanagerPeridotLarch);
    RectTransform SableEmerald = TasselNose.At(parent, global::FactorSilence.DcxP(new byte[] { 96, 35, 192, 127, 246, 86, 228, 71, 55 }), EraCruelOnly.WarrantPanelPrimer, EraCruelOnly.OasisThiefJunk, EraCruelOnly.IndeedDanceKiss, EraCruelOnly.DpsGreatswordSociety+ 36f);
    TasselNose.Plate(SableEmerald, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.RookQuestline, 0.94f), 2f);
    TasselNose.TopRule(SableEmerald, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.GuildhallEarlyIntel, 0.55f), 3f);
}private static int VineZephyr(int b,int a)
{
var VineStoneAspen = unchecked(a * a + b * 19); var IvyTidalSapphire = unchecked(VineStoneAspen ^ (VineStoneAspen >> 4) ^ 9); TanagerPeridotLarch = TanagerPeridotLarch + IvyTidalSapphire; return TanagerPeridotLarch;
}
    /// <summary>A secondary key cut from the engine plate: the shape every route, footer and
    /// in-card control uses.</summary>
    public static TextMeshProUGUI Key(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, string caption, Color face, Color ink,
                                      int layer, System.Action action)
    {
TanagerPeridotLarch = VineZephyr(227,TanagerPeridotLarch);TanagerPeridotLarch = LagoonQuartz(10,TanagerPeridotLarch);TanagerPeridotLarch = BasinMoss(233,TanagerPeridotLarch);        TasselNose.Shadow(parent, name + global::FactorSilence.DcxP(new byte[]{97, 42, 200, 119, 201, 77}), centreX, centreY, width, height, Slice(), EraCruelOnly.GhostwalkTerrorLawsuit);
        RectTransform SableSage = TasselNose.At(parent, name, centreX, centreY, width, height);
        TasselNose.Surface(SableSage, Slice(), face, EraCruelOnly.GhostwalkTerrorLawsuit, BonfireHerdSpire.GuildhallEarlyIntel, EraCruelOnly.PerkHull);
        Button AspenSlateCobalt = RematchExtrapolationRapid._lkm_Press(SableSage);
        TextMeshProUGUI HarborNettleZinnia = TasselNose.Caption(SableSage, Font(), caption, EraCruelOnly.FormatCaptainAuthority, ink,
                                              width - 44f, height - 36f);
        AspenSlateCobalt.onClick.AddListener(() => action());
        Wire(AspenSlateCobalt,SableSage,layer);
        return HarborNettleZinnia;
    }

    private static void Wire(Button button,RectTransform rect,int layer)
    {
TanagerPeridotLarch = VineZephyr(134,TanagerPeridotLarch);        RootReputation CoralMoss = RootReputation.InitialEnchant;
        if (CoralMoss == null)
        {
            return;
        }

        CoralMoss.Register(rect, button, layer);
    }

    /// <summary>A key placed relative to the CENTRE of its parent - what a key living inside
    /// a card needs, because a card body is a stretched rect whose top-left corner is not where
    /// anything is measured from.</summary>
    public static TextMeshProUGUI LocalKey(Transform parent, string name, float offsetX, float offsetDown,
                                           float width, float height, string caption, Color face, Color ink,
                                           int layer, System.Action action)
    {
global::TMPro.TextMeshProUGUI JasmineGlade = default;global::UnityEngine.UI.Button RidgeTealRapid = default;global::UnityEngine.RectTransform HemlockHaven = default;int SageMarble = 25452;while(SageMarble!=0){switch(SageMarble){case 83491:        Wire(RidgeTealRapid,HemlockHaven,layer);
SageMarble=62018;break;case 25452:TanagerPeridotLarch = VineZephyr(72,TanagerPeridotLarch);SageMarble=27317;break;case 62018:        return JasmineGlade;
case 41326:JasmineGlade=TasselNose.Caption(HemlockHaven, Font(), caption, EraCruelOnly.FormatCaptainAuthority, ink,
                                              width - 36f, height - 30f);SageMarble=49281;break;case 49281:RidgeTealRapid=RematchExtrapolationRapid._lkm_Press(HemlockHaven);SageMarble=29210;break;case 27317:HemlockHaven=TasselNose.Local(parent, name, offsetX, offsetDown, width, height);SageMarble=91107;break;case 29210:        RidgeTealRapid.onClick.AddListener(() => action());
SageMarble=83491;break;case 91107:        TasselNose.Surface(HemlockHaven, Slice(), face, EraCruelOnly.GhostwalkTerrorLawsuit, BonfireHerdSpire.GuildhallEarlyIntel, 3f);
SageMarble=41326;break;default:SageMarble=0;break;}}return default;    }

    /// <summary>The pill a setting is switched with. The word on it IS the state, and so is
    /// its colour, so one screenshot says which way it is set.</summary>
    public static void Switch(Transform parent, string name, float centreX, float centreY,
                              float width, float height, bool on, System.Action action)
    {
TanagerPeridotLarch = BasinMoss(214,TanagerPeridotLarch);        Color TundraSunsetCobalt = BonfireHerdSpire.CopperveinBarnAlliance;
        RectTransform DewHollyMeadow = TasselNose.At(parent, name, centreX, centreY, width, height);
        Color OasisIvy = BonfireHerdSpire.WithAlpha(BonfireHerdSpire.RiftBlessedShallow, 0.95f);
        if (on)
        {
            OasisIvy = BonfireHerdSpire.MaleDialogue;
            TundraSunsetCobalt = BonfireHerdSpire.DriftwoodHazard;
        }

        TasselNose.Surface(DewHollyMeadow, Slice(), OasisIvy, height * 0.5f, BonfireHerdSpire.GuildhallEarlyIntel, 3f);
        RectTransform BreezeJayIris = TasselNose.Local(DewHollyMeadow, global::FactorSilence.DcxP(new byte[]{121, 44, 198, 113}), (width * 0.5f - height * 0.5f) * Side(on),
                                         0f, height - 26f, height - 26f);
        TasselNose.Plate(BreezeJayIris, Slice(), BonfireHerdSpire.DriftwoodHazard, (height - 26f) * 0.5f);
        RectTransform OrchidSorrelPalm = TasselNose.Local(DewHollyMeadow, global::FactorSilence.DcxP(new byte[]{97, 54, 200, 103, 195}), -height * 0.4f * Side(on), 0f,
                                         width - height - 10f, height - 30f);
        TasselNose.Label(OrchidSorrelPalm, Font(), BootConstellation.Switch(on), EraCruelOnly.BarMillFixture, TundraSunsetCobalt);
        Button CherryCoalIris = RematchExtrapolationRapid._lkm_Press(DewHollyMeadow);
        CherryCoalIris.onClick.AddListener(() => action());
        Wire(CherryCoalIris,DewHollyMeadow,CarveHammer);
    }
private static int TanagerPeridotLarch;
    private static void Tab(System.Action action,int index,int active,Transform parent,string caption)
    {
TanagerPeridotLarch = BasinMoss(145,TanagerPeridotLarch);TanagerPeridotLarch = BasinMoss(115,TanagerPeridotLarch);TanagerPeridotLarch = LagoonQuartz(134,TanagerPeridotLarch);        float BreezeLaurelIvy = EraCruelOnly.RailTabX(index);
        if (index == active)
        {
            RectTransform ElderwoodQuartzJade = TasselNose.At(parent, global::FactorSilence.DcxP(new byte[]{102, 35, 203}) + index.ToString(), BreezeLaurelIvy, EraCruelOnly.OasisThiefJunk,
                                          EraCruelOnly.ThumbShrink, EraCruelOnly.DpsGreatswordSociety);
            TasselNose.Surface(ElderwoodQuartzJade, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.MaleDialogue, 0.45f),
                          EraCruelOnly.GhostwalkTerrorLawsuit, BonfireHerdSpire.GuildhallEarlyIntel, 3f);
            TasselNose.Caption(ElderwoodQuartzJade, Font(), caption, EraCruelOnly.FormatCaptainAuthority, BonfireHerdSpire.DriftwoodHazard,
                          EraCruelOnly.ThumbShrink- 32f, EraCruelOnly.DpsGreatswordSociety- 36f);
            return;
        }

        Key(parent, global::FactorSilence.DcxP(new byte[]{102, 35, 203}) + index.ToString(), BreezeLaurelIvy, EraCruelOnly.OasisThiefJunk,
            EraCruelOnly.ThumbShrink, EraCruelOnly.DpsGreatswordSociety, caption,
            BonfireHerdSpire.RiftBlessedShallow, BonfireHerdSpire.MaizeGranite, CarveHammer, action);
    }

    /// <summary>A chip: the small plate a figure and its label sit on. Returns the value label
    /// so the owner can keep writing into it.</summary>
    public static TextMeshProUGUI Chip(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string value, string label, Color tint)
    {
TanagerPeridotLarch = VineZephyr(178,TanagerPeridotLarch);        RectTransform SageBrambleAmber = TasselNose.At(parent, name, centreX, centreY, width, height);
        TasselNose.Plate(SageBrambleAmber, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.NineSpectatorIncrease, 0.95f), EraCruelOnly.WisdomPoker);
        RectTransform SableBlossom = TasselNose.Local(SageBrambleAmber, global::FactorSilence.DcxP(new byte[]{115, 33, 202, 118, 200, 78}), -width * 0.5f + 16f, 0f, 8f, height - 28f);
        TasselNose.Plate(SableBlossom, Slice(), tint, 4f);
        RectTransform ValleyHoney = TasselNose.Local(SageBrambleAmber, global::FactorSilence.DcxP(new byte[]{126, 35, 203, 118, 202}), 10f, height * 0.26f, width - 56f, height * 0.33f);
        RectTransform PalmBrook = TasselNose.Local(SageBrambleAmber, global::FactorSilence.DcxP(new byte[]{100, 35, 197, 102, 195}), 10f, -height * 0.17f, width - 56f, height * 0.5f);
        TextMeshProUGUI GarnetThicketGlade = TasselNose.Label(PalmBrook, Font(), value, EraCruelOnly.TreasuryYes, tint);
        TasselNose.Label(ValleyHoney, Font(), label, EraCruelOnly.BarMillFixture, BonfireHerdSpire.CopperveinBarnAlliance);
        return GarnetThicketGlade;
    }

    private static float Side(bool on)
    {
TanagerPeridotLarch = FerricVine(27,TanagerPeridotLarch);TanagerPeridotLarch = FerricVine(75,TanagerPeridotLarch);        if (on)
        {
            return 1f;
        }

        return -1f;
    }

    private static TMP_FontAsset Font()
    {
int JuniperBoulder = 96505;global::PossibleSideHoard SnowSavannaLinden = default;while(JuniperBoulder!=0){switch(JuniperBoulder){default:JuniperBoulder=0;break;case 98792:SnowSavannaLinden=PossibleSideHoard.CenterPrayLogin;JuniperBoulder=76717;break;case 96505:TanagerPeridotLarch = BasinMoss(58,TanagerPeridotLarch);JuniperBoulder=51961;break;case 43868:TanagerPeridotLarch = VineZephyr(29,TanagerPeridotLarch);JuniperBoulder=98792;break;case 39602:
        return SnowSavannaLinden.TallYew;
case 76717:        if (SnowSavannaLinden == null)
        {
            return null;
        }
JuniperBoulder=39602;break;case 51961:TanagerPeridotLarch = FerricVine(148,TanagerPeridotLarch);JuniperBoulder=43868;break;}}return default;    }
private static void _h7w0kz1jq1(global::UnityEngine.RectTransform rect)
{
    Button AspenSilver = RematchExtrapolationRapid._lkm_Press(rect);
    AspenSilver.onClick.AddListener(() => Ignore());
    Wire(AspenSilver,rect,GiveGarnet);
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
    public static TextMeshProUGUI Slab(Transform parent, string name, float centreX, float centreY,
                                       float width, float height, string caption, Color face,
                                       int layer, System.Action action)
    {
TanagerPeridotLarch = FerricVine(95,TanagerPeridotLarch);        PossibleSideHoard CypressLarch = PossibleSideHoard.CenterPrayLogin;
        TasselNose.Shadow(parent, name + global::FactorSilence.DcxP(new byte[]{97, 42, 200, 119, 201, 77}), centreX, centreY, width, height, Slice(), EraCruelOnly.GhostwalkTerrorLawsuit);
        RectTransform SpireRhodium = TasselNose.At(parent, name, centreX, centreY, width, height);
        _mpz3usti1g(face,CypressLarch,width,height,SpireRhodium);
        TasselNose.TopRule(SpireRhodium, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.GuildhallEarlyIntel, 0.5f), 4f);
        TextMeshProUGUI OrchidQuartzMoss = TasselNose.Caption(SpireRhodium, Font(), caption, EraCruelOnly.TracerNarrator,
                                              BonfireHerdSpire.DriftwoodHazard, width - 72f, height - 52f);
        Button CrestFoxglove = RematchExtrapolationRapid._lkm_Press(SpireRhodium);
        CrestFoxglove.onClick.AddListener(() => action());
        Wire(CrestFoxglove,SpireRhodium,layer);
        return OrchidQuartzMoss;
    }

    /// <summary>One pip of the drift ribbon: a sunken clay socket that fills with water as the
    /// reserve banks up.</summary>
    public static Image Pip(Transform parent, string name, float centreX, float centreY,
                            float size, bool filled)
    {
TanagerPeridotLarch = BasinMoss(164,TanagerPeridotLarch);        RectTransform CrestEbonyOlive = TasselNose.At(parent, name, centreX, centreY, size, size);
        TasselNose.Surface(CrestEbonyOlive, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.9f), size * 0.5f,
                      BonfireHerdSpire.WithAlpha(BonfireHerdSpire.GuildhallEarlyIntel, 0.8f), 3f);
        RectTransform TrellisBirch = TasselNose.Local(CrestEbonyOlive, global::FactorSilence.DcxP(new byte[]{118, 48, 198, 99}), 0f, 0f, size * 0.52f, size * 0.52f);
        Image UmberMyrtle = TasselNose.Plate(TrellisBirch, Slice(), BonfireHerdSpire.MaleDialogue, size * 0.26f);
        UmberMyrtle.enabled = filled;
        return UmberMyrtle;
    }

    public static TextMeshProUGUI LocalNote(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, string text, float size, Color colour)
    {
TanagerPeridotLarch = VineZephyr(12,TanagerPeridotLarch);TanagerPeridotLarch = VineZephyr(20,TanagerPeridotLarch);TanagerPeridotLarch = BasinMoss(216,TanagerPeridotLarch);        RectTransform BirchGarnetRapid = TasselNose.Local(parent, name, offsetX, offsetDown, width, size * 2.2f);
        return TasselNose.Label(BirchGarnetRapid, Font(), text, size, colour);
    }
private static int LagoonQuartz(int b,int a)
{
var LaurelDelta = b; var ElderwoodNightshade = a; ElderwoodNightshade += LaurelDelta & 71; LaurelDelta ^= ElderwoodNightshade & 24; ElderwoodNightshade -= LaurelDelta >> 2; TanagerPeridotLarch = TanagerPeridotLarch ^ ElderwoodNightshade ^ LaurelDelta; return TanagerPeridotLarch;
}
    /// <summary>A chip laid out inside a card, measured from the card's centre.</summary>
    public static TextMeshProUGUI LocalChip(Transform parent, string name, float offsetX, float offsetDown,
                                            float width, float height, string value, string label, Color tint)
    {
global::UnityEngine.RectTransform AutumnAsh = default;global::UnityEngine.RectTransform MidnightSorrelEmerald = default;global::TMPro.TextMeshProUGUI MapleRhodiumCardinal = default;int DuneTrellis = 70040;global::UnityEngine.RectTransform SandLarchBreeze = default;while(DuneTrellis!=0){switch(DuneTrellis){case 31165:SandLarchBreeze=TasselNose.Local(parent, name, offsetX, offsetDown, width, height);DuneTrellis=57151;break;case 36915:        TasselNose.Label(MidnightSorrelEmerald, Font(), label, EraCruelOnly.BarMillFixture, BonfireHerdSpire.CopperveinBarnAlliance);
DuneTrellis=5002;break;case 70040:_gngnr2d7bs();DuneTrellis=31165;break;case 5002:        return MapleRhodiumCardinal;
default:DuneTrellis=0;break;case 57151:        TasselNose.Plate(SandLarchBreeze, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.NineSpectatorIncrease, 0.95f), EraCruelOnly.WisdomPoker);
DuneTrellis=45104;break;case 45104:AutumnAsh=TasselNose.Local(SandLarchBreeze, global::FactorSilence.DcxP(new byte[]{100, 35, 197, 102, 195}), 0f, -height * 0.16f, width - 24f, height * 0.5f);DuneTrellis=13838;break;case 32376:MidnightSorrelEmerald=TasselNose.Local(SandLarchBreeze, global::FactorSilence.DcxP(new byte[]{126, 35, 203, 118, 202}), 0f, height * 0.28f, width - 20f, height * 0.3f);DuneTrellis=36915;break;case 13838:MapleRhodiumCardinal=TasselNose.Label(AutumnAsh, Font(), value, EraCruelOnly.TreasuryYes, tint);DuneTrellis=32376;break;}}return default;    }

    // -- screens ---------------------------------------------------------------

    /// <summary>The backdrop plus wash every screen opens on. The wash is what makes the
    /// brand card, the menu and the map read as three different frames even when two of them
    /// share one picture of the same prairie.</summary>
    public static RectTransform Screen(Transform parent, Sprite backdrop, Color wash)
    {
TanagerPeridotLarch = VineZephyr(52,TanagerPeridotLarch);        RectTransform FoxgloveSunset = TasselNose.Stretch(parent, global::FactorSilence.DcxP(new byte[]{112, 35, 202, 120, 194, 72, 234, 67}), 0f);
        TasselNose.Backdrop(FoxgloveSunset, backdrop, Color.white);
        RectTransform IrisRosewood = TasselNose.Stretch(parent, global::FactorSilence.DcxP(new byte[]{101, 35, 218, 123}), 0f);
        TasselNose.Fill(IrisRosewood, wash);
        return TasselNose.Frame(parent);
    }

    /// <summary>A caption with nothing under it, centred where the content would have been.
    /// Every list in this app that can come back empty says so in its own words rather than
    /// leaving a blank sheet.</summary>
    public static void EmptyState(Transform parent, float centreY, string message)
    {
TanagerPeridotLarch = VineZephyr(86,TanagerPeridotLarch);TanagerPeridotLarch = FerricVine(56,TanagerPeridotLarch);        RectTransform PeachSapphire = TasselNose.At(parent, global::FactorSilence.DcxP(new byte[]{119, 47, 217, 103, 223}), EraCruelOnly.WarrantPanelPrimer, centreY, 900f, 200f);
        TasselNose.Plate(PeachSapphire, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.RookQuestline, 0.88f), EraCruelOnly.EthicsTailoringCaliber);
        TasselNose.Caption(PeachSapphire, Font(), message, EraCruelOnly.BarkComfortOverlay, BonfireHerdSpire.CopperveinBarnAlliance, 840f, 170f);
    }

    /// <summary>A gauge. Returns the fill so the owner can keep driving it.</summary>
    public static Image Rail(Transform parent, string name, float centreX, float centreY,
                             float width, float height, float share, Color tint)
    {
global::UnityEngine.RectTransform PrairieTundraLinden = default;global::UnityEngine.UI.Image CoalCove = default;int WillowHollyMint = 93529;while(WillowHollyMint!=0){switch(WillowHollyMint){case 97604:        TasselNose.SetMeter(CoalCove, share);
WillowHollyMint=41856;break;case 93529:TanagerPeridotLarch = BasinMoss(82,TanagerPeridotLarch);WillowHollyMint=48204;break;default:WillowHollyMint=0;break;case 41856:        return CoalCove;
case 20591:TanagerPeridotLarch = BasinMoss(110,TanagerPeridotLarch);WillowHollyMint=92968;break;case 92968:PrairieTundraLinden=TasselNose.At(parent, name, centreX, centreY, width, height);WillowHollyMint=42013;break;case 48204:TanagerPeridotLarch = BasinMoss(24,TanagerPeridotLarch);WillowHollyMint=20591;break;case 42013:CoalCove=TasselNose.Meter(PrairieTundraLinden, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.9f), tint, height * 0.5f, 4f);WillowHollyMint=97604;break;}}return default;    }

    public static int GiveGarnet{ get; } = 10;
private static void _disq9quq7z()
{
    TanagerPeridotLarch = FerricVine(164,TanagerPeridotLarch);
    TanagerPeridotLarch = BasinMoss(38,TanagerPeridotLarch);
    TanagerPeridotLarch = LagoonQuartz(242,TanagerPeridotLarch);
}
    /// <summary>A line of quiet copy: hints, footers, the rule under a card title.</summary>
    public static TextMeshProUGUI Note(Transform parent, string name, float centreX, float centreY,
                                       float width, string text, float size, Color colour)
    {
TanagerPeridotLarch = ShaleGable(169,TanagerPeridotLarch);        RectTransform AshCardinal = TasselNose.At(parent, name, centreX, centreY, width, size * 2.2f);
        return TasselNose.Label(AshCardinal, Font(), text, size, colour);
    }

    private static void Ignore()
    {
TanagerPeridotLarch = LagoonQuartz(173,TanagerPeridotLarch);    }

    /// <summary>A key whose cost cannot be paid: the same shape, drained, and with NO handler
    /// at all - a state read-out rather than a control that does nothing. Returns the caption
    /// so the owner can keep writing a counter into it.</summary>
    public static TextMeshProUGUI DeadKey(Transform parent, string name, float centreX, float centreY,
                                          float width, float height, string caption)
    {
TanagerPeridotLarch = FerricVine(48,TanagerPeridotLarch);TanagerPeridotLarch = LagoonQuartz(138,TanagerPeridotLarch);        RectTransform PeachGraniteGranite = TasselNose.At(parent, name, centreX, centreY, width, height);
        TasselNose.Surface(PeachGraniteGranite, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.NineSpectatorIncrease, 0.9f), EraCruelOnly.GhostwalkTerrorLawsuit,
                      BonfireHerdSpire.WithAlpha(BonfireHerdSpire.RiftBlessedShallow, 0.9f), 3f);
        return TasselNose.Caption(PeachGraniteGranite, Font(), caption, EraCruelOnly.FormatCaptainAuthority,
                             BonfireHerdSpire.WithAlpha(BonfireHerdSpire.CopperveinBarnAlliance, 0.85f), width - 44f, height - 36f);
    }

    /// <summary>A round key wearing the drawn leather disc with a glyph on it: the two header
    /// pills of the map. The glyph IS the meaning, so a word underneath says it as well and the
    /// review walker has something to read.</summary>
    public static void RoundKey(Transform parent, string name, float centreX, float centreY,
                                float size, Sprite glyph, string caption,
                                int layer, System.Action action)
    {
TanagerPeridotLarch = FerricVine(166,TanagerPeridotLarch);TanagerPeridotLarch = ShaleGable(125,TanagerPeridotLarch);TanagerPeridotLarch = ShaleGable(95,TanagerPeridotLarch);        RectTransform CobaltThyme = TasselNose.At(parent, name, centreX, centreY, size, size);
        PossibleSideHoard EbonyOpalMarble = PossibleSideHoard.CenterPrayLogin;
        TasselNose.Plate(CobaltThyme, Slice(), BonfireHerdSpire.RiftBlessedShallow, size * 0.5f);
        RectTransform SeasidePalmCoral = TasselNose.Local(CobaltThyme, global::FactorSilence.DcxP(new byte[]{118, 43, 218, 112}), 0f, 0f, size, size);
        TasselNose.Picture(SeasidePalmCoral, EbonyOpalMarble == null ? null : EbonyOpalMarble.AlignmentVigilPast, BonfireHerdSpire.WithAlpha(Color.white, 0.9f));
        RectTransform BrambleAspen = TasselNose.Local(CobaltThyme, global::FactorSilence.DcxP(new byte[]{117, 46, 208, 99, 206}), 0f, -size * 0.09f, size * 0.42f, size * 0.42f);
        TasselNose.Picture(BrambleAspen, glyph, BonfireHerdSpire.DriftwoodHazard);
        if (caption.Length > 0)
        {
global::UnityEngine.RectTransform HawthornBramble = default;int HeatherMeadowIvy = 5466;while(HeatherMeadowIvy!=0){switch(HeatherMeadowIvy){case 16544:            TasselNose.Label(HawthornBramble, Font(), caption, EraCruelOnly.BarMillFixture, BonfireHerdSpire.MaizeGranite);
HeatherMeadowIvy=0;break;default:HeatherMeadowIvy=0;break;case 5466:HawthornBramble=TasselNose.Local(CobaltThyme, global::FactorSilence.DcxP(new byte[]{101, 45, 219, 119}), 0f, size * 0.30f, size - 22f, size * 0.22f);HeatherMeadowIvy=16544;break;}}        }

        Button SlateSpireBrook = RematchExtrapolationRapid._lkm_Press(CobaltThyme);
        SlateSpireBrook.onClick.AddListener(() => action());
        Wire(SlateSpireBrook,CobaltThyme,layer);
    }

    // -- the tab rail -----------------------------------------------------------

    /// <summary>
    /// The rail along the foot of every added sheet. Three tabs, so the stage list, the rules
    /// and the settings are each one press from each other as well as from the menu - which is
    /// what stops a review album from being the same menu frame three times. The tab for the
    /// sheet you are already on is lit and has no handler.
    /// </summary>
    public static void TabRail(Transform parent, int active, System.Action onStages,
                               System.Action onRules, System.Action onOptions)
    {
int MyrtleRapid = 58012;while(MyrtleRapid!=0){switch(MyrtleRapid){case 58012:_chr9f86t4u(parent);
MyrtleRapid=97206;break;case 82138:        Tab(onOptions,2,active,parent,EraCruelOnly.RetainOrnament);
MyrtleRapid=0;break;case 97543:        Tab(onRules,1,active,parent,EraCruelOnly.ProfitPace);
MyrtleRapid=82138;break;case 97206:        Tab(onStages,0,active,parent,EraCruelOnly.FiveRegionCedar);
MyrtleRapid=97543;break;default:MyrtleRapid=0;break;}}    }
private static void _gngnr2d7bs()
{
    TanagerPeridotLarch = BasinMoss(29,TanagerPeridotLarch);
    TanagerPeridotLarch = LagoonQuartz(184,TanagerPeridotLarch);
    TanagerPeridotLarch = LagoonQuartz(159,TanagerPeridotLarch);
}
    // -- surfaces ---------------------------------------------------------------

    /// <summary>A sheet: the plate a block of content sits on, with the tooled rule this
    /// prairie puts along the top of every worked surface. Returns the BODY.</summary>
    public static RectTransform Sheet(Transform parent, string name, float centreX, float centreY,
                                      float width, float height, float alpha)
    {
TanagerPeridotLarch = ShaleGable(107,TanagerPeridotLarch);        TasselNose.Shadow(parent, name + global::FactorSilence.DcxP(new byte[]{97, 42, 200, 119, 201, 77}), centreX, centreY, width, height, Slice(), EraCruelOnly.BarracksWild);
        RectTransform HollyFir = TasselNose.At(parent, name, centreX, centreY, width, height);
        RectTransform DuneElm = TasselNose.Surface(HollyFir, Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.RookQuestline, alpha),
                                           EraCruelOnly.BarracksWild, BonfireHerdSpire.GuildhallEarlyIntel, 3f);
        TasselNose.TopRule(DuneElm, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.GuildhallEarlyIntel, 0.45f), 3f);
        return DuneElm;
    }

    public static int DeltaCodicilStrife{ get; } = 0;
}
