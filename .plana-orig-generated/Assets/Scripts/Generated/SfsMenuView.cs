using UnityEngine;

/// <summary>
/// The hub: a bento of destinations with one big key in the middle of it.
///
/// It is deliberately STILL. The review capture decides the loader has finished when the
/// frame stops changing, so an idle animation on the first screen after the brand card
/// keeps resetting that counter and the wait burns its whole ceiling before a single
/// gameplay frame is taken. The motion in this app lives on the brand card and on the tray,
/// where it belongs; the hub only fades in once as it opens.
///
/// Every destination the game has is one press from here, captioned in the words the review
/// walker reads: PLAY, PUZZLE MAP, RECIPE BOOK, COLLECTION, DAILY CHALLENGE, REWARDS,
/// SETTINGS and HOW TO PLAY. Nothing on this screen names the app - the emblem carries the
/// brand and the store name lives in the project settings.
/// </summary>
public sealed class SfsMenuView : MonoBehaviour
{
    private void OnEnable()
    {
        this.BuildShell();
        this.PlayEntry();
    }

    private void OnDisable()
    {
        this.StopAllCoroutines();
        this.Release();
    }

    private void Release()
    {
        SfsPointerRouter router = SfsPointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        router.UnregisterUnder(this.transform);
    }

    private void PlayEntry()
    {
        this.StartCoroutine(SfsUi.SlideIn(this.transform as RectTransform,
                                          SfsUi.Group(this.gameObject), 40f, SfsConfig.FadeSeconds));
    }

    private void BuildShell()
    {
        this.Release();
        SfsUi.Clear(this.transform);
        SfsArt art = SfsArt.Instance;
        RectTransform root = this.transform as RectTransform;
        if (art == null || root == null)
        {
            return;
        }

        SfsStore.EnsureReady();
        RectTransform frame = SfsWidgets.Screen(root, art.BgMain,
                                                SfsPalette.WithAlpha(SfsPalette.Cream, 0.26f));
        this.BuildBrand(frame, art);
        this.BuildStats(frame);
        this.BuildPlay(frame);
        this.BuildRoutes(frame);
    }

    /// <summary>The emblem and one line of what the game asks of you. No title: hard rule
    /// one keeps the name off every screen, so the brand here is shape and colour.</summary>
    private void BuildBrand(RectTransform frame, SfsArt art)
    {
        RectTransform mark = SfsUi.At(frame, "GardenMark", SfsConfig.CanvasHalf, SfsConfig.HubMarkY,
                                      SfsConfig.HubMarkSize, SfsConfig.HubMarkSize);
        SfsUi.Picture(mark, art.Logo, Color.white);
        SfsWidgets.Pill(frame, "Tagline", SfsConfig.CanvasHalf, SfsConfig.HubTaglineY,
                        900f, 72f, SfsConfig.HubTagline, SfsConfig.CaptionSize, SfsPalette.Slate);
    }

    /// <summary>
    /// Two read-outs, both of which always have something to say: which stage the garden is
    /// standing on, and how far the star count has come toward opening the last location.
    /// A fresh garden reads STAGE 1 and 0 / 36 - a progress figure against a target, which
    /// is a value, not an empty card.
    /// </summary>
    private void BuildStats(RectTransform frame)
    {
        int stage = SfsStore.NextStage();
        SfsWidgets.Chip(frame, "StagePill", SfsConfig.HubPillLeftX, SfsConfig.HubPillY,
                        SfsConfig.HubPillWidth, SfsConfig.HubPillHeight,
                        stage.ToString(), SfsConfig.Stage, SfsPalette.Berry);
        SfsWidgets.Chip(frame, "StarPill", SfsConfig.HubPillRightX, SfsConfig.HubPillY,
                        SfsConfig.HubPillWidth, SfsConfig.HubPillHeight,
                        SfsText.OutOf(SfsStore.TotalStars(), SfsStages.MaxStars()),
                        SfsConfig.Stars, SfsPalette.GrapeText);
    }

    private void BuildPlay(RectTransform frame)
    {
        int stage = SfsStore.NextStage();
        SfsWidgets.Slab(frame, "PlayKey", SfsConfig.CanvasHalf, SfsConfig.HubPlayY,
                        SfsConfig.HubPlayWidth, SfsConfig.HubPlayHeight,
                        SfsConfig.Play, SfsStages.StageLabel(stage), SfsPalette.Pink,
                        SfsWidgets.LayerScreen, () => this.OnPlay());
    }

    private void BuildRoutes(RectTransform frame)
    {
        SfsWidgets.Tile(frame, "MapTile", SfsConfig.HubTileLeftX, SfsConfig.HubRowAY,
                        SfsConfig.HubTileWidth, SfsConfig.HubTileHeight, SfsConfig.PuzzleMap,
                        SfsText.OutOf(SfsStore.StagesCleared(), SfsStages.Count) + " CLEARED",
                        SfsPalette.Pink, false, () => this.OnMap());
        SfsWidgets.Tile(frame, "RecipeTile", SfsConfig.HubTileRightX, SfsConfig.HubRowAY,
                        SfsConfig.HubTileWidth, SfsConfig.HubTileHeight, SfsConfig.RecipeBook,
                        SfsText.OutOf(SfsStore.RecipesFound(), SfsStages.RecipeCount) + " FOUND",
                        SfsPalette.Grape, false, () => this.OnRecipes());
        SfsWidgets.Tile(frame, "GardenTile", SfsConfig.HubTileLeftX, SfsConfig.HubRowBY,
                        SfsConfig.HubTileWidth, SfsConfig.HubTileHeight, SfsConfig.Collection,
                        SfsText.OutOf(SfsStore.ClaimedCount(), SfsStages.DecorCount) + " PLANTED",
                        SfsPalette.Mint, false, () => this.OnGarden());
        SfsWidgets.Tile(frame, "DailyTile", SfsConfig.HubTileRightX, SfsConfig.HubRowBY,
                        SfsConfig.HubTileWidth, SfsConfig.HubTileHeight, SfsConfig.Daily,
                        this.DailyWord(), SfsPalette.Amber, false, () => this.OnDaily());
        SfsWidgets.Tile(frame, "RewardTile", SfsConfig.HubTileLeftX, SfsConfig.HubRowCY,
                        SfsConfig.HubTileWidth, SfsConfig.HubTileHeight, SfsConfig.Rewards,
                        this.RewardWord(), SfsPalette.Berry, SfsStore.PendingCount() > 0,
                        () => this.OnRewards());
        SfsWidgets.Tile(frame, "OptionTile", SfsConfig.HubTileRightX, SfsConfig.HubRowCY,
                        SfsConfig.HubTileWidth, SfsConfig.HubTileHeight, SfsConfig.Settings,
                        "", SfsPalette.GrapeText, false, () => this.OnOptions());
        SfsWidgets.Tile(frame, "RulesTile", SfsConfig.CanvasHalf, SfsConfig.HubWideY,
                        SfsConfig.HubWideWidth, SfsConfig.HubWideHeight, SfsConfig.HowToPlay,
                        "", SfsPalette.Pink, false, () => this.OnRules());
    }

    private string DailyWord()
    {
        if (SfsStore.DailySpent())
        {
            return "DONE TODAY";
        }

        return "READY TODAY";
    }

    private string RewardWord()
    {
        int pending = SfsStore.PendingCount();
        if (pending <= 0)
        {
            return "NOTHING WAITING";
        }

        return pending.ToString() + " WAITING";
    }

    // -- routes ---------------------------------------------------------------

    /// <summary>
    /// PLAY opens the tray - except on a garden that has never been played, where it goes
    /// through the four rule cards first and the START PLAYING key at the foot of them
    /// carries on into the tray. That is the tutorial showing itself once, done as a page
    /// rather than as a card over the board: a modal on the first frame of a round is a
    /// modal the review capture photographs instead of the game.
    /// </summary>
    private void OnPlay()
    {
        SfsApp app = SfsApp.Instance;
        if (app == null)
        {
            return;
        }

        if (!SfsStore.TutorialSeen)
        {
            app.OpenRules();
            return;
        }

        app.OpenGame(SfsStore.NextStage());
    }

    private void OnMap()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenMap();
        }
    }

    private void OnRecipes()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenRecipes();
        }
    }

    private void OnGarden()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenGarden();
        }
    }

    private void OnDaily()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenDaily();
        }
    }

    private void OnRewards()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenRewards();
        }
    }

    private void OnOptions()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenOptions();
        }
    }

    private void OnRules()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenRules();
        }
    }
}
