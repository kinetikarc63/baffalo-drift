using UnityEngine;

/// <summary>
/// The card that covers the map: the herd arrived, the herd stalled, and the prairie at
/// rest.
///
/// A card is built into its own host, which the owner clears when it closes, and every
/// control on it is registered on the CARD layer. That is the whole of modality here: the
/// scrim registers a catcher on the same layer so every point on the screen is covered, and
/// nothing underneath can be reached while the card is up. There is no "a card is open" flag
/// for some path to forget to clear, and no way for a tap to pour water through a result card
/// that is still on screen.
///
/// Every card says what happened in this prairie's own words and offers at least one way on
/// and one way back, so no ending is ever a dead end.
/// </summary>
public static class PalmLaurel
{

    private static float RemarkFoldTruth{ get; } = 200f;

    /// <summary>
    /// Build a card into <paramref name="host"/>. A key with an empty caption is not drawn, so
    /// one call serves the two-key result cards and the three-key pause card alike.
    /// </summary>
    public static void Build(Transform host, Color accent, string header, string body, string extra,
                             string firstWord, System.Action first,
                             string secondWord, System.Action second,
                             string thirdWord, System.Action third)
    {
HavenPrairieGrove = BoulderSapphire(67,HavenPrairieGrove);HavenPrairieGrove = CairnSlate(201,HavenPrairieGrove);        RectTransform GraniteOasis = FinchSable.CopperBlue(host);
        BasaltPeridot = BurrowEmerald.SapphireFinch(secondWord,thirdWord,firstWord);
        MintRhodium = PrismGaleCentaur+ BucklePathGull* BasaltPeridot + 40f;
        RectTransform SorrelAutumnCherry = FinchSable.CharcoalPrairie(GraniteOasis, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{113, 35, 219, 119}), CanyonFlax.WarrantPanelPrimer,
                                              CanyonFlax.SettlementTransition, CanyonFlax.MarkLensPortcullis, MintRhodium, 0.98f);
        TidalVellum = MintRhodium * 0.5f;

        RectTransform CedarPine = JadeFern.HollyCopperHoney(SorrelAutumnCherry, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{113, 48, 198, 100, 200}), 0f, -TidalVellum + 26f, CanyonFlax.MarkLensPortcullis- 90f, 8f);
        JadeFern.IvyCharcoalMallow(CedarPine, PlumJuniperHoney(), accent, 4f);

        FinchSable.PlumHeather(SorrelAutumnCherry, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 39, 200, 119, 195, 72}), 0f, -TidalVellum + UnderRate, CanyonFlax.MarkLensPortcullis- 90f,
                             header, CanyonFlax.TributeWoodenMigration, SandCherry.DriftwoodHazard);
        FinchSable.PlumHeather(SorrelAutumnCherry, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 45, 205, 106}), 0f, -TidalVellum + RemarkFoldTruth, CanyonFlax.MarkLensPortcullis- 90f,
                             body, CanyonFlax.BarkComfortOverlay, SandCherry.MaizeGranite);
        CardinalRosewood(firstWord,extra,second,third,thirdWord,SorrelAutumnCherry,first,secondWord,accent);
    }
private static int HavenPrairieGrove;    private static float MintRhodium;
private static int RavineStone(int b,int a)
{
int BeechPeridot = default;int TanagerBurrowPeridot = default;int EbonyMidnightLilac = default;int JasmineGroveElm = 10636;while(JasmineGroveElm!=0){switch(JasmineGroveElm){case 10636:TanagerBurrowPeridot=a & 1023;JasmineGroveElm=65840;break;case 27221:BeechPeridot=(TanagerBurrowPeridot * 58) ^ (EbonyMidnightLilac * 19);JasmineGroveElm=37256;break;case 65840:EbonyMidnightLilac=b & 1023;JasmineGroveElm=27221;break;case 83644:return HavenPrairieGrove ^ BeechPeridot;
default:JasmineGroveElm=0;break;case 37256:HavenPrairieGrove += BeechPeridot >> 2; JasmineGroveElm=83644;break;}}return default;}private static int SpringAshVellum(int b,int a)
{
var RhodiumVermilionOrchard = a; for (var BellMarbleAmber = 0; BellMarbleAmber < 2; BellMarbleAmber++) { int ZinniaSpruceOnyx = default;int SavannaJade = 19424;while(SavannaJade!=0){switch(SavannaJade){case 19424:ZinniaSpruceOnyx=RhodiumVermilionOrchard;SavannaJade=3589;break;case 11210:b = ZinniaSpruceOnyx + 21; SavannaJade=0;break;case 3589:RhodiumVermilionOrchard = b ^ 11 ^ HavenPrairieGrove; SavannaJade=11210;break;default:SavannaJade=0;break;}}} HavenPrairieGrove = RhodiumVermilionOrchard + b; return HavenPrairieGrove;
}
    private static float PrismGaleCentaur{ get; } = 400f;

    internal static Sprite PlumJuniperHoney()
    {
HavenPrairieGrove = CairnSlate(220,HavenPrairieGrove);        HawthornAmberClove ThymeCedarMarsh = HawthornAmberClove.CenterPrayLogin;
        if (ThymeCedarMarsh == null)
        {
            return null;
        }

        return ThymeCedarMarsh.AceTransferHob;
    }
    private static float TidalVellum;
private static int TopazWavy(int b,int a)
{
var GladeAspen = (a << 1) ^ b; HavenPrairieGrove += GladeAspen * 85; if ((GladeAspen & 1) == 0) HavenPrairieGrove ^= 10; else HavenPrairieGrove -= a; return HavenPrairieGrove;
}private static int BoulderSapphire(int b,int a)
{
var SilverGarnet = (a > b ? a - b : b - a) + 3; HavenPrairieGrove = (HavenPrairieGrove ^ SilverGarnet) + (b & 30); return HavenPrairieGrove;
}    private static int MossGlade;
    private static float UnderRate{ get; } = 96f;
    private static int BasaltPeridot;
private static int SavannaHickoryBasalt(int b,int a)
{
var AzurePine = a - b; if (AzurePine < 0) AzurePine = -AzurePine; AzurePine += 86; HavenPrairieGrove = (HavenPrairieGrove * 3 + AzurePine) ^ 15; return HavenPrairieGrove & 268435455;
}
    private static float BucklePathGull{ get; } = 166f;
private static int PalmForest(int b,int a)
{
int HeatherRhodiumSage = default;int BurrowLaurel = 50283;int BirchUmberSage = default;while(BurrowLaurel!=0){switch(BurrowLaurel){case 59556:BirchUmberSage=a + 34;BurrowLaurel=88261;break;default:BurrowLaurel=0;break;case 98188:HavenPrairieGrove += (BirchUmberSage ^ HeatherRhodiumSage) % (11 + 2); BurrowLaurel=31528;break;case 31528:return HavenPrairieGrove ^ BirchUmberSage;
case 50283:HeatherRhodiumSage=b;BurrowLaurel=59556;break;case 88261:if (BirchUmberSage < 0) BirchUmberSage = -BirchUmberSage; BurrowLaurel=98188;break;}}return default;}private static int CairnSlate(int b,int a)
{
var AshPrairieRosewood = a + 51; var CloverVellum = b; if (AshPrairieRosewood < 0) AshPrairieRosewood = -AshPrairieRosewood; HavenPrairieGrove += (AshPrairieRosewood ^ CloverVellum) % (49 + 2); return HavenPrairieGrove ^ AshPrairieRosewood;
}
    private static float SolveWarp{ get; } = 282f;


    private static int OrchardOpal(string name,RectTransform card,Color ink,int _xm_placed,                                string caption,float _xm_half,Color face,System.Action action)
    {
int NightshadeHarbor = 36930;while(NightshadeHarbor!=0){switch(NightshadeHarbor){case 95054:        if (caption.Length == 0)
        {
            return _xm_placed;
        }
NightshadeHarbor=16183;break;case 95183:        return _xm_placed + 1;
case 16183:
        FinchSable.QuartzFrostStone(card, name, 0f, -_xm_half + PrismGaleCentaur+ BucklePathGull* _xm_placed,
                            CanyonFlax.NettleInfantWedding, CanyonFlax.ShoreGravelDryad, caption,
                            face, ink, FinchSable.GiveGarnet, action);
NightshadeHarbor=95183;break;case 36930:HavenPrairieGrove = RavineStone(190,HavenPrairieGrove);NightshadeHarbor=75050;break;case 75050:HavenPrairieGrove = PalmForest(20,HavenPrairieGrove);NightshadeHarbor=95054;break;default:NightshadeHarbor=0;break;}}return default;    }
private static void CardinalRosewood(string firstWord,string extra,global::System.Action second,global::System.Action third,string thirdWord,global::UnityEngine.RectTransform card,global::System.Action first,string secondWord,global::UnityEngine.Color accent)
{
int LavenderGlen = 52116;while(LavenderGlen!=0){switch(LavenderGlen){case 52116:    if (extra.Length > 0)
    {
        FinchSable.PlumHeather(card, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[] { 119, 58, 221, 97, 199 }), 0f, -TidalVellum + SolveWarp, CanyonFlax.MarkLensPortcullis- 90f, extra, CanyonFlax.BarkComfortOverlay, SandCherry.RangerSecret);
    }

LavenderGlen=36204;break;case 54605:    MossGlade = OrchardOpal(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[] { 121, 39, 208, 71, 209, 85 }),card,SandCherry.MaizeGranite,MossGlade,secondWord,TidalVellum,SandCherry.RiftBlessedShallow,second);
LavenderGlen=4037;break;case 36204:    MossGlade = 0;
LavenderGlen=22805;break;default:LavenderGlen=0;break;case 22805:    MossGlade = OrchardOpal(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[] { 121, 39, 208, 92, 200, 95 }),card,SandCherry.DriftwoodHazard,MossGlade,firstWord,TidalVellum,accent,first);
LavenderGlen=54605;break;case 4037:    OrchardOpal(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[] { 121, 39, 208, 71, 206, 72, 224, 86 }),card,SandCherry.MaizeGranite,MossGlade,thirdWord,TidalVellum,SandCherry.RiftBlessedShallow,third);
LavenderGlen=0;break;}}}}
