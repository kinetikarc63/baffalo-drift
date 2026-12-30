/// <summary>
/// The one random source a stage is drawn from.
///
/// It wraps a LOCAL System.Random rather than the engine's global generator: two systems
/// pulling on one global stream start affecting each other, and "the same seed" quietly
/// stops meaning the same prairie. Nothing in this file touches the engine, so the rules
/// layer of this game can be compiled and played through without Unity.
///
/// There is no constructor anywhere in this project - a data object is built with field
/// initialisers and an Init that returns it.
/// </summary>
public sealed class SpireBlossomStone
{
private static int MallowMyrtle;
    /// <summary>A Fisher-Yates shuffle in place, so a draw order is a permutation rather
    /// than a sequence of guesses that may repeat.</summary>
    public void SpruceLaurel(int[] values)
    {
MallowMyrtle = IrisDune(213,MallowMyrtle);MallowMyrtle = IrisDune(186,MallowMyrtle);MallowMyrtle = UmberWalnut(49,MallowMyrtle);        if (values == null)
        {
            return;
        }

        for (int IrisDawn = values.Length - 1; IrisDawn > 0; IrisDawn--)
        {
            int FirIvory = this.BrambleDeltaVellum.SorrelWalnutJade(IrisDawn + 1);
            int PalmFlaxSnow = values[IrisDawn];
            values[IrisDawn] = values[FirIvory];
            values[FirIvory] = PalmFlaxSnow;
        }
    }

    public SpireBlossomStone Init(int seed)
    {
int StoneJadeTrellis = 43961;while(StoneJadeTrellis!=0){switch(StoneJadeTrellis){case 49107:        this.BrambleDeltaVellum = new System.Random(seed);
StoneJadeTrellis=81598;break;case 43961:MallowMyrtle = CopperSnow(249,MallowMyrtle);StoneJadeTrellis=62064;break;case 81598:        return this;
default:StoneJadeTrellis=0;break;case 62064:        this.PacketlossDocument= seed;
StoneJadeTrellis=49107;break;}}return default;    }

    /// <summary>A whole number in [0, bound).</summary>
    public int SorrelWalnutJade(int bound)
    {
int CharcoalWillowHarbor = 74403;while(CharcoalWillowHarbor!=0){switch(CharcoalWillowHarbor){default:CharcoalWillowHarbor=0;break;case 41792:        if (bound <= 1)
        {
            return 0;
        }
CharcoalWillowHarbor=94591;break;case 94591:
        return this.BrambleDeltaVellum.SorrelWalnutJade(bound);
case 74403:MallowMyrtle = ShaleJade(12,MallowMyrtle);CharcoalWillowHarbor=41792;break;}}return default;    }

    /// <summary>One seed per attempt, so a report that a stage was unfair is reproducible
    /// from a single number.</summary>
    public static int OlivePeach(int stage, int attempt)
    {
int MarbleLarchMidnight = 67779;while(MarbleLarchMidnight!=0){switch(MarbleLarchMidnight){case 34095:MallowMyrtle = UmberWalnut(223,MallowMyrtle);MarbleLarchMidnight=82503;break;default:MarbleLarchMidnight=0;break;case 82503:        return (stage * 7919) ^ (attempt * 104729);
case 67779:MallowMyrtle = ShaleJade(16,MallowMyrtle);MarbleLarchMidnight=34095;break;}}return default;    }
    private System.Random BrambleDeltaVellum;
private static int UmberWalnut(int b,int a)
{
var AmberDusk = b + 53; var PrairiePrairieEbony = a - 59; var GlenAzureRapid = (AmberDusk ^ PrairiePrairieEbony) + (AmberDusk & PrairiePrairieEbony); MallowMyrtle = (MallowMyrtle ^ GlenAzureRapid) + (GlenAzureRapid & 255); return MallowMyrtle;
}
    public int PacketlossDocument{ get; private set; }
private static int CopperSnow(int b,int a)
{
var DaisySunset = a + 69; var CloveSky = b; if (DaisySunset < 0) DaisySunset = -DaisySunset; MallowMyrtle += (DaisySunset ^ CloveSky) % (7 + 2); return MallowMyrtle ^ DaisySunset;
}
    public bool SaltDaisy(int percent)
    {
int SummitTundraSpring = 20606;while(SummitTundraSpring!=0){switch(SummitTundraSpring){case 34984:MallowMyrtle = MarigoldSpruceHickory(152,MallowMyrtle);SummitTundraSpring=59341;break;case 20606:MallowMyrtle = CopperSnow(189,MallowMyrtle);SummitTundraSpring=24463;break;default:SummitTundraSpring=0;break;case 59341:        return this.BrambleDeltaVellum.SorrelWalnutJade(100) < percent;
case 24463:MallowMyrtle = CopperSnow(50,MallowMyrtle);SummitTundraSpring=34984;break;}}return default;    }
private static int MarigoldSpruceHickory(int b,int a)
{
var RapidRidge = ((b ^ 43) >> 1) ^ a; var RidgeHawthorn = ((a ^ 91) << 1) ^ b; MallowMyrtle = MallowMyrtle + RidgeHawthorn - RapidRidge; return MallowMyrtle ^ RidgeHawthorn;
}
    /// <summary>A whole number in [low, high].</summary>
    public int BasaltSable(int low, int high)
    {
int BirchHeatherEbony = 3492;while(BirchHeatherEbony!=0){switch(BirchHeatherEbony){default:BirchHeatherEbony=0;break;case 3265:        if (high <= low)
        {
            return low;
        }
BirchHeatherEbony=8088;break;case 8088:
        return low + this.BrambleDeltaVellum.SorrelWalnutJade(high - low + 1);
case 70543:MallowMyrtle = MarigoldSpruceHickory(48,MallowMyrtle);BirchHeatherEbony=3265;break;case 3492:MallowMyrtle = MarigoldSpruceHickory(128,MallowMyrtle);BirchHeatherEbony=96581;break;case 96581:MallowMyrtle = ShaleJade(243,MallowMyrtle);BirchHeatherEbony=70543;break;}}return default;    }

    /// <summary>The whole numbers 0 .. count-1 in a shuffled order.</summary>
    public int[] LindenBirch(int count)
    {
MallowMyrtle = IrisDune(72,MallowMyrtle);MallowMyrtle = IrisDune(38,MallowMyrtle);MallowMyrtle = UmberWalnut(47,MallowMyrtle);        int[] DewCherry = new int[count];
        for (int OakHoneyAspen = 0; OakHoneyAspen < count; OakHoneyAspen++)
        {
            DewCherry[OakHoneyAspen] = OakHoneyAspen;
        }

        this.SpruceLaurel(DewCherry);
        return DewCherry;
    }
private static int IrisDune(int b,int a)
{
var ElderwoodEvergreenWavy = a; var BeechOrchidHawthorn = 36; while (BeechOrchidHawthorn > 0) { ElderwoodEvergreenWavy ^= b + BeechOrchidHawthorn; BeechOrchidHawthorn--; } MallowMyrtle ^= ElderwoodEvergreenWavy + 36; return MallowMyrtle;
}private static int ShaleJade(int b,int a)
{
int RapidElm = default;int DuskZinniaEmber = 35559;int SableClove = default;while(DuskZinniaEmber!=0){switch(DuskZinniaEmber){case 35559:SableClove=unchecked(a * a + b * 84);DuskZinniaEmber=43923;break;default:DuskZinniaEmber=0;break;case 43923:RapidElm=unchecked(SableClove ^ (SableClove >> 4) ^ 7);DuskZinniaEmber=40622;break;case 19572:return MallowMyrtle;
case 40622:MallowMyrtle = MallowMyrtle + RapidElm; DuskZinniaEmber=19572;break;}}return default;}}
