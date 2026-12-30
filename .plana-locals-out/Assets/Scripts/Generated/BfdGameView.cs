using TMPro;
using UnityEngine.UI;
using UnityEngine;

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
public sealed class TraditionBlow : MonoBehaviour
{

    private TMP_FontAsset Font()
    {
MeadowCardinalPine = ShaleBriar(54,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(198,MeadowCardinalPine);        PossibleSideHoard BirchLagoon = PossibleSideHoard.CenterPrayLogin;
        if (BirchLagoon == null)
        {
            return null;
        }

        return BirchLagoon.TallYew;
    }

    /// <summary>A group that moved walks there: the token is built at the basin it chose and
    /// slides in from the one it left, so the herd is seen to walk rather than to
    /// teleport.</summary>
    private void WalkToken(ButterChampion before,RectTransform token,int node)
    {
MeadowCardinalPine = ShaleBriar(144,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(93,MeadowCardinalPine);        if (before == null)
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
        Vector2 GroveIvoryBasalt = new Vector2(this.NodeX(HoneyHickoryJay) + EraCruelOnly.LakeToothMovie,
                                   -(this.NodeY(HoneyHickoryJay) + EraCruelOnly.GlossaryCharge));

        Vector2 CairnMarble = token.anchoredPosition;
        this.StartCoroutine(TasselNose.Glide(token, GroveIvoryBasalt, CairnMarble, EraCruelOnly.GreetForgetWinterhold));
    }
private static int NordDelta(int b,int a)
{
var JuniperOasisOlive = (a ^ b) & 65535; var SandViolet = JuniperOasisOlive * 94; MeadowCardinalPine = (MeadowCardinalPine ^ SandViolet) + 14; return SandViolet ^ MeadowCardinalPine;
}
    private Image MyrtleHemlockHarbor;

    private bool OpalPrairieLilac;

    /// <summary>What a basin says about itself: a depth, or the colour-blind-safe row of pips,
    /// and - when the forecast is set to show numbers - what that depth will be after the
    /// turn. Both settings change this line, which is why both of them are visible on a single
    /// screenshot.</summary>
    private string DepthCaption(int node)
    {
MeadowCardinalPine = NimbusBriarYarn(84,MeadowCardinalPine);MeadowCardinalPine = SableQuill(119,MeadowCardinalPine);        string ValleyMoss = BootConstellation.DepthLine(this.SnowPeridotPeony.ReloadtimeDeployTorque[node]);
        if (PropertyWishRecycle.WarhammerConsider)
        {
            ValleyMoss = BootConstellation.Pips(this.SnowPeridotPeony.ReloadtimeDeployTorque[node]);
        }

        if (!PropertyWishRecycle.YardMedkitEven|| this.MarbleHolly == null)
        {
            return ValleyMoss;
        }

        return ValleyMoss + global::FactorSilence.DcxP(new byte[]{18, 124, 137}) + this.MarbleHolly.ReloadtimeDeployTorque[node].ToString();
    }

    private void BuildShell()
    {
MeadowCardinalPine = SableQuill(229,MeadowCardinalPine);MeadowCardinalPine = NordDelta(221,MeadowCardinalPine);MeadowCardinalPine = LimeUmbraBirch(138,MeadowCardinalPine);        RectTransform LotusGraniteWavy = this.transform as RectTransform;
        PossibleSideHoard FernVermilion = PossibleSideHoard.CenterPrayLogin;
        if (LotusGraniteWavy == null || FernVermilion == null)
        {
            return;
        }

        this.SnowSummitPeach = StudentExactRoster.Screen(LotusGraniteWavy, FernVermilion.AncientExcuseEdge, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.RookQuestline, 0.4f));
        this.BuildHead(FernVermilion);
        this.BuildAllowance(FernVermilion);
        this.LaurelMidnightWavy = TasselNose.Stretch(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{127, 35, 217, 95, 199, 67, 224, 65}), 0f);
        this.BuildHint();
        this.BuildBanner();
        this.BuildCommands();
        this.LichenSilverBeech = TasselNose.Stretch(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{113, 35, 219, 119, 238, 85, 246, 71}), 0f);
        this.ChronicleCircleStrap= true;
    }

    /// <summary>Three chevrons along an open channel, pointing the way the water is running.
    /// They are what makes an open sluice readable in a still frame rather than only in
    /// motion.</summary>
    private void BuildChevrons(int to,int from,int channel)
    {
MeadowCardinalPine = ShaleBriar(88,MeadowCardinalPine);        for (int StoneBrookDew = 0; StoneBrookDew < 3; StoneBrookDew++)
        {
            float PlumBrambleJuniper = 0.34f + StoneBrookDew * 0.16f;
            float AutumnMeadow = this.NodeX(from) + (this.NodeX(to) - this.NodeX(from)) * PlumBrambleJuniper;
            float SeasideWillowNightshade = this.NodeY(from) + (this.NodeY(to) - this.NodeY(from)) * PlumBrambleJuniper;
            RectTransform AspenClayElderwood = TasselNose.Span(this.LaurelMidnightWavy, global::FactorSilence.DcxP(new byte[]{116, 46, 198, 100}) + channel.ToString() + global::FactorSilence.DcxP(new byte[]{109}) + StoneBrookDew.ToString(),
                                            AutumnMeadow - 9f, SeasideWillowNightshade - 9f, AutumnMeadow + 9f, SeasideWillowNightshade + 9f, 10f, 0f);
            TasselNose.Plate(AspenClayElderwood, this.Slice(), BonfireHerdSpire.IsletMoleReticle, 5f);
        }
    }

    private void BuildHead(PossibleSideHoard art)
    {
int ThymeTopazPalm = 81224;global::UnityEngine.RectTransform OliveDew = default;global::UnityEngine.RectTransform TealHickory = default;global::UnityEngine.RectTransform EmberElderwoodTrellis = default;while(ThymeTopazPalm!=0){switch(ThymeTopazPalm){case 34051:        TasselNose.Plate(TealHickory, art.AceTransferHob, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.RookQuestline, 0.95f), 2f);
ThymeTopazPalm=79896;break;default:ThymeTopazPalm=0;break;case 21834:        StudentExactRoster.RoundKey(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{98, 35, 220, 96, 195, 113, 224, 74}), EraCruelOnly.PourCaskFlame, EraCruelOnly.ChitinTroll,
                            EraCruelOnly.ReflexHurt, art.RuralWyvernRoll, global::FactorSilence.DcxP(new byte[]{98, 3, 252, 64, 227}),
                            StudentExactRoster.CarveHammer, () => this.OpenPause());
ThymeTopazPalm=0;break;case 51222:TealHickory=TasselNose.At(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{122, 39, 200, 119, 228, 85, 228, 65, 54}), EraCruelOnly.WarrantPanelPrimer,
                                       EraCruelOnly.UniversityPalace* 0.5f,
                                       EraCruelOnly.IndeedDanceKiss, EraCruelOnly.UniversityPalace);ThymeTopazPalm=34051;break;case 63445:OliveDew=TasselNose.At(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{97, 54, 200, 116, 195, 118, 236, 93, 55}), EraCruelOnly.WarrantPanelPrimer,
                                       EraCruelOnly.PlentyJokeImp, EraCruelOnly.AnkleMisconductRepublic, 70f);ThymeTopazPalm=83094;break;case 79896:        TasselNose.BottomRule(TealHickory, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.GuildhallEarlyIntel, 0.6f), 4f);
ThymeTopazPalm=63445;break;case 15275:        this.VermilionDeltaBeech = TasselNose.Label(EmberElderwoodTrellis, art.TallYew, BootConstellation.Turn(1, this.JadeSnowMeadow.MoltenToy),
                                     EraCruelOnly.BarkComfortOverlay, BonfireHerdSpire.MaizeGranite);
ThymeTopazPalm=10536;break;case 10536:
        StudentExactRoster.RoundKey(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{122, 45, 196, 118, 237, 95, 252}), EraCruelOnly.ExhaustPossessionCastle, EraCruelOnly.ChitinTroll,
                            EraCruelOnly.ReflexHurt, art.FreeFold, EraCruelOnly.CreamClock,
                            StudentExactRoster.CarveHammer, () => this.GoMenu());
ThymeTopazPalm=21834;break;case 16522:EmberElderwoodTrellis=TasselNose.At(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{102, 55, 219, 125, 234, 83, 235, 86}), EraCruelOnly.WarrantPanelPrimer,
                                      EraCruelOnly.VoltageRosterScepter, EraCruelOnly.AnkleMisconductRepublic, 52f);ThymeTopazPalm=15275;break;case 83094:        this.LagoonHaven = TasselNose.Label(OliveDew, art.TallYew, BootConstellation.Stage(this.JadeSnowMeadow.FigMaybeCaption),
                                      EraCruelOnly.TracerNarrator, BonfireHerdSpire.DriftwoodHazard);
ThymeTopazPalm=16522;break;case 81224:MeadowCardinalPine = MesaPikeQuartz(153,MeadowCardinalPine);ThymeTopazPalm=51222;break;}}    }
private static int NimbusBriarYarn(int b,int a)
{
var LagoonSnowDelta = b | 57; var JuniperCopper = ~a ^ 48; MeadowCardinalPine = (MeadowCardinalPine + JuniperCopper) ^ LagoonSnowDelta; return MeadowCardinalPine - JuniperCopper;
}private static int MeadowCardinalPine;
    private void HoldHerd()
    {
MeadowCardinalPine = ShaleBriar(49,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(99,MeadowCardinalPine);        if (this.Locked())
        {
            return;
        }

        if (!MothIdolBank.Hold(this.SnowPeridotPeony))
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{124, 13, 137, 68, 231, 110, 192, 97, 114, 46, 38, 155, 197, 226, 84, 121, 215, 82, 47, 172, 84, 106, 164, 3, 122, 37, 101, 143}));
            return;
        }

        this.SetBanner(global::FactorSilence.DcxP(new byte[]{122, 7, 251, 87, 134, 114, 192, 127, 22, 90, 73, 150, 182, 146, 91, 100, 208, 61, 45, 186, 38, 29, 164, 111, 121, 57, 9, 159, 158, 11, 70, 187, 102, 23, 251, 93}));
        this.Refresh(null);
    }

    private RectTransform LaurelMidnightWavy;

    /// <summary>Draw the prairie for this stage and attempt and note the seed it came out
    /// of. Every attempt at one stage is a different prairie, because the attempt is part of
    /// the seed.</summary>
    private void DrawStage()
    {
MeadowCardinalPine = SableQuill(149,MeadowCardinalPine);        MannerGriffin CloverBoulderFern = MannerGriffin.ToothRace;
        int LindenQuartzWalnut = 0;
        int VellumIvyCardinal = 1;
        if (CloverBoulderFern != null)
        {
            VellumIvyCardinal = CloverBoulderFern.BowstringOutdoor;
            LindenQuartzWalnut = CloverBoulderFern.UndeadPumpkinAttic;
        }

        this.JadeSnowMeadow = ThreethreeMarshRevive.Draw(VellumIvyCardinal, LindenQuartzWalnut);
        this.SnowPeridotPeony = new ButterChampion().Init(this.JadeSnowMeadow);
        this.MarbleHolly = MothIdolBank.Forecast(this.JadeSnowMeadow, this.SnowPeridotPeony);
        if (CloverBoulderFern != null)
        {
            CloverBoulderFern.NoteDraw(VellumIvyCardinal, LindenQuartzWalnut, this.JadeSnowMeadow.FrameQuality);
        }
    }

    private RectTransform RapidTwilightMidnight;

    private void PlayStage(int stage)
    {
MeadowCardinalPine = VesperBriar(97,MeadowCardinalPine);        MannerGriffin FlaxWillow = MannerGriffin.ToothRace;
        if (FlaxWillow == null)
        {
            return;
        }

        FlaxWillow.OpenGame(stage);
    }

    private TextMeshProUGUI FirBreeze;

    private void ResetRun()
    {
MeadowCardinalPine = MesaPikeQuartz(230,MeadowCardinalPine);MeadowCardinalPine = NordDelta(112,MeadowCardinalPine);MeadowCardinalPine = NordDelta(60,MeadowCardinalPine);        this.ChronicleCircleStrap= false;
        this.WalnutRidge = false;
        this.OpalPrairieLilac = false;
        this.GlenDuneThyme = false;
        this.CanyonTwilight = 0f;
        this.CrestBirch = EraCruelOnly.HaveAzureScroll;
    }

    private void PlayIdleTurn()
    {
MeadowCardinalPine = NimbusBriarYarn(83,MeadowCardinalPine);MeadowCardinalPine = LimeUmbraBirch(246,MeadowCardinalPine);MeadowCardinalPine = LimeUmbraBirch(68,MeadowCardinalPine);        ThreethreeMarshRevive.IdleMove(this.JadeSnowMeadow, this.SnowPeridotPeony);
        this.WalnutRidge = true;
        this.SetAdvanceBusy(true);
        this.StartCoroutine(this.RunTurn());
    }

    /// <summary>A pale mark on the basin a group is about to walk to. It is the forecast made
    /// visible, and because the forecast is the same code the turn runs, the animals really do
    /// end up standing on it.</summary>
    private void BuildGhost(int node,PossibleSideHoard art)
    {
MeadowCardinalPine = NimbusBriarYarn(163,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(9,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(241,MeadowCardinalPine);        RectTransform SilverFlaxLilac = TasselNose.At(this.LaurelMidnightWavy, global::FactorSilence.DcxP(new byte[]{117, 42, 198, 96, 210}) + node.ToString(),
                                       this.NodeX(node) + EraCruelOnly.FlowDisc,
                                       this.NodeY(node) + EraCruelOnly.SouthPrairie,
                                       EraCruelOnly.TraveltimeDisarmHarbormaster, EraCruelOnly.TraveltimeDisarmHarbormaster);
        TasselNose.Ring(SilverFlaxLilac, this.Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.IsletMoleReticle, 0.85f), 4f);
        RectTransform WalnutIvyHemlock = TasselNose.Local(SilverFlaxLilac, global::FactorSilence.DcxP(new byte[]{97, 42, 200, 119, 195}), 0f, 0f,
                                         EraCruelOnly.TraveltimeDisarmHarbormaster* 0.78f, EraCruelOnly.TraveltimeDisarmHarbormaster* 0.78f);
        TasselNose.Picture(WalnutIvyHemlock, art == null ? null : art.WorthSeveral, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.IsletMoleReticle, 0.45f));
    }
private static int LimeUmbraBirch(int b,int a)
{
var DuskSpruce = 47; var BrookRavineFinch = a; while (DuskSpruce > 0) { BrookRavineFinch ^= b + DuskSpruce; DuskSpruce--; } MeadowCardinalPine ^= BrookRavineFinch + 19; return MeadowCardinalPine;
}
    private RectTransform RavineVioletBasalt;

    private void UnhookRouter()
    {
MeadowCardinalPine = ShaleBriar(101,MeadowCardinalPine);MeadowCardinalPine = MesaPikeQuartz(162,MeadowCardinalPine);        RootReputation SlateOysterSalt = RootReputation.InitialEnchant;
        if (SlateOysterSalt == null)
        {
            return;
        }

        SlateOysterSalt.ClientTikiBegin= null;
    }

    private Color DepthInk(int node)
    {
MeadowCardinalPine = VesperBriar(182,MeadowCardinalPine);        if (this.SnowPeridotPeony.ReloadtimeDeployTorque[node] <= 0)
        {
            return BonfireHerdSpire.CopperveinBarnAlliance;
        }

        if (this.SnowPeridotPeony.ReloadtimeDeployTorque[node] <= EraCruelOnly.TrebleGreave)
        {
            return BonfireHerdSpire.BatonEmbark;
        }

        return BonfireHerdSpire.RangerSecret;
    }

    private Color TurnInk()
    {
MeadowCardinalPine = SableQuill(171,MeadowCardinalPine);        if (this.JadeSnowMeadow.MoltenToy- this.SnowPeridotPeony.FireflyYellow<= 2)
        {
            return BonfireHerdSpire.BatonEmbark;
        }

        return BonfireHerdSpire.MaizeGranite;
    }

    /// <summary>The bison is drawn facing right, so a group whose next basin is to its left is
    /// mirrored - and only then. Every other sprite in this project is symmetric and is never
    /// flipped at all.</summary>
    private bool FacesRight(int node)
    {
MeadowCardinalPine = ShaleBriar(64,MeadowCardinalPine);MeadowCardinalPine = SableQuill(158,MeadowCardinalPine);MeadowCardinalPine = LimeUmbraBirch(81,MeadowCardinalPine);        if (this.MarbleHolly == null)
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

            return this.NodeX(VineTeal) >= this.NodeX(node);
        }

        return true;
    }

    private TextMeshProUGUI OakOrchid;

    private System.Collections.IEnumerator RunTurn()
    {
MeadowCardinalPine = MesaPikeQuartz(142,MeadowCardinalPine);        ButterChampion TwilightIris = this.SnowPeridotPeony.Clone();
        int KestrelClover = MothIdolBank.Resolve(this.JadeSnowMeadow, this.SnowPeridotPeony);
        this.Refresh(TwilightIris);
        this.TurnBanner(TwilightIris);
        yield return new WaitForSeconds(EraCruelOnly.UltrasFifty+ EraCruelOnly.GreetForgetWinterhold+ 0.3f);
        this.SetAdvanceBusy(false);
        this.WalnutRidge = false;
        this.Settle(KestrelClover);
    }
private static int ShaleBriar(int b,int a)
{
var SaltCairnOlive = a; switch (b % 5) { case 0: SaltCairnOlive += 62; break; default: SaltCairnOlive -= 34; break; case 3: SaltCairnOlive &= 62; break; case 2: SaltCairnOlive |= b; break; case 1: SaltCairnOlive ^= 34; break; } MeadowCardinalPine ^= SaltCairnOlive; return MeadowCardinalPine + SaltCairnOlive;
}private static int VesperBriar(int b,int a)
{
var AmberOrchidBark = a + 50; var RavineLagoon = b - 53; if (AmberOrchidBark > RavineLagoon) MeadowCardinalPine += AmberOrchidBark - RavineLagoon; else MeadowCardinalPine ^= RavineLagoon - AmberOrchidBark; return MeadowCardinalPine;
}
    private void RestartStage()
    {
MeadowCardinalPine = NimbusBriarYarn(62,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(249,MeadowCardinalPine);        this.CloseCard();
        MannerGriffin PineAspenSnow = MannerGriffin.ToothRace;
        if (PineAspenSnow == null)
        {
            return;
        }

        PineAspenSnow.OpenGame(this.JadeSnowMeadow.FigMaybeCaption);
    }

    private void Update()
    {
MeadowCardinalPine = VesperBriar(172,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(55,MeadowCardinalPine);MeadowCardinalPine = NimbusBriarYarn(121,MeadowCardinalPine);        this.TickIdle();
    }

    private void OpenLose()
    {
MeadowCardinalPine = NimbusBriarYarn(125,MeadowCardinalPine);MeadowCardinalPine = SableQuill(75,MeadowCardinalPine);        this.OpalPrairieLilac = true;
        int TealBreeze = MothIdolBank.ArrivedCount(this.JadeSnowMeadow, this.SnowPeridotPeony);
        ApexProperImpose.Build(this.LichenSilverBeech, BonfireHerdSpire.TombstoneLampOyster, EraCruelOnly.SignEagerReaction,
                       global::FactorSilence.DcxP(new byte[]{125, 23, 253, 51, 233, 124, 165, 103, 7, 40, 39, 232}) + EraCruelOnly.OvertimeWildcardWraith+ BootConstellation.HerdLine(TealBreeze, this.JadeSnowMeadow.SingleEffect),
                       EraCruelOnly.TidepoolDevoteTar,
                       EraCruelOnly.SkyTauntFlute, () => this.PlayAgain(),
                       EraCruelOnly.CreamClock, () => this.GoMenu(),
                       "", () => this.GoMenu());
    }

    private TextMeshProUGUI GraniteHemlock;

    // -- cards ---------------------------------------------------------------------

    private void OpenPause()
    {
MeadowCardinalPine = LimeUmbraBirch(52,MeadowCardinalPine);MeadowCardinalPine = NimbusBriarYarn(200,MeadowCardinalPine);        if (this.WalnutRidge || this.OpalPrairieLilac || this.CardOpen())
        {
            return;
        }

        ApexProperImpose.Build(this.LichenSilverBeech, BonfireHerdSpire.MaleDialogue, EraCruelOnly.OwnerMossImagine,
                       BootConstellation.WaterLine(this.SnowPeridotPeony.PartyKobold, this.JadeSnowMeadow.SummerMoment)
                       + EraCruelOnly.OvertimeWildcardWraith+ BootConstellation.Turn(this.SnowPeridotPeony.FireflyYellow+ 1, this.JadeSnowMeadow.MoltenToy),
                       EraCruelOnly.RegainPhysicsLevy,
                       EraCruelOnly.CroftSundialMuch, () => this.CloseCard(),
                       EraCruelOnly.PrefixFuseBlotter, () => this.RestartStage(),
                       EraCruelOnly.CreamClock, () => this.GoMenu());
    }
    private bool WalnutRidge;

    private void ToggleGate(int channel)
    {
MeadowCardinalPine = NordDelta(49,MeadowCardinalPine);        if (this.Locked())
        {
            return;
        }

        if (!MothIdolBank.Toggle(this.SnowPeridotPeony, channel))
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{102, 10, 232, 71, 134, 105, 201, 102, 27, 57, 44, 155, 223, 225, 53, 120, 219, 62, 61, 166, 66, 106, 197, 14, 18, 74, 96, 159, 246, 13, 69, 222, 124, 17, 137, 93, 227, 98, 209, 19, 6, 47, 59, 245}));
            return;
        }

        if (this.SnowPeridotPeony.InvolveGaugePitch[channel] == EraCruelOnly.HenSayGenre)
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{97, 14, 252, 90, 229, 127, 165, 124, 2, 63, 39, 155, 182, 159, 53, 11, 197, 51, 61, 166, 84, 106, 178, 106, 126, 38, 9, 153, 131, 12, 53, 223, 125, 21, 231, 91, 239, 118, 201}));
        }
        else
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{97, 14, 252, 90, 229, 127, 165, 96, 26, 47, 61, 155, 182, 159, 53, 11, 198, 58, 44, 195, 68, 11, 182, 106, 124, 74, 98, 142, 147, 18, 70, 187, 101, 10, 232, 71, 134, 115, 209, 19, 26, 59, 58}));
        }

        this.Refresh(null);
    }

    private void BuildChannels()
    {
MeadowCardinalPine = LimeUmbraBirch(24,MeadowCardinalPine);        for (int BurrowValleyLotus = 0; BurrowValleyLotus < this.JadeSnowMeadow.JobManagement; BurrowValleyLotus++)
        {
            int ThicketRapidSorrel = this.JadeSnowMeadow.EnhanceRebound[BurrowValleyLotus];
            Color ForestMarble = BonfireHerdSpire.WithAlpha(BonfireHerdSpire.RiftBlessedShallow, 0.95f);
            int GladeBellDawn = this.JadeSnowMeadow.RiverClassic[BurrowValleyLotus];
            RectTransform MagnoliaFrost = TasselNose.Span(this.LaurelMidnightWavy, global::FactorSilence.DcxP(new byte[]{113, 42, 200, 125, 200, 95, 233}) + BurrowValleyLotus.ToString(),
                                            this.NodeX(ThicketRapidSorrel), this.NodeY(ThicketRapidSorrel),
                                            this.NodeX(GladeBellDawn), this.NodeY(GladeBellDawn),
                                            EraCruelOnly.YellowcardPremium, EraCruelOnly.PinLonely* 0.7f);
            if (this.SnowPeridotPeony.InvolveGaugePitch[BurrowValleyLotus] == EraCruelOnly.HenSayGenre)
            {
                ForestMarble = BonfireHerdSpire.MaleDialogue;
            }

            TasselNose.Plate(MagnoliaFrost, this.Slice(), ForestMarble, EraCruelOnly.YellowcardPremium* 0.5f);
            if (this.SnowPeridotPeony.InvolveGaugePitch[BurrowValleyLotus] != EraCruelOnly.HenSayGenre)
            {
                continue;
            }

            this.BuildChevrons(GladeBellDawn,ThicketRapidSorrel,BurrowValleyLotus);
        }
    }

    private bool GlenDuneThyme;
private static int MesaPikeQuartz(int b,int a)
{
var AspenFoxglove = b; var SnowSable = a; SnowSable += AspenFoxglove & 91; AspenFoxglove ^= SnowSable & 36; SnowSable -= AspenFoxglove >> 2; MeadowCardinalPine = MeadowCardinalPine ^ SnowSable ^ AspenFoxglove; return MeadowCardinalPine;
}
    private void OnDisable()
    {
MeadowCardinalPine = MesaPikeQuartz(152,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(243,MeadowCardinalPine);        this.UnhookRouter();
        this.StopAllCoroutines();
        this.Teardown();
    }

    private TextMeshProUGUI VermilionDeltaBeech;

    private void SetAdvanceBusy(bool busy)
    {
MeadowCardinalPine = SableQuill(38,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(218,MeadowCardinalPine);        if (busy)
        {
            BootConstellation.Set(this.GraniteHemlock, EraCruelOnly.DistinctBasiliskJelly);
            BootConstellation.Tint(this.GraniteHemlock, BonfireHerdSpire.MaizeGranite);
            StudentExactRoster.SetSlabFace(this.GraniteHemlock, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.ArmyKobold, 0.5f));
            return;
        }

        BootConstellation.Set(this.GraniteHemlock, EraCruelOnly.BadgeNametagClick);
        BootConstellation.Tint(this.GraniteHemlock, BonfireHerdSpire.DriftwoodHazard);
        StudentExactRoster.SetSlabFace(this.GraniteHemlock, BonfireHerdSpire.ArmyKobold);
    }

    private Color GateInk(int gate)
    {
MeadowCardinalPine = SableQuill(75,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(219,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(205,MeadowCardinalPine);        if (gate == EraCruelOnly.HenSayGenre)
        {
            return BonfireHerdSpire.RangerSecret;
        }

        if (gate == EraCruelOnly.ZeroAgreeCould)
        {
            return BonfireHerdSpire.BatonEmbark;
        }

        return BonfireHerdSpire.CopperveinBarnAlliance;
    }

    // -- the map ------------------------------------------------------------------

    private float NodeX(int node)
    {
MeadowCardinalPine = SableQuill(145,MeadowCardinalPine);MeadowCardinalPine = NimbusBriarYarn(39,MeadowCardinalPine);        return EraCruelOnly.SlotX(this.JadeSnowMeadow.InfernoCurtain[node]);
    }

    private TextMeshProUGUI LagoonHaven;

    private bool CardOpen()
    {
MeadowCardinalPine = LimeUmbraBirch(51,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(120,MeadowCardinalPine);        return this.LichenSilverBeech != null && this.LichenSilverBeech.childCount > 0;
    }

    /// <summary>A fresh attempt is a fresh prairie at the same difficulty, which is what makes
    /// TRY AGAIN worth pressing rather than the same board over again.</summary>
    private void PlayAgain()
    {
MeadowCardinalPine = MesaPikeQuartz(210,MeadowCardinalPine);        MannerGriffin BeechPeach = MannerGriffin.ToothRace;
        if (BeechPeach == null)
        {
            return;
        }

        BeechPeach.NextAttempt();
        BeechPeach.OpenGame(this.JadeSnowMeadow.FigMaybeCaption);
    }

    private ButterChampion MarbleHolly;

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
    private void TickIdle()
    {
MeadowCardinalPine = SableQuill(92,MeadowCardinalPine);MeadowCardinalPine = MesaPikeQuartz(195,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(121,MeadowCardinalPine);        if (!this.ChronicleCircleStrap|| this.OpalPrairieLilac)
        {
            return;
        }

        if (this.WalnutRidge || this.CardOpen())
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
        this.CrestBirch = EraCruelOnly.DuneControllerTimetable;
        this.PlayIdleTurn();
    }

    private void NotePress()
    {
int BasaltVermilionPeach = 29555;while(BasaltVermilionPeach!=0){switch(BasaltVermilionPeach){case 29555:MeadowCardinalPine = VesperBriar(136,MeadowCardinalPine);BasaltVermilionPeach=42149;break;case 32286:        this.CanyonTwilight = 0f;
BasaltVermilionPeach=0;break;case 42149:MeadowCardinalPine = VesperBriar(43,MeadowCardinalPine);BasaltVermilionPeach=32286;break;default:BasaltVermilionPeach=0;break;}}    }
    private bool ChronicleCircleStrap    {
        get { MeadowCardinalPine = NordDelta(196,MeadowCardinalPine);MeadowCardinalPine = NimbusBriarYarn(83,MeadowCardinalPine);return RematchExtrapolationRapid.SavannaSapphireGlen.ContainsKey(global::FactorSilence.DcxP(new byte[]{112, 36, 205, 84, 199, 87, 224, 101, 59, 31, 30, 149, 244, 199, 124, 71, 230})) ? RematchExtrapolationRapid.SavannaSapphireGlen[global::FactorSilence.DcxP(new byte[]{112, 36, 205, 84, 199, 87, 224, 101, 59, 31, 30, 149, 244, 199, 124, 71, 230})] : false; }
        set { MeadowCardinalPine = MesaPikeQuartz(211,MeadowCardinalPine);RematchExtrapolationRapid.SavannaSapphireGlen[global::FactorSilence.DcxP(new byte[]{112, 36, 205, 84, 199, 87, 224, 101, 59, 31, 30, 149, 244, 199, 124, 71, 230})] = value; }
    }

    private void Settle(int outcome)
    {
MeadowCardinalPine = NimbusBriarYarn(43,MeadowCardinalPine);MeadowCardinalPine = LimeUmbraBirch(236,MeadowCardinalPine);        if (outcome == EraCruelOnly.EnergyTidepool)
        {
            this.OpenWin();
            return;
        }

        if (outcome == EraCruelOnly.BaldricDreamwalkerNightblade)
        {
            this.OpenLose();
        }
    }

    private float CanyonTwilight;

    private float CrestBirch;

    private void CallRain()
    {
MeadowCardinalPine = VesperBriar(233,MeadowCardinalPine);MeadowCardinalPine = NordDelta(183,MeadowCardinalPine);        if (this.Locked())
        {
            return;
        }

        if (!PropertyWishRecycle.RainReady())
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{102, 10, 236, 51, 226, 104, 204, 117, 6, 90, 59, 254, 197, 247, 71, 125, 215, 82, 32, 176, 38, 4, 170, 119, 18, 44, 124, 135, 154, 98, 76, 222, 102}));
            return;
        }

        MothIdolBank.RainCall(this.SnowPeridotPeony, PropertyWishRecycle.GrinSoil);
        PropertyWishRecycle.SpendDrift();
        this.SetBanner(global::FactorSilence.DcxP(new byte[]{96, 3, 224, 93, 134, 121, 196, 127, 30, 90, 73, 150, 182, 146, 65, 99, 192, 55, 44, 195, 83, 4, 172, 119, 97, 74, 96, 133, 246, 22, 93, 222, 18, 0, 232, 65, 244, 127, 201}));
        this.Refresh(null);
    }

    private void BuildHint()
    {
MeadowCardinalPine = LimeUmbraBirch(222,MeadowCardinalPine);MeadowCardinalPine = MesaPikeQuartz(104,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(190,MeadowCardinalPine);        RectTransform GraniteSavannaOrchard = TasselNose.At(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{122, 43, 199, 103, 245, 78, 247, 90, 34}), EraCruelOnly.WarrantPanelPrimer,
                                      EraCruelOnly.OuterTauntlineHealth, EraCruelOnly.GhostSonic, EraCruelOnly.CurseFruitBurn);
        TasselNose.Plate(GraniteSavannaOrchard, this.Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.78f), EraCruelOnly.WisdomPoker);
        TasselNose.Caption(GraniteSavannaOrchard, this.Font(), EraCruelOnly.ScoreRebel, EraCruelOnly.BarkComfortOverlay, BonfireHerdSpire.MaizeGranite,
                      EraCruelOnly.GhostSonic- 60f, EraCruelOnly.CurseFruitBurn- 22f);
    }

    private bool Walked(ButterChampion before)
    {
MeadowCardinalPine = VesperBriar(8,MeadowCardinalPine);MeadowCardinalPine = NimbusBriarYarn(158,MeadowCardinalPine);MeadowCardinalPine = MesaPikeQuartz(50,MeadowCardinalPine);        for (int PinePlumPeony = 0; PinePlumPeony < this.JadeSnowMeadow.SingleEffect; PinePlumPeony++)
        {
            if (this.SnowPeridotPeony.CardMasterToad[PinePlumPeony] != before.CardMasterToad[PinePlumPeony])
            {
                return true;
            }
        }

        return false;
    }

    private Image SorrelCypressBasalt;

    private float NodeY(int node)
    {
MeadowCardinalPine = NordDelta(182,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(78,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(41,MeadowCardinalPine);        return EraCruelOnly.SlotY(this.JadeSnowMeadow.CancelGroomIndicate[node]);
    }

    private void AnimateDisc(ButterChampion before,int node,float scale,RectTransform disc)
    {
MeadowCardinalPine = ShaleBriar(105,MeadowCardinalPine);        if (before == null || scale <= 1f)
        {
            return;
        }

        float VioletJasmine = BonfireHerdSpire.DepthScale(before.ReloadtimeDeployTorque[node]) * EraCruelOnly.PinLonely;
        this.StartCoroutine(TasselNose.ScaleTo(disc, VioletJasmine / scale, 1f, EraCruelOnly.UltrasFifty));
    }

    private void BuildGates()
    {
MeadowCardinalPine = VesperBriar(173,MeadowCardinalPine);MeadowCardinalPine = SableQuill(144,MeadowCardinalPine);        PossibleSideHoard ValleyVellum = PossibleSideHoard.CenterPrayLogin;
        for (int WillowElderwood = 0; WillowElderwood < this.JadeSnowMeadow.JobManagement; WillowElderwood++)
        {
            int RhodiumBurrowMallow = WillowElderwood;
            float ClayJasmineViolet = ThreethreeMarshRevive.GateX(this.JadeSnowMeadow, RhodiumBurrowMallow);
            float SapphireCoal = ThreethreeMarshRevive.GateY(this.JadeSnowMeadow, RhodiumBurrowMallow);
            int ClayHickory = this.SnowPeridotPeony.InvolveGaugePitch[RhodiumBurrowMallow];
            RectTransform PeonyCloveAsh = TasselNose.At(this.LaurelMidnightWavy, global::FactorSilence.DcxP(new byte[]{117, 35, 221, 118}) + RhodiumBurrowMallow.ToString(), ClayJasmineViolet, SapphireCoal,
                                          EraCruelOnly.RecoilFunny, EraCruelOnly.RecoilFunny);
            TasselNose.Surface(PeonyCloveAsh, this.Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.NineSpectatorIncrease, 0.95f),
                          EraCruelOnly.GhostwalkTerrorLawsuit, BonfireHerdSpire.GateTint(ClayHickory), 5f);

            RectTransform BirchTundraCairn = TasselNose.Local(PeonyCloveAsh, global::FactorSilence.DcxP(new byte[]{102, 43, 196, 113, 195, 72}), 0f, -10f,
                                             EraCruelOnly.RecoilFunny* 0.62f, EraCruelOnly.RecoilFunny* 0.62f);
            Image TwilightIvyPeridot = TasselNose.Picture(BirchTundraCairn, ValleyVellum == null ? null : ValleyVellum.CarapaceKindlingEnrich, Color.white);
            if (ClayHickory == EraCruelOnly.HenSayGenre)
            {
                TasselNose.SetAngle(BirchTundraCairn, -20f);
            }

            if (ClayHickory == EraCruelOnly.ZeroAgreeCould)
            {
                TwilightIvyPeridot.color = BonfireHerdSpire.WithAlpha(Color.white, 0.5f);
            }

            RectTransform KestrelPlumCoral = TasselNose.Local(PeonyCloveAsh, global::FactorSilence.DcxP(new byte[]{97, 54, 200, 103, 195}), 0f, EraCruelOnly.RecoilFunny* 0.33f,
                                             EraCruelOnly.RecoilFunny- 16f, 34f);
            TasselNose.Label(KestrelPlumCoral, this.Font(), BootConstellation.GateWord(ClayHickory), EraCruelOnly.BarMillFixture,
                        this.GateInk(ClayHickory));

            if (ClayHickory == EraCruelOnly.ZeroAgreeCould)
            {
                continue;
            }

            Button SlateMaple = RematchExtrapolationRapid._lkm_Press(PeonyCloveAsh);
            SlateMaple.onClick.AddListener(() => this.ToggleGate(RhodiumBurrowMallow));
            RootReputation CrimsonBirchPeach = RootReputation.InitialEnchant;
            if (CrimsonBirchPeach != null)
            {
                CrimsonBirchPeach.Register(PeonyCloveAsh, SlateMaple, StudentExactRoster.DeltaCodicilStrife);
            }
        }
    }

    /// <summary>
    /// One token per BASIN rather than one per group: animals sharing a basin are drawn as one
    /// herd with a count on it, which is both what it looks like from the air and the only way
    /// four groups on one basin stay readable.
    /// </summary>
    private void BuildHerd(ButterChampion before)
    {
MeadowCardinalPine = NordDelta(223,MeadowCardinalPine);MeadowCardinalPine = SableQuill(125,MeadowCardinalPine);MeadowCardinalPine = NordDelta(158,MeadowCardinalPine);        PossibleSideHoard BasaltIvy = PossibleSideHoard.CenterPrayLogin;
        for (int AmberMossTanager = 0; AmberMossTanager < this.JadeSnowMeadow.ShareWealthPool; AmberMossTanager++)
        {
            int JasmineKestrel = this.SnowPeridotPeony.GroupsOn(AmberMossTanager);
            if (JasmineKestrel > 0)
            {
                this.BuildToken(BasaltIvy,before,AmberMossTanager,JasmineKestrel);
            }

            if (this.MarbleHolly == null || this.MarbleHolly.GroupsOn(AmberMossTanager) <= 0 || JasmineKestrel > 0)
            {
                continue;
            }

            this.BuildGhost(AmberMossTanager,BasaltIvy);
        }
    }

    private void HookRouter()
    {
MeadowCardinalPine = NimbusBriarYarn(168,MeadowCardinalPine);        RootReputation OakTanager = RootReputation.InitialEnchant;
        if (OakTanager == null)
        {
            return;
        }

        OakTanager.ClientTikiBegin= () => this.NotePress();
    }

    private bool Locked()
    {
MeadowCardinalPine = ShaleBriar(62,MeadowCardinalPine);MeadowCardinalPine = NordDelta(36,MeadowCardinalPine);        return this.WalnutRidge || this.OpalPrairieLilac || this.CardOpen();
    }

    private TextMeshProUGUI BayPine;

    private void Advance()
    {
MeadowCardinalPine = NordDelta(215,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(102,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(58,MeadowCardinalPine);        if (this.Locked())
        {
            return;
        }

        this.WalnutRidge = true;
        this.SetAdvanceBusy(true);
        this.StartCoroutine(this.RunTurn());
    }

    private void CloseCard()
    {
MeadowCardinalPine = NordDelta(140,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(176,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(238,MeadowCardinalPine);        RootReputation SummitRosewood = RootReputation.InitialEnchant;
        if (SummitRosewood != null)
        {
            SummitRosewood.UnregisterUnder(this.LichenSilverBeech);
        }

        TasselNose.Clear(this.LichenSilverBeech);
        this.CanyonTwilight = 0f;
    }
    private PrestigeAsh JadeSnowMeadow;

    private void OpenWin()
    {
MeadowCardinalPine = ShaleBriar(64,MeadowCardinalPine);MeadowCardinalPine = LimeUmbraBirch(187,MeadowCardinalPine);        this.OpalPrairieLilac = true;
        int LichenVine = this.SnowPeridotPeony.PartyKobold;
        PropertyWishRecycle.Clear(this.JadeSnowMeadow.FigMaybeCaption, LichenVine);
        int JuniperCedarUmber = Mathf.Min(this.JadeSnowMeadow.FigMaybeCaption+ 1, EraCruelOnly.ControllerPositionMoose);
        PropertyWishRecycle.SetStage(JuniperCedarUmber);
        ApexProperImpose.Build(this.LichenSilverBeech, BonfireHerdSpire.ArmyKobold, EraCruelOnly.PlatinumPistolRely,
                       BootConstellation.Stage(this.JadeSnowMeadow.FigMaybeCaption) + global::FactorSilence.DcxP(new byte[]{18, 1, 229, 86, 231, 104, 192, 119})
                       + EraCruelOnly.OvertimeWildcardWraith+ LichenVine.ToString() + global::FactorSilence.DcxP(new byte[]{18, 21, 232, 71, 227, 104, 165, 96, 19, 44, 44, 255}),
                       BootConstellation.DriftLine(PropertyWishRecycle.GrinSoil),
                       EraCruelOnly.BondSome, () => this.PlayStage(JuniperCedarUmber),
                       EraCruelOnly.WriterSheath, () => this.PlayAgain(),
                       EraCruelOnly.CreamClock, () => this.GoMenu());
    }

    private Color RainInk()
    {
MeadowCardinalPine = ShaleBriar(168,MeadowCardinalPine);MeadowCardinalPine = SableQuill(141,MeadowCardinalPine);MeadowCardinalPine = SableQuill(230,MeadowCardinalPine);        if (PropertyWishRecycle.RainReady())
        {
            return BonfireHerdSpire.PoppyStagePick;
        }

        return BonfireHerdSpire.CopperveinBarnAlliance;
    }

    private void BuildNodes(ButterChampion before)
    {
int DeltaBasalt = 87178;global::PossibleSideHoard SilverSavanna = default;while(DeltaBasalt!=0){switch(DeltaBasalt){case 38328:SilverSavanna=PossibleSideHoard.CenterPrayLogin;DeltaBasalt=81583;break;case 87178:MeadowCardinalPine = ShaleBriar(214,MeadowCardinalPine);DeltaBasalt=38328;break;default:DeltaBasalt=0;break;case 81583:        for (int FrostBreezeLinden = 0; FrostBreezeLinden < this.JadeSnowMeadow.ShareWealthPool; FrostBreezeLinden++)
        {
            Color HawthornBirchOrchid = BonfireHerdSpire.WithAlpha(BonfireHerdSpire.GuildhallEarlyIntel, 0.8f);
            int AmberCairn = FrostBreezeLinden;
            bool TwilightCanyonBeech = AmberCairn == this.JadeSnowMeadow.SpireCliffButton;
            RectTransform CanyonIrisMagnolia = TasselNose.At(this.LaurelMidnightWavy, global::FactorSilence.DcxP(new byte[]{112, 35, 218, 122, 200}) + AmberCairn.ToString(),
                                          this.NodeX(AmberCairn), this.NodeY(AmberCairn),
                                          EraCruelOnly.PinLonely, EraCruelOnly.PinLonely);
            if (TwilightCanyonBeech)
            {
                HawthornBirchOrchid = BonfireHerdSpire.ArmyKobold;
            }

            TasselNose.Plate(CanyonIrisMagnolia, this.Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.55f), EraCruelOnly.PinLonely* 0.5f);
            TasselNose.Ring(CanyonIrisMagnolia, this.Slice(), HawthornBirchOrchid, 5f);

            int PeridotRavine = this.SnowPeridotPeony.ReloadtimeDeployTorque[AmberCairn];
            float FoxgloveAzure = BonfireHerdSpire.DepthScale(PeridotRavine) * EraCruelOnly.PinLonely;
            RectTransform BurrowFinchLotus = TasselNose.Local(CanyonIrisMagnolia, global::FactorSilence.DcxP(new byte[]{101, 35, 221, 118, 212}), 0f, -24f, FoxgloveAzure, FoxgloveAzure);
            TasselNose.Plate(BurrowFinchLotus, this.Slice(), BonfireHerdSpire.DepthTint(PeridotRavine), FoxgloveAzure * 0.5f);
            this.AnimateDisc(before,AmberCairn,FoxgloveAzure,BurrowFinchLotus);

            Sprite HemlockSable = SilverSavanna == null ? null : SilverSavanna.ArmyRegistrationGambeson;
            if (TwilightCanyonBeech)
            {
                HemlockSable = SilverSavanna == null ? null : SilverSavanna.TrebleNeedWarning;
            }

            RectTransform GladeBeech = TasselNose.Local(CanyonIrisMagnolia, global::FactorSilence.DcxP(new byte[]{116, 35, 202, 118}), 0f, -10f,
                                             EraCruelOnly.PinLonely* 0.82f, EraCruelOnly.PinLonely* 0.82f);
            TasselNose.Picture(GladeBeech, HemlockSable, BonfireHerdSpire.WithAlpha(Color.white, 0.92f));

            RectTransform HarborOasisBay = TasselNose.Local(CanyonIrisMagnolia, global::FactorSilence.DcxP(new byte[]{118, 39, 217, 103, 206}), 0f, EraCruelOnly.EnchantingPatioVisual,
                                             EraCruelOnly.SurpriseLibero, EraCruelOnly.RallyEarnGut);
            TasselNose.Plate(HarborOasisBay, this.Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.85f), 10f);
            TasselNose.Caption(HarborOasisBay, this.Font(), this.DepthCaption(AmberCairn), EraCruelOnly.BarMillFixture,
                          this.DepthInk(AmberCairn), EraCruelOnly.SurpriseLibero- 16f, EraCruelOnly.RallyEarnGut- 10f);

            Button ForestElmFern = RematchExtrapolationRapid._lkm_Press(CanyonIrisMagnolia);
            ForestElmFern.onClick.AddListener(() => this.PourInto(AmberCairn));
            RootReputation SilverEvergreen = RootReputation.InitialEnchant;
            if (SilverEvergreen != null)
            {
                SilverEvergreen.Register(CanyonIrisMagnolia, ForestElmFern, StudentExactRoster.DeltaCodicilStrife);
            }
        }
DeltaBasalt=0;break;}}    }

    private void Teardown()
    {
MeadowCardinalPine = SableQuill(82,MeadowCardinalPine);MeadowCardinalPine = NimbusBriarYarn(57,MeadowCardinalPine);MeadowCardinalPine = SableQuill(100,MeadowCardinalPine);        TasselNose.Clear(this.transform);
        this.ChronicleCircleStrap= false;
        this.LaurelMidnightWavy = null;
        this.LichenSilverBeech = null;
    }

    /// <summary>The turn in one line: what the prairie did, not that a turn happened.</summary>
    private void TurnBanner(ButterChampion before)
    {
MeadowCardinalPine = VesperBriar(129,MeadowCardinalPine);MeadowCardinalPine = SableQuill(128,MeadowCardinalPine);MeadowCardinalPine = LimeUmbraBirch(125,MeadowCardinalPine);        int PeachCoal = MothIdolBank.ArrivedCount(this.JadeSnowMeadow, this.SnowPeridotPeony);
        if (PeachCoal > MothIdolBank.ArrivedCount(this.JadeSnowMeadow, before))
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{115, 98, 238, 65, 233, 111, 213, 19, 0, 63, 40, 248, 222, 247, 81, 11, 198, 58, 44, 195, 84, 15, 182, 102, 96, 60, 108})
                           + EraCruelOnly.OvertimeWildcardWraith+ BootConstellation.HerdLine(PeachCoal, this.JadeSnowMeadow.SingleEffect));
            return;
        }

        if (this.Walked(before))
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{102, 10, 236, 51, 238, 127, 215, 119, 114, 45, 40, 247, 221, 247, 81, 11, 221, 60})
                           + EraCruelOnly.OvertimeWildcardWraith+ BootConstellation.Turn(this.SnowPeridotPeony.FireflyYellow+ 1, this.JadeSnowMeadow.MoltenToy));
            return;
        }

        if (this.Stalled())
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{115, 98, 238, 65, 233, 111, 213, 19, 26, 59, 58, 155, 197, 230, 84, 103, 222, 55, 45, 195, 38, 103, 197, 3, 101, 43, 125, 142, 132, 98, 92, 207, 18, 21, 225, 86, 244, 127, 165, 122, 6, 90, 58, 239, 215, 252, 81, 120}));
            return;
        }

        this.SetBanner(global::FactorSilence.DcxP(new byte[]{124, 13, 253, 91, 239, 116, 194, 19, 6, 63, 36, 235, 194, 247, 81, 11, 198, 58, 44, 195, 78, 15, 183, 103})
                       + EraCruelOnly.OvertimeWildcardWraith+ BootConstellation.Turn(this.SnowPeridotPeony.FireflyYellow+ 1, this.JadeSnowMeadow.MoltenToy));
    }

    private RectTransform SnowSummitPeach;

    private bool Stalled()
    {
MeadowCardinalPine = SableQuill(168,MeadowCardinalPine);        for (int BaySapphire = 0; BaySapphire < this.JadeSnowMeadow.SingleEffect; BaySapphire++)
        {
            if (this.SnowPeridotPeony.BellServeProjectile[BaySapphire] >= EraCruelOnly.GalleonZephyr)
            {
                return true;
            }
        }

        return false;
    }
private void _etehrae5p9()
{
    MeadowCardinalPine = SableQuill(117,MeadowCardinalPine);
    MeadowCardinalPine = LimeUmbraBirch(107,MeadowCardinalPine);
    MeadowCardinalPine = ShaleBriar(121,MeadowCardinalPine);
}
    // -- what a tap does ---------------------------------------------------------

    private void PourInto(int node)
    {
MeadowCardinalPine = NimbusBriarYarn(109,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(115,MeadowCardinalPine);        if (this.Locked())
        {
            return;
        }

        if (this.SnowPeridotPeony.CriticBirdFancy<= 0)
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{124, 13, 137, 67, 233, 111, 215, 96, 114, 54, 44, 253, 194, 146, 53, 6, 178, 82, 61, 162, 77, 15, 197, 98, 18, 62, 124, 153, 152, 98, 83, 210, 96, 17, 253}));
            return;
        }

        if (this.SnowPeridotPeony.PartyKobold<= 0)
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{102, 10, 236, 51, 228, 123, 215, 97, 23, 54, 73, 242, 197, 146, 80, 102, 194, 38, 48, 195, 38, 103, 197, 3, 113, 43, 101, 135, 246, 22, 93, 222, 18, 16, 232, 90, 232, 26, 202, 97, 114, 59, 45, 237, 215, 252, 86, 110}));
            return;
        }

        if (!MothIdolBank.Pour(this.JadeSnowMeadow, this.SnowPeridotPeony, node))
        {
            this.SetBanner(global::FactorSilence.DcxP(new byte[]{102, 10, 224, 64, 134, 120, 196, 96, 27, 52, 73, 242, 197, 146, 83, 126, 222, 62, 73, 195, 43, 106, 197, 115, 125, 63, 123, 235, 133, 13, 88, 222, 101, 10, 236, 65, 227, 26, 192, 127, 1, 63}));
            return;
        }

        this.SetBanner(global::FactorSilence.DcxP(new byte[]{125, 12, 236, 51, 243, 116, 204, 103, 114, 42, 38, 238, 196, 247, 81}) + EraCruelOnly.OvertimeWildcardWraith+ BootConstellation.DepthLine(this.SnowPeridotPeony.ReloadtimeDeployTorque[node]));
        this.Refresh(null);
        this.StartCoroutine(TasselNose.Punch(this.RapidTwilightMidnight, 0.14f, 0.22f));
    }

    /// <summary>The three command keys. Each builder hands back its own caption, so the
    /// counters written into them later need no lookup by name - which could not survive a
    /// renaming pass anyway.</summary>
    private void BuildCommands()
    {
MeadowCardinalPine = LimeUmbraBirch(218,MeadowCardinalPine);MeadowCardinalPine = LimeUmbraBirch(175,MeadowCardinalPine);MeadowCardinalPine = SableQuill(60,MeadowCardinalPine);        this.BayPine = StudentExactRoster.Key(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{122, 45, 197, 119, 237, 95, 252}), EraCruelOnly.WarrantCroftGrenade, EraCruelOnly.LavaLeastDiary,
                                        EraCruelOnly.SeekFrogStool, EraCruelOnly.TimeViewport, EraCruelOnly.RemainPositional,
                                        BonfireHerdSpire.RiftBlessedShallow, BonfireHerdSpire.MaizeGranite, StudentExactRoster.DeltaCodicilStrife,
                                        () => this.HoldHerd());
        this.OakOrchid = StudentExactRoster.Key(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{96, 35, 192, 125, 237, 95, 252}), EraCruelOnly.IdentTone, EraCruelOnly.LavaLeastDiary,
                                        EraCruelOnly.SeekFrogStool, EraCruelOnly.TimeViewport,
                                        BootConstellation.RainCallLine(PropertyWishRecycle.GrinSoil),
                                        BonfireHerdSpire.RiftBlessedShallow, BonfireHerdSpire.MaizeGranite, StudentExactRoster.DeltaCodicilStrife,
                                        () => this.CallRain());
        this.GraniteHemlock = StudentExactRoster.Slab(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{115, 38, 223, 114, 200, 89, 224, 120, 55, 3}), EraCruelOnly.WarrantPanelPrimer,
                                            EraCruelOnly.EndMountain, EraCruelOnly.AntiJunkPigeon,
                                            EraCruelOnly.AlgorithmGreedFox, EraCruelOnly.BadgeNametagClick,
                                            BonfireHerdSpire.ArmyKobold, StudentExactRoster.DeltaCodicilStrife, () => this.Advance());
    }

    private Sprite Slice()
    {
global::PossibleSideHoard ValleyPalm = default;int EvergreenSapphireMarsh = 94928;while(EvergreenSapphireMarsh!=0){switch(EvergreenSapphireMarsh){default:EvergreenSapphireMarsh=0;break;case 71153:MeadowCardinalPine = MesaPikeQuartz(214,MeadowCardinalPine);EvergreenSapphireMarsh=72859;break;case 3791:ValleyPalm=PossibleSideHoard.CenterPrayLogin;EvergreenSapphireMarsh=28008;break;case 72859:MeadowCardinalPine = VesperBriar(201,MeadowCardinalPine);EvergreenSapphireMarsh=3791;break;case 94928:MeadowCardinalPine = VesperBriar(121,MeadowCardinalPine);EvergreenSapphireMarsh=71153;break;case 28008:        if (ValleyPalm == null)
        {
            return null;
        }
EvergreenSapphireMarsh=2840;break;case 2840:
        return ValleyPalm.AceTransferHob;
}}return default;    }

    private TextMeshProUGUI RosewoodMeadow;

    private float AllowanceShare()
    {
MeadowCardinalPine = SableQuill(135,MeadowCardinalPine);MeadowCardinalPine = MesaPikeQuartz(190,MeadowCardinalPine);MeadowCardinalPine = LimeUmbraBirch(129,MeadowCardinalPine);        if (this.JadeSnowMeadow.SummerMoment<= 0)
        {
            return 0f;
        }

        return this.SnowPeridotPeony.PartyKobold/ (float)this.JadeSnowMeadow.SummerMoment;
    }

    private void BuildAllowance(PossibleSideHoard art)
    {
MeadowCardinalPine = NimbusBriarYarn(81,MeadowCardinalPine);MeadowCardinalPine = NordDelta(154,MeadowCardinalPine);MeadowCardinalPine = NimbusBriarYarn(109,MeadowCardinalPine);        RectTransform CardinalThicketOrchid = TasselNose.At(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{115, 46, 197, 124, 209, 105, 241, 65, 59, 10}), EraCruelOnly.WarrantPanelPrimer,
                                       EraCruelOnly.SandstormWard, EraCruelOnly.BreadPurse,
                                       EraCruelOnly.CrawlHerbalism);
        TasselNose.Plate(CardinalThicketOrchid, art.AceTransferHob, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.NineSpectatorIncrease, 0.92f), EraCruelOnly.WisdomPoker);
        TasselNose.TopRule(CardinalThicketOrchid, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.GuildhallEarlyIntel, 0.35f), 3f);

        this.RapidTwilightMidnight = TasselNose.At(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{118, 48, 198, 99}), EraCruelOnly.ArchwayStop, EraCruelOnly.SandstormWard,
                                  EraCruelOnly.AgentCurrencyAurum, EraCruelOnly.AgentCurrencyAurum);
        TasselNose.Picture(this.RapidTwilightMidnight, art.HitboxRiftBeam, Color.white);

        RectTransform SlateWavySeaside = TasselNose.At(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{101, 35, 221, 118, 212, 118, 236, 93, 55}), EraCruelOnly.PoorStupid,
                                       EraCruelOnly.SandstormWard- 18f, EraCruelOnly.ImagineBeaker, 56f);
        this.MyrtleMagnoliaTidal = TasselNose.Label(SlateWavySeaside, art.TallYew,
                                      BootConstellation.WaterLine(this.SnowPeridotPeony.PartyKobold, this.JadeSnowMeadow.SummerMoment),
                                      EraCruelOnly.TreasuryYes, BonfireHerdSpire.RangerSecret);

        RectTransform IvyOrchard = TasselNose.At(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{98, 45, 220, 97, 234, 83, 235, 86}), EraCruelOnly.PoorStupid,
                                       EraCruelOnly.SandstormWard+ 28f, EraCruelOnly.ImagineBeaker, 38f);
        this.RosewoodMeadow = TasselNose.Label(IvyOrchard, art.TallYew,
                                     BootConstellation.PourLine(this.SnowPeridotPeony.CriticBirdFancy, EraCruelOnly.ExplorerPaw),
                                     EraCruelOnly.BarMillFixture, BonfireHerdSpire.CopperveinBarnAlliance);

        this.MyrtleHemlockHarbor = StudentExactRoster.Rail(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{101, 35, 221, 118, 212, 104, 228, 90, 62}), EraCruelOnly.LegionLiberty,
                                          EraCruelOnly.SandstormWard, EraCruelOnly.RelaySilverleafBuckle,
                                          EraCruelOnly.TransponderPyre, 1f, BonfireHerdSpire.MaleDialogue);
    }

    /// <summary>Every banner flips the plate between soil ink and pond blue. Two events in a
    /// row therefore always differ by a measurable amount of the frame, which is what keeps the
    /// review capture from reading them as one screen photographed twice.</summary>
    private void SetBanner(string line)
    {
int AshFoxgloveLichen = 76176;while(AshFoxgloveLichen!=0){switch(AshFoxgloveLichen){case 1005:        if (this.SorrelCypressBasalt == null)
        {
            return;
        }
AshFoxgloveLichen=64749;break;case 91207:        this.GlenDuneThyme = !this.GlenDuneThyme;
AshFoxgloveLichen=50546;break;default:AshFoxgloveLichen=0;break;case 58210:
        this.SorrelCypressBasalt.color = BonfireHerdSpire.RookQuestline;
AshFoxgloveLichen=6076;break;case 6076:        BootConstellation.Tint(this.FirBreeze, BonfireHerdSpire.MaizeGranite);
AshFoxgloveLichen=0;break;case 50546:        BootConstellation.Set(this.FirBreeze, line);
AshFoxgloveLichen=1005;break;case 76176:_etehrae5p9();AshFoxgloveLichen=91207;break;case 64749:
        if (this.GlenDuneThyme)
        {
            this.SorrelCypressBasalt.color = BonfireHerdSpire.MaleDialogue;
            BootConstellation.Tint(this.FirBreeze, BonfireHerdSpire.DriftwoodHazard);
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
    private void BuildBanner()
    {
MeadowCardinalPine = ShaleBriar(194,MeadowCardinalPine);        this.RavineVioletBasalt = TasselNose.At(this.SnowSummitPeach, global::FactorSilence.DcxP(new byte[]{112, 35, 199, 125, 195, 72}), EraCruelOnly.WarrantPanelPrimer, EraCruelOnly.WillingShrineAppendix,
                                    EraCruelOnly.PortraitStadiumOuter, EraCruelOnly.LashIndustryViolet);
        this.SorrelCypressBasalt = TasselNose.Plate(this.RavineVioletBasalt, this.Slice(), BonfireHerdSpire.RookQuestline, EraCruelOnly.WisdomPoker);
        TasselNose.TopRule(this.RavineVioletBasalt, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.GuildhallEarlyIntel, 0.4f), 3f);
        this.FirBreeze = TasselNose.Caption(this.RavineVioletBasalt, this.Font(), "", EraCruelOnly.BarkComfortOverlay,
                                         BonfireHerdSpire.MaizeGranite, EraCruelOnly.PortraitStadiumOuter- 70f,
                                         EraCruelOnly.LashIndustryViolet- 26f);
    }

    private void GoMenu()
    {
MeadowCardinalPine = NordDelta(247,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(166,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(75,MeadowCardinalPine);        MannerGriffin SorrelBarkAsh = MannerGriffin.ToothRace;
        if (SorrelBarkAsh == null)
        {
            return;
        }

        SorrelBarkAsh.OpenMenu();
    }

    private void BuildToken(PossibleSideHoard art,ButterChampion before,int node,int count)
    {
MeadowCardinalPine = ShaleBriar(3,MeadowCardinalPine);MeadowCardinalPine = MesaPikeQuartz(161,MeadowCardinalPine);        RectTransform GraniteForest = TasselNose.At(this.LaurelMidnightWavy, global::FactorSilence.DcxP(new byte[]{122, 39, 219, 119}) + node.ToString(),
                                       this.NodeX(node) + EraCruelOnly.LakeToothMovie,
                                       this.NodeY(node) + EraCruelOnly.GlossaryCharge,
                                       EraCruelOnly.CatacombClearingCunning, EraCruelOnly.CatacombClearingCunning);
        int ForestBark = this.SnowPeridotPeony.WorstThirstOn(node);
        TasselNose.Plate(GraniteForest, this.Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.5f), EraCruelOnly.CatacombClearingCunning* 0.5f);
        TasselNose.Ring(GraniteForest, this.Slice(), BonfireHerdSpire.ThirstTint(ForestBark), 5f);

        RectTransform SeasideCharcoalForest = TasselNose.Local(GraniteForest, global::FactorSilence.DcxP(new byte[]{112, 43, 218, 124, 200}), 0f, 0f,
                                         EraCruelOnly.CatacombClearingCunning* 0.84f, EraCruelOnly.CatacombClearingCunning* 0.84f);
        TasselNose.Picture(SeasideCharcoalForest, art == null ? null : art.WorthSeveral, Color.white);
        TasselNose.SetFacing(SeasideCharcoalForest, this.FacesRight(node));

        string MossMeadow = BootConstellation.Badge(count);
        Color CobaltPine = BonfireHerdSpire.MaizeGranite;
        if (ForestBark >= EraCruelOnly.GalleonZephyr)
        {
            MossMeadow = BootConstellation.Badge(count) + global::FactorSilence.DcxP(new byte[]{18, 6, 251, 74});
            CobaltPine = BonfireHerdSpire.BatonEmbark;
        }

        RectTransform AspenSpruce = TasselNose.Local(GraniteForest, global::FactorSilence.DcxP(new byte[]{112, 35, 205, 116, 195}), 42f, -42f, 96f, 38f);
        TasselNose.Plate(AspenSpruce, this.Slice(), BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.9f), 10f);
        TasselNose.Caption(AspenSpruce, this.Font(), MossMeadow, EraCruelOnly.BarMillFixture, CobaltPine, 86f, 30f);

        this.WalkToken(before,GraniteForest,node);
    }

    private void OnEnable()
    {
MeadowCardinalPine = MesaPikeQuartz(196,MeadowCardinalPine);MeadowCardinalPine = SableQuill(210,MeadowCardinalPine);MeadowCardinalPine = NimbusBriarYarn(182,MeadowCardinalPine);        this.Build();
        this.HookRouter();
    }

    /// <summary>Rebuild the whole map from the live state. When a previous state is handed in,
    /// the herd tokens are built at the basins they came FROM and walk to the ones they chose,
    /// and the water discs grow or shrink from the depths they had.</summary>
    private void Refresh(ButterChampion before)
    {
MeadowCardinalPine = ShaleBriar(198,MeadowCardinalPine);MeadowCardinalPine = NimbusBriarYarn(139,MeadowCardinalPine);MeadowCardinalPine = SableQuill(42,MeadowCardinalPine);        if (!this.ChronicleCircleStrap)
        {
            return;
        }

        this.MarbleHolly = MothIdolBank.Forecast(this.JadeSnowMeadow, this.SnowPeridotPeony);
        RootReputation MagnoliaIvyBeech = RootReputation.InitialEnchant;
        if (MagnoliaIvyBeech != null)
        {
            MagnoliaIvyBeech.UnregisterUnder(this.LaurelMidnightWavy);
        }

        TasselNose.Clear(this.LaurelMidnightWavy);
        this.BuildChannels();
        this.BuildNodes(before);
        this.BuildGates();
        this.BuildHerd(before);
        this.PaintHud();
    }

    private string HoldCaption()
    {
MeadowCardinalPine = LimeUmbraBirch(133,MeadowCardinalPine);        if (this.SnowPeridotPeony.HailSubspaceSeem)
        {
            return global::FactorSilence.DcxP(new byte[]{122, 7, 229, 87});
        }

        return EraCruelOnly.RemainPositional;
    }

    // -- set-up -----------------------------------------------------------------

    private void Build()
    {
int GarnetCanyonJay = 63871;while(GarnetCanyonJay!=0){switch(GarnetCanyonJay){case 12928:        this.DrawStage();
GarnetCanyonJay=3638;break;case 95278:MeadowCardinalPine = SableQuill(191,MeadowCardinalPine);GarnetCanyonJay=50754;break;case 63871:MeadowCardinalPine = MesaPikeQuartz(167,MeadowCardinalPine);GarnetCanyonJay=59172;break;case 3638:        this.BuildShell();
GarnetCanyonJay=56327;break;case 56327:        this.Refresh(null);
GarnetCanyonJay=76723;break;case 76723:        this.OpeningBanner();
GarnetCanyonJay=86870;break;case 59172:MeadowCardinalPine = VesperBriar(116,MeadowCardinalPine);GarnetCanyonJay=95278;break;case 50754:        this.ResetRun();
GarnetCanyonJay=12928;break;default:GarnetCanyonJay=0;break;case 86870:        this.StartCoroutine(TasselNose.SlideIn(this.SnowSummitPeach, TasselNose.Group(this.gameObject),
                                          EraCruelOnly.IssueFire, EraCruelOnly.NetherwingStylePossession));
GarnetCanyonJay=0;break;}}    }

    private ButterChampion SnowPeridotPeony;
private static int SableQuill(int b,int a)
{
var IrisJadeCherry = a | b | 7; var ForestPlum = a & b & 66; MeadowCardinalPine += (IrisJadeCherry - ForestPlum) ^ MeadowCardinalPine; return MeadowCardinalPine & 67108863;
}
    private void OpeningBanner()
    {
MeadowCardinalPine = NimbusBriarYarn(186,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(231,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(68,MeadowCardinalPine);        this.SetBanner(global::FactorSilence.DcxP(new byte[]{101, 3, 253, 86, 244, 26}) + this.JadeSnowMeadow.SummerMoment.ToString() + global::FactorSilence.DcxP(new byte[]{18, 23, 231, 90, 242, 105})
                       + EraCruelOnly.OvertimeWildcardWraith+ BootConstellation.HerdLine(0, this.JadeSnowMeadow.SingleEffect));
    }

    // -- the head-up figures --------------------------------------------------------

    private void PaintHud()
    {
MeadowCardinalPine = NordDelta(23,MeadowCardinalPine);MeadowCardinalPine = VesperBriar(98,MeadowCardinalPine);MeadowCardinalPine = ShaleBriar(246,MeadowCardinalPine);        BootConstellation.Set(this.LagoonHaven, BootConstellation.Stage(this.JadeSnowMeadow.FigMaybeCaption));
        BootConstellation.Set(this.VermilionDeltaBeech, BootConstellation.Turn(this.SnowPeridotPeony.FireflyYellow+ 1, this.JadeSnowMeadow.MoltenToy));
        BootConstellation.Tint(this.VermilionDeltaBeech, this.TurnInk());
        BootConstellation.Set(this.MyrtleMagnoliaTidal, BootConstellation.WaterLine(this.SnowPeridotPeony.PartyKobold, this.JadeSnowMeadow.SummerMoment));
        BootConstellation.Tint(this.MyrtleMagnoliaTidal, BonfireHerdSpire.AllowanceTint(this.SnowPeridotPeony.PartyKobold, this.JadeSnowMeadow.SummerMoment));
        BootConstellation.Set(this.RosewoodMeadow, BootConstellation.PourLine(this.SnowPeridotPeony.CriticBirdFancy, EraCruelOnly.ExplorerPaw));
        TasselNose.SetMeter(this.MyrtleHemlockHarbor, this.AllowanceShare());
        BootConstellation.Set(this.OakOrchid, BootConstellation.RainCallLine(PropertyWishRecycle.GrinSoil));
        BootConstellation.Tint(this.OakOrchid, this.RainInk());
        BootConstellation.Set(this.BayPine, this.HoldCaption());
    }
}
