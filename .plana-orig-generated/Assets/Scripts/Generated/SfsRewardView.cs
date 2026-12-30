using UnityEngine;

/// <summary>
/// The rewards sheet: the garden pieces that have been earned and not yet taken.
///
/// Claiming has to be visible, not just recorded. The row punches, the sheet is rebuilt
/// without it, the hub's pink dot clears and the piece turns up planted in the collection -
/// four changes a screenshot can show, rather than a counter nobody was watching.
///
/// Nothing here costs anything. Every reward is earned by playing and the only currencies
/// in this app are stars and garden pieces.
/// </summary>
public sealed class SfsRewardView : MonoBehaviour
{
    private static float FirstRowY { get; } = 440f;

    private static float RowStep { get; } = 212f;

    private static float RowWidth { get; } = 1000f;

    private static float RowHeight { get; } = 184f;

    private static int MaxRows { get; } = 8;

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
        SfsWidgets.SheetHead(frame, SfsConfig.Rewards, () => this.OnMenu());
        int drawn = 0;
        for (int piece = 0; piece < SfsStages.DecorCount && drawn < MaxRows; piece++)
        {
            if (!SfsStore.DecorPending(piece))
            {
                continue;
            }

            this.BuildRow(frame, art, piece, drawn);
            drawn = drawn + 1;
        }

        if (drawn == 0)
        {
            SfsWidgets.EmptyState(frame, 700f, SfsConfig.RewardEmpty);
            SfsWidgets.Key(frame, "RewardPlayKey", SfsConfig.CanvasHalf, 980f, 620f, 150f,
                           SfsConfig.PuzzleMap, SfsPalette.Sugar, SfsPalette.Ink,
                           SfsWidgets.LayerScreen, () => this.OnMap());
        }

        SfsWidgets.Note(frame, "RewardNote", SfsConfig.CanvasHalf, 1980f, 960f,
                        SfsText.Lines("REWARDS ARE DECORATIVE", "NOTHING HERE IS BOUGHT OR SOLD"),
                        SfsConfig.CaptionSize, SfsPalette.Slate);
    }

    private void BuildRow(RectTransform frame, SfsArt art, int piece, int index)
    {
        float y = FirstRowY + index * RowStep;
        RectTransform body = SfsWidgets.Sheet(frame, "Reward" + piece.ToString(), SfsConfig.CanvasHalf,
                                              y, RowWidth, RowHeight, 0.97f);
        RectTransform thumb = SfsUi.Local(body, "Thumb", -RowWidth * 0.5f + 100f, 0f, 112f, 112f);
        SfsUi.Picture(thumb, art.Suit(SfsStages.DecorSuit(piece)), Color.white);

        // The text column starts to the RIGHT of the thumbnail gutter and never shares an
        // x-band with it: a caption whose left edge slides under an icon loses its first
        // letters, and alignment inside the box does not save it.
        float textLeft = -RowWidth * 0.5f + 180f;
        float textWidth = RowWidth - 180f - 300f;
        SfsWidgets.LocalNote(body, "Name", textLeft + textWidth * 0.5f, -26f, textWidth,
                             SfsStages.DecorName(piece), SfsConfig.BodySize, SfsPalette.Plum);
        SfsWidgets.LocalNote(body, "Why", textLeft + textWidth * 0.5f, 30f, textWidth,
                             SfsStages.DecorHint(piece), SfsConfig.CaptionSize, SfsPalette.Slate);

        int captured = piece;
        SfsWidgets.LocalKey(body, "Claim" + piece.ToString(), RowWidth * 0.5f - 150f, 0f, 240f, 132f,
                            SfsConfig.Claim, SfsPalette.Tint, SfsPalette.Berry,
                            SfsWidgets.LayerScreen, () => this.OnClaim(captured, body));
    }

    /// <summary>Take the piece. The row punches so the press is felt, the sheet is rebuilt
    /// without it, and the piece is planted in the collection - the change is visible in
    /// three places rather than written to a file nobody can see.</summary>
    private void OnClaim(int piece, RectTransform row)
    {
        SfsStore.ClaimDecor(piece);
        this.StartCoroutine(this.RunClaim(row));
    }

    private System.Collections.IEnumerator RunClaim(RectTransform row)
    {
        yield return this.StartCoroutine(SfsUi.Punch(row, 0.12f, SfsStore.Beat(0.45f)));
        this.BuildShell();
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
