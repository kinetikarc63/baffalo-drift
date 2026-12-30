using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen panel
/// under the canvas and a transition is SetActive - no index-based or name-based scene switch
/// happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the brand card ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive one panel - which stage is being played
/// and which attempt it is - because a result card has to be correct on the very first frame
/// anyone sees of it, which means it has to be filled before it is shown.
/// </summary>
public sealed class SkyEmberSavanna : MonoBehaviour
{
private static int LindenClayLinden(int b,int a)
{
int LichenAspenOpal = 70073;int TrellisBreezeClay = default;int CedarFoxgloveMyrtle = default;while(LichenAspenOpal!=0){switch(LichenAspenOpal){case 5601:TrellisBreezeClay = (TrellisBreezeClay + b) * CedarFoxgloveMyrtle + 39; LichenAspenOpal=26732;break;case 95459:return AzureThyme;
case 70855:AzureThyme ^= TrellisBreezeClay + CedarFoxgloveMyrtle; LichenAspenOpal=95459;break;default:LichenAspenOpal=0;break;case 45913:CedarFoxgloveMyrtle=35;LichenAspenOpal=5601;break;case 26732:CedarFoxgloveMyrtle = (CedarFoxgloveMyrtle ^ TrellisBreezeClay) & 255; LichenAspenOpal=70855;break;case 70073:TrellisBreezeClay=a;LichenAspenOpal=45913;break;}}return default;}
    public static SkyEmberSavanna ToothRace{ get; private set; }

    [SerializeField] private GameObject LarchMeadowMoss;

    internal void JasmineMoss()
    {
AzureThyme = CrestHaven(10,AzureThyme);AzureThyme = QuartzBirch(213,AzureThyme);AzureThyme = DawnRapidTopaz(62,AzureThyme);ToothRace= this;
    }
private static int AzureThyme;
    /// <summary>Note the seed a prairie was drawn from. Under the logging build it is printed
    /// once per draw and nowhere else.</summary>
    public void CairnCardinalFoxglove(int stage, int attempt, int seed)
    {
int PeachEvergreen = 43191;while(PeachEvergreen!=0){switch(PeachEvergreen){case 4733:        this.BowstringOutdoor= stage;
PeachEvergreen=89508;break;case 89508:        this.UndeadPumpkinAttic= attempt;
PeachEvergreen=66000;break;case 66000:        this.DoubtChampionRelation= seed;
PeachEvergreen=5943;break;default:PeachEvergreen=0;break;case 43191:AzureThyme = LindenClayLinden(44,AzureThyme);PeachEvergreen=37686;break;case 5943:        this.ElmCoral();
PeachEvergreen=0;break;case 37686:AzureThyme = SpringOysterTundra(94,AzureThyme);PeachEvergreen=60385;break;case 60385:AzureThyme = LindenClayLinden(14,AzureThyme);PeachEvergreen=4733;break;}}    }

    /// <summary>A fresh attempt at the SAME stage: a different prairie at the same difficulty,
    /// which is what TRY AGAIN has to mean.</summary>
    public void ZinniaDune()
    {
int SpruceNettleTopaz = 10663;while(SpruceNettleTopaz!=0){switch(SpruceNettleTopaz){default:SpruceNettleTopaz=0;break;case 13243:AzureThyme = MossIvyTeal(203,AzureThyme);SpruceNettleTopaz=4418;break;case 10663:AzureThyme = CrestHaven(198,AzureThyme);SpruceNettleTopaz=13243;break;case 4418:        this.UndeadPumpkinAttic= this.UndeadPumpkinAttic+ 1;
SpruceNettleTopaz=0;break;}}    }

    private void CoveJasmine()
    {
int RhodiumCairn = 47645;while(RhodiumCairn!=0){switch(RhodiumCairn){case 729:        this.BowstringOutdoor= BasaltTrellisSpring.PaintPot;
RhodiumCairn=0;break;case 47645:AzureThyme = LindenClayLinden(42,AzureThyme);RhodiumCairn=27459;break;default:RhodiumCairn=0;break;case 27459:AzureThyme = SpringOysterTundra(21,AzureThyme);RhodiumCairn=22926;break;case 22926:AzureThyme = LindenClayLinden(220,AzureThyme);RhodiumCairn=52894;break;case 52894:        BasaltTrellisSpring.TopazDew();
RhodiumCairn=729;break;}}    }
    [SerializeField] private GameObject SpruceObsidianHaven;

    private void OliveOyster(GameObject target)
    {
AzureThyme = CrestHaven(132,AzureThyme);AzureThyme = LindenClayLinden(119,AzureThyme);AzureThyme = SpringOysterTundra(137,AzureThyme);        this.Toggle(this.SpruceObsidianHaven, target);
        this.Toggle(this.VineBurrowViolet, target);
        this.Toggle(this.LarchMeadowMoss, target);
        this.Toggle(this.PlumPrairie, target);
        this.Toggle(this.CobaltMoss, target);
        this.Toggle(this.MossCedar, target);
    }

    /// <summary>The stage the next map will be drawn for.</summary>
    public int BowstringOutdoor{ get; private set; } = 1;


[global::System.Diagnostics.Conditional("B_LOGS")]
private void BasaltLaurelHeather()
{
AzureThyme = DawnRapidTopaz(134,AzureThyme);AzureThyme = TanagerZinniaJasmine(186,AzureThyme);AzureThyme = QuartzBirch(99,AzureThyme);    {
        Debug.Log(global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{105, 49, 221, 114, 193, 95, 216, 19, 59, 20, 13, 222, 238, 143}) + this.BowstringOutdoor.ToString() + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{18, 35, 221, 103, 195, 87, 245, 71, 111}) + this.UndeadPumpkinAttic.ToString() + global::ThicketSunsetSpire.HawthornObsidianJuniper(new byte[]{18, 49, 204, 118, 194, 7}) + this.DoubtChampionRelation.ToString());
    }
}

    private void Update()
    {
int TwilightHoneyJasmine = 23760;while(TwilightHoneyJasmine!=0){switch(TwilightHoneyJasmine){case 91857:        this.CopperCrest();
TwilightHoneyJasmine=0;break;case 71582:AzureThyme = SpringOysterTundra(33,AzureThyme);TwilightHoneyJasmine=44070;break;case 44070:AzureThyme = QuartzBirch(128,AzureThyme);TwilightHoneyJasmine=91857;break;case 23760:AzureThyme = MossIvyTeal(55,AzureThyme);TwilightHoneyJasmine=71582;break;default:TwilightHoneyJasmine=0;break;}}    }

    private void CopperBurrow()
    {
int DaisyGarnet = 95319;while(DaisyGarnet!=0){switch(DaisyGarnet){case 63889:
        this.AzureSnowHickory();
DaisyGarnet=0;break;case 96887:        if (this.SpruceObsidianHaven != null && this.SpruceObsidianHaven.activeSelf)
        {
            return;
        }
DaisyGarnet=5105;break;case 5105:
        if (this.VineBurrowViolet != null && this.VineBurrowViolet.activeSelf)
        {
            return;
        }
DaisyGarnet=63889;break;case 80356:AzureThyme = TanagerZinniaJasmine(84,AzureThyme);DaisyGarnet=96887;break;default:DaisyGarnet=0;break;case 95319:AzureThyme = LindenClayLinden(76,AzureThyme);DaisyGarnet=80356;break;}}    }

    [SerializeField] private GameObject PlumPrairie;
private static int QuartzBirch(int b,int a)
{
var TidalEmber = a; for (var OpalShoreSummit = 0; OpalShoreSummit < 2; OpalShoreSummit++) { int TopazEmber = 40538;int MyrtleSpring = default;while(TopazEmber!=0){switch(TopazEmber){case 40538:MyrtleSpring=TidalEmber;TopazEmber=8252;break;case 8252:TidalEmber = b ^ 52 ^ AzureThyme; TopazEmber=31630;break;default:TopazEmber=0;break;case 31630:b = MyrtleSpring + 28; TopazEmber=0;break;}}} AzureThyme = TidalEmber + b; return AzureThyme;
}
    internal void Toggle(GameObject panel, GameObject target)
    {
AzureThyme = LindenClayLinden(89,AzureThyme);AzureThyme = LindenClayLinden(42,AzureThyme);        if (panel == null)
        {
            return;
        }

        bool MossDewBlue = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != MossDewBlue)
        {
            panel.SetActive(MossDewBlue);
        }
    }

    public void WillowElmMint()
    {
int LilacLilac = 78845;while(LilacLilac!=0){switch(LilacLilac){case 78845:AzureThyme = SpringOysterTundra(148,AzureThyme);LilacLilac=52758;break;case 52758:AzureThyme = DawnRapidTopaz(244,AzureThyme);LilacLilac=1526;break;default:LilacLilac=0;break;case 1526:AzureThyme = DawnRapidTopaz(216,AzureThyme);LilacLilac=98475;break;case 98475:        this.OliveOyster(this.PlumPrairie);
LilacLilac=0;break;}}    }

    [SerializeField] private GameObject MossCedar;

    public void CobaltSapphireEmber()
    {
AzureThyme = QuartzBirch(246,AzureThyme);AzureThyme = MossIvyTeal(234,AzureThyme);        this.OliveOyster(this.CobaltMoss);
    }

    // -- screens --------------------------------------------------------------

    public void BurrowNettleSlate()
    {
int BrookShale = 74379;while(BrookShale!=0){switch(BrookShale){case 74379:AzureThyme = QuartzBirch(194,AzureThyme);BrookShale=61947;break;default:BrookShale=0;break;case 23327:        this.OliveOyster(this.SpruceObsidianHaven);
BrookShale=0;break;case 61947:AzureThyme = MossIvyTeal(244,AzureThyme);BrookShale=23327;break;}}    }
private static int SpringOysterTundra(int b,int a)
{
var GraniteMyrtleDusk = 15; var RidgeOakMyrtle = a; while (GraniteMyrtleDusk > 0) { int RapidOnyx = 92018;while(RapidOnyx!=0){switch(RapidOnyx){default:RapidOnyx=0;break;case 92018:RidgeOakMyrtle ^= b + GraniteMyrtleDusk; RapidOnyx=14423;break;case 14423:GraniteMyrtleDusk--; RapidOnyx=0;break;}}} AzureThyme ^= RidgeOakMyrtle + 48; return AzureThyme;
}
    public void LavenderMarigold(int stage)
    {
AzureThyme = QuartzBirch(123,AzureThyme);        this.BowstringOutdoor= Mathf.Clamp(stage, 1, CanyonFlax.ControllerPositionMoose);
    }

    /// <summary>The seed the live prairie came out of. Logged once per draw so a report that a
    /// stage was unfair is reproducible from one number.</summary>
    public int DoubtChampionRelation{ get; private set; }

    [SerializeField] private GameObject VineBurrowViolet;

    private void ElmCoral()
    {
AzureThyme = CrestHaven(181,AzureThyme);        {
            BasaltLaurelHeather();
        }
    }
private static int TanagerZinniaJasmine(int b,int a)
{
var SandIrisRavine = (a + b + 73) & 4095; var GarnetCoal = (SandIrisRavine << 4) ^ 19; AzureThyme ^= GarnetCoal + SandIrisRavine; return (AzureThyme + GarnetCoal) & 16777215;
}
    private void OnDisable()
    {
AzureThyme = MossIvyTeal(31,AzureThyme);AzureThyme = SpringOysterTundra(85,AzureThyme);AzureThyme = SpringOysterTundra(203,AzureThyme);        this.SpringHarborUmber();
    }

    /// <summary>
    /// Open the map. The panel is switched OFF first even when it is already the open one,
    /// because SetActive(true) on an active object raises no OnEnable - and without that, TRY
    /// AGAIN, the one key every losing player reaches, would be dead.
    /// </summary>
    public void BirchBoulder(int stage)
    {
AzureThyme = DawnRapidTopaz(146,AzureThyme);AzureThyme = DawnRapidTopaz(72,AzureThyme);AzureThyme = SpringOysterTundra(109,AzureThyme);        this.LavenderMarigold(stage);
        this.OliveOyster(null);
        this.OliveOyster(this.LarchMeadowMoss);
    }
private static int MossIvyTeal(int b,int a)
{
var JuniperDelta = b; var ForestShaleHolly = a + 43; if (ForestShaleHolly < 0) ForestShaleHolly = -ForestShaleHolly; AzureThyme += (ForestShaleHolly ^ JuniperDelta) % (20 + 2); return AzureThyme ^ ForestShaleHolly;
}
    [SerializeField] private GameObject CobaltMoss;
private static int CrestHaven(int b,int a)
{
int SableRidge = default;int MyrtleMeadowCove = default;int MarshWavyCedar = default;int SandFern = 85693;while(SandFern!=0){switch(SandFern){case 47032:return AzureThyme;
case 49432:AzureThyme = (AzureThyme ^ MyrtleMeadowCove) + (MyrtleMeadowCove & 255); SandFern=47032;break;default:SandFern=0;break;case 85693:MarshWavyCedar=b + 48;SandFern=29499;break;case 1703:MyrtleMeadowCove=(MarshWavyCedar ^ SableRidge) + (MarshWavyCedar & SableRidge);SandFern=49432;break;case 29499:SableRidge=a - 25;SandFern=1703;break;}}return default;}private static int DawnRapidTopaz(int b,int a)
{
int LavenderTundraCopper = 76478;int RavineCharcoalSeaside = default;while(LavenderTundraCopper!=0){switch(LavenderTundraCopper){default:LavenderTundraCopper=0;break;case 48509:AzureThyme = RavineCharcoalSeaside + b; LavenderTundraCopper=82982;break;case 82982:return AzureThyme;
case 12640:for (var VioletEmberShale = 0; VioletEmberShale < 2; VioletEmberShale++) { var OrchardTealDune = RavineCharcoalSeaside; RavineCharcoalSeaside = b ^ 89 ^ AzureThyme; b = OrchardTealDune + 18; } LavenderTundraCopper=48509;break;case 76478:RavineCharcoalSeaside=a;LavenderTundraCopper=12640;break;}}return default;}
    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the menu; Back on the menu leaves the app to the system,
    /// and the brand card never answers at all - start-up belongs to the template.</summary>
    private void CopperCrest()
    {
AzureThyme = MossIvyTeal(58,AzureThyme);        if (!this.CoalBirch())
        {
            return;
        }

        this.CopperBurrow();
    }

    private bool CoalBirch()
    {
AzureThyme = SpringOysterTundra(99,AzureThyme);        UnityEngine.InputSystem.Keyboard LarchSilver = UnityEngine.InputSystem.Keyboard.current;
        if (LarchSilver == null)
        {
            return false;
        }

        return LarchSilver.escapeKey.wasPressedThisFrame;
    }

    private void OnEnable()
    {
int TundraOakFinch = 12422;while(TundraOakFinch!=0){switch(TundraOakFinch){case 11670:        this.JasmineMoss();
TundraOakFinch=0;break;default:TundraOakFinch=0;break;case 62174:AzureThyme = LindenClayLinden(75,AzureThyme);TundraOakFinch=11670;break;case 12422:AzureThyme = LindenClayLinden(131,AzureThyme);TundraOakFinch=62174;break;}}    }

    /// <summary>The attempt that stage is drawn from. Two goes at one stage are two different
    /// prairies because this changes between them.</summary>
    public int UndeadPumpkinAttic{ get; private set; }

    private void Start()
    {
AzureThyme = DawnRapidTopaz(190,AzureThyme);AzureThyme = LindenClayLinden(207,AzureThyme);AzureThyme = MossIvyTeal(45,AzureThyme);        this.CoveJasmine();
        this.BurrowNettleSlate();
    }

    public void MintClovePine()
    {
int BluePalm = 82580;while(BluePalm!=0){switch(BluePalm){case 80140:        this.OliveOyster(this.MossCedar);
BluePalm=0;break;default:BluePalm=0;break;case 34604:AzureThyme = TanagerZinniaJasmine(211,AzureThyme);BluePalm=65592;break;case 65592:AzureThyme = LindenClayLinden(243,AzureThyme);BluePalm=80140;break;case 82580:AzureThyme = SpringOysterTundra(126,AzureThyme);BluePalm=34604;break;}}    }

    public void AzureSnowHickory()
    {
AzureThyme = DawnRapidTopaz(131,AzureThyme);AzureThyme = MossIvyTeal(233,AzureThyme);AzureThyme = QuartzBirch(16,AzureThyme);        this.OliveOyster(this.VineBurrowViolet);
    }

    private void SpringHarborUmber()
    {
AzureThyme = CrestHaven(196,AzureThyme);AzureThyme = TanagerZinniaJasmine(55,AzureThyme);AzureThyme = DawnRapidTopaz(232,AzureThyme);        if (ReferenceEquals(ToothRace, this))
        {
ToothRace= null;
        }
    }
}
