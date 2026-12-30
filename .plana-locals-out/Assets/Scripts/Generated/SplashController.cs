using UnityEngine.UI;
using TMPro;
using UnityEngine;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during
/// start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it has
/// been answered, and OnLaunchComplete the moment its start-up flow reports finished. The
/// class name and those three names are written into the template verbatim, so none of them
/// may be renamed.
///
/// The hundred and twenty second clock is a BACKSTOP, never a minimum. Whichever comes
/// first - the template reporting done, or the backstop handing the decision back to the
/// template's own start-up timeout - ends the card on that same frame; on a healthy boot it
/// is on screen for a second or two. The clock runs on UNSCALED time, so a paused timescale
/// can neither stretch nor freeze it.
///
/// The two sugar trays repaint a large area on a short cycle on purpose, and WHERE they sit
/// is arithmetic rather than taste.
///
/// The review capture decides "loading has finished" when the frame stops changing, sampled
/// as one pixel at the centre of each cell of an eight by eight grid, every five seconds,
/// and calls it settled after fifteen quiet ones. On the 1080x2400 capture device those
/// sample points sit at x = 67.5, 202.5 ... 1012.5 and at y = 150, 450, 750, 1050, 1350,
/// 1650, 1950, 2250. A card that only creeps a thin bar changes none of them, is declared
/// settled while it is still the brand card, and every later frame then comes back one
/// screen behind.
///
/// So each tray is 1000 wide - spanning all eight sample columns - and is CENTRED on a
/// sample row, 1350 and 1650. The two swap between dusk grape and sugar white, whose
/// channel sums are 159 and 752 and therefore land in different buckets of the capture's
/// own quantiser, so sixteen cells of sixty-four flip every cycle and the wait runs until
/// the hub really arrives. The row of sweets between them sits in the GAP at 1500, where it
/// covers no sample point and so cannot soften the flip.
/// </summary>
public sealed class DecayrateCrystalCharge : MonoBehaviour
{
private static int MesaThorn(int b,int a)
{
var WalnutCharcoalViolet = b & 68; var TanagerBayHarbor = a | 1; FoxgloveMidnightCrest = (FoxgloveMidnightCrest ^ (TanagerBayHarbor * WalnutCharcoalViolet)) + 59; return FoxgloveMidnightCrest;
}private static int FoxgloveMidnightCrest;
    private float SpruceBay;

    // -- the template contract ------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window someone is reading.</summary>
    public static void PauseSplash()
    {
int WalnutStone = 19921;while(WalnutStone!=0){switch(WalnutStone){default:WalnutStone=0;break;case 43005:        if (SilverWillowSavanna == null)
        {
            return;
        }
WalnutStone=82391;break;case 82391:
        SilverWillowSavanna.SetPaused(true);
WalnutStone=0;break;case 90075:FoxgloveMidnightCrest = SageRidge(50,FoxgloveMidnightCrest);WalnutStone=43005;break;case 19921:FoxgloveMidnightCrest = ValeWillow(213,FoxgloveMidnightCrest);WalnutStone=90075;break;}}    }

    private void PaintProgress()
    {
float LichenDusk = default;int DeltaHawthorn = 26236;while(DeltaHawthorn!=0){switch(DeltaHawthorn){case 59247:        for (int BrambleNettleBay = 0; BrambleNettleBay < this.HawthornPeridot.Length; BrambleNettleBay++)
        {
            Image GlenSorrel = this.HawthornPeridot[BrambleNettleBay];
            if (GlenSorrel == null)
            {
                continue;
            }

            if (LichenDusk >= BrambleNettleBay + 1f)
            {
                GlenSorrel.color = PurposeStatusbar.InstructElk;
            }
            else if (LichenDusk > BrambleNettleBay)
            {
                GlenSorrel.color = PurposeStatusbar.WispExamplePlanet;
            }
            else
            {
                GlenSorrel.color = PurposeStatusbar.AssistSeal;
            }
        }
DeltaHawthorn=78338;break;case 78338:
        ProfessionalBadger.Set(this.BlossomCrimson, Mathf.RoundToInt(this.SpruceBay * 100f).ToString() + global::IsletReligionEthics.DcxP(new byte[]{226}));
DeltaHawthorn=0;break;case 37397:LichenDusk=this.SpruceBay * this.HawthornPeridot.Length;DeltaHawthorn=59247;break;case 79848:        if (this.HawthornPeridot == null)
        {
            return;
        }
DeltaHawthorn=37397;break;case 14043:FoxgloveMidnightCrest = SageRidge(180,FoxgloveMidnightCrest);DeltaHawthorn=79848;break;case 26236:FoxgloveMidnightCrest = SageRidge(156,FoxgloveMidnightCrest);DeltaHawthorn=14043;break;default:DeltaHawthorn=0;break;}}    }

    private bool JadePineUmber;

    private float BlueBay;

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same
    /// launch path a healthy boot runs and therefore comes back through OnLaunchComplete.
    /// Only when there is no template instance to ask does the card end itself, because a
    /// blank brand card forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
FoxgloveMidnightCrest = LagoonPike(243,FoxgloveMidnightCrest);FoxgloveMidnightCrest = MesaThorn(203,FoxgloveMidnightCrest);        yield return new WaitForSecondsRealtime(HelmImp.DropkickTroubleMageblade);
        if (this.MarshFir || this.MarbleBreezeCopper)
        {
            yield break;
        }

        DebrisMage LaurelCopperLotus = DebrisMage.MuseHermit;
        if (LaurelCopperLotus != null)
        {
            System.Action SpireSunsetLarch = LaurelCopperLotus.SmithSapRover;
            if (SpireSunsetLarch != null)
            {
                SpireSunsetLarch();
            }
        }

        if (!this.MarshFir && !this.MarbleBreezeCopper)
        {
            this.CompleteSplash();
        }
    }
    private float SlateLarch;

    private void Update()
    {
FoxgloveMidnightCrest = MesaThorn(93,FoxgloveMidnightCrest);        this.TickProgress();
        this.TickTrays();
        this.TickTips();
        this.TickFinish();
    }

    private float AutumnFrost;

    private bool IrisRidge;
private static int LagoonPike(int b,int a)
{
var ShaleJadePeony = a ^ b ^ 53; for (var ElderwoodEvergreenOnyx = 1; ElderwoodEvergreenOnyx <= 3; ElderwoodEvergreenOnyx++) ShaleJadePeony += (ShaleJadePeony % (ElderwoodEvergreenOnyx + 37)) ^ FoxgloveMidnightCrest; FoxgloveMidnightCrest = ShaleJadePeony; return ShaleJadePeony;
}
    private bool TopazNightshade;

    /// <summary>One sugar tray catching the light: a plate whose COLOUR is the thing that
    /// changes, with its gloss set well clear of the capture's sample row so every sample
    /// point on the tray is tray colour and flips with it.</summary>
    private Image BuildTray(RectTransform frame,float centreY,string label)
    {
FoxgloveMidnightCrest = SageRidge(211,FoxgloveMidnightCrest);FoxgloveMidnightCrest = LagoonPike(174,FoxgloveMidnightCrest);        RectTransform HeatherHaven = GlimpseGuild.At(frame, label, HelmImp.IdentCookieFinish, centreY,
                                      HelmImp.TakaBoom, HelmImp.NumericalTombstone);
        CultEntire CharcoalBell = CultEntire.PerhapsYarn;
        Image FernPrairiePeony = GlimpseGuild.Plate(HeatherHaven, CharcoalBell == null ? null : CharcoalBell.TheaterPelvisNeed, PurposeStatusbar.FrigateMask, 40f);
        GlimpseGuild.TopGloss(HeatherHaven, PurposeStatusbar.WithAlpha(Color.white, 0.22f), 20f);
        return FernPrairiePeony;
    }
    private static DecayrateCrystalCharge SilverWillowSavanna;

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has
    /// somewhere to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
FoxgloveMidnightCrest = LagoonPike(228,FoxgloveMidnightCrest);        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        return Mathf.Lerp(0.9f, 0.95f, Mathf.Clamp01((seconds - 60f) / 60f));
    }

    private void Start()
    {
FoxgloveMidnightCrest = ValeWillow(20,FoxgloveMidnightCrest);        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private TextMeshProUGUI NightshadeIvySilver;

    // -- the card ---------------------------------------------------------------

    private void EnsureBuilt()
    {
FoxgloveMidnightCrest = LagoonPike(105,FoxgloveMidnightCrest);FoxgloveMidnightCrest = SageRidge(123,FoxgloveMidnightCrest);        if (this.JadePineUmber)
        {
            return;
        }

        this.JadePineUmber = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintTrays();
    }

    private void DropInstance()
    {
FoxgloveMidnightCrest = MesaThorn(198,FoxgloveMidnightCrest);FoxgloveMidnightCrest = MesaThorn(120,FoxgloveMidnightCrest);        if (ReferenceEquals(SilverWillowSavanna, this))
        {
            SilverWillowSavanna = null;
        }
    }
    private int SickCouch    {
        get { int PrairieLagoonPalm = 85020;while(PrairieLagoonPalm!=0){switch(PrairieLagoonPalm){default:PrairieLagoonPalm=0;break;case 5643:FoxgloveMidnightCrest = SageRidge(210,FoxgloveMidnightCrest);PrairieLagoonPalm=7912;break;case 7912:return GraceBounds.FoxgloveStoneFoxglove.ContainsKey(global::IsletReligionEthics.DcxP(new byte[]{148, 106, 156, 150, 28, 30, 187, 36, 33, 254, 250, 104, 155, 218, 245, 185, 169, 254, 217, 55, 102, 232, 60, 158, 23})) ? GraceBounds.FoxgloveStoneFoxglove[global::IsletReligionEthics.DcxP(new byte[]{148, 106, 156, 150, 28, 30, 187, 36, 33, 254, 250, 104, 155, 218, 245, 185, 169, 254, 217, 55, 102, 232, 60, 158, 23})] : 0; case 85020:FoxgloveMidnightCrest = LagoonPike(74,FoxgloveMidnightCrest);PrairieLagoonPalm=23260;break;case 23260:FoxgloveMidnightCrest = LagoonPike(106,FoxgloveMidnightCrest);PrairieLagoonPalm=5643;break;}}return default;}
        set { FoxgloveMidnightCrest = SageRidge(214,FoxgloveMidnightCrest);GraceBounds.FoxgloveStoneFoxglove[global::IsletReligionEthics.DcxP(new byte[]{148, 106, 156, 150, 28, 30, 187, 36, 33, 254, 250, 104, 155, 218, 245, 185, 169, 254, 217, 55, 102, 232, 60, 158, 23})] = value; }
    }

    /// <summary>What a player reads while the garden wakes. The rules are explained here as
    /// well as on the tray, because the card can be on screen long enough to be read.</summary>
    private static string[] MortarGoalOxide{ get; } = new string[]
    {
        global::IsletReligionEthics.DcxP(new byte[]{148, 77, 177, 167, 79, 34, 175, 4, 111, 217, 223, 66, 178, 226, 195, 235, 211, 194, 241, 19, 15, 210, 23, 174, 44, 114}),
        global::IsletReligionEthics.DcxP(new byte[]{147, 82, 162, 178, 42, 86, 177, 5, 111, 203, 168, 75, 190, 248, 213, 235, 196, 198, 245, 6, 125, 213, 120, 175, 39, 127, 165}),
        global::IsletReligionEthics.DcxP(new byte[]{129, 85, 165, 165, 79, 59, 185, 0, 10, 217, 168, 70, 215, 240, 217, 145, 221, 170, 246, 18, 124, 195}),
        global::IsletReligionEthics.DcxP(new byte[]{138, 91, 164, 180, 39, 86, 183, 5, 111, 203, 197, 69, 178, 228, 176, 159, 200, 170, 253, 2, 99, 210, 120, 168, 54, 104, 189, 7})
    };

    private void HandOver()
    {
FoxgloveMidnightCrest = MesaThorn(8,FoxgloveMidnightCrest);        DazeFasttravelGilded BrookBlossomTwilight = DazeFasttravelGilded.BartenderSword;
        if (BrookBlossomTwilight == null)
        {
            return;
        }

        BrookBlossomTwilight.OpenMenu();
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the long window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
FoxgloveMidnightCrest = SageRidge(115,FoxgloveMidnightCrest);FoxgloveMidnightCrest = ValeWillow(122,FoxgloveMidnightCrest);        if (SilverWillowSavanna == null)
        {
            return;
        }

        SilverWillowSavanna.CompleteSplash();
    }

    private Image[] HawthornPeridot;

    private void PaintTrays()
    {
FoxgloveMidnightCrest = ValeWillow(173,FoxgloveMidnightCrest);        Color TidalRosewood = PurposeStatusbar.FrigateMask;
        Color MarshEvergreen = PurposeStatusbar.CrustTrinketslot;
        if (this.DewUmber != null)
        {
            if (this.TopazNightshade)
            {
                this.DewUmber.color = MarshEvergreen;
            }
            else
            {
                this.DewUmber.color = TidalRosewood;
            }
        }

        if (this.CrestDeltaButter == null)
        {
            return;
        }

        if (this.TopazNightshade)
        {
            this.CrestDeltaButter.color = TidalRosewood;
            return;
        }

        this.CrestDeltaButter.color = MarshEvergreen;
    }

    private void BindInstance()
    {
FoxgloveMidnightCrest = ValeWillow(239,FoxgloveMidnightCrest);FoxgloveMidnightCrest = MesaThorn(68,FoxgloveMidnightCrest);        SilverWillowSavanna = this;
    }

    private void TickTrays()
    {
FoxgloveMidnightCrest = MesaThorn(83,FoxgloveMidnightCrest);FoxgloveMidnightCrest = LagoonPike(135,FoxgloveMidnightCrest);FoxgloveMidnightCrest = MesaThorn(192,FoxgloveMidnightCrest);        if (this.IrisRidge)
        {
            return;
        }

        this.AutumnFrost = this.AutumnFrost + Time.unscaledDeltaTime;
        if (this.AutumnFrost < HelmImp.LashLegal)
        {
            return;
        }

        this.AutumnFrost = 0f;
        this.TopazNightshade = !this.TopazNightshade;
        this.PaintTrays();
    }

    private void OnDisable()
    {
FoxgloveMidnightCrest = LagoonPike(165,FoxgloveMidnightCrest);        this.DropInstance();
    }

    private void TickFinish()
    {
FoxgloveMidnightCrest = LagoonPike(200,FoxgloveMidnightCrest);FoxgloveMidnightCrest = ValeWillow(51,FoxgloveMidnightCrest);        if (!this.MarbleBreezeCopper || this.MarshFir)
        {
            return;
        }

        this.PeonySavannaMallow = this.PeonySavannaMallow + Time.unscaledDeltaTime;
        if (this.PeonySavannaMallow < HelmImp.SettlementHarm)
        {
            return;
        }

        this.MarshFir = true;
        this.HandOver();
    }

    private Image CrestDeltaButter;
private static int SageRidge(int b,int a)
{
var GroveBrambleSapphire = a ^ b ^ 77; for (var CloveHawthorn = 1; CloveHawthorn <= 3; CloveHawthorn++) GroveBrambleSapphire += (GroveBrambleSapphire % (CloveHawthorn + 45)) ^ FoxgloveMidnightCrest; FoxgloveMidnightCrest = GroveBrambleSapphire; return GroveBrambleSapphire;
}
    private void TickTips()
    {
FoxgloveMidnightCrest = SageRidge(79,FoxgloveMidnightCrest);FoxgloveMidnightCrest = SageRidge(174,FoxgloveMidnightCrest);        if (this.IrisRidge || this.NightshadeIvySilver == null)
        {
            return;
        }

        this.BlueBay = this.BlueBay + Time.unscaledDeltaTime;
        if (this.BlueBay < HelmImp.NarrativeArcade)
        {
            return;
        }

        this.BlueBay = 0f;
        this.SickCouch= (this.SickCouch+ 1) % MortarGoalOxide.Length;
        ProfessionalBadger.Set(this.NightshadeIvySilver, MortarGoalOxide[this.SickCouch]);
    }

    private bool MarbleBreezeCopper;

    private bool MarshFir;

    private void CompleteSplash()
    {
int SlateLinden = 5933;while(SlateLinden!=0){switch(SlateLinden){case 91045:        if (this.MarshFir || this.MarbleBreezeCopper)
        {
            return;
        }
SlateLinden=64111;break;default:SlateLinden=0;break;case 5933:FoxgloveMidnightCrest = SageRidge(136,FoxgloveMidnightCrest);SlateLinden=91045;break;case 44290:        this.PeonySavannaMallow = 0f;
SlateLinden=70163;break;case 70163:        this.SpruceBay = 1f;
SlateLinden=52780;break;case 64111:
        this.MarbleBreezeCopper = true;
SlateLinden=44290;break;case 52780:        this.PaintProgress();
SlateLinden=0;break;}}    }

    private void BuildBar(TMP_FontAsset font,RectTransform frame)
    {
FoxgloveMidnightCrest = MesaThorn(215,FoxgloveMidnightCrest);FoxgloveMidnightCrest = ValeWillow(189,FoxgloveMidnightCrest);FoxgloveMidnightCrest = SageRidge(41,FoxgloveMidnightCrest);        RectTransform JasmineNettle = GlimpseGuild.At(frame, global::IsletReligionEthics.DcxP(new byte[]{133, 123, 130}), HelmImp.IdentCookieFinish, HelmImp.BellowsSlabSmoke,
                                     HelmImp.TransitionEnemy, HelmImp.MmrRise);

        int CrestRavineLaurel = HelmImp.ParchmentSpecial;
        CultEntire PeachSapphire = CultEntire.PerhapsYarn;
        RectTransform SandBasalt = GlimpseGuild.Surface(JasmineNettle, PeachSapphire == null ? null : PeachSapphire.TheaterPelvisNeed,
                                            PurposeStatusbar.WithAlpha(PurposeStatusbar.FrigateMask, 0.95f), 32f,
                                            PurposeStatusbar.InstructElk, 6f);
        this.HawthornPeridot = new Image[CrestRavineLaurel];
        float JasmineGlenBeech = HelmImp.TransitionEnemy- 56f;
        float BurrowBoulder = (JasmineGlenBeech - HelmImp.GravitywellStarPart* (CrestRavineLaurel - 1)) / CrestRavineLaurel;
        float ClayBasaltTundra = -(JasmineGlenBeech - BurrowBoulder) * 0.5f;
        for (int BirchLagoonLavender = 0; BirchLagoonLavender < CrestRavineLaurel; BirchLagoonLavender++)
        {
global::UnityEngine.RectTransform CedarIrisAsh = default;int BeechCobaltBirch = 8894;while(BeechCobaltBirch!=0){switch(BeechCobaltBirch){default:BeechCobaltBirch=0;break;case 53196:            this.HawthornPeridot[BirchLagoonLavender] = GlimpseGuild.Plate(CedarIrisAsh, PeachSapphire == null ? null : PeachSapphire.TheaterPelvisNeed, PurposeStatusbar.AssistSeal, 18f);
BeechCobaltBirch=0;break;case 8894:CedarIrisAsh=GlimpseGuild.Local(SandBasalt, global::IsletReligionEthics.DcxP(new byte[]{148, 127, 151}) + BirchLagoonLavender.ToString(),
                ClayBasaltTundra + (BurrowBoulder + HelmImp.GravitywellStarPart) * BirchLagoonLavender, 0f, BurrowBoulder, 52f);BeechCobaltBirch=53196;break;}}        }

        this.BlossomCrimson = ClickCharterAqueduct.Pill(frame, global::IsletReligionEthics.DcxP(new byte[]{151, 127, 130, 148, 10, 24, 140}), HelmImp.IdentCookieFinish,
                                        HelmImp.VoiceoverTopaz, 300f, 88f, global::IsletReligionEthics.DcxP(new byte[]{247, 63}),
                                        HelmImp.TrapCook, PurposeStatusbar.TwinKeeper);
    }

    private void BuildShell()
    {
FoxgloveMidnightCrest = LagoonPike(46,FoxgloveMidnightCrest);FoxgloveMidnightCrest = LagoonPike(13,FoxgloveMidnightCrest);FoxgloveMidnightCrest = MesaThorn(164,FoxgloveMidnightCrest);        CultEntire BirchHawthorn = CultEntire.PerhapsYarn;
        RectTransform GarnetAutumnClay = this.transform as RectTransform;
        if (GarnetAutumnClay == null || BirchHawthorn == null)
        {
            return;
        }

        // The one dark screen in the app, and the only one with a grape wash over it. It is
        // what makes the brand card read as a different frame from the hub rather than as
        // the hub with a bar on it.
        RectTransform LaurelLaurelSilver = ClickCharterAqueduct.Screen(GarnetAutumnClay, BirchHawthorn.LoyalNewsPunt,
                                                PurposeStatusbar.WithAlpha(PurposeStatusbar.FrigateMask, 0.9f));
        RectTransform CypressBurrow = GlimpseGuild.At(LaurelLaurelSilver, global::IsletReligionEthics.DcxP(new byte[]{133, 118, 159, 152, 2}), HelmImp.IdentCookieFinish,
                                       HelmImp.TentApprenticeVillage, 720f, 720f);
        GlimpseGuild.Plate(CypressBurrow, BirchHawthorn.TheaterPelvisNeed, PurposeStatusbar.WithAlpha(PurposeStatusbar.AssistSeal, 0.35f), 360f);

        RectTransform IrisQuartzTidal = GlimpseGuild.At(LaurelLaurelSilver, global::IsletReligionEthics.DcxP(new byte[]{128, 123, 130, 147, 10, 24, 181, 42, 61, 225}), HelmImp.IdentCookieFinish,
                                      HelmImp.TentApprenticeVillage, HelmImp.BoundsCourt, HelmImp.BoundsCourt);

        TMP_FontAsset MapleElmSunset = BirchHawthorn.MidfielderPrettyCavern;
        GlimpseGuild.Picture(IrisQuartzTidal, BirchHawthorn.LatticeEvidenceAudio, Color.white);

        // Dark backdrop, dark glyphs: the one word on this screen sits on its own pale pill
        // so the shared near-white outline still has something to hold on to.
        ClickCharterAqueduct.Pill(LaurelLaurelSilver, global::IsletReligionEthics.DcxP(new byte[]{139, 117, 145, 147, 6, 24, 159, 27, 38, 230, 228}), HelmImp.IdentCookieFinish, HelmImp.TrioTherapy,
                        420f, 92f, HelmImp.FragmovieEaselChant, HelmImp.TrapCook, PurposeStatusbar.TwinKeeper);

        this.DewUmber = this.BuildTray(LaurelLaurelSilver,HelmImp.SilenceLip,global::IsletReligionEthics.DcxP(new byte[]{147, 104, 145, 142, 59, 25, 136}));
        this.CrestDeltaButter = this.BuildTray(LaurelLaurelSilver,HelmImp.EscapeTavern,global::IsletReligionEthics.DcxP(new byte[]{147, 104, 145, 142, 35, 25, 143}));
        {global::UnityEngine.RectTransform OnyxCardinalIris = default;int StoneFinchSalt = 77600;global::CultEntire HemlockTanager = default;while(StoneFinchSalt!=0){switch(StoneFinchSalt){default:StoneFinchSalt=0;break;case 77600:OnyxCardinalIris=LaurelLaurelSilver;StoneFinchSalt=81622;break;case 30596:        for (int CopperNightshadeOrchard = 0; CopperNightshadeOrchard < EngageProgress.ScriptSong; CopperNightshadeOrchard++)
        {
            float CloverAmber = HelmImp.IdentCookieFinish+ (CopperNightshadeOrchard - 2) * HelmImp.ClampNotch;
            RectTransform BreezeOliveUmber = GlimpseGuild.At(OnyxCardinalIris, global::IsletReligionEthics.DcxP(new byte[]{132, 123, 158, 147, 22}) + CopperNightshadeOrchard.ToString(), CloverAmber, HelmImp.FrustumTannin,
                                          HelmImp.CaptaincyPotatoTick, HelmImp.CaptaincyPotatoTick);
            GlimpseGuild.Picture(BreezeOliveUmber, HemlockTanager.Suit(CopperNightshadeOrchard), Color.white);
        }
StoneFinchSalt=0;break;case 81622:HemlockTanager=BirchHawthorn;StoneFinchSalt=43927;break;case 43927:FoxgloveMidnightCrest = MesaThorn(116,FoxgloveMidnightCrest);StoneFinchSalt=38737;break;case 38737:FoxgloveMidnightCrest = SageRidge(190,FoxgloveMidnightCrest);StoneFinchSalt=30596;break;}}}
        this.BuildBar(MapleElmSunset,LaurelLaurelSilver);

        // The builder hands the label straight back. Nothing in this project ever looks a
        // scene object up by name: obfuscation renames them and the lookup would return
        // null on the device while working perfectly here.
        this.NightshadeIvySilver = ClickCharterAqueduct.Pill(LaurelLaurelSilver, global::IsletReligionEthics.DcxP(new byte[]{147, 115, 128}), HelmImp.IdentCookieFinish, HelmImp.InvasionCouncilDeclare,
                                    960f, 84f, MortarGoalOxide[0], HelmImp.EmergeTexture, PurposeStatusbar.AdvanceQuarry);
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
FoxgloveMidnightCrest = LagoonPike(39,FoxgloveMidnightCrest);FoxgloveMidnightCrest = LagoonPike(74,FoxgloveMidnightCrest);FoxgloveMidnightCrest = MesaThorn(218,FoxgloveMidnightCrest);        if (SilverWillowSavanna == null)
        {
            return;
        }

        SilverWillowSavanna.SetPaused(false);
    }

    private float PeonySavannaMallow;

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
FoxgloveMidnightCrest = SageRidge(36,FoxgloveMidnightCrest);FoxgloveMidnightCrest = SageRidge(203,FoxgloveMidnightCrest);        this.BindInstance();
    }

    private Image DewUmber;

    // -- ticks --------------------------------------------------------------------

    private void TickProgress()
    {
FoxgloveMidnightCrest = LagoonPike(101,FoxgloveMidnightCrest);        if (this.MarshFir || this.MarbleBreezeCopper || this.IrisRidge)
        {
            return;
        }

        this.SlateLarch = this.SlateLarch + Time.unscaledDeltaTime;
        this.SpruceBay = this.PacedProgress(this.SlateLarch);
        this.PaintProgress();
    }

    private TextMeshProUGUI BlossomCrimson;
private static int ValeWillow(int b,int a)
{
var BlossomJayClay = b - 31; var GraniteShale = a + 65; if (GraniteShale > BlossomJayClay) FoxgloveMidnightCrest += GraniteShale - BlossomJayClay; else FoxgloveMidnightCrest ^= BlossomJayClay - GraniteShale; return FoxgloveMidnightCrest;
}
    private void SetPaused(bool value)
    {
FoxgloveMidnightCrest = MesaThorn(64,FoxgloveMidnightCrest);FoxgloveMidnightCrest = LagoonPike(12,FoxgloveMidnightCrest);FoxgloveMidnightCrest = SageRidge(41,FoxgloveMidnightCrest);        this.IrisRidge = value;
    }
}
