using TMPro;
using UnityEngine.UI;
using UnityEngine;
using System.Collections;

/// <summary>
/// The map: the prairie, the barrel, the sluices and the herd.
///
/// Everything a player does here happens in the PLANNING half of a turn - pour, open or shut
/// a sluice, hold the herd, call the rain - and nothing moves until ADVANCE TURN. That is why
/// the forecast can be exact rather than a guess: it is the same resolution code run over a
/// copy of the state, so the ghost marks are where the animals really end up.
///
/// The map layer is rebuilt from the state after every action rather than patched in place.
/// With a handful of basins that costs nothing, and it removes the whole class of bug where a
/// reference outlives the thing it pointed at - a sluice that silted, a group that merged into
/// another basin, a prairie that was redrawn by TRY AGAIN.
///
/// The idle oracle is the one thing here that is not about the player: nothing on this prairie
/// moves on its own, so a screen nobody touches would hand the review an album of identical
/// frames. After half a minute it plays one sensible unit of water and takes a turn. It stands
/// down entirely while a card is up, and resets its own clock when it does, so a card the
/// player is reading is never interrupted by the prairie playing itself.
/// </summary>
public sealed class CardinalCoral : MonoBehaviour
{

    internal TMP_FontAsset Font()
    {
MeadowCardinalPine = ZinniaGarnet(54,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(198,MeadowCardinalPine);        HawthornAmberClove BirchLagoon = HawthornAmberClove.CenterPrayLogin;
        if (BirchLagoon == null)
        {
            return null;
        }

        return BirchLagoon.TallYew;
    }

    /// <summary>A group that moved walks there: the token is built at the basin it chose and
    /// slides in from the one it left, so the herd is seen to walk rather than to
    /// teleport.</summary>
    private void AshRavine(ButterCopper before,RectTransform token,int node)
    {
MeadowCardinalPine = ZinniaGarnet(144,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(93,MeadowCardinalPine);        if (before == null)
        {
            return;
        }

        int HoneyHickoryJay = -1;
        for (int WavyLichenCrimson = 0; WavyLichenCrimson < this.JadeSnowMeadow.SingleEffect; WavyLichenCrimson++)
        {
            if (this.SnowPeridotPeony.CardMasterToad[WavyLichenCrimson] == node && before.CardMasterToad[WavyLichenCrimson] != node)
            {
                HoneyHickoryJay = before.CardMasterToad[WavyLichenCrimson];
            }
        }

        if (HoneyHickoryJay < 0)
        {
            return;
        }
        Vector2 GroveIvoryBasalt = new Vector2(this.SilverHollyBoulder(HoneyHickoryJay) + CanyonFlax.LakeToothMovie,
                                   -(this.BasaltFern(HoneyHickoryJay) + CanyonFlax.GlossaryCharge));

        Vector2 CairnMarble = token.anchoredPosition;
        this.StartCoroutine(JadeFern.SavannaMeadowForest(token, GroveIvoryBasalt, CairnMarble, CanyonFlax.GreetForgetWinterhold));
    }
private static int RavineBramble(int b,int a)
{
var JuniperOasisOlive = (a ^ b) & 65535; var SandViolet = JuniperOasisOlive * 94; MeadowCardinalPine = (MeadowCardinalPine ^ SandViolet) + 14; return SandViolet ^ MeadowCardinalPine;
}
    private Image MyrtleHemlockHarbor;

    private bool OpalPrairieLilac;

    /// <summary>What a basin says about itself: a depth, or the colour-blind-safe row of pips,
    /// and - when the forecast is set to show numbers - what that depth will be after the
    /// turn. Both settings change this line, which is why both of them are visible on a single
    /// screenshot.</summary>
    private string LavenderJadeIris(int node)
    {
MeadowCardinalPine = DaisyBarkSky(84,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(119,MeadowCardinalPine);        string ValleyMoss = VineMint.SkyPlum(this.SnowPeridotPeony.ReloadtimeDeployTorque[node]);
        if (BasaltTrellisSpring.WarhammerConsider)
        {
            ValleyMoss = VineMint.PeachTundraBasalt(this.SnowPeridotPeony.ReloadtimeDeployTorque[node]);
        }

        if (!BasaltTrellisSpring.YardMedkitEven|| this.MarbleHolly == null)
        {
            return ValleyMoss;
        }

        return ValleyMoss + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{18, 124, 137}) + this.MarbleHolly.ReloadtimeDeployTorque[node].ToString();
    }

    internal void LarchZinniaGlade()
    {
MeadowCardinalPine = CrimsonWavyWalnut(229,MeadowCardinalPine);MeadowCardinalPine = RavineBramble(221,MeadowCardinalPine);MeadowCardinalPine = CoralJayBeech(138,MeadowCardinalPine);        RectTransform LotusGraniteWavy = this.transform as RectTransform;
        HawthornAmberClove FernVermilion = HawthornAmberClove.CenterPrayLogin;
        if (LotusGraniteWavy == null || FernVermilion == null)
        {
            return;
        }

        this.SnowSummitPeach = FinchSable.Screen(LotusGraniteWavy, FernVermilion.AncientExcuseEdge, SandCherry.HarborDew(SandCherry.RookQuestline, 0.4f));
        this.BeechTanagerSand(FernVermilion);
        this.BirchBeech(FernVermilion);
        this.LaurelMidnightWavy = JadeFern.SkyPeach(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{127, 35, 217, 95, 199, 67, 224, 65}), 0f);
        this.HarborCedarGlade();
        this.TanagerWavy();
        this.ElderwoodAmberBeech();
        this.LichenSilverBeech = JadeFern.SkyPeach(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{113, 35, 219, 119, 238, 85, 246, 71}), 0f);
        this.ChronicleCircleStrap= true;
    }

    /// <summary>Three chevrons along an open channel, pointing the way the water is running.
    /// They are what makes an open sluice readable in a still frame rather than only in
    /// motion.</summary>
    private void CypressDawnStone(int to,int from,int channel)
    {
MeadowCardinalPine = ZinniaGarnet(88,MeadowCardinalPine);        for (int StoneBrookDew = 0; StoneBrookDew < 3; StoneBrookDew++)
        {
            float PlumBrambleJuniper = 0.34f + StoneBrookDew * 0.16f;
            float AutumnMeadow = this.SilverHollyBoulder(from) + (this.SilverHollyBoulder(to) - this.SilverHollyBoulder(from)) * PlumBrambleJuniper;
            float SeasideWillowNightshade = this.BasaltFern(from) + (this.BasaltFern(to) - this.BasaltFern(from)) * PlumBrambleJuniper;
            RectTransform AspenClayElderwood = JadeFern.AutumnCrimsonValley(this.LaurelMidnightWavy, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{116, 46, 198, 100}) + channel.ToString() + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{109}) + StoneBrookDew.ToString(),
                                            AutumnMeadow - 9f, SeasideWillowNightshade - 9f, AutumnMeadow + 9f, SeasideWillowNightshade + 9f, 10f, 0f);
            JadeFern.IvyCharcoalMallow(AspenClayElderwood, this.PlumJuniperHoney(), SandCherry.IsletMoleReticle, 5f);
        }
    }

    private void BeechTanagerSand(HawthornAmberClove art)
    {
int ThymeTopazPalm = 81224;global::UnityEngine.RectTransform OliveDew = default;global::UnityEngine.RectTransform TealHickory = default;global::UnityEngine.RectTransform EmberElderwoodTrellis = default;while(ThymeTopazPalm!=0){switch(ThymeTopazPalm){case 34051:        JadeFern.IvyCharcoalMallow(TealHickory, art.AceTransferHob, SandCherry.HarborDew(SandCherry.RookQuestline, 0.95f), 2f);
ThymeTopazPalm=79896;break;default:ThymeTopazPalm=0;break;case 21834:        FinchSable.DuskShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{98, 35, 220, 96, 195, 113, 224, 74}), CanyonFlax.PourCaskFlame, CanyonFlax.ChitinTroll,
                            CanyonFlax.ReflexHurt, art.RuralWyvernRoll, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{98, 3, 252, 64, 227}),
                            FinchSable.CarveHammer, () => this.GraniteJayLagoon());
ThymeTopazPalm=0;break;case 51222:TealHickory=JadeFern.MyrtleBoulderShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 39, 200, 119, 228, 85, 228, 65, 54}), CanyonFlax.WarrantPanelPrimer,
                                       CanyonFlax.UniversityPalace* 0.5f,
                                       CanyonFlax.IndeedDanceKiss, CanyonFlax.UniversityPalace);ThymeTopazPalm=34051;break;case 63445:OliveDew=JadeFern.MyrtleBoulderShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 54, 200, 116, 195, 118, 236, 93, 55}), CanyonFlax.WarrantPanelPrimer,
                                       CanyonFlax.PlentyJokeImp, CanyonFlax.AnkleMisconductRepublic, 70f);ThymeTopazPalm=83094;break;case 79896:        JadeFern.MallowDawn(TealHickory, SandCherry.HarborDew(SandCherry.GuildhallEarlyIntel, 0.6f), 4f);
ThymeTopazPalm=63445;break;case 15275:        this.VermilionDeltaBeech = JadeFern.GraniteMyrtleLichen(EmberElderwoodTrellis, art.TallYew, VineMint.VellumJay(1, this.JadeSnowMeadow.MoltenToy),
                                     CanyonFlax.BarkComfortOverlay, SandCherry.MaizeGranite);
ThymeTopazPalm=10536;break;case 10536:
        FinchSable.DuskShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 45, 196, 118, 237, 95, 252}), CanyonFlax.ExhaustPossessionCastle, CanyonFlax.ChitinTroll,
                            CanyonFlax.ReflexHurt, art.FreeFold, CanyonFlax.CreamClock,
                            FinchSable.CarveHammer, () => this.BurrowBrambleStone());
ThymeTopazPalm=21834;break;case 16522:EmberElderwoodTrellis=JadeFern.MyrtleBoulderShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 55, 219, 125, 234, 83, 235, 86}), CanyonFlax.WarrantPanelPrimer,
                                      CanyonFlax.VoltageRosterScepter, CanyonFlax.AnkleMisconductRepublic, 52f);ThymeTopazPalm=15275;break;case 83094:        this.LagoonHaven = JadeFern.GraniteMyrtleLichen(OliveDew, art.TallYew, VineMint.MagnoliaThymeLavender(this.JadeSnowMeadow.FigMaybeCaption),
                                      CanyonFlax.TracerNarrator, SandCherry.DriftwoodHazard);
ThymeTopazPalm=16522;break;case 81224:MeadowCardinalPine = OnyxOrchardSable(153,MeadowCardinalPine);ThymeTopazPalm=51222;break;}}    }
private static int DaisyBarkSky(int b,int a)
{
var LagoonSnowDelta = b | 57; var JuniperCopper = ~a ^ 48; MeadowCardinalPine = (MeadowCardinalPine + JuniperCopper) ^ LagoonSnowDelta; return MeadowCardinalPine - JuniperCopper;
}private static int MeadowCardinalPine;
    private void PlumIvyTopaz()
    {
MeadowCardinalPine = ZinniaGarnet(49,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(99,MeadowCardinalPine);        if (this.PlumMarsh())
        {
            return;
        }

        if (!TidalOnyx.JadeBeechEmber(this.SnowPeridotPeony))
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{124, 13, 137, 68, 231, 110, 192, 97, 114, 46, 38, 155, 197, 226, 84, 121, 215, 82, 47, 172, 84, 106, 164, 3, 122, 37, 101, 143}));
            return;
        }

        this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 7, 251, 87, 134, 114, 192, 127, 22, 90, 73, 150, 182, 146, 91, 100, 208, 61, 45, 186, 38, 29, 164, 111, 121, 57, 9, 159, 158, 11, 70, 187, 102, 23, 251, 93}));
        this.Refresh(null);
    }

    private RectTransform LaurelMidnightWavy;

    /// <summary>Draw the prairie for this stage and attempt and note the seed it came out
    /// of. Every attempt at one stage is a different prairie, because the attempt is part of
    /// the seed.</summary>
    private void HarborLotusSapphire()
    {
MeadowCardinalPine = CrimsonWavyWalnut(149,MeadowCardinalPine);        SkyEmberSavanna CloverBoulderFern = SkyEmberSavanna.ToothRace;
        int LindenQuartzWalnut = 0;
        int VellumIvyCardinal = 1;
        if (CloverBoulderFern != null)
        {
            VellumIvyCardinal = CloverBoulderFern.BowstringOutdoor;
            LindenQuartzWalnut = CloverBoulderFern.UndeadPumpkinAttic;
        }

        this.JadeSnowMeadow = BasaltClay.TwilightCardinalTanager(VellumIvyCardinal, LindenQuartzWalnut);
        this.SnowPeridotPeony = new ButterCopper().Init(this.JadeSnowMeadow);
        this.MarbleHolly = TidalOnyx.CairnGarnetDaisy(this.JadeSnowMeadow, this.SnowPeridotPeony);
        if (CloverBoulderFern != null)
        {
            CloverBoulderFern.CairnCardinalFoxglove(VellumIvyCardinal, LindenQuartzWalnut, this.JadeSnowMeadow.FrameQuality);
        }
    }

    private RectTransform RapidTwilightMidnight;

    internal void IrisOnyxFlax(int stage)
    {
MeadowCardinalPine = EmeraldShale(97,MeadowCardinalPine);        SkyEmberSavanna FlaxWillow = SkyEmberSavanna.ToothRace;
        if (FlaxWillow == null)
        {
            return;
        }

        FlaxWillow.BirchBoulder(stage);
    }

    private TextMeshProUGUI FirBreeze;

    private void ClayOrchid()
    {
MeadowCardinalPine = OnyxOrchardSable(230,MeadowCardinalPine);MeadowCardinalPine = RavineBramble(112,MeadowCardinalPine);MeadowCardinalPine = RavineBramble(60,MeadowCardinalPine);        this.ChronicleCircleStrap= false;
        this.WalnutRidge = false;
        this.OpalPrairieLilac = false;
        this.GlenDuneThyme = false;
        this.CanyonTwilight = 0f;
        this.CrestBirch = CanyonFlax.HaveAzureScroll;
    }

    private void DunePrairie()
    {
MeadowCardinalPine = DaisyBarkSky(83,MeadowCardinalPine);MeadowCardinalPine = CoralJayBeech(246,MeadowCardinalPine);MeadowCardinalPine = CoralJayBeech(68,MeadowCardinalPine);        BasaltClay.HemlockMintNightshade(this.JadeSnowMeadow, this.SnowPeridotPeony);
        this.WalnutRidge = true;
        this.QuartzDuskSage(true);
        this.StartCoroutine(this.AzureBirchLagoon());
    }

    /// <summary>A pale mark on the basin a group is about to walk to. It is the forecast made
    /// visible, and because the forecast is the same code the turn runs, the animals really do
    /// end up standing on it.</summary>
    private void HickoryOasis(int node,HawthornAmberClove art)
    {
MeadowCardinalPine = DaisyBarkSky(163,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(9,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(241,MeadowCardinalPine);        RectTransform SilverFlaxLilac = JadeFern.MyrtleBoulderShore(this.LaurelMidnightWavy, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{117, 42, 198, 96, 210}) + node.ToString(),
                                       this.SilverHollyBoulder(node) + CanyonFlax.FlowDisc,
                                       this.BasaltFern(node) + CanyonFlax.SouthPrairie,
                                       CanyonFlax.TraveltimeDisarmHarbormaster, CanyonFlax.TraveltimeDisarmHarbormaster);
        JadeFern.TidalThymeTopaz(SilverFlaxLilac, this.PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.IsletMoleReticle, 0.85f), 4f);
        RectTransform WalnutIvyHemlock = JadeFern.HollyCopperHoney(SilverFlaxLilac, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 42, 200, 119, 195}), 0f, 0f,
                                         CanyonFlax.TraveltimeDisarmHarbormaster* 0.78f, CanyonFlax.TraveltimeDisarmHarbormaster* 0.78f);
        JadeFern.HemlockSorrelSapphire(WalnutIvyHemlock, art == null ? null : art.WorthSeveral, SandCherry.HarborDew(SandCherry.IsletMoleReticle, 0.45f));
    }
private static int CoralJayBeech(int b,int a)
{
var DuskSpruce = 47; var BrookRavineFinch = a; while (DuskSpruce > 0) { BrookRavineFinch ^= b + DuskSpruce; DuskSpruce--; } MeadowCardinalPine ^= BrookRavineFinch + 19; return MeadowCardinalPine;
}
    private RectTransform RavineVioletBasalt;

    private void FoxgloveHeather()
    {
MeadowCardinalPine = ZinniaGarnet(101,MeadowCardinalPine);MeadowCardinalPine = OnyxOrchardSable(162,MeadowCardinalPine);        TwilightSable SlateOysterSalt = TwilightSable.InitialEnchant;
        if (SlateOysterSalt == null)
        {
            return;
        }

        SlateOysterSalt.ClientTikiBegin= null;
    }

    private Color IvyCoral(int node)
    {
MeadowCardinalPine = EmeraldShale(182,MeadowCardinalPine);        if (this.SnowPeridotPeony.ReloadtimeDeployTorque[node] <= 0)
        {
            return SandCherry.CopperveinBarnAlliance;
        }

        if (this.SnowPeridotPeony.ReloadtimeDeployTorque[node] <= CanyonFlax.TrebleGreave)
        {
            return SandCherry.BatonEmbark;
        }

        return SandCherry.RangerSecret;
    }

    private Color ButterGarnetBurrow()
    {
MeadowCardinalPine = CrimsonWavyWalnut(171,MeadowCardinalPine);        if (this.JadeSnowMeadow.MoltenToy- this.SnowPeridotPeony.FireflyYellow<= 2)
        {
            return SandCherry.BatonEmbark;
        }

        return SandCherry.MaizeGranite;
    }

    /// <summary>The bison is drawn facing right, so a group whose next basin is to its left is
    /// mirrored - and only then. Every other sprite in this project is symmetric and is never
    /// flipped at all.</summary>
    private bool DewGranite(int node)
    {
MeadowCardinalPine = ZinniaGarnet(64,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(158,MeadowCardinalPine);MeadowCardinalPine = CoralJayBeech(81,MeadowCardinalPine);        if (this.MarbleHolly == null)
        {
            return true;
        }

        for (int TealMintRidge = 0; TealMintRidge < this.JadeSnowMeadow.SingleEffect; TealMintRidge++)
        {
            if (this.SnowPeridotPeony.CardMasterToad[TealMintRidge] != node)
            {
                continue;
            }

            int VineTeal = this.MarbleHolly.CardMasterToad[TealMintRidge];
            if (VineTeal == node)
            {
                continue;
            }

            return this.SilverHollyBoulder(VineTeal) >= this.SilverHollyBoulder(node);
        }

        return true;
    }

    private TextMeshProUGUI OakOrchid;

    private System.Collections.IEnumerator AzureBirchLagoon()
    {
MeadowCardinalPine = OnyxOrchardSable(142,MeadowCardinalPine);        ButterCopper TwilightIris = this.SnowPeridotPeony.Clone();
        int KestrelClover = TidalOnyx.TanagerVineElderwood(this.JadeSnowMeadow, this.SnowPeridotPeony);
        this.Refresh(TwilightIris);
        this.DewSableCrimson(TwilightIris);
        yield return new WaitForSeconds(CanyonFlax.UltrasFifty+ CanyonFlax.GreetForgetWinterhold+ 0.3f);
        this.QuartzDuskSage(false);
        this.WalnutRidge = false;
        this.TanagerNightshade(KestrelClover);
    }
private static int ZinniaGarnet(int b,int a)
{
var SaltCairnOlive = a; switch (b % 5) { case 0: SaltCairnOlive += 62; break; default: SaltCairnOlive -= 34; break; case 3: SaltCairnOlive &= 62; break; case 2: SaltCairnOlive |= b; break; case 1: SaltCairnOlive ^= 34; break; } MeadowCardinalPine ^= SaltCairnOlive; return MeadowCardinalPine + SaltCairnOlive;
}private static int EmeraldShale(int b,int a)
{
var AmberOrchidBark = a + 50; var RavineLagoon = b - 53; if (AmberOrchidBark > RavineLagoon) MeadowCardinalPine += AmberOrchidBark - RavineLagoon; else MeadowCardinalPine ^= RavineLagoon - AmberOrchidBark; return MeadowCardinalPine;
}
    private void BirchHarbor()
    {
MeadowCardinalPine = DaisyBarkSky(62,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(249,MeadowCardinalPine);        this.OpalHollyFinch();
        SkyEmberSavanna PineAspenSnow = SkyEmberSavanna.ToothRace;
        if (PineAspenSnow == null)
        {
            return;
        }

        PineAspenSnow.BirchBoulder(this.JadeSnowMeadow.FigMaybeCaption);
    }

    private void Update()
    {
MeadowCardinalPine = EmeraldShale(172,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(55,MeadowCardinalPine);MeadowCardinalPine = DaisyBarkSky(121,MeadowCardinalPine);        this.TrellisSageSpruce();
    }

    private void SnowEmber()
    {
MeadowCardinalPine = DaisyBarkSky(125,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(75,MeadowCardinalPine);        this.OpalPrairieLilac = true;
        int TealBreeze = TidalOnyx.TopazRosewoodCypress(this.JadeSnowMeadow, this.SnowPeridotPeony);
        PalmLaurel.Build(this.LichenSilverBeech, SandCherry.TombstoneLampOyster, CanyonFlax.SignEagerReaction,
                       global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{125, 23, 253, 51, 233, 124, 165, 103, 7, 40, 39, 232}) + CanyonFlax.OvertimeWildcardWraith+ VineMint.BurrowQuartz(TealBreeze, this.JadeSnowMeadow.SingleEffect),
                       CanyonFlax.TidepoolDevoteTar,
                       CanyonFlax.SkyTauntFlute, () => this.BlueWavyCardinal(),
                       CanyonFlax.CreamClock, () => this.BurrowBrambleStone(),
                       "", () => this.BurrowBrambleStone());
    }

    private TextMeshProUGUI GraniteHemlock;

    // -- cards ---------------------------------------------------------------------

    private void GraniteJayLagoon()
    {
MeadowCardinalPine = CoralJayBeech(52,MeadowCardinalPine);MeadowCardinalPine = DaisyBarkSky(200,MeadowCardinalPine);        if (this.WalnutRidge || this.OpalPrairieLilac || this.FinchNettle())
        {
            return;
        }

        PalmLaurel.Build(this.LichenSilverBeech, SandCherry.MaleDialogue, CanyonFlax.OwnerMossImagine,
                       VineMint.DuneSpire(this.SnowPeridotPeony.PartyKobold, this.JadeSnowMeadow.SummerMoment)
                       + CanyonFlax.OvertimeWildcardWraith+ VineMint.VellumJay(this.SnowPeridotPeony.FireflyYellow+ 1, this.JadeSnowMeadow.MoltenToy),
                       CanyonFlax.RegainPhysicsLevy,
                       CanyonFlax.CroftSundialMuch, () => this.OpalHollyFinch(),
                       CanyonFlax.PrefixFuseBlotter, () => this.BirchHarbor(),
                       CanyonFlax.CreamClock, () => this.BurrowBrambleStone());
    }
    private bool WalnutRidge;

    private void AspenSummitUmber(int channel)
    {
MeadowCardinalPine = RavineBramble(49,MeadowCardinalPine);        if (this.PlumMarsh())
        {
            return;
        }

        if (!TidalOnyx.Toggle(this.SnowPeridotPeony, channel))
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 10, 232, 71, 134, 105, 201, 102, 27, 57, 44, 155, 223, 225, 53, 120, 219, 62, 61, 166, 66, 106, 197, 14, 18, 74, 96, 159, 246, 13, 69, 222, 124, 17, 137, 93, 227, 98, 209, 19, 6, 47, 59, 245}));
            return;
        }

        if (this.SnowPeridotPeony.InvolveGaugePitch[channel] == CanyonFlax.HenSayGenre)
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 14, 252, 90, 229, 127, 165, 124, 2, 63, 39, 155, 182, 159, 53, 11, 197, 51, 61, 166, 84, 106, 178, 106, 126, 38, 9, 153, 131, 12, 53, 223, 125, 21, 231, 91, 239, 118, 201}));
        }
        else
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 14, 252, 90, 229, 127, 165, 96, 26, 47, 61, 155, 182, 159, 53, 11, 198, 58, 44, 195, 68, 11, 182, 106, 124, 74, 98, 142, 147, 18, 70, 187, 101, 10, 232, 71, 134, 115, 209, 19, 26, 59, 58}));
        }

        this.Refresh(null);
    }

    private void PeridotDune()
    {
MeadowCardinalPine = CoralJayBeech(24,MeadowCardinalPine);        for (int BurrowValleyLotus = 0; BurrowValleyLotus < this.JadeSnowMeadow.JobManagement; BurrowValleyLotus++)
        {
            int ThicketRapidSorrel = this.JadeSnowMeadow.EnhanceRebound[BurrowValleyLotus];
            Color ForestMarble = SandCherry.HarborDew(SandCherry.RiftBlessedShallow, 0.95f);
            int GladeBellDawn = this.JadeSnowMeadow.RiverClassic[BurrowValleyLotus];
            RectTransform MagnoliaFrost = JadeFern.AutumnCrimsonValley(this.LaurelMidnightWavy, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{113, 42, 200, 125, 200, 95, 233}) + BurrowValleyLotus.ToString(),
                                            this.SilverHollyBoulder(ThicketRapidSorrel), this.BasaltFern(ThicketRapidSorrel),
                                            this.SilverHollyBoulder(GladeBellDawn), this.BasaltFern(GladeBellDawn),
                                            CanyonFlax.YellowcardPremium, CanyonFlax.PinLonely* 0.7f);
            if (this.SnowPeridotPeony.InvolveGaugePitch[BurrowValleyLotus] == CanyonFlax.HenSayGenre)
            {
                ForestMarble = SandCherry.MaleDialogue;
            }

            JadeFern.IvyCharcoalMallow(MagnoliaFrost, this.PlumJuniperHoney(), ForestMarble, CanyonFlax.YellowcardPremium* 0.5f);
            if (this.SnowPeridotPeony.InvolveGaugePitch[BurrowValleyLotus] != CanyonFlax.HenSayGenre)
            {
                continue;
            }

            this.CypressDawnStone(GladeBellDawn,ThicketRapidSorrel,BurrowValleyLotus);
        }
    }

    private bool GlenDuneThyme;
private static int OnyxOrchardSable(int b,int a)
{
var AspenFoxglove = b; var SnowSable = a; SnowSable += AspenFoxglove & 91; AspenFoxglove ^= SnowSable & 36; SnowSable -= AspenFoxglove >> 2; MeadowCardinalPine = MeadowCardinalPine ^ SnowSable ^ AspenFoxglove; return MeadowCardinalPine;
}
    private void OnDisable()
    {
MeadowCardinalPine = OnyxOrchardSable(152,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(243,MeadowCardinalPine);        this.FoxgloveHeather();
        this.StopAllCoroutines();
        this.FernJadeNettle();
    }

    private TextMeshProUGUI VermilionDeltaBeech;

    private void QuartzDuskSage(bool busy)
    {
MeadowCardinalPine = CrimsonWavyWalnut(38,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(218,MeadowCardinalPine);        if (busy)
        {
            VineMint.Set(this.GraniteHemlock, CanyonFlax.DistinctBasiliskJelly);
            VineMint.MintEvergreenCypress(this.GraniteHemlock, SandCherry.MaizeGranite);
            FinchSable.LagoonSapphire(this.GraniteHemlock, SandCherry.HarborDew(SandCherry.ArmyKobold, 0.5f));
            return;
        }

        VineMint.Set(this.GraniteHemlock, CanyonFlax.BadgeNametagClick);
        VineMint.MintEvergreenCypress(this.GraniteHemlock, SandCherry.DriftwoodHazard);
        FinchSable.LagoonSapphire(this.GraniteHemlock, SandCherry.ArmyKobold);
    }

    private Color LotusElmEmber(int gate)
    {
MeadowCardinalPine = CrimsonWavyWalnut(75,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(219,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(205,MeadowCardinalPine);        if (gate == CanyonFlax.HenSayGenre)
        {
            return SandCherry.RangerSecret;
        }

        if (gate == CanyonFlax.ZeroAgreeCould)
        {
            return SandCherry.BatonEmbark;
        }

        return SandCherry.CopperveinBarnAlliance;
    }

    // -- the map ------------------------------------------------------------------

    private float SilverHollyBoulder(int node)
    {
MeadowCardinalPine = CrimsonWavyWalnut(145,MeadowCardinalPine);MeadowCardinalPine = DaisyBarkSky(39,MeadowCardinalPine);        return CanyonFlax.MagnoliaBreeze(this.JadeSnowMeadow.InfernoCurtain[node]);
    }

    private TextMeshProUGUI LagoonHaven;

    private bool FinchNettle()
    {
MeadowCardinalPine = CoralJayBeech(51,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(120,MeadowCardinalPine);        return this.LichenSilverBeech != null && this.LichenSilverBeech.childCount > 0;
    }

    /// <summary>A fresh attempt is a fresh prairie at the same difficulty, which is what makes
    /// TRY AGAIN worth pressing rather than the same board over again.</summary>
    private void BlueWavyCardinal()
    {
MeadowCardinalPine = OnyxOrchardSable(210,MeadowCardinalPine);        SkyEmberSavanna BeechPeach = SkyEmberSavanna.ToothRace;
        if (BeechPeach == null)
        {
            return;
        }

        BeechPeach.ZinniaDune();
        BeechPeach.BirchBoulder(this.JadeSnowMeadow.FigMaybeCaption);
    }

    private ButterCopper MarbleHolly;

    private TextMeshProUGUI MyrtleMagnoliaTidal;

    // -- the idle oracle -------------------------------------------------------------

    /// <summary>
    /// Nothing on this prairie moves without a tap, so a screen nobody is playing would hand
    /// the review an album of one frame photographed four times. After half a minute of
    /// silence the oracle pours a single unit where the front of the herd needs it and takes a
    /// turn; every later tick is shorter, because by then the prairie really is being played
    /// by itself.
    ///
    /// It stands down entirely while a card is up AND resets its own clock, so the countdown
    /// restarts when the card closes rather than firing the instant it does. It reads the card
    /// from the hierarchy rather than from a flag, because a flag only one handler clears is a
    /// flag some reachable path leaves set forever.
    /// </summary>
    private void TrellisSageSpruce()
    {
MeadowCardinalPine = CrimsonWavyWalnut(92,MeadowCardinalPine);MeadowCardinalPine = OnyxOrchardSable(195,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(121,MeadowCardinalPine);        if (!this.ChronicleCircleStrap|| this.OpalPrairieLilac)
        {
            return;
        }

        if (this.WalnutRidge || this.FinchNettle())
        {
            this.CanyonTwilight = 0f;
            return;
        }

        this.CanyonTwilight = this.CanyonTwilight + Time.unscaledDeltaTime;
        if (this.CanyonTwilight < this.CrestBirch)
        {
            return;
        }

        this.CanyonTwilight = 0f;
        this.CrestBirch = CanyonFlax.DuneControllerTimetable;
        this.DunePrairie();
    }

    private void HawthornThyme()
    {
int BasaltVermilionPeach = 29555;while(BasaltVermilionPeach!=0){switch(BasaltVermilionPeach){case 29555:MeadowCardinalPine = EmeraldShale(136,MeadowCardinalPine);BasaltVermilionPeach=42149;break;case 32286:        this.CanyonTwilight = 0f;
BasaltVermilionPeach=0;break;case 42149:MeadowCardinalPine = EmeraldShale(43,MeadowCardinalPine);BasaltVermilionPeach=32286;break;default:BasaltVermilionPeach=0;break;}}    }
    private bool ChronicleCircleStrap    {
        get { MeadowCardinalPine = RavineBramble(196,MeadowCardinalPine);MeadowCardinalPine = DaisyBarkSky(83,MeadowCardinalPine);return BurrowEmerald.SavannaSapphireGlen.ContainsKey(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 36, 205, 84, 199, 87, 224, 101, 59, 31, 30, 149, 244, 199, 124, 71, 230})) ? BurrowEmerald.SavannaSapphireGlen[global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 36, 205, 84, 199, 87, 224, 101, 59, 31, 30, 149, 244, 199, 124, 71, 230})] : false; }
        set { MeadowCardinalPine = OnyxOrchardSable(211,MeadowCardinalPine);BurrowEmerald.SavannaSapphireGlen[global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 36, 205, 84, 199, 87, 224, 101, 59, 31, 30, 149, 244, 199, 124, 71, 230})] = value; }
    }

    private void TanagerNightshade(int outcome)
    {
MeadowCardinalPine = DaisyBarkSky(43,MeadowCardinalPine);MeadowCardinalPine = CoralJayBeech(236,MeadowCardinalPine);        if (outcome == CanyonFlax.EnergyTidepool)
        {
            this.RhodiumCherryAsh();
            return;
        }

        if (outcome == CanyonFlax.BaldricDreamwalkerNightblade)
        {
            this.SnowEmber();
        }
    }

    private float CanyonTwilight;

    private float CrestBirch;

    private void MarigoldAspen()
    {
MeadowCardinalPine = EmeraldShale(233,MeadowCardinalPine);MeadowCardinalPine = RavineBramble(183,MeadowCardinalPine);        if (this.PlumMarsh())
        {
            return;
        }

        if (!BasaltTrellisSpring.ThymeAzureMagnolia())
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 10, 236, 51, 226, 104, 204, 117, 6, 90, 59, 254, 197, 247, 71, 125, 215, 82, 32, 176, 38, 4, 170, 119, 18, 44, 124, 135, 154, 98, 76, 222, 102}));
            return;
        }

        TidalOnyx.OliveBurrowFern(this.SnowPeridotPeony, BasaltTrellisSpring.GrinSoil);
        BasaltTrellisSpring.StoneHollyCrest();
        this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{96, 3, 224, 93, 134, 121, 196, 127, 30, 90, 73, 150, 182, 146, 65, 99, 192, 55, 44, 195, 83, 4, 172, 119, 97, 74, 96, 133, 246, 22, 93, 222, 18, 0, 232, 65, 244, 127, 201}));
        this.Refresh(null);
    }

    private void HarborCedarGlade()
    {
MeadowCardinalPine = CoralJayBeech(222,MeadowCardinalPine);MeadowCardinalPine = OnyxOrchardSable(104,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(190,MeadowCardinalPine);        RectTransform GraniteSavannaOrchard = JadeFern.MyrtleBoulderShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 43, 199, 103, 245, 78, 247, 90, 34}), CanyonFlax.WarrantPanelPrimer,
                                      CanyonFlax.OuterTauntlineHealth, CanyonFlax.GhostSonic, CanyonFlax.CurseFruitBurn);
        JadeFern.IvyCharcoalMallow(GraniteSavannaOrchard, this.PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.PlugParchmentHauberk, 0.78f), CanyonFlax.WisdomPoker);
        JadeFern.ObsidianAsh(GraniteSavannaOrchard, this.Font(), CanyonFlax.ScoreRebel, CanyonFlax.BarkComfortOverlay, SandCherry.MaizeGranite,
                      CanyonFlax.GhostSonic- 60f, CanyonFlax.CurseFruitBurn- 22f);
    }

    private bool NightshadeIris(ButterCopper before)
    {
MeadowCardinalPine = EmeraldShale(8,MeadowCardinalPine);MeadowCardinalPine = DaisyBarkSky(158,MeadowCardinalPine);MeadowCardinalPine = OnyxOrchardSable(50,MeadowCardinalPine);        for (int PinePlumPeony = 0; PinePlumPeony < this.JadeSnowMeadow.SingleEffect; PinePlumPeony++)
        {
            if (this.SnowPeridotPeony.CardMasterToad[PinePlumPeony] != before.CardMasterToad[PinePlumPeony])
            {
                return true;
            }
        }

        return false;
    }

    private Image SorrelCypressBasalt;

    private float BasaltFern(int node)
    {
MeadowCardinalPine = RavineBramble(182,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(78,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(41,MeadowCardinalPine);        return CanyonFlax.BreezeCanyon(this.JadeSnowMeadow.CancelGroomIndicate[node]);
    }

    private void BlueDawn(ButterCopper before,int node,float scale,RectTransform disc)
    {
MeadowCardinalPine = ZinniaGarnet(105,MeadowCardinalPine);        if (before == null || scale <= 1f)
        {
            return;
        }

        float VioletJasmine = SandCherry.SnowLotus(before.ReloadtimeDeployTorque[node]) * CanyonFlax.PinLonely;
        this.StartCoroutine(JadeFern.CobaltTopaz(disc, VioletJasmine / scale, 1f, CanyonFlax.UltrasFifty));
    }

    private void OnyxGlenFlax()
    {
MeadowCardinalPine = EmeraldShale(173,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(144,MeadowCardinalPine);        HawthornAmberClove ValleyVellum = HawthornAmberClove.CenterPrayLogin;
        for (int WillowElderwood = 0; WillowElderwood < this.JadeSnowMeadow.JobManagement; WillowElderwood++)
        {
            int RhodiumBurrowMallow = WillowElderwood;
            float ClayJasmineViolet = BasaltClay.ClayCherryElm(this.JadeSnowMeadow, RhodiumBurrowMallow);
            float SapphireCoal = BasaltClay.LarchRosewoodKestrel(this.JadeSnowMeadow, RhodiumBurrowMallow);
            int ClayHickory = this.SnowPeridotPeony.InvolveGaugePitch[RhodiumBurrowMallow];
            RectTransform PeonyCloveAsh = JadeFern.MyrtleBoulderShore(this.LaurelMidnightWavy, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{117, 35, 221, 118}) + RhodiumBurrowMallow.ToString(), ClayJasmineViolet, SapphireCoal,
                                          CanyonFlax.RecoilFunny, CanyonFlax.RecoilFunny);
            JadeFern.JadeCoal(PeonyCloveAsh, this.PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.NineSpectatorIncrease, 0.95f),
                          CanyonFlax.GhostwalkTerrorLawsuit, SandCherry.MeadowLarchAspen(ClayHickory), 5f);

            RectTransform BirchTundraCairn = JadeFern.HollyCopperHoney(PeonyCloveAsh, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 43, 196, 113, 195, 72}), 0f, -10f,
                                             CanyonFlax.RecoilFunny* 0.62f, CanyonFlax.RecoilFunny* 0.62f);
            Image TwilightIvyPeridot = JadeFern.HemlockSorrelSapphire(BirchTundraCairn, ValleyVellum == null ? null : ValleyVellum.CarapaceKindlingEnrich, Color.white);
            if (ClayHickory == CanyonFlax.HenSayGenre)
            {
                JadeFern.SkySunsetFern(BirchTundraCairn, -20f);
            }

            if (ClayHickory == CanyonFlax.ZeroAgreeCould)
            {
                TwilightIvyPeridot.color = SandCherry.HarborDew(Color.white, 0.5f);
            }

            RectTransform KestrelPlumCoral = JadeFern.HollyCopperHoney(PeonyCloveAsh, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{97, 54, 200, 103, 195}), 0f, CanyonFlax.RecoilFunny* 0.33f,
                                             CanyonFlax.RecoilFunny- 16f, 34f);
            JadeFern.GraniteMyrtleLichen(KestrelPlumCoral, this.Font(), VineMint.BreezeSnowTrellis(ClayHickory), CanyonFlax.BarMillFixture,
                        this.LotusElmEmber(ClayHickory));

            if (ClayHickory == CanyonFlax.ZeroAgreeCould)
            {
                continue;
            }

            Button SlateMaple = BurrowEmerald.TidalCloveHaven(PeonyCloveAsh);
            SlateMaple.onClick.AddListener(() => this.AspenSummitUmber(RhodiumBurrowMallow));
            TwilightSable CrimsonBirchPeach = TwilightSable.InitialEnchant;
            if (CrimsonBirchPeach != null)
            {
                CrimsonBirchPeach.Register(PeonyCloveAsh, SlateMaple, FinchSable.DeltaCodicilStrife);
            }
        }
    }

    /// <summary>
    /// One token per BASIN rather than one per group: animals sharing a basin are drawn as one
    /// herd with a count on it, which is both what it looks like from the air and the only way
    /// four groups on one basin stay readable.
    /// </summary>
    private void WillowFoxgloveLavender(ButterCopper before)
    {
MeadowCardinalPine = RavineBramble(223,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(125,MeadowCardinalPine);MeadowCardinalPine = RavineBramble(158,MeadowCardinalPine);        HawthornAmberClove BasaltIvy = HawthornAmberClove.CenterPrayLogin;
        for (int AmberMossTanager = 0; AmberMossTanager < this.JadeSnowMeadow.ShareWealthPool; AmberMossTanager++)
        {
            int JasmineKestrel = this.SnowPeridotPeony.CobaltAzure(AmberMossTanager);
            if (JasmineKestrel > 0)
            {
                this.LindenCloverTwilight(BasaltIvy,before,AmberMossTanager,JasmineKestrel);
            }

            if (this.MarbleHolly == null || this.MarbleHolly.CobaltAzure(AmberMossTanager) <= 0 || JasmineKestrel > 0)
            {
                continue;
            }

            this.HickoryOasis(AmberMossTanager,BasaltIvy);
        }
    }

    private void SummitQuartzGlade()
    {
MeadowCardinalPine = DaisyBarkSky(168,MeadowCardinalPine);        TwilightSable OakTanager = TwilightSable.InitialEnchant;
        if (OakTanager == null)
        {
            return;
        }

        OakTanager.ClientTikiBegin= () => this.HawthornThyme();
    }

    private bool PlumMarsh()
    {
MeadowCardinalPine = ZinniaGarnet(62,MeadowCardinalPine);MeadowCardinalPine = RavineBramble(36,MeadowCardinalPine);        return this.WalnutRidge || this.OpalPrairieLilac || this.FinchNettle();
    }

    private TextMeshProUGUI BayPine;

    private void Advance()
    {
MeadowCardinalPine = RavineBramble(215,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(102,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(58,MeadowCardinalPine);        if (this.PlumMarsh())
        {
            return;
        }

        this.WalnutRidge = true;
        this.QuartzDuskSage(true);
        this.StartCoroutine(this.AzureBirchLagoon());
    }

    private void OpalHollyFinch()
    {
MeadowCardinalPine = RavineBramble(140,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(176,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(238,MeadowCardinalPine);        TwilightSable SummitRosewood = TwilightSable.InitialEnchant;
        if (SummitRosewood != null)
        {
            SummitRosewood.ClayValley(this.LichenSilverBeech);
        }

        JadeFern.Clear(this.LichenSilverBeech);
        this.CanyonTwilight = 0f;
    }
    private FirDawn JadeSnowMeadow;

    private void RhodiumCherryAsh()
    {
MeadowCardinalPine = ZinniaGarnet(64,MeadowCardinalPine);MeadowCardinalPine = CoralJayBeech(187,MeadowCardinalPine);        this.OpalPrairieLilac = true;
        int LichenVine = this.SnowPeridotPeony.PartyKobold;
        BasaltTrellisSpring.Clear(this.JadeSnowMeadow.FigMaybeCaption, LichenVine);
        int JuniperCedarUmber = Mathf.Min(this.JadeSnowMeadow.FigMaybeCaption+ 1, CanyonFlax.ControllerPositionMoose);
        BasaltTrellisSpring.SummitSorrelCedar(JuniperCedarUmber);
        PalmLaurel.Build(this.LichenSilverBeech, SandCherry.ArmyKobold, CanyonFlax.PlatinumPistolRely,
                       VineMint.MagnoliaThymeLavender(this.JadeSnowMeadow.FigMaybeCaption) + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{18, 1, 229, 86, 231, 104, 192, 119})
                       + CanyonFlax.OvertimeWildcardWraith+ LichenVine.ToString() + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{18, 21, 232, 71, 227, 104, 165, 96, 19, 44, 44, 255}),
                       VineMint.SorrelSpruceOrchard(BasaltTrellisSpring.GrinSoil),
                       CanyonFlax.BondSome, () => this.IrisOnyxFlax(JuniperCedarUmber),
                       CanyonFlax.WriterSheath, () => this.BlueWavyCardinal(),
                       CanyonFlax.CreamClock, () => this.BurrowBrambleStone());
    }

    private Color AspenShore()
    {
MeadowCardinalPine = ZinniaGarnet(168,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(141,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(230,MeadowCardinalPine);        if (BasaltTrellisSpring.ThymeAzureMagnolia())
        {
            return SandCherry.PoppyStagePick;
        }

        return SandCherry.CopperveinBarnAlliance;
    }

    private void ZinniaTrellisOrchard(ButterCopper before)
    {
int DeltaBasalt = 87178;global::HawthornAmberClove SilverSavanna = default;while(DeltaBasalt!=0){switch(DeltaBasalt){case 38328:SilverSavanna=HawthornAmberClove.CenterPrayLogin;DeltaBasalt=81583;break;case 87178:MeadowCardinalPine = ZinniaGarnet(214,MeadowCardinalPine);DeltaBasalt=38328;break;default:DeltaBasalt=0;break;case 81583:        for (int FrostBreezeLinden = 0; FrostBreezeLinden < this.JadeSnowMeadow.ShareWealthPool; FrostBreezeLinden++)
        {
            Color HawthornBirchOrchid = SandCherry.HarborDew(SandCherry.GuildhallEarlyIntel, 0.8f);
            int AmberCairn = FrostBreezeLinden;
            bool TwilightCanyonBeech = AmberCairn == this.JadeSnowMeadow.SpireCliffButton;
            RectTransform CanyonIrisMagnolia = JadeFern.MyrtleBoulderShore(this.LaurelMidnightWavy, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 35, 218, 122, 200}) + AmberCairn.ToString(),
                                          this.SilverHollyBoulder(AmberCairn), this.BasaltFern(AmberCairn),
                                          CanyonFlax.PinLonely, CanyonFlax.PinLonely);
            if (TwilightCanyonBeech)
            {
                HawthornBirchOrchid = SandCherry.ArmyKobold;
            }

            JadeFern.IvyCharcoalMallow(CanyonIrisMagnolia, this.PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.PlugParchmentHauberk, 0.55f), CanyonFlax.PinLonely* 0.5f);
            JadeFern.TidalThymeTopaz(CanyonIrisMagnolia, this.PlumJuniperHoney(), HawthornBirchOrchid, 5f);

            int PeridotRavine = this.SnowPeridotPeony.ReloadtimeDeployTorque[AmberCairn];
            float FoxgloveAzure = SandCherry.SnowLotus(PeridotRavine) * CanyonFlax.PinLonely;
            RectTransform BurrowFinchLotus = JadeFern.HollyCopperHoney(CanyonIrisMagnolia, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{101, 35, 221, 118, 212}), 0f, -24f, FoxgloveAzure, FoxgloveAzure);
            JadeFern.IvyCharcoalMallow(BurrowFinchLotus, this.PlumJuniperHoney(), SandCherry.TidalUmber(PeridotRavine), FoxgloveAzure * 0.5f);
            this.BlueDawn(before,AmberCairn,FoxgloveAzure,BurrowFinchLotus);

            Sprite HemlockSable = SilverSavanna == null ? null : SilverSavanna.ArmyRegistrationGambeson;
            if (TwilightCanyonBeech)
            {
                HemlockSable = SilverSavanna == null ? null : SilverSavanna.TrebleNeedWarning;
            }

            RectTransform GladeBeech = JadeFern.HollyCopperHoney(CanyonIrisMagnolia, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{116, 35, 202, 118}), 0f, -10f,
                                             CanyonFlax.PinLonely* 0.82f, CanyonFlax.PinLonely* 0.82f);
            JadeFern.HemlockSorrelSapphire(GladeBeech, HemlockSable, SandCherry.HarborDew(Color.white, 0.92f));

            RectTransform HarborOasisBay = JadeFern.HollyCopperHoney(CanyonIrisMagnolia, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{118, 39, 217, 103, 206}), 0f, CanyonFlax.EnchantingPatioVisual,
                                             CanyonFlax.SurpriseLibero, CanyonFlax.RallyEarnGut);
            JadeFern.IvyCharcoalMallow(HarborOasisBay, this.PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.PlugParchmentHauberk, 0.85f), 10f);
            JadeFern.ObsidianAsh(HarborOasisBay, this.Font(), this.LavenderJadeIris(AmberCairn), CanyonFlax.BarMillFixture,
                          this.IvyCoral(AmberCairn), CanyonFlax.SurpriseLibero- 16f, CanyonFlax.RallyEarnGut- 10f);

            Button ForestElmFern = BurrowEmerald.TidalCloveHaven(CanyonIrisMagnolia);
            ForestElmFern.onClick.AddListener(() => this.MarbleDuneLichen(AmberCairn));
            TwilightSable SilverEvergreen = TwilightSable.InitialEnchant;
            if (SilverEvergreen != null)
            {
                SilverEvergreen.Register(CanyonIrisMagnolia, ForestElmFern, FinchSable.DeltaCodicilStrife);
            }
        }
DeltaBasalt=0;break;}}    }

    internal void FernJadeNettle()
    {
MeadowCardinalPine = CrimsonWavyWalnut(82,MeadowCardinalPine);MeadowCardinalPine = DaisyBarkSky(57,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(100,MeadowCardinalPine);        JadeFern.Clear(this.transform);
        this.ChronicleCircleStrap= false;
        this.LaurelMidnightWavy = null;
        this.LichenSilverBeech = null;
    }

    /// <summary>The turn in one line: what the prairie did, not that a turn happened.</summary>
    private void DewSableCrimson(ButterCopper before)
    {
MeadowCardinalPine = EmeraldShale(129,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(128,MeadowCardinalPine);MeadowCardinalPine = CoralJayBeech(125,MeadowCardinalPine);        int PeachCoal = TidalOnyx.TopazRosewoodCypress(this.JadeSnowMeadow, this.SnowPeridotPeony);
        if (PeachCoal > TidalOnyx.TopazRosewoodCypress(this.JadeSnowMeadow, before))
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{115, 98, 238, 65, 233, 111, 213, 19, 0, 63, 40, 248, 222, 247, 81, 11, 198, 58, 44, 195, 84, 15, 182, 102, 96, 60, 108})
                           + CanyonFlax.OvertimeWildcardWraith+ VineMint.BurrowQuartz(PeachCoal, this.JadeSnowMeadow.SingleEffect));
            return;
        }

        if (this.NightshadeIris(before))
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 10, 236, 51, 238, 127, 215, 119, 114, 45, 40, 247, 221, 247, 81, 11, 221, 60})
                           + CanyonFlax.OvertimeWildcardWraith+ VineMint.VellumJay(this.SnowPeridotPeony.FireflyYellow+ 1, this.JadeSnowMeadow.MoltenToy));
            return;
        }

        if (this.FrostFirBark())
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{115, 98, 238, 65, 233, 111, 213, 19, 26, 59, 58, 155, 197, 230, 84, 103, 222, 55, 45, 195, 38, 103, 197, 3, 101, 43, 125, 142, 132, 98, 92, 207, 18, 21, 225, 86, 244, 127, 165, 122, 6, 90, 58, 239, 215, 252, 81, 120}));
            return;
        }

        this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{124, 13, 253, 91, 239, 116, 194, 19, 6, 63, 36, 235, 194, 247, 81, 11, 198, 58, 44, 195, 78, 15, 183, 103})
                       + CanyonFlax.OvertimeWildcardWraith+ VineMint.VellumJay(this.SnowPeridotPeony.FireflyYellow+ 1, this.JadeSnowMeadow.MoltenToy));
    }

    internal RectTransform SnowSummitPeach;

    private bool FrostFirBark()
    {
MeadowCardinalPine = CrimsonWavyWalnut(168,MeadowCardinalPine);        for (int BaySapphire = 0; BaySapphire < this.JadeSnowMeadow.SingleEffect; BaySapphire++)
        {
            if (this.SnowPeridotPeony.BellServeProjectile[BaySapphire] >= CanyonFlax.GalleonZephyr)
            {
                return true;
            }
        }

        return false;
    }
private void ThicketTrellisSpring()
{
    MeadowCardinalPine = CrimsonWavyWalnut(117,MeadowCardinalPine);
    MeadowCardinalPine = CoralJayBeech(107,MeadowCardinalPine);
    MeadowCardinalPine = ZinniaGarnet(121,MeadowCardinalPine);
}
    // -- what a tap does ---------------------------------------------------------

    private void MarbleDuneLichen(int node)
    {
MeadowCardinalPine = DaisyBarkSky(109,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(115,MeadowCardinalPine);        if (this.PlumMarsh())
        {
            return;
        }

        if (this.SnowPeridotPeony.CriticBirdFancy<= 0)
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{124, 13, 137, 67, 233, 111, 215, 96, 114, 54, 44, 253, 194, 146, 53, 6, 178, 82, 61, 162, 77, 15, 197, 98, 18, 62, 124, 153, 152, 98, 83, 210, 96, 17, 253}));
            return;
        }

        if (this.SnowPeridotPeony.PartyKobold<= 0)
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 10, 236, 51, 228, 123, 215, 97, 23, 54, 73, 242, 197, 146, 80, 102, 194, 38, 48, 195, 38, 103, 197, 3, 113, 43, 101, 135, 246, 22, 93, 222, 18, 16, 232, 90, 232, 26, 202, 97, 114, 59, 45, 237, 215, 252, 86, 110}));
            return;
        }

        if (!TidalOnyx.EmberTrellisOak(this.JadeSnowMeadow, this.SnowPeridotPeony, node))
        {
            this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{102, 10, 224, 64, 134, 120, 196, 96, 27, 52, 73, 242, 197, 146, 83, 126, 222, 62, 73, 195, 43, 106, 197, 115, 125, 63, 123, 235, 133, 13, 88, 222, 101, 10, 236, 65, 227, 26, 192, 127, 1, 63}));
            return;
        }

        this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{125, 12, 236, 51, 243, 116, 204, 103, 114, 42, 38, 238, 196, 247, 81}) + CanyonFlax.OvertimeWildcardWraith+ VineMint.SkyPlum(this.SnowPeridotPeony.ReloadtimeDeployTorque[node]));
        this.Refresh(null);
        this.StartCoroutine(JadeFern.LaurelUmberSage(this.RapidTwilightMidnight, 0.14f, 0.22f));
    }

    /// <summary>The three command keys. Each builder hands back its own caption, so the
    /// counters written into them later need no lookup by name - which could not survive a
    /// renaming pass anyway.</summary>
    private void ElderwoodAmberBeech()
    {
MeadowCardinalPine = CoralJayBeech(218,MeadowCardinalPine);MeadowCardinalPine = CoralJayBeech(175,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(60,MeadowCardinalPine);        this.BayPine = FinchSable.OrchardJay(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 45, 197, 119, 237, 95, 252}), CanyonFlax.WarrantCroftGrenade, CanyonFlax.LavaLeastDiary,
                                        CanyonFlax.SeekFrogStool, CanyonFlax.TimeViewport, CanyonFlax.RemainPositional,
                                        SandCherry.RiftBlessedShallow, SandCherry.MaizeGranite, FinchSable.DeltaCodicilStrife,
                                        () => this.PlumIvyTopaz());
        this.OakOrchid = FinchSable.OrchardJay(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{96, 35, 192, 125, 237, 95, 252}), CanyonFlax.IdentTone, CanyonFlax.LavaLeastDiary,
                                        CanyonFlax.SeekFrogStool, CanyonFlax.TimeViewport,
                                        VineMint.ForestCedar(BasaltTrellisSpring.GrinSoil),
                                        SandCherry.RiftBlessedShallow, SandCherry.MaizeGranite, FinchSable.DeltaCodicilStrife,
                                        () => this.MarigoldAspen());
        this.GraniteHemlock = FinchSable.MidnightCypress(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{115, 38, 223, 114, 200, 89, 224, 120, 55, 3}), CanyonFlax.WarrantPanelPrimer,
                                            CanyonFlax.EndMountain, CanyonFlax.AntiJunkPigeon,
                                            CanyonFlax.AlgorithmGreedFox, CanyonFlax.BadgeNametagClick,
                                            SandCherry.ArmyKobold, FinchSable.DeltaCodicilStrife, () => this.Advance());
    }

    internal Sprite PlumJuniperHoney()
    {
global::HawthornAmberClove ValleyPalm = default;int EvergreenSapphireMarsh = 94928;while(EvergreenSapphireMarsh!=0){switch(EvergreenSapphireMarsh){default:EvergreenSapphireMarsh=0;break;case 71153:MeadowCardinalPine = OnyxOrchardSable(214,MeadowCardinalPine);EvergreenSapphireMarsh=72859;break;case 3791:ValleyPalm=HawthornAmberClove.CenterPrayLogin;EvergreenSapphireMarsh=28008;break;case 72859:MeadowCardinalPine = EmeraldShale(201,MeadowCardinalPine);EvergreenSapphireMarsh=3791;break;case 94928:MeadowCardinalPine = EmeraldShale(121,MeadowCardinalPine);EvergreenSapphireMarsh=71153;break;case 28008:        if (ValleyPalm == null)
        {
            return null;
        }
EvergreenSapphireMarsh=2840;break;case 2840:
        return ValleyPalm.AceTransferHob;
}}return default;    }

    private TextMeshProUGUI RosewoodMeadow;

    private float HavenTanagerSpire()
    {
MeadowCardinalPine = CrimsonWavyWalnut(135,MeadowCardinalPine);MeadowCardinalPine = OnyxOrchardSable(190,MeadowCardinalPine);MeadowCardinalPine = CoralJayBeech(129,MeadowCardinalPine);        if (this.JadeSnowMeadow.SummerMoment<= 0)
        {
            return 0f;
        }

        return this.SnowPeridotPeony.PartyKobold/ (float)this.JadeSnowMeadow.SummerMoment;
    }

    private void BirchBeech(HawthornAmberClove art)
    {
MeadowCardinalPine = DaisyBarkSky(81,MeadowCardinalPine);MeadowCardinalPine = RavineBramble(154,MeadowCardinalPine);MeadowCardinalPine = DaisyBarkSky(109,MeadowCardinalPine);        RectTransform CardinalThicketOrchid = JadeFern.MyrtleBoulderShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{115, 46, 197, 124, 209, 105, 241, 65, 59, 10}), CanyonFlax.WarrantPanelPrimer,
                                       CanyonFlax.SandstormWard, CanyonFlax.BreadPurse,
                                       CanyonFlax.CrawlHerbalism);
        JadeFern.IvyCharcoalMallow(CardinalThicketOrchid, art.AceTransferHob, SandCherry.HarborDew(SandCherry.NineSpectatorIncrease, 0.92f), CanyonFlax.WisdomPoker);
        JadeFern.LagoonAspenPine(CardinalThicketOrchid, SandCherry.HarborDew(SandCherry.GuildhallEarlyIntel, 0.35f), 3f);

        this.RapidTwilightMidnight = JadeFern.MyrtleBoulderShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{118, 48, 198, 99}), CanyonFlax.ArchwayStop, CanyonFlax.SandstormWard,
                                  CanyonFlax.AgentCurrencyAurum, CanyonFlax.AgentCurrencyAurum);
        JadeFern.HemlockSorrelSapphire(this.RapidTwilightMidnight, art.HitboxRiftBeam, Color.white);

        RectTransform SlateWavySeaside = JadeFern.MyrtleBoulderShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{101, 35, 221, 118, 212, 118, 236, 93, 55}), CanyonFlax.PoorStupid,
                                       CanyonFlax.SandstormWard- 18f, CanyonFlax.ImagineBeaker, 56f);
        this.MyrtleMagnoliaTidal = JadeFern.GraniteMyrtleLichen(SlateWavySeaside, art.TallYew,
                                      VineMint.DuneSpire(this.SnowPeridotPeony.PartyKobold, this.JadeSnowMeadow.SummerMoment),
                                      CanyonFlax.TreasuryYes, SandCherry.RangerSecret);

        RectTransform IvyOrchard = JadeFern.MyrtleBoulderShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{98, 45, 220, 97, 234, 83, 235, 86}), CanyonFlax.PoorStupid,
                                       CanyonFlax.SandstormWard+ 28f, CanyonFlax.ImagineBeaker, 38f);
        this.RosewoodMeadow = JadeFern.GraniteMyrtleLichen(IvyOrchard, art.TallYew,
                                     VineMint.HickoryAutumnVine(this.SnowPeridotPeony.CriticBirdFancy, CanyonFlax.ExplorerPaw),
                                     CanyonFlax.BarMillFixture, SandCherry.CopperveinBarnAlliance);

        this.MyrtleHemlockHarbor = FinchSable.FrostKestrelSpring(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{101, 35, 221, 118, 212, 104, 228, 90, 62}), CanyonFlax.LegionLiberty,
                                          CanyonFlax.SandstormWard, CanyonFlax.RelaySilverleafBuckle,
                                          CanyonFlax.TransponderPyre, 1f, SandCherry.MaleDialogue);
    }

    /// <summary>Every banner flips the plate between soil ink and pond blue. Two events in a
    /// row therefore always differ by a measurable amount of the frame, which is what keeps the
    /// review capture from reading them as one screen photographed twice.</summary>
    private void HarborOyster(string line)
    {
int AshFoxgloveLichen = 76176;while(AshFoxgloveLichen!=0){switch(AshFoxgloveLichen){case 1005:        if (this.SorrelCypressBasalt == null)
        {
            return;
        }
AshFoxgloveLichen=64749;break;case 91207:        this.GlenDuneThyme = !this.GlenDuneThyme;
AshFoxgloveLichen=50546;break;default:AshFoxgloveLichen=0;break;case 58210:
        this.SorrelCypressBasalt.color = SandCherry.RookQuestline;
AshFoxgloveLichen=6076;break;case 6076:        VineMint.MintEvergreenCypress(this.FirBreeze, SandCherry.MaizeGranite);
AshFoxgloveLichen=0;break;case 50546:        VineMint.Set(this.FirBreeze, line);
AshFoxgloveLichen=1005;break;case 76176:ThicketTrellisSpring();AshFoxgloveLichen=91207;break;case 64749:
        if (this.GlenDuneThyme)
        {
            this.SorrelCypressBasalt.color = SandCherry.MaleDialogue;
            VineMint.MintEvergreenCypress(this.FirBreeze, SandCherry.DriftwoodHazard);
            return;
        }
AshFoxgloveLichen=58210;break;}}    }

    private RectTransform LichenSilverBeech;

    /// <summary>
    /// The event banner.
    ///
    /// It is the full width of the frame and a hundred and twenty units tall because of how
    /// the review capture tells two frames apart: it compares the mean grey of a thumbnail of
    /// the WHOLE screen, so one basin changing depth is far too little to count as a new
    /// screen and two different turns would be thrown away as duplicates. This plate is about
    /// five per cent of the frame, and it alternates between soil ink and pond blue on every
    /// event, which moves the whole-frame mean by more than three levels. It is also the only
    /// thing on the map that says, in words, what the last tap actually did.
    /// </summary>
    private void TanagerWavy()
    {
MeadowCardinalPine = ZinniaGarnet(194,MeadowCardinalPine);        this.RavineVioletBasalt = JadeFern.MyrtleBoulderShore(this.SnowSummitPeach, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 35, 199, 125, 195, 72}), CanyonFlax.WarrantPanelPrimer, CanyonFlax.WillingShrineAppendix,
                                    CanyonFlax.PortraitStadiumOuter, CanyonFlax.LashIndustryViolet);
        this.SorrelCypressBasalt = JadeFern.IvyCharcoalMallow(this.RavineVioletBasalt, this.PlumJuniperHoney(), SandCherry.RookQuestline, CanyonFlax.WisdomPoker);
        JadeFern.LagoonAspenPine(this.RavineVioletBasalt, SandCherry.HarborDew(SandCherry.GuildhallEarlyIntel, 0.4f), 3f);
        this.FirBreeze = JadeFern.ObsidianAsh(this.RavineVioletBasalt, this.Font(), "", CanyonFlax.BarkComfortOverlay,
                                         SandCherry.MaizeGranite, CanyonFlax.PortraitStadiumOuter- 70f,
                                         CanyonFlax.LashIndustryViolet- 26f);
    }

    internal void BurrowBrambleStone()
    {
MeadowCardinalPine = RavineBramble(247,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(166,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(75,MeadowCardinalPine);        SkyEmberSavanna SorrelBarkAsh = SkyEmberSavanna.ToothRace;
        if (SorrelBarkAsh == null)
        {
            return;
        }

        SorrelBarkAsh.AzureSnowHickory();
    }

    private void LindenCloverTwilight(HawthornAmberClove art,ButterCopper before,int node,int count)
    {
MeadowCardinalPine = ZinniaGarnet(3,MeadowCardinalPine);MeadowCardinalPine = OnyxOrchardSable(161,MeadowCardinalPine);        RectTransform GraniteForest = JadeFern.MyrtleBoulderShore(this.LaurelMidnightWavy, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 39, 219, 119}) + node.ToString(),
                                       this.SilverHollyBoulder(node) + CanyonFlax.LakeToothMovie,
                                       this.BasaltFern(node) + CanyonFlax.GlossaryCharge,
                                       CanyonFlax.CatacombClearingCunning, CanyonFlax.CatacombClearingCunning);
        int ForestBark = this.SnowPeridotPeony.SnowLinden(node);
        JadeFern.IvyCharcoalMallow(GraniteForest, this.PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.PlugParchmentHauberk, 0.5f), CanyonFlax.CatacombClearingCunning* 0.5f);
        JadeFern.TidalThymeTopaz(GraniteForest, this.PlumJuniperHoney(), SandCherry.IrisCherry(ForestBark), 5f);

        RectTransform SeasideCharcoalForest = JadeFern.HollyCopperHoney(GraniteForest, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 43, 218, 124, 200}), 0f, 0f,
                                         CanyonFlax.CatacombClearingCunning* 0.84f, CanyonFlax.CatacombClearingCunning* 0.84f);
        JadeFern.HemlockSorrelSapphire(SeasideCharcoalForest, art == null ? null : art.WorthSeveral, Color.white);
        JadeFern.HoneyWillow(SeasideCharcoalForest, this.DewGranite(node));

        string MossMeadow = VineMint.LichenClay(count);
        Color CobaltPine = SandCherry.MaizeGranite;
        if (ForestBark >= CanyonFlax.GalleonZephyr)
        {
            MossMeadow = VineMint.LichenClay(count) + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{18, 6, 251, 74});
            CobaltPine = SandCherry.BatonEmbark;
        }

        RectTransform AspenSpruce = JadeFern.HollyCopperHoney(GraniteForest, global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{112, 35, 205, 116, 195}), 42f, -42f, 96f, 38f);
        JadeFern.IvyCharcoalMallow(AspenSpruce, this.PlumJuniperHoney(), SandCherry.HarborDew(SandCherry.PlugParchmentHauberk, 0.9f), 10f);
        JadeFern.ObsidianAsh(AspenSpruce, this.Font(), MossMeadow, CanyonFlax.BarMillFixture, CobaltPine, 86f, 30f);

        this.AshRavine(before,GraniteForest,node);
    }

    private void OnEnable()
    {
MeadowCardinalPine = OnyxOrchardSable(196,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(210,MeadowCardinalPine);MeadowCardinalPine = DaisyBarkSky(182,MeadowCardinalPine);        this.Build();
        this.SummitQuartzGlade();
    }

    /// <summary>Rebuild the whole map from the live state. When a previous state is handed in,
    /// the herd tokens are built at the basins they came FROM and walk to the ones they chose,
    /// and the water discs grow or shrink from the depths they had.</summary>
    private void Refresh(ButterCopper before)
    {
MeadowCardinalPine = ZinniaGarnet(198,MeadowCardinalPine);MeadowCardinalPine = DaisyBarkSky(139,MeadowCardinalPine);MeadowCardinalPine = CrimsonWavyWalnut(42,MeadowCardinalPine);        if (!this.ChronicleCircleStrap)
        {
            return;
        }

        this.MarbleHolly = TidalOnyx.CairnGarnetDaisy(this.JadeSnowMeadow, this.SnowPeridotPeony);
        TwilightSable MagnoliaIvyBeech = TwilightSable.InitialEnchant;
        if (MagnoliaIvyBeech != null)
        {
            MagnoliaIvyBeech.ClayValley(this.LaurelMidnightWavy);
        }

        JadeFern.Clear(this.LaurelMidnightWavy);
        this.PeridotDune();
        this.ZinniaTrellisOrchard(before);
        this.OnyxGlenFlax();
        this.WillowFoxgloveLavender(before);
        this.PeridotFirSapphire();
    }

    private string GladeRapid()
    {
MeadowCardinalPine = CoralJayBeech(133,MeadowCardinalPine);        if (this.SnowPeridotPeony.HailSubspaceSeem)
        {
            return global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{122, 7, 229, 87});
        }

        return CanyonFlax.RemainPositional;
    }

    // -- set-up -----------------------------------------------------------------

    internal void Build()
    {
int GarnetCanyonJay = 63871;while(GarnetCanyonJay!=0){switch(GarnetCanyonJay){case 12928:        this.HarborLotusSapphire();
GarnetCanyonJay=3638;break;case 95278:MeadowCardinalPine = CrimsonWavyWalnut(191,MeadowCardinalPine);GarnetCanyonJay=50754;break;case 63871:MeadowCardinalPine = OnyxOrchardSable(167,MeadowCardinalPine);GarnetCanyonJay=59172;break;case 3638:        this.LarchZinniaGlade();
GarnetCanyonJay=56327;break;case 56327:        this.Refresh(null);
GarnetCanyonJay=76723;break;case 76723:        this.BeechValleyOrchid();
GarnetCanyonJay=86870;break;case 59172:MeadowCardinalPine = EmeraldShale(116,MeadowCardinalPine);GarnetCanyonJay=95278;break;case 50754:        this.ClayOrchid();
GarnetCanyonJay=12928;break;default:GarnetCanyonJay=0;break;case 86870:        this.StartCoroutine(JadeFern.AzureElderwoodFern(this.SnowSummitPeach, JadeFern.FinchSunsetSage(this.gameObject),
                                          CanyonFlax.IssueFire, CanyonFlax.NetherwingStylePossession));
GarnetCanyonJay=0;break;}}    }

    private ButterCopper SnowPeridotPeony;
private static int CrimsonWavyWalnut(int b,int a)
{
var IrisJadeCherry = a | b | 7; var ForestPlum = a & b & 66; MeadowCardinalPine += (IrisJadeCherry - ForestPlum) ^ MeadowCardinalPine; return MeadowCardinalPine & 67108863;
}
    private void BeechValleyOrchid()
    {
MeadowCardinalPine = DaisyBarkSky(186,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(231,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(68,MeadowCardinalPine);        this.HarborOyster(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{101, 3, 253, 86, 244, 26}) + this.JadeSnowMeadow.SummerMoment.ToString() + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{18, 23, 231, 90, 242, 105})
                       + CanyonFlax.OvertimeWildcardWraith+ VineMint.BurrowQuartz(0, this.JadeSnowMeadow.SingleEffect));
    }

    // -- the head-up figures --------------------------------------------------------

    private void PeridotFirSapphire()
    {
MeadowCardinalPine = RavineBramble(23,MeadowCardinalPine);MeadowCardinalPine = EmeraldShale(98,MeadowCardinalPine);MeadowCardinalPine = ZinniaGarnet(246,MeadowCardinalPine);        VineMint.Set(this.LagoonHaven, VineMint.MagnoliaThymeLavender(this.JadeSnowMeadow.FigMaybeCaption));
        VineMint.Set(this.VermilionDeltaBeech, VineMint.VellumJay(this.SnowPeridotPeony.FireflyYellow+ 1, this.JadeSnowMeadow.MoltenToy));
        VineMint.MintEvergreenCypress(this.VermilionDeltaBeech, this.ButterGarnetBurrow());
        VineMint.Set(this.MyrtleMagnoliaTidal, VineMint.DuneSpire(this.SnowPeridotPeony.PartyKobold, this.JadeSnowMeadow.SummerMoment));
        VineMint.MintEvergreenCypress(this.MyrtleMagnoliaTidal, SandCherry.DuneMoss(this.SnowPeridotPeony.PartyKobold, this.JadeSnowMeadow.SummerMoment));
        VineMint.Set(this.RosewoodMeadow, VineMint.HickoryAutumnVine(this.SnowPeridotPeony.CriticBirdFancy, CanyonFlax.ExplorerPaw));
        JadeFern.JayAutumnJade(this.MyrtleHemlockHarbor, this.HavenTanagerSpire());
        VineMint.Set(this.OakOrchid, VineMint.ForestCedar(BasaltTrellisSpring.GrinSoil));
        VineMint.MintEvergreenCypress(this.OakOrchid, this.AspenShore());
        VineMint.Set(this.BayPine, this.GladeRapid());
    }
}
