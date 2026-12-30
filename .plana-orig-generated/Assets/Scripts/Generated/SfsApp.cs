using UnityEngine;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen panel
/// under the canvas and a transition is SetActive - no index-based or name-based scene
/// switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the brand card ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive one panel - which stage is being
/// played, which attempt it is, whether the run is today's challenge - because a result
/// card has to be correct on the very first frame anyone sees of it, which means it has to
/// be filled before it is shown.
/// </summary>
public sealed class SfsApp : MonoBehaviour
{
    [SerializeField] private GameObject _splashPanel;

    [SerializeField] private GameObject _menuPanel;

    [SerializeField] private GameObject _gamePanel;

    [SerializeField] private GameObject _mapPanel;

    [SerializeField] private GameObject _recipePanel;

    [SerializeField] private GameObject _gardenPanel;

    [SerializeField] private GameObject _dailyPanel;

    [SerializeField] private GameObject _rewardPanel;

    [SerializeField] private GameObject _optionsPanel;

    [SerializeField] private GameObject _rulesPanel;

    public static SfsApp Instance { get; private set; }

    /// <summary>The stage the next run will be drawn for.</summary>
    public int Stage { get; private set; } = 1;

    /// <summary>The attempt that stage is drawn from. Two goes at one stage are two
    /// different trays because this changes between them.</summary>
    public int Attempt { get; private set; }

    /// <summary>The seed the live tray came out of. Logged once per draw so a report that
    /// a tray was unfair is reproducible from one number.</summary>
    public int Seed { get; private set; }

    /// <summary>Whether the live run is today's challenge rather than a stage of the map.
    /// A challenge has its own move budget, its own tray and one attempt a day.</summary>
    public bool DailyRun { get; private set; }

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
        this.Prepare();
        this.OpenSplash();
    }

    private void Update()
    {
        this.TickBackKey();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    private void Prepare()
    {
        SfsStore.EnsureReady();
        this.Stage = SfsStore.NextStage();
    }

    /// <summary>Note the seed a tray was drawn from, and whether the generator had to fall
    /// back. Under the logging build it is printed once per draw and nowhere else.</summary>
    public void NoteDraw(int stage, int attempt, int seed, bool fallback)
    {
        this.Stage = stage;
        this.Attempt = attempt;
        this.Seed = seed;
        this.LogDraw(fallback);
    }

    private void LogDraw(bool fallback)
    {
        {
#if B_LOGS
            {
                Debug.Log("[tray] stage=" + this.Stage.ToString()
                          + " attempt=" + this.Attempt.ToString()
                          + " seed=" + this.Seed.ToString()
                          + " fallback=" + fallback.ToString()
                          + " daily=" + this.DailyRun.ToString());
            }
#endif
        }
    }

    /// <summary>A fresh attempt at the SAME stage: a different tray at the same difficulty,
    /// which is what PLAY AGAIN has to mean.</summary>
    public void NextAttempt()
    {
        this.Attempt = this.Attempt + 1;
    }

    public void SelectStage(int stage)
    {
        this.Stage = SfsStages.Clamp(stage);
    }

    // -- screens --------------------------------------------------------------

    public void OpenSplash()
    {
        this.SetPanel(this._splashPanel);
    }

    public void OpenMenu()
    {
        this.SetPanel(this._menuPanel);
    }

    public void OpenMap()
    {
        this.SetPanel(this._mapPanel);
    }

    public void OpenRecipes()
    {
        this.SetPanel(this._recipePanel);
    }

    public void OpenGarden()
    {
        this.SetPanel(this._gardenPanel);
    }

    public void OpenDaily()
    {
        this.SetPanel(this._dailyPanel);
    }

    public void OpenRewards()
    {
        this.SetPanel(this._rewardPanel);
    }

    public void OpenOptions()
    {
        this.SetPanel(this._optionsPanel);
    }

    public void OpenRules()
    {
        this.SetPanel(this._rulesPanel);
    }

    /// <summary>
    /// Open a stage of the map. The panel is switched OFF first even when it is already the
    /// open one, because SetActive(true) on an active object raises no OnEnable - and
    /// without that, PLAY AGAIN, the one key every losing player reaches, would be dead.
    /// </summary>
    public void OpenGame(int stage)
    {
        this.DailyRun = false;
        this.SelectStage(stage);
        this.SetPanel(null);
        this.SetPanel(this._gamePanel);
    }

    /// <summary>Open today's challenge: the same tray machinery on a date-seeded draw with
    /// its own budget, played once a day.</summary>
    public void OpenDailyRun()
    {
        this.DailyRun = true;
        this.Attempt = SfsStore.Today() % 977;
        this.SetPanel(null);
        this.SetPanel(this._gamePanel);
    }

    private void SetPanel(GameObject target)
    {
        this.Toggle(this._splashPanel, target);
        this.Toggle(this._menuPanel, target);
        this.Toggle(this._gamePanel, target);
        this.Toggle(this._mapPanel, target);
        this.Toggle(this._recipePanel, target);
        this.Toggle(this._gardenPanel, target);
        this.Toggle(this._dailyPanel, target);
        this.Toggle(this._rewardPanel, target);
        this.Toggle(this._optionsPanel, target);
        this.Toggle(this._rulesPanel, target);
    }

    private void Toggle(GameObject panel, GameObject target)
    {
        if (panel == null)
        {
            return;
        }

        bool wanted = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != wanted)
        {
            panel.SetActive(wanted);
        }
    }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hub; Back on the hub leaves the app to the system,
    /// and the brand card never answers at all - start-up belongs to the template.</summary>
    private void TickBackKey()
    {
        if (!this.BackPressed())
        {
            return;
        }

        this.HandleBack();
    }

    private bool BackPressed()
    {
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        return keyboard.escapeKey.wasPressedThisFrame;
    }

    private void HandleBack()
    {
        if (this._splashPanel != null && this._splashPanel.activeSelf)
        {
            return;
        }

        if (this._menuPanel != null && this._menuPanel.activeSelf)
        {
            return;
        }

        this.OpenMenu();
    }
}
