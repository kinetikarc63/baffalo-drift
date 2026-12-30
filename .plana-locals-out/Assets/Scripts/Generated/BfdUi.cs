using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// The whole prairie is uGUI built at runtime on one canvas, so this factory is the only
/// place a RectTransform is ever positioned.
///
/// POSITIONING. Every screen opens a 1080-wide Frame centred in the canvas, and a box inside
/// it is placed by its CENTRE: x from the frame's left edge, y measured DOWN from its top.
/// Content living inside a card is placed relative to that card's CENTRE instead, because a
/// card body is a stretched rect whose top-left corner is nowhere useful.
///
/// POINT ANCHORS, ALWAYS, for anything that will carry text. Adding a TMP component triggers
/// a layout rebuild that re-derives offsets from sizeDelta around the pivot, so insets
/// written before the component arrives are thrown away - which renders, on device only, as
/// the first few letters of every caption falling off the left edge. Point anchors give
/// sizeDelta its literal meaning and cannot be invalidated that way.
///
/// RAYCASTS. Every graphic is created with raycastTarget off. Input belongs to
/// BfdPointerRouter, which hit-tests the registered rects itself, so a uGUI raycast could
/// only ever deliver a second, competing event.
/// </summary>
public static class TasselNose
{

    /// <summary>The tooled line along the top edge of a plate - the one piece of trim every
    /// surface on this prairie carries, and what keeps a flat rectangle reading as worked
    /// leather rather than as a block of colour.</summary>
    public static Image TopRule(RectTransform host, Color colour, float thickness)
    {
NightshadeMarsh = VerdeKelp(71,NightshadeMarsh);        RectTransform SpruceLavenderIris = Node(host, global::FactorSilence.DcxP(new byte[]{102, 45, 198, 127, 207, 84, 226}));
        _ddcfn8hjbb(SpruceLavenderIris,thickness);
        return Fill(SpruceLavenderIris, colour);
    }
private static void _icuffbjstf(global::UnityEngine.Color colour,float offMaxY,float thickness,float offMinX,global::UnityEngine.Sprite plate,float maxX,float maxY,float offMinY,float offMaxX,global::UnityEngine.RectTransform rt)
{
int VellumHeather = 44269;while(VellumHeather!=0){switch(VellumHeather){case 73485:    rt.offsetMax = new Vector2(offMaxX, offMaxY);
VellumHeather=20980;break;default:VellumHeather=0;break;case 62624:    rt.pivot = new Vector2(0.5f, 0.5f);
VellumHeather=1541;break;case 20980:    Plate(rt, plate, colour, Mathf.Max(2f, thickness * 0.5f));
VellumHeather=0;break;case 1541:    rt.offsetMin = new Vector2(offMinX, offMinY);
VellumHeather=73485;break;case 44269:    rt.anchorMax = new Vector2(maxX, maxY);
VellumHeather=62624;break;}}}    /// <summary>The engine nine-slice every surface is cut from carries a 12-unit border,
    /// and a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner radius
    /// IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float PromoteStratBow{ get; } = 12f;

    public static void BottomRule(RectTransform host, Color colour, float thickness)
    {
NightshadeMarsh = DeltaMoss(114,NightshadeMarsh);NightshadeMarsh = DeltaMoss(113,NightshadeMarsh);        RectTransform OliveSummit = Node(host, global::FactorSilence.DcxP(new byte[]{126, 39, 205, 116, 195}));
        OliveSummit.anchorMin = new Vector2(0f, 0f);
        _odq2bmv9vy(OliveSummit,thickness);
        Fill(OliveSummit, colour);
    }
private static int GlenVerde(int b,int a)
{
var WillowShale = 0; var AzurePeony = (a ^ 79) | 1; for (var CedarTidalHoney = 0; CedarTidalHoney < 3; CedarTidalHoney++) WillowShale = (WillowShale + AzurePeony) ^ (b + CedarTidalHoney * 44); NightshadeMarsh ^= WillowShale; return NightshadeMarsh;
}private static void _kc067y1mp3(global::UnityEngine.RectTransform rt)
{
    rt.anchorMin = new Vector2(0.5f, 0.5f);
    rt.anchorMax = new Vector2(0.5f, 0.5f);
    rt.pivot = new Vector2(0.5f, 0.5f);
}
    /// <summary>
    /// A full-bleed backdrop. The device aspect has to win here, so the picture IS stretched
    /// - and it says so by drawing Sliced with a one-to-one multiplier rather than by setting
    /// preserveAspect false and leaving the stretch implicit. The backdrop metas carry a zero
    /// border, so a sliced draw is one quad across the rect: identical pixels, stated intent.
    /// With no art it becomes deep soil instead of a white sheet.
    /// </summary>
    public static Image Backdrop(RectTransform rt, Sprite sprite, Color tint)
    {
NightshadeMarsh = CoralIvory(184,NightshadeMarsh);        Image TealHeatherQuartz = rt.gameObject.AddComponent<Image>();
        _oo7k344edy(TealHeatherQuartz,tint,sprite);
        if (sprite == null)
        {
            TealHeatherQuartz.type = Image.Type.Simple;
            TealHeatherQuartz.color = BonfireHerdSpire.PlugParchmentHauberk;
        }

        return TealHeatherQuartz;
    }

    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform At(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
int SavannaObsidian = 43984;global::UnityEngine.RectTransform WalnutAsh = default;while(SavannaObsidian!=0){switch(SavannaObsidian){case 79053:        WalnutAsh.anchorMin = new Vector2(0f, 1f);
SavannaObsidian=19778;break;case 12278:WalnutAsh=Node(parent, label);SavannaObsidian=79053;break;case 97640:NightshadeMarsh = CoralIvory(26,NightshadeMarsh);SavannaObsidian=12278;break;case 19778:        _tt5dxoy4hq(centreY,height,centreX,WalnutAsh,width);
SavannaObsidian=30285;break;default:SavannaObsidian=0;break;case 30285:        return WalnutAsh;
case 43984:NightshadeMarsh = DeltaMoss(89,NightshadeMarsh);SavannaObsidian=97640;break;}}return default;    }
private static int DeltaMoss(int b,int a)
{
var DawnIvoryAutumn = b ^ 47; var CedarRapidButter = a ^ 5; var SandUmber = (CedarRapidButter + DawnIvoryAutumn) ^ (CedarRapidButter - DawnIvoryAutumn); NightshadeMarsh ^= SandUmber; return SandUmber + NightshadeMarsh;
}private static void _oo7k344edy(global::UnityEngine.UI.Image img,global::UnityEngine.Color tint,global::UnityEngine.Sprite sprite)
{
    img.sprite = sprite;
    img.type = Image.Type.Sliced;
    img.pixelsPerUnitMultiplier = 1f;
    img.color = tint;
    img.raycastTarget = false;
}
    /// <summary>A horizontal bar that fills from the left by a share of its track. The fill is
    /// anchor-driven rather than measured, so it is correct on the first frame, before any
    /// layout pass has run.</summary>
    public static Image Meter(RectTransform track, Sprite plate, Color trackColour, Color fillColour, float cornerRadius, float inset)
    {
NightshadeMarsh = GlenVerde(170,NightshadeMarsh);NightshadeMarsh = DeltaMoss(212,NightshadeMarsh);NightshadeMarsh = VerdeKelp(17,NightshadeMarsh);        Plate(track, plate, trackColour, cornerRadius);
        RectTransform TidalRapidQuartz = Node(track, global::FactorSilence.DcxP(new byte[]{116, 43, 197, 127}));
        TidalRapidQuartz.anchorMin = new Vector2(0f, 0f);
        TidalRapidQuartz.anchorMax = new Vector2(1f, 1f);
        TidalRapidQuartz.pivot = new Vector2(0f, 0.5f);
        TidalRapidQuartz.offsetMin = new Vector2(inset, inset);
        TidalRapidQuartz.offsetMax = new Vector2(-inset, -inset);
        return Plate(TidalRapidQuartz, plate, fillColour, Mathf.Max(2f, cornerRadius - inset));
    }

    public static void SetShown(Component host, bool shown)
    {
int ThicketMarsh = 17765;while(ThicketMarsh!=0){switch(ThicketMarsh){case 42363:        if (host == null)
        {
            return;
        }
ThicketMarsh=90273;break;case 17765:NightshadeMarsh = DeltaMoss(23,NightshadeMarsh);ThicketMarsh=42363;break;default:ThicketMarsh=0;break;case 90273:
        if (host.gameObject.activeSelf != shown)
        {
            host.gameObject.SetActive(shown);
        }
ThicketMarsh=0;break;}}    }
private static void _tl05ygcmbr(global::UnityEngine.Color tint,global::UnityEngine.Sprite sprite,global::UnityEngine.UI.Image img)
{
    img.sprite = sprite;
    img.type = Image.Type.Sliced;
    img.pixelsPerUnitMultiplier = 1f;
    img.color = tint;
    img.raycastTarget = false;
}
    /// <summary>The fixed-width design column every screen is laid out inside. It is as tall
    /// as the canvas, so a y measured down from its top is a y measured down from the screen;
    /// it is narrower than a wide phone, so a squat screen gets more prairie around the edges
    /// rather than a stretched layout.</summary>
    public static RectTransform Frame(Transform parent)
    {
NightshadeMarsh = DeltaVesper(29,NightshadeMarsh);NightshadeMarsh = UmberMica(181,NightshadeMarsh);NightshadeMarsh = DuneOpal(29,NightshadeMarsh);        RectTransform CoalValley = Node(parent, global::FactorSilence.DcxP(new byte[]{116, 48, 200, 126, 195}));
        CoalValley.anchorMin = new Vector2(0.5f, 0f);
        CoalValley.anchorMax = new Vector2(0.5f, 1f);
        CoalValley.pivot = new Vector2(0.5f, 0.5f);
        CoalValley.sizeDelta = new Vector2(EraCruelOnly.IndeedDanceKiss, 0f);
        CoalValley.anchoredPosition = new Vector2(0f, 0f);
        return CoalValley;
    }

    /// <summary>A caption laid over a surface. It is a LATER sibling than the plate, so the
    /// words are drawn on top of their own background, and its box is given explicitly so it
    /// cannot overshoot the surface and be clipped.</summary>
    public static TextMeshProUGUI Caption(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float width, float height)
    {
NightshadeMarsh = UmberMica(15,NightshadeMarsh);NightshadeMarsh = GlenVerde(65,NightshadeMarsh);        RectTransform HavenLaurelHickory = Local(host, global::FactorSilence.DcxP(new byte[]{113, 35, 217, 103, 207, 85, 235}), 0f, 0f, width, height);
        return Label(HavenLaurelHickory, font, text, size, colour);
    }

    /// <summary>Re-point an existing picture. preserveAspect is restated after the assignment
    /// on purpose: the aspect gate reads the ASSIGNMENT, not the builder that originally set
    /// the flag.</summary>
    public static void SetPicture(Image image, Sprite sprite)
    {
NightshadeMarsh = DeltaMoss(120,NightshadeMarsh);        if (image == null)
        {
            return;
        }

        image.sprite = sprite;
        image.preserveAspect = true;
        image.enabled = sprite != null;
    }
private static int UmberMica(int b,int a)
{
int ObsidianDeltaBrook = default;int MossLichenUmber = 10037;while(MossLichenUmber!=0){switch(MossLichenUmber){case 10037:ObsidianDeltaBrook=a;MossLichenUmber=23492;break;default:MossLichenUmber=0;break;case 57601:return NightshadeMarsh + (ObsidianDeltaBrook & 4095);
case 64390:NightshadeMarsh = NightshadeMarsh ^ (ObsidianDeltaBrook * 43); MossLichenUmber=57601;break;case 23492:ObsidianDeltaBrook = (ObsidianDeltaBrook << 5) - ObsidianDeltaBrook + b + 14; MossLichenUmber=64390;break;}}return default;}private static int DeltaVesper(int b,int a)
{
var TanagerSavanna = a; switch ((a ^ b ^ 23) & 3) { default: NightshadeMarsh -= TanagerSavanna | 23; break; case 1: NightshadeMarsh ^= TanagerSavanna * 39; break; case 0: NightshadeMarsh += TanagerSavanna + 39; break; } return NightshadeMarsh ^ TanagerSavanna;
}
    /// <summary>
    /// A bar laid along the line between two points of the parent's frame: a dry channel cut
    /// between two basins, or one of the chevrons sliding down it.
    ///
    /// The y figures are measured DOWN from the frame's top like every other placement here,
    /// which is why the rotation is taken from the negated difference.
    /// </summary>
    public static RectTransform Span(Transform parent, string label, float fromX, float fromY,
                                     float toX, float toY, float thickness, float shrink)
    {
NightshadeMarsh = DeltaVesper(128,NightshadeMarsh);NightshadeMarsh = DeltaVesper(106,NightshadeMarsh);NightshadeMarsh = GlenVerde(248,NightshadeMarsh);        float IrisJayRapid = toX - fromX;
        float LindenBramble = toY - fromY;
        float BellBellWillow = Mathf.Sqrt(IrisJayRapid * IrisJayRapid + LindenBramble * LindenBramble) - shrink;
        if (BellBellWillow < 1f)
        {
            BellBellWillow = 1f;
        }

        RectTransform IvyRapidVine = At(parent, label, (fromX + toX) * 0.5f, (fromY + toY) * 0.5f, BellBellWillow, thickness);
        IvyRapidVine.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-LindenBramble, IrisJayRapid) * Mathf.Rad2Deg);
        return IvyRapidVine;
    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: BfdPointerRouter owns press feedback and invokes onClick itself.</summary>

    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform Surface(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
NightshadeMarsh = DeltaMoss(83,NightshadeMarsh);NightshadeMarsh = VerdeKelp(121,NightshadeMarsh);NightshadeMarsh = VerdeKelp(242,NightshadeMarsh);        Plate(rt, plate, rim, cornerRadius);
        RectTransform CedarHeather = Stretch(rt, global::FactorSilence.DcxP(new byte[]{112, 45, 205, 106}), border);
        Plate(CedarHeather, plate, fill, Mathf.Max(2f, cornerRadius - border));
        return CedarHeather;
    }

    public static CanvasGroup Group(GameObject host)
    {
NightshadeMarsh = DuneOpal(121,NightshadeMarsh);        CanvasGroup GroveDawn = host.GetComponent<CanvasGroup>();
        if (GroveDawn == null)
        {
            GroveDawn = host.AddComponent<CanvasGroup>();
        }

        GroveDawn.alpha = 1f;
        GroveDawn.blocksRaycasts = false;
        GroveDawn.interactable = false;
        return GroveDawn;
    }

    /// <summary>
    /// A content picture: a bison, a basin, a sluice, the prairie mark. The PNG aspect is
    /// always kept, because a stretched animal reads as a bug on the first review frame. A
    /// sprite that never reached the build would draw a solid WHITE rectangle, so a picture
    /// with nothing to draw is switched OFF rather than tinted away - an alpha a later path
    /// forgets to restore is invisible and impossible to spot.
    /// </summary>
    public static Image Picture(RectTransform rt, Sprite sprite, Color tint)
    {
int SummitDawnEmber = 67835;global::UnityEngine.UI.Image OysterSpruceThyme = default;while(SummitDawnEmber!=0){switch(SummitDawnEmber){default:SummitDawnEmber=0;break;case 49129:
        return OysterSpruceThyme;
case 22949:OysterSpruceThyme=rt.gameObject.AddComponent<Image>();SummitDawnEmber=88767;break;case 7468:        OysterSpruceThyme.color = tint;
SummitDawnEmber=93725;break;case 24028:        OysterSpruceThyme.type = Image.Type.Simple;
SummitDawnEmber=7468;break;case 88767:        OysterSpruceThyme.sprite = sprite;
SummitDawnEmber=81503;break;case 75955:NightshadeMarsh = DeltaVesper(59,NightshadeMarsh);SummitDawnEmber=22949;break;case 75343:        if (sprite == null)
        {
            OysterSpruceThyme.enabled = false;
        }
SummitDawnEmber=49129;break;case 93725:        OysterSpruceThyme.raycastTarget = false;
SummitDawnEmber=75343;break;case 67835:NightshadeMarsh = GlenVerde(148,NightshadeMarsh);SummitDawnEmber=75955;break;case 81503:        OysterSpruceThyme.preserveAspect = true;
SummitDawnEmber=24028;break;}}return default;    }

    /// <summary>
    /// Set a gauge built by <see cref="Meter"/> to a share of its track.
    ///
    /// The fill is never driven below a sliver: its inset is in UNITS while its width is a
    /// SHARE, so a share near zero asks for a rect narrower than its own two insets and Unity
    /// draws that inside out. At empty the fill is switched off instead, which is also what an
    /// emptied gauge should look like.
    /// </summary>
    public static void SetMeter(Image fill, float share)
    {
NightshadeMarsh = DuneOpal(219,NightshadeMarsh);        if (fill == null)
        {
            return;
        }

        RectTransform MarbleAutumnMint = fill.rectTransform;
        float ForestBrookTanager = Mathf.Clamp01(share);
        MarbleAutumnMint.anchorMin = new Vector2(0f, MarbleAutumnMint.anchorMin.y);
        MarbleAutumnMint.anchorMax = new Vector2(Mathf.Max(ForestBrookTanager, FurnitureMammoth), MarbleAutumnMint.anchorMax.y);
        fill.enabled = ForestBrookTanager > 0.004f;
    }

    public static float RadiusLever(float cornerRadius)
    {
NightshadeMarsh = DeltaVesper(172,NightshadeMarsh);NightshadeMarsh = DeltaVesper(122,NightshadeMarsh);NightshadeMarsh = GlenVerde(146,NightshadeMarsh);        return PromoteStratBow/ Mathf.Max(1f, cornerRadius);
    }

    public static void Clear(Transform parent)
    {
NightshadeMarsh = UmberMica(48,NightshadeMarsh);        if (parent == null)
        {
            return;
        }

        for (int OliveZinniaSunset = parent.childCount - 1; OliveZinniaSunset >= 0; OliveZinniaSunset--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement for
            // exactly one frame - which is one frame a review capture could land on.
            GameObject MossDawnThicket = parent.GetChild(OliveZinniaSunset).gameObject;
            MossDawnThicket.SetActive(false);
            Object.Destroy(MossDawnThicket);
        }
    }

    /// <summary>
    /// A rounded plate, cut from the engine nine-slice rather than from drawn art. Almost
    /// every piece of chrome on this prairie is one of these - the exceptions are the two
    /// drawn key faces, which carry their own painted rim and so are drawn through their OWN
    /// nine-slice border by <see cref="Nine"/> instead.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 24 for a soft card,
    /// around 12 for a crisp chip.
    /// </summary>
    public static Image Plate(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
global::UnityEngine.UI.Image ElmCharcoal = default;int CypressTopaz = 63148;while(CypressTopaz!=0){switch(CypressTopaz){case 27229:NightshadeMarsh = DuneOpal(218,NightshadeMarsh);CypressTopaz=86313;break;case 86313:ElmCharcoal=rt.gameObject.AddComponent<Image>();CypressTopaz=36008;break;case 5326:        ElmCharcoal.raycastTarget = false;
CypressTopaz=69474;break;default:CypressTopaz=0;break;case 80115:
        return ElmCharcoal;
case 36008:        _cm5a7ff9gf(sliced,ElmCharcoal,colour,cornerRadius);
CypressTopaz=5326;break;case 63148:NightshadeMarsh = CoralIvory(110,NightshadeMarsh);CypressTopaz=27229;break;case 69474:        if (sliced == null)
        {
            ElmCharcoal.type = Image.Type.Simple;
        }
CypressTopaz=80115;break;}}return default;    }

    /// <summary>The one place a sprite is ever mirrored, and it is only ever the bison: a
    /// group walking to a basin on its left has to face that way.</summary>
    public static void SetFacing(RectTransform rt, bool faceRight)
    {
NightshadeMarsh = VerdeKelp(57,NightshadeMarsh);        if (rt == null)
        {
            return;
        }

        float IvoryFlax = 1f;
        if (!faceRight)
        {
            IvoryFlax = -1f;
        }

        rt.localScale = new Vector3(IvoryFlax, 1f, 1f);
    }

    /// <summary>
    /// A hollow outline: four bars around the edge of a rect, with nothing in the middle.
    ///
    /// Drawn as bars rather than as a plate with a transparent fill on purpose. An alpha of
    /// zero is how a graphic becomes invisible WITHOUT becoming absent, and the first code
    /// path that later gives that graphic a sprite and forgets to restore the colour ships an
    /// image that is there and cannot be seen. Four opaque bars cannot fail that way.
    /// </summary>
    public static void Ring(RectTransform host, Sprite plate, Color colour, float thickness)
    {
NightshadeMarsh = DuneOpal(182,NightshadeMarsh);NightshadeMarsh = GlenVerde(30,NightshadeMarsh);        Bar(0f,host,0f,1f,0f,thickness,0f,global::FactorSilence.DcxP(new byte[]{96, 43, 199, 116, 242, 85, 245}),plate,1f,-thickness,colour,1f);
        Bar(0f,host,thickness,0f,0f,thickness,0f,global::FactorSilence.DcxP(new byte[]{96, 43, 199, 116, 234, 85, 242}),plate,0f,0f,colour,1f);
        Bar(thickness,host,0f,1f,0f,thickness,0f,global::FactorSilence.DcxP(new byte[]{96, 43, 199, 116, 234, 95, 227, 71}),plate,0f,0f,colour,0f);
        Bar(0f,host,0f,1f,1f,thickness,-thickness,global::FactorSilence.DcxP(new byte[]{96, 43, 199, 116, 244, 83, 226, 91, 38}),plate,0f,0f,colour,1f);
    }
private static void _cm5a7ff9gf(global::UnityEngine.Sprite sliced,global::UnityEngine.UI.Image img,global::UnityEngine.Color colour,float cornerRadius)
{
int GarnetAutumn = 57696;while(GarnetAutumn!=0){switch(GarnetAutumn){case 67253:    img.type = Image.Type.Sliced;
GarnetAutumn=2793;break;case 77419:    img.color = colour;
GarnetAutumn=0;break;default:GarnetAutumn=0;break;case 57696:    img.preserveAspect = false;
GarnetAutumn=32952;break;case 32952:    img.sprite = sliced;
GarnetAutumn=67253;break;case 2793:    img.pixelsPerUnitMultiplier = RadiusLever(cornerRadius);
GarnetAutumn=77419;break;}}}private static int DuneOpal(int b,int a)
{
var ValleyClayCypress = a; for (var LaurelTopazDaisy = 0; LaurelTopazDaisy < 2; LaurelTopazDaisy++) { var AspenEmberBell = ValleyClayCypress; ValleyClayCypress = b ^ 93 ^ NightshadeMarsh; b = AspenEmberBell + 46; } NightshadeMarsh = ValleyClayCypress + b; return NightshadeMarsh;
}
    public static void Move(RectTransform rt, float centreX, float centreY)
    {
NightshadeMarsh = UmberMica(23,NightshadeMarsh);        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(centreX, -centreY);
    }

    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap. It is driven by wall-clock time and ALWAYS ends at alpha 1: a
    /// reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator SlideIn(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
NightshadeMarsh = GlenVerde(91,NightshadeMarsh);        if (rect == null)
        {
            yield break;
        }
        float VineLilacShore = Mathf.Max(0.05f, seconds);
        float TidalThyme = 0f;

        Vector2 PlumNightshade = rect.anchoredPosition;
        Vector2 ButterEmberOpal = PlumNightshade + new Vector2(0f, -rise);
        while (TidalThyme < VineLilacShore)
        {
            TidalThyme = TidalThyme + Time.unscaledDeltaTime;
            float TidalEvergreenBlue = Mathf.Clamp01(TidalThyme / VineLilacShore);
            float FernIvory = 1f - (1f - TidalEvergreenBlue) * (1f - TidalEvergreenBlue);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(ButterEmberOpal, PlumNightshade, FernIvory);
            if (group != null)
            {
                group.alpha = FernIvory;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = PlumNightshade;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }
private static int VerdeKelp(int b,int a)
{
int LagoonGarnetMarble = default;int SableDeltaSage = default;int MyrtleOrchidAmber = 74320;while(MyrtleOrchidAmber!=0){switch(MyrtleOrchidAmber){case 74320:LagoonGarnetMarble=a & b & 61;MyrtleOrchidAmber=57105;break;default:MyrtleOrchidAmber=0;break;case 57105:SableDeltaSage=a | b | 5;MyrtleOrchidAmber=99962;break;case 4212:return NightshadeMarsh & 67108863;
case 99962:NightshadeMarsh += (SableDeltaSage - LagoonGarnetMarble) ^ NightshadeMarsh; MyrtleOrchidAmber=4212;break;}}return default;}
    public static void SetAngle(RectTransform rt, float degrees)
    {
NightshadeMarsh = VerdeKelp(156,NightshadeMarsh);        if (rt == null)
        {
            return;
        }

        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }

    /// <summary>Scale a rect from one size to another: a water disc taking a new depth, a
    /// drop landing in a basin.</summary>
    public static System.Collections.IEnumerator ScaleTo(RectTransform rect, float from, float to, float seconds)
    {
NightshadeMarsh = DeltaMoss(126,NightshadeMarsh);        if (rect == null)
        {
            yield break;
        }
        float FernBeech = Mathf.Max(0.02f, seconds);

        float DuskButterMeadow = 0f;
        while (DuskButterMeadow < FernBeech)
        {
            DuskButterMeadow = DuskButterMeadow + Time.deltaTime;
            float GarnetShoreBasalt = Mathf.Clamp01(DuskButterMeadow / FernBeech);
            float MidnightCherry = 1f - (1f - GarnetShoreBasalt) * (1f - GarnetShoreBasalt);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * Mathf.Lerp(from, to, MidnightCherry);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one * to;
        }
    }

    public static RectTransform Node(Transform parent, string label)
    {
NightshadeMarsh = DeltaMoss(220,NightshadeMarsh);        GameObject AutumnHollyHickory = new GameObject(label, typeof(RectTransform));
        RectTransform CloverFrostHickory = AutumnHollyHickory.GetComponent<RectTransform>();
        CloverFrostHickory.SetParent(parent, false);
        CloverFrostHickory.localScale = Vector3.one;
        CloverFrostHickory.localRotation = Quaternion.identity;
        return CloverFrostHickory;
    }

    /// <summary>
    /// A drawn plate stretched across a control, through its own nine-slice border.
    ///
    /// This is the right draw for the rectangular key face and the wrong one for everything
    /// else: drawing it with preserveAspect instead would letterbox a wide key, and drawing
    /// it stretched without a border would smear its painted rim.
    /// </summary>
    public static Image Nine(RectTransform rt, Sprite sprite, Color tint)
    {
global::UnityEngine.UI.Image BrookDusk = default;int NettlePeach = 86917;while(NettlePeach!=0){switch(NettlePeach){case 72515:NightshadeMarsh = VerdeKelp(66,NightshadeMarsh);NettlePeach=37491;break;case 22212:NightshadeMarsh = DeltaMoss(42,NightshadeMarsh);NettlePeach=72515;break;case 310:        return BrookDusk;
default:NettlePeach=0;break;case 57166:        BrookDusk.enabled = sprite != null;
NettlePeach=310;break;case 37491:BrookDusk=rt.gameObject.AddComponent<Image>();NettlePeach=93519;break;case 86917:NightshadeMarsh = CoralIvory(194,NightshadeMarsh);NettlePeach=22212;break;case 93519:        _tl05ygcmbr(tint,sprite,BrookDusk);
NettlePeach=57166;break;}}return default;    }

    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still measured
    /// downward. This is what content inside a card needs.</summary>
    public static RectTransform Local(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
NightshadeMarsh = VerdeKelp(73,NightshadeMarsh);NightshadeMarsh = DeltaMoss(249,NightshadeMarsh);NightshadeMarsh = DeltaMoss(66,NightshadeMarsh);        RectTransform ElderwoodBasaltObsidian = Node(parent, label);
        _kc067y1mp3(ElderwoodBasaltObsidian);
        ElderwoodBasaltObsidian.sizeDelta = new Vector2(width, height);
        ElderwoodBasaltObsidian.anchoredPosition = new Vector2(offsetX, -offsetDown);
        return ElderwoodBasaltObsidian;
    }

    /// <summary>The narrowest a gauge fill is ever laid out at, so its own insets can never
    /// turn the rect inside out.</summary>
    private static float FurnitureMammoth{ get; } = 0.03f;
private static void _ddcfn8hjbb(global::UnityEngine.RectTransform rt,float thickness)
{
int CairnHawthorn = 33883;while(CairnHawthorn!=0){switch(CairnHawthorn){case 31202:    rt.anchorMax = new Vector2(1f, 1f);
CairnHawthorn=62712;break;case 37691:    rt.offsetMin = new Vector2(0f, -thickness);
CairnHawthorn=59734;break;default:CairnHawthorn=0;break;case 62712:    rt.pivot = new Vector2(0.5f, 1f);
CairnHawthorn=37691;break;case 33883:    rt.anchorMin = new Vector2(0f, 1f);
CairnHawthorn=31202;break;case 59734:    rt.offsetMax = new Vector2(0f, 0f);
CairnHawthorn=0;break;}}}
    public static TextMeshProUGUI Label(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
NightshadeMarsh = VerdeKelp(225,NightshadeMarsh);        TextMeshProUGUI GraniteDawnJuniper = rt.gameObject.AddComponent<TextMeshProUGUI>();
        BootConstellation.Apply(GraniteDawnJuniper, font, size, colour);
        BootConstellation.Set(GraniteDawnJuniper, text);
        GraniteDawnJuniper.ForceMeshUpdate(false, true);  // ANDROID-4871 (29.12.2026): rebuild the mesh in this frame
        return GraniteDawnJuniper;
    }

    /// <summary>A rect filling its parent. Only ever used for backdrops, washes and scrims -
    /// things with no text in them.</summary>
    public static RectTransform Stretch(Transform parent, string label, float inset)
    {
NightshadeMarsh = GlenVerde(236,NightshadeMarsh);        RectTransform VermilionLarchWavy = Node(parent, label);
        VermilionLarchWavy.anchorMin = new Vector2(0f, 0f);
        VermilionLarchWavy.anchorMax = new Vector2(1f, 1f);
        VermilionLarchWavy.pivot = new Vector2(0.5f, 0.5f);
        VermilionLarchWavy.offsetMin = new Vector2(inset, inset);
        VermilionLarchWavy.offsetMax = new Vector2(-inset, -inset);
        return VermilionLarchWavy;
    }

    /// <summary>A tint fading between two palette colours and back: a basin flashing as the
    /// sun takes a unit, a gauge warning that the barrel is nearly out.</summary>
    public static System.Collections.IEnumerator FlashTint(Image image, Color flash, Color home, float seconds)
    {
NightshadeMarsh = CoralIvory(45,NightshadeMarsh);NightshadeMarsh = UmberMica(58,NightshadeMarsh);NightshadeMarsh = VerdeKelp(52,NightshadeMarsh);        if (image == null)
        {
            yield break;
        }

        float OlivePeridotStone = 0f;
        float BurrowHoney = Mathf.Max(0.05f, seconds);
        while (OlivePeridotStone < BurrowHoney)
        {
            OlivePeridotStone = OlivePeridotStone + Time.deltaTime;
            float HollyDewIvory = Mathf.Clamp01(OlivePeridotStone / BurrowHoney);
            float PeridotTanagerDune = Mathf.Abs(Mathf.Sin(HollyDewIvory * 6.2831853f));
            if (image == null)
            {
                yield break;
            }

            image.color = Color.Lerp(home, flash, PeridotTanagerDune);
            yield return null;
        }

        if (image != null)
        {
            image.color = home;
        }
    }
private static void _odq2bmv9vy(global::UnityEngine.RectTransform rt,float thickness)
{
    rt.anchorMax = new Vector2(1f, 0f);
    rt.pivot = new Vector2(0.5f, 0f);
    rt.offsetMin = new Vector2(0f, 0f);
    rt.offsetMax = new Vector2(0f, thickness);
}private static int CoralIvory(int b,int a)
{
var ClayEmerald = (a % 17) + (b % 19) + 37; var MallowWalnutCoal = (ClayEmerald * 57) ^ NightshadeMarsh; NightshadeMarsh = MallowWalnutCoal + ClayEmerald; return MallowWalnutCoal;
}
    /// <summary>Slide a rect from one place to another: a herd walking down a channel to the
    /// basin it chose.</summary>
    public static System.Collections.IEnumerator Glide(RectTransform rect, Vector2 from, Vector2 to, float seconds)
    {
NightshadeMarsh = DuneOpal(54,NightshadeMarsh);NightshadeMarsh = DuneOpal(203,NightshadeMarsh);NightshadeMarsh = UmberMica(19,NightshadeMarsh);        if (rect == null)
        {
            yield break;
        }
        float BellVermilionIvy = Mathf.Max(0.02f, seconds);

        float BasaltBasalt = 0f;
        while (BasaltBasalt < BellVermilionIvy)
        {
            BasaltBasalt = BasaltBasalt + Time.deltaTime;
            float OliveIrisViolet = Mathf.Clamp01(BasaltBasalt / BellVermilionIvy);
            float LaurelDaisyBasalt = OliveIrisViolet * OliveIrisViolet * (3f - 2f * OliveIrisViolet);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(from, to, LaurelDaisyBasalt);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = to;
        }
    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad, which
    /// is what a wash, a hairline and a chisel mark all are.</summary>
    public static Image Fill(RectTransform rt, Color colour)
    {
NightshadeMarsh = CoralIvory(37,NightshadeMarsh);NightshadeMarsh = GlenVerde(233,NightshadeMarsh);        Image SpringSunset = rt.gameObject.AddComponent<Image>();
        SpringSunset.color = colour;
        SpringSunset.raycastTarget = false;
        return SpringSunset;
    }
private static void _tt5dxoy4hq(float centreY,float height,float centreX,global::UnityEngine.RectTransform rt,float width)
{
int MyrtleBasalt = 62846;while(MyrtleBasalt!=0){switch(MyrtleBasalt){case 47781:    rt.pivot = new Vector2(0.5f, 0.5f);
MyrtleBasalt=86162;break;case 86162:    rt.sizeDelta = new Vector2(width, height);
MyrtleBasalt=79540;break;case 62846:    rt.anchorMax = new Vector2(0f, 1f);
MyrtleBasalt=47781;break;default:MyrtleBasalt=0;break;case 79540:    rt.anchoredPosition = new Vector2(centreX, -centreY);
MyrtleBasalt=0;break;}}}
    private static void Bar(float offMaxX,RectTransform host,float offMaxY,float maxY,float minX,float thickness,                            float offMinX,string label,                            Sprite plate,float minY,float offMinY,Color colour,float maxX)
    {
NightshadeMarsh = VerdeKelp(110,NightshadeMarsh);        RectTransform GladeObsidianWalnut = Node(host, label);
        GladeObsidianWalnut.anchorMin = new Vector2(minX, minY);
        _icuffbjstf(colour,offMaxY,thickness,offMinX,plate,maxX,maxY,offMinY,offMaxX,GladeObsidianWalnut);
    }

    /// <summary>The soft shadow under a sheet or a key. A plain plate offset downward and
    /// placed BEFORE its owner, so it is drawn under the thing it lifts rather than over
    /// it.</summary>
    public static void Shadow(Transform parent, string label, float centreX, float centreY, float width, float height, Sprite plate, float radius)
    {
NightshadeMarsh = DeltaMoss(121,NightshadeMarsh);        RectTransform MeadowTeal = At(parent, label, centreX, centreY + 12f, width, height);
        Plate(MeadowTeal, plate, BonfireHerdSpire.WithAlpha(BonfireHerdSpire.PlugParchmentHauberk, 0.55f), radius);
    }

    /// <summary>A short scale punch: what a read-out does when the number on it changed, so a
    /// figure that moved is a figure the player watched move.</summary>
    public static System.Collections.IEnumerator Punch(RectTransform rect, float amount, float seconds)
    {
NightshadeMarsh = CoralIvory(175,NightshadeMarsh);NightshadeMarsh = DuneOpal(220,NightshadeMarsh);        if (rect == null)
        {
            yield break;
        }

        float ObsidianFlax = 0f;
        float TealSpire = Mathf.Max(0.05f, seconds);
        while (ObsidianFlax < TealSpire)
        {
            ObsidianFlax = ObsidianFlax + Time.unscaledDeltaTime;
            float SaltElm = Mathf.Clamp01(ObsidianFlax / TealSpire);
            float IvoryCedar = Mathf.Sin(SaltElm * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * IvoryCedar);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    public static void Resize(RectTransform rt, float width, float height)
    {
NightshadeMarsh = GlenVerde(72,NightshadeMarsh);        if (rt == null)
        {
            return;
        }

        rt.sizeDelta = new Vector2(width, height);
    }
private static int NightshadeMarsh;}
