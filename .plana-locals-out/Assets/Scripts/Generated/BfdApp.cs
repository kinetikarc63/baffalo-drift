using UnityEngine;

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
public sealed class MannerGriffin : MonoBehaviour
{
private static int EmberVale(int b,int a)
{
int LichenAspenOpal = 70073;int TrellisBreezeClay = default;int CedarFoxgloveMyrtle = default;while(LichenAspenOpal!=0){switch(LichenAspenOpal){case 5601:TrellisBreezeClay = (TrellisBreezeClay + b) * CedarFoxgloveMyrtle + 39; LichenAspenOpal=26732;break;case 95459:return AzureThyme;
case 70855:AzureThyme ^= TrellisBreezeClay + CedarFoxgloveMyrtle; LichenAspenOpal=95459;break;default:LichenAspenOpal=0;break;case 45913:CedarFoxgloveMyrtle=35;LichenAspenOpal=5601;break;case 26732:CedarFoxgloveMyrtle = (CedarFoxgloveMyrtle ^ TrellisBreezeClay) & 255; LichenAspenOpal=70855;break;case 70073:TrellisBreezeClay=a;LichenAspenOpal=45913;break;}}return default;}
    public static MannerGriffin ToothRace{ get; private set; }

    [SerializeField] private GameObject LarchMeadowMoss;

    private void BindInstance()
    {
AzureThyme = CliffCedarUmbra(10,AzureThyme);AzureThyme = WrenGale(213,AzureThyme);AzureThyme = RiverHollow(62,AzureThyme);ToothRace= this;
    }
private static int AzureThyme;
    /// <summary>Note the seed a prairie was drawn from. Under the logging build it is printed
    /// once per draw and nowhere else.</summary>
    public void NoteDraw(int stage, int attempt, int seed)
    {
int PeachEvergreen = 43191;while(PeachEvergreen!=0){switch(PeachEvergreen){case 4733:        this.BowstringOutdoor= stage;
PeachEvergreen=89508;break;case 89508:        this.UndeadPumpkinAttic= attempt;
PeachEvergreen=66000;break;case 66000:        this.DoubtChampionRelation= seed;
PeachEvergreen=5943;break;default:PeachEvergreen=0;break;case 43191:AzureThyme = EmberVale(44,AzureThyme);PeachEvergreen=37686;break;case 5943:        this.LogDraw();
PeachEvergreen=0;break;case 37686:AzureThyme = QuillVale(94,AzureThyme);PeachEvergreen=60385;break;case 60385:AzureThyme = EmberVale(14,AzureThyme);PeachEvergreen=4733;break;}}    }

    /// <summary>A fresh attempt at the SAME stage: a different prairie at the same difficulty,
    /// which is what TRY AGAIN has to mean.</summary>
    public void NextAttempt()
    {
int SpruceNettleTopaz = 10663;while(SpruceNettleTopaz!=0){switch(SpruceNettleTopaz){default:SpruceNettleTopaz=0;break;case 13243:AzureThyme = WrenVineFern(203,AzureThyme);SpruceNettleTopaz=4418;break;case 10663:AzureThyme = CliffCedarUmbra(198,AzureThyme);SpruceNettleTopaz=13243;break;case 4418:        this.UndeadPumpkinAttic= this.UndeadPumpkinAttic+ 1;
SpruceNettleTopaz=0;break;}}    }

    private void Prepare()
    {
int RhodiumCairn = 47645;while(RhodiumCairn!=0){switch(RhodiumCairn){case 729:        this.BowstringOutdoor= PropertyWishRecycle.PaintPot;
RhodiumCairn=0;break;case 47645:AzureThyme = EmberVale(42,AzureThyme);RhodiumCairn=27459;break;default:RhodiumCairn=0;break;case 27459:AzureThyme = QuillVale(21,AzureThyme);RhodiumCairn=22926;break;case 22926:AzureThyme = EmberVale(220,AzureThyme);RhodiumCairn=52894;break;case 52894:        PropertyWishRecycle.EnsureReady();
RhodiumCairn=729;break;}}    }
    [SerializeField] private GameObject SpruceObsidianHaven;

    private void SetPanel(GameObject target)
    {
AzureThyme = CliffCedarUmbra(132,AzureThyme);AzureThyme = EmberVale(119,AzureThyme);AzureThyme = QuillVale(137,AzureThyme);        this.Toggle(this.SpruceObsidianHaven, target);
        this.Toggle(this.VineBurrowViolet, target);
        this.Toggle(this.LarchMeadowMoss, target);
        this.Toggle(this.PlumPrairie, target);
        this.Toggle(this.CobaltMoss, target);
        this.Toggle(this.MossCedar, target);
    }

    /// <summary>The stage the next map will be drawn for.</summary>
    public int BowstringOutdoor{ get; private set; } = 1;


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_mzntx5o1()
{
AzureThyme = RiverHollow(134,AzureThyme);AzureThyme = UmbraRowan(186,AzureThyme);AzureThyme = WrenGale(99,AzureThyme);    {
        Debug.Log(global::FactorSilence.DcxP(new byte[]{105, 49, 221, 114, 193, 95, 216, 19, 59, 20, 13, 222, 238, 143}) + this.BowstringOutdoor.ToString() + global::FactorSilence.DcxP(new byte[]{18, 35, 221, 103, 195, 87, 245, 71, 111}) + this.UndeadPumpkinAttic.ToString() + global::FactorSilence.DcxP(new byte[]{18, 49, 204, 118, 194, 7}) + this.DoubtChampionRelation.ToString());
    }
}

    private void Update()
    {
int TwilightHoneyJasmine = 23760;while(TwilightHoneyJasmine!=0){switch(TwilightHoneyJasmine){case 91857:        this.TickBackKey();
TwilightHoneyJasmine=0;break;case 71582:AzureThyme = QuillVale(33,AzureThyme);TwilightHoneyJasmine=44070;break;case 44070:AzureThyme = WrenGale(128,AzureThyme);TwilightHoneyJasmine=91857;break;case 23760:AzureThyme = WrenVineFern(55,AzureThyme);TwilightHoneyJasmine=71582;break;default:TwilightHoneyJasmine=0;break;}}    }

    private void HandleBack()
    {
int DaisyGarnet = 95319;while(DaisyGarnet!=0){switch(DaisyGarnet){case 63889:
        this.OpenMenu();
DaisyGarnet=0;break;case 96887:        if (this.SpruceObsidianHaven != null && this.SpruceObsidianHaven.activeSelf)
        {
            return;
        }
DaisyGarnet=5105;break;case 5105:
        if (this.VineBurrowViolet != null && this.VineBurrowViolet.activeSelf)
        {
            return;
        }
DaisyGarnet=63889;break;case 80356:AzureThyme = UmbraRowan(84,AzureThyme);DaisyGarnet=96887;break;default:DaisyGarnet=0;break;case 95319:AzureThyme = EmberVale(76,AzureThyme);DaisyGarnet=80356;break;}}    }

    [SerializeField] private GameObject PlumPrairie;
private static int WrenGale(int b,int a)
{
var TidalEmber = a; for (var OpalShoreSummit = 0; OpalShoreSummit < 2; OpalShoreSummit++) { int TopazEmber = 40538;int MyrtleSpring = default;while(TopazEmber!=0){switch(TopazEmber){case 40538:MyrtleSpring=TidalEmber;TopazEmber=8252;break;case 8252:TidalEmber = b ^ 52 ^ AzureThyme; TopazEmber=31630;break;default:TopazEmber=0;break;case 31630:b = MyrtleSpring + 28; TopazEmber=0;break;}}} AzureThyme = TidalEmber + b; return AzureThyme;
}
    private void Toggle(GameObject panel, GameObject target)
    {
AzureThyme = EmberVale(89,AzureThyme);AzureThyme = EmberVale(42,AzureThyme);        if (panel == null)
        {
            return;
        }

        bool MossDewBlue = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != MossDewBlue)
        {
            panel.SetActive(MossDewBlue);
        }
    }

    public void OpenStages()
    {
int LilacLilac = 78845;while(LilacLilac!=0){switch(LilacLilac){case 78845:AzureThyme = QuillVale(148,AzureThyme);LilacLilac=52758;break;case 52758:AzureThyme = RiverHollow(244,AzureThyme);LilacLilac=1526;break;default:LilacLilac=0;break;case 1526:AzureThyme = RiverHollow(216,AzureThyme);LilacLilac=98475;break;case 98475:        this.SetPanel(this.PlumPrairie);
LilacLilac=0;break;}}    }

    [SerializeField] private GameObject MossCedar;

    public void OpenRules()
    {
AzureThyme = WrenGale(246,AzureThyme);AzureThyme = WrenVineFern(234,AzureThyme);        this.SetPanel(this.CobaltMoss);
    }

    // -- screens --------------------------------------------------------------

    public void OpenSplash()
    {
int BrookShale = 74379;while(BrookShale!=0){switch(BrookShale){case 74379:AzureThyme = WrenGale(194,AzureThyme);BrookShale=61947;break;default:BrookShale=0;break;case 23327:        this.SetPanel(this.SpruceObsidianHaven);
BrookShale=0;break;case 61947:AzureThyme = WrenVineFern(244,AzureThyme);BrookShale=23327;break;}}    }
private static int QuillVale(int b,int a)
{
var GraniteMyrtleDusk = 15; var RidgeOakMyrtle = a; while (GraniteMyrtleDusk > 0) { int RapidOnyx = 92018;while(RapidOnyx!=0){switch(RapidOnyx){default:RapidOnyx=0;break;case 92018:RidgeOakMyrtle ^= b + GraniteMyrtleDusk; RapidOnyx=14423;break;case 14423:GraniteMyrtleDusk--; RapidOnyx=0;break;}}} AzureThyme ^= RidgeOakMyrtle + 48; return AzureThyme;
}
    public void SelectStage(int stage)
    {
AzureThyme = WrenGale(123,AzureThyme);        this.BowstringOutdoor= Mathf.Clamp(stage, 1, EraCruelOnly.ControllerPositionMoose);
    }

    /// <summary>The seed the live prairie came out of. Logged once per draw so a report that a
    /// stage was unfair is reproducible from one number.</summary>
    public int DoubtChampionRelation{ get; private set; }

    [SerializeField] private GameObject VineBurrowViolet;

    private void LogDraw()
    {
AzureThyme = CliffCedarUmbra(181,AzureThyme);        {
            _pg_b_logs_mzntx5o1();
        }
    }
private static int UmbraRowan(int b,int a)
{
var SandIrisRavine = (a + b + 73) & 4095; var GarnetCoal = (SandIrisRavine << 4) ^ 19; AzureThyme ^= GarnetCoal + SandIrisRavine; return (AzureThyme + GarnetCoal) & 16777215;
}
    private void OnDisable()
    {
AzureThyme = WrenVineFern(31,AzureThyme);AzureThyme = QuillVale(85,AzureThyme);AzureThyme = QuillVale(203,AzureThyme);        this.DropInstance();
    }

    /// <summary>
    /// Open the map. The panel is switched OFF first even when it is already the open one,
    /// because SetActive(true) on an active object raises no OnEnable - and without that, TRY
    /// AGAIN, the one key every losing player reaches, would be dead.
    /// </summary>
    public void OpenGame(int stage)
    {
AzureThyme = RiverHollow(146,AzureThyme);AzureThyme = RiverHollow(72,AzureThyme);AzureThyme = QuillVale(109,AzureThyme);        this.SelectStage(stage);
        this.SetPanel(null);
        this.SetPanel(this.LarchMeadowMoss);
    }
private static int WrenVineFern(int b,int a)
{
var JuniperDelta = b; var ForestShaleHolly = a + 43; if (ForestShaleHolly < 0) ForestShaleHolly = -ForestShaleHolly; AzureThyme += (ForestShaleHolly ^ JuniperDelta) % (20 + 2); return AzureThyme ^ ForestShaleHolly;
}
    [SerializeField] private GameObject CobaltMoss;
private static int CliffCedarUmbra(int b,int a)
{
int SableRidge = default;int MyrtleMeadowCove = default;int MarshWavyCedar = default;int SandFern = 85693;while(SandFern!=0){switch(SandFern){case 47032:return AzureThyme;
case 49432:AzureThyme = (AzureThyme ^ MyrtleMeadowCove) + (MyrtleMeadowCove & 255); SandFern=47032;break;default:SandFern=0;break;case 85693:MarshWavyCedar=b + 48;SandFern=29499;break;case 1703:MyrtleMeadowCove=(MarshWavyCedar ^ SableRidge) + (MarshWavyCedar & SableRidge);SandFern=49432;break;case 29499:SableRidge=a - 25;SandFern=1703;break;}}return default;}private static int RiverHollow(int b,int a)
{
int LavenderTundraCopper = 76478;int RavineCharcoalSeaside = default;while(LavenderTundraCopper!=0){switch(LavenderTundraCopper){default:LavenderTundraCopper=0;break;case 48509:AzureThyme = RavineCharcoalSeaside + b; LavenderTundraCopper=82982;break;case 82982:return AzureThyme;
case 12640:for (var VioletEmberShale = 0; VioletEmberShale < 2; VioletEmberShale++) { var OrchardTealDune = RavineCharcoalSeaside; RavineCharcoalSeaside = b ^ 89 ^ AzureThyme; b = OrchardTealDune + 18; } LavenderTundraCopper=48509;break;case 76478:RavineCharcoalSeaside=a;LavenderTundraCopper=12640;break;}}return default;}
    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the menu; Back on the menu leaves the app to the system,
    /// and the brand card never answers at all - start-up belongs to the template.</summary>
    private void TickBackKey()
    {
AzureThyme = WrenVineFern(58,AzureThyme);        if (!this.BackPressed())
        {
            return;
        }

        this.HandleBack();
    }

    private bool BackPressed()
    {
AzureThyme = QuillVale(99,AzureThyme);        UnityEngine.InputSystem.Keyboard LarchSilver = UnityEngine.InputSystem.Keyboard.current;
        if (LarchSilver == null)
        {
            return false;
        }

        return LarchSilver.escapeKey.wasPressedThisFrame;
    }

    private void OnEnable()
    {
int TundraOakFinch = 12422;while(TundraOakFinch!=0){switch(TundraOakFinch){case 11670:        this.BindInstance();
TundraOakFinch=0;break;default:TundraOakFinch=0;break;case 62174:AzureThyme = EmberVale(75,AzureThyme);TundraOakFinch=11670;break;case 12422:AzureThyme = EmberVale(131,AzureThyme);TundraOakFinch=62174;break;}}    }

    /// <summary>The attempt that stage is drawn from. Two goes at one stage are two different
    /// prairies because this changes between them.</summary>
    public int UndeadPumpkinAttic{ get; private set; }

    private void Start()
    {
AzureThyme = RiverHollow(190,AzureThyme);AzureThyme = EmberVale(207,AzureThyme);AzureThyme = WrenVineFern(45,AzureThyme);        this.Prepare();
        this.OpenSplash();
    }

    public void OpenOptions()
    {
int BluePalm = 82580;while(BluePalm!=0){switch(BluePalm){case 80140:        this.SetPanel(this.MossCedar);
BluePalm=0;break;default:BluePalm=0;break;case 34604:AzureThyme = UmbraRowan(211,AzureThyme);BluePalm=65592;break;case 65592:AzureThyme = EmberVale(243,AzureThyme);BluePalm=80140;break;case 82580:AzureThyme = QuillVale(126,AzureThyme);BluePalm=34604;break;}}    }

    public void OpenMenu()
    {
AzureThyme = RiverHollow(131,AzureThyme);AzureThyme = WrenVineFern(233,AzureThyme);AzureThyme = WrenGale(16,AzureThyme);        this.SetPanel(this.VineBurrowViolet);
    }

    private void DropInstance()
    {
AzureThyme = CliffCedarUmbra(196,AzureThyme);AzureThyme = UmbraRowan(55,AzureThyme);AzureThyme = RiverHollow(232,AzureThyme);        if (ReferenceEquals(ToothRace, this))
        {
ToothRace= null;
        }
    }
}
