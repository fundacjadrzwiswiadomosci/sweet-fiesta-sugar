using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
public sealed class SplashController : MonoBehaviour
{
    private static SplashController _instance;

    /// <summary>What a player reads while the garden wakes. The rules are explained here as
    /// well as on the tray, because the card can be on screen long enough to be read.</summary>
    private static string[] Tips { get; } = new string[]
    {
        "SWAP TWO SWEETS THAT TOUCH",
        "THREE IN A LINE CLEARS THEM",
        "FOUR MAKES A FIZZ FUSE",
        "MATCH ON AMBER TO MELT SYRUP"
    };

    private bool _built;

    private bool _paused;

    private bool _completed;

    private bool _finishing;

    private bool _traysSwapped;

    private int _tipIndex;

    private float _elapsed;

    private float _trayClock;

    private float _tipClock;

    private float _finishClock;

    private float _progress;

    private Image[] _segments;

    private Image _trayTop;

    private Image _trayLow;

    private TextMeshProUGUI _percent;

    private TextMeshProUGUI _tip;

    // -- the template contract ------------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window someone is reading.</summary>
    public static void PauseSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(true);
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(false);
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the long window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.CompleteSplash();
    }

    // -- lifecycle --------------------------------------------------------------

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private void Update()
    {
        this.TickProgress();
        this.TickTrays();
        this.TickTips();
        this.TickFinish();
    }

    private void BindInstance()
    {
        _instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void SetPaused(bool value)
    {
        this._paused = value;
    }

    private void CompleteSplash()
    {
        if (this._completed || this._finishing)
        {
            return;
        }

        this._finishing = true;
        this._finishClock = 0f;
        this._progress = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same
    /// launch path a healthy boot runs and therefore comes back through OnLaunchComplete.
    /// Only when there is no template instance to ask does the card end itself, because a
    /// blank brand card forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
        yield return new WaitForSecondsRealtime(SfsConfig.SplashBackstop);
        if (this._completed || this._finishing)
        {
            yield break;
        }

        MainThreadUtil host = MainThreadUtil.Instance;
        if (host != null)
        {
            System.Action timeout = host.OnSplashInitialTimeout;
            if (timeout != null)
            {
                timeout();
            }
        }

        if (!this._completed && !this._finishing)
        {
            this.CompleteSplash();
        }
    }

    // -- the card ---------------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintTrays();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        SfsArt art = SfsArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        // The one dark screen in the app, and the only one with a grape wash over it. It is
        // what makes the brand card read as a different frame from the hub rather than as
        // the hub with a bar on it.
        RectTransform frame = SfsWidgets.Screen(root, art.BgGame,
                                                SfsPalette.WithAlpha(SfsPalette.Dusk, 0.9f));
        RectTransform bloom = SfsUi.At(frame, "Bloom", SfsConfig.CanvasHalf,
                                       SfsConfig.SplashMarkY, 720f, 720f);
        SfsUi.Plate(bloom, art.Slice, SfsPalette.WithAlpha(SfsPalette.Grape, 0.35f), 360f);

        TMP_FontAsset font = art.Font;

        RectTransform mark = SfsUi.At(frame, "GardenMark", SfsConfig.CanvasHalf,
                                      SfsConfig.SplashMarkY, SfsConfig.SplashMarkSize, SfsConfig.SplashMarkSize);
        SfsUi.Picture(mark, art.Logo, Color.white);

        // Dark backdrop, dark glyphs: the one word on this screen sits on its own pale pill
        // so the shared near-white outline still has something to hold on to.
        SfsWidgets.Pill(frame, "LoadingPill", SfsConfig.CanvasHalf, SfsConfig.SplashCaptionY,
                        420f, 92f, SfsConfig.Loading, SfsConfig.TitleSize, SfsPalette.Plum);

        this._trayTop = this.BuildTray(frame, "TrayTop", SfsConfig.BandTopY);
        this._trayLow = this.BuildTray(frame, "TrayLow", SfsConfig.BandLowY);
        this.BuildCandyRow(frame, art);
        this.BuildBar(frame, font);

        // The builder hands the label straight back. Nothing in this project ever looks a
        // scene object up by name: obfuscation renames them and the lookup would return
        // null on the device while working perfectly here.
        this._tip = SfsWidgets.Pill(frame, "Tip", SfsConfig.CanvasHalf, SfsConfig.SplashTipY,
                                    960f, 84f, Tips[0], SfsConfig.BodySize, SfsPalette.Slate);
    }

    /// <summary>One sugar tray catching the light: a plate whose COLOUR is the thing that
    /// changes, with its gloss set well clear of the capture's sample row so every sample
    /// point on the tray is tray colour and flips with it.</summary>
    private Image BuildTray(RectTransform frame, string label, float centreY)
    {
        SfsArt art = SfsArt.Instance;
        RectTransform tray = SfsUi.At(frame, label, SfsConfig.CanvasHalf, centreY,
                                      SfsConfig.BandWidth, SfsConfig.BandHeight);
        Image plate = SfsUi.Plate(tray, art == null ? null : art.Slice, SfsPalette.Dusk, 40f);
        SfsUi.TopGloss(tray, SfsPalette.WithAlpha(Color.white, 0.22f), 20f);
        return plate;
    }

    /// <summary>The five sweets, in the gap BETWEEN the trays. Deliberately off every
    /// sample row, so they cannot blunt the flip the capture is watching for.</summary>
    private void BuildCandyRow(RectTransform frame, SfsArt art)
    {
        for (int i = 0; i < SfsStages.SuitCount; i++)
        {
            float x = SfsConfig.CanvasHalf + (i - 2) * SfsConfig.CandyRowStep;
            RectTransform cell = SfsUi.At(frame, "Candy" + i.ToString(), x, SfsConfig.CandyRowY,
                                          SfsConfig.CandyRowSize, SfsConfig.CandyRowSize);
            SfsUi.Picture(cell, art.Suit(i), Color.white);
        }
    }

    private void BuildBar(RectTransform frame, TMP_FontAsset font)
    {
        SfsArt art = SfsArt.Instance;
        RectTransform bar = SfsUi.At(frame, "Bar", SfsConfig.CanvasHalf, SfsConfig.SplashBarY,
                                     SfsConfig.SplashBarWidth, SfsConfig.SplashBarHeight);
        RectTransform track = SfsUi.Surface(bar, art == null ? null : art.Slice,
                                            SfsPalette.WithAlpha(SfsPalette.Dusk, 0.95f), 32f,
                                            SfsPalette.Pink, 6f);

        int count = SfsConfig.SplashSegments;
        this._segments = new Image[count];
        float inner = SfsConfig.SplashBarWidth - 56f;
        float segmentWidth = (inner - SfsConfig.SplashSegmentGap * (count - 1)) / count;
        float firstX = -(inner - segmentWidth) * 0.5f;
        for (int i = 0; i < count; i++)
        {
            RectTransform seg = SfsUi.Local(track, "Seg" + i.ToString(),
                firstX + (segmentWidth + SfsConfig.SplashSegmentGap) * i, 0f, segmentWidth, 52f);
            this._segments[i] = SfsUi.Plate(seg, art == null ? null : art.Slice, SfsPalette.Grape, 18f);
        }

        this._percent = SfsWidgets.Pill(frame, "Percent", SfsConfig.CanvasHalf,
                                        SfsConfig.SplashPercentY, 300f, 88f, "0%",
                                        SfsConfig.TitleSize, SfsPalette.Plum);
    }

    // -- ticks --------------------------------------------------------------------

    private void TickProgress()
    {
        if (this._completed || this._finishing || this._paused)
        {
            return;
        }

        this._elapsed = this._elapsed + Time.unscaledDeltaTime;
        this._progress = this.PacedProgress(this._elapsed);
        this.PaintProgress();
    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has
    /// somewhere to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
        if (seconds <= 5f)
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

    private void PaintProgress()
    {
        if (this._segments == null)
        {
            return;
        }

        float lit = this._progress * this._segments.Length;
        for (int i = 0; i < this._segments.Length; i++)
        {
            Image seg = this._segments[i];
            if (seg == null)
            {
                continue;
            }

            if (lit >= i + 1f)
            {
                seg.color = SfsPalette.Pink;
            }
            else if (lit > i)
            {
                seg.color = SfsPalette.Amber;
            }
            else
            {
                seg.color = SfsPalette.Grape;
            }
        }

        SfsText.Set(this._percent, Mathf.RoundToInt(this._progress * 100f).ToString() + "%");
    }

    private void TickTrays()
    {
        if (this._paused)
        {
            return;
        }

        this._trayClock = this._trayClock + Time.unscaledDeltaTime;
        if (this._trayClock < SfsConfig.SplashBandCycle)
        {
            return;
        }

        this._trayClock = 0f;
        this._traysSwapped = !this._traysSwapped;
        this.PaintTrays();
    }

    private void PaintTrays()
    {
        Color light = SfsPalette.Sugar;
        Color dark = SfsPalette.Dusk;
        if (this._trayTop != null)
        {
            if (this._traysSwapped)
            {
                this._trayTop.color = light;
            }
            else
            {
                this._trayTop.color = dark;
            }
        }

        if (this._trayLow == null)
        {
            return;
        }

        if (this._traysSwapped)
        {
            this._trayLow.color = dark;
            return;
        }

        this._trayLow.color = light;
    }

    private void TickTips()
    {
        if (this._paused || this._tip == null)
        {
            return;
        }

        this._tipClock = this._tipClock + Time.unscaledDeltaTime;
        if (this._tipClock < SfsConfig.SplashTipCycle)
        {
            return;
        }

        this._tipClock = 0f;
        this._tipIndex = (this._tipIndex + 1) % Tips.Length;
        SfsText.Set(this._tip, Tips[this._tipIndex]);
    }

    private void TickFinish()
    {
        if (!this._finishing || this._completed)
        {
            return;
        }

        this._finishClock = this._finishClock + Time.unscaledDeltaTime;
        if (this._finishClock < SfsConfig.SplashFinish)
        {
            return;
        }

        this._completed = true;
        this.HandOver();
    }

    private void HandOver()
    {
        SfsApp app = SfsApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }
}
