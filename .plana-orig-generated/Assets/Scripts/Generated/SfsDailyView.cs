using UnityEngine;

/// <summary>
/// The daily challenge: one tray a day, drawn from the calendar date rather than from an
/// attempt counter, so every garden in the world gets the same tray today and a different
/// one tomorrow.
///
/// It is a short, fixed-budget run, and the attempt is spent whether it is won or lost -
/// which is what makes it a challenge rather than a grind. A win raises the challenge
/// count, and that count is what earns the last two garden pieces, so the card promises a
/// garden piece and nothing else: a card that offered stars it cannot grant would be worse
/// than a card that offered nothing.
///
/// Once the day's attempt is gone the card says so and the key becomes a way on to the map,
/// so the screen is never a dead end.
/// </summary>
public sealed class SfsDailyView : MonoBehaviour
{
    private static float CardY { get; } = 820f;

    private static float CardWidth { get; } = 980f;

    private static float CardHeight { get; } = 760f;

    private static float KeyY { get; } = 1420f;

    private static float DailyMoves { get; } = 20f;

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
        if (router != null)
        {
            router.UnregisterUnder(this.transform);
        }
    }

    private void PlayEntry()
    {
        this.StartCoroutine(SfsUi.SlideIn(this.transform as RectTransform,
                                          SfsUi.Group(this.gameObject), 36f, SfsConfig.FadeSeconds));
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
                                                SfsPalette.WithAlpha(SfsPalette.Cream, 0.44f));
        SfsWidgets.SheetHead(frame, SfsConfig.Daily, () => this.OnMenu());
        this.BuildCard(frame, art);
        this.BuildAction(frame);
        SfsWidgets.Note(frame, "DailyWins", SfsConfig.CanvasHalf, 1620f, 960f,
                        "CHALLENGES WON " + SfsStore.DailyWins.ToString(),
                        SfsConfig.BodySize, SfsPalette.Slate);
        SfsWidgets.Note(frame, "DailyFair", SfsConfig.CanvasHalf, 1740f, 960f,
                        SfsText.Lines("ONE ATTEMPT A DAY", "NOTHING TO BUY, NOTHING TO WAGER"),
                        SfsConfig.CaptionSize, SfsPalette.Slate);
    }

    private void BuildCard(RectTransform frame, SfsArt art)
    {
        int stage = this.TodayStage();
        RectTransform body = SfsWidgets.Sheet(frame, "DailyCard", SfsConfig.CanvasHalf, CardY,
                                              CardWidth, CardHeight, 0.97f);
        SfsWidgets.LocalNote(body, "Date", 0f, -CardHeight * 0.5f + 64f, CardWidth - 70f,
                             "TODAY ONLY", SfsConfig.HeadSize, SfsPalette.Berry);
        SfsWidgets.LocalNote(body, "Goal", 0f, -CardHeight * 0.5f + 160f, CardWidth - 70f,
                             SfsStages.GoalLine(stage), SfsConfig.BodySize, SfsPalette.Plum);
        for (int slot = 0; slot < 3; slot++)
        {
            int suit = (stage + slot) % SfsStages.SuitCount;
            RectTransform cell = SfsUi.Local(body, "Thumb" + slot.ToString(), (slot - 1) * 150f, -22f, 124f, 124f);
            SfsUi.Picture(cell, art.Suit(suit), Color.white);
        }

        SfsWidgets.LocalChip(body, "MovesChip", -200f, 150f, 300f, 150f,
                             Mathf.RoundToInt(DailyMoves).ToString(), SfsConfig.Moves, SfsPalette.Ink);
        SfsWidgets.LocalChip(body, "RewardChip", 200f, 150f, 300f, 150f,
                             "1", "GARDEN PIECE", SfsPalette.GrapeText);
        SfsWidgets.LocalNote(body, "Stage", 0f, CardHeight * 0.5f - 52f, CardWidth - 70f,
                             SfsStages.StageLabel(stage) + SfsConfig.Sep + "DAILY TRAY",
                             SfsConfig.CaptionSize, SfsPalette.Slate);
    }

    private void BuildAction(RectTransform frame)
    {
        if (SfsStore.DailySpent())
        {
            RectTransform done = SfsWidgets.DeadKey(frame, "DailyDone", SfsConfig.CanvasHalf, KeyY,
                                                    800f, 160f, "");
            SfsWidgets.LocalNote(done, "DoneWords", 0f, 0f, 740f, SfsConfig.DailyDone,
                                 SfsConfig.BodySize, SfsPalette.Slate);
            SfsWidgets.Key(frame, "DailyMapKey", SfsConfig.CanvasHalf, KeyY + 200f, 620f, 150f,
                           SfsConfig.PuzzleMap, SfsPalette.Sugar, SfsPalette.Ink,
                           SfsWidgets.LayerScreen, () => this.OnMap());
            return;
        }

        SfsWidgets.Slab(frame, "DailyStartKey", SfsConfig.CanvasHalf, KeyY, 820f, 190f,
                        SfsConfig.StartChallenge, "", SfsPalette.Pink,
                        SfsWidgets.LayerScreen, () => this.OnStart());
    }

    /// <summary>Today's tray borrows one of the twelve recipes, picked by the date, so the
    /// challenge is a real stage rather than a nameless board.</summary>
    private int TodayStage()
    {
        return (SfsStore.Today() % SfsStages.Count) + 1;
    }

    private void OnStart()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenDailyRun();
        }
    }

    private void OnMap()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenMap();
        }
    }

    private void OnMenu()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
    }
}
