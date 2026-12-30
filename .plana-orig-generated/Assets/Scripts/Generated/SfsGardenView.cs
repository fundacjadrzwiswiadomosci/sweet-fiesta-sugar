using UnityEngine;

/// <summary>
/// The collection: the twelve decorative pieces the garden can be dressed with, and a strip
/// along the top showing the ones already planted.
///
/// Nothing here is bought and nothing here is spent. A piece is EARNED by clearing stages,
/// discovering recipes or winning daily challenges, and then CLAIMED on the rewards sheet -
/// which is why a piece can be earned and still missing from this page, and why the strip
/// says so rather than leaving a gap.
/// </summary>
public sealed class SfsGardenView : MonoBehaviour
{
    private static float StripY { get; } = 470f;

    private static float StripWidth { get; } = 1020f;

    private static float StripHeight { get; } = 300f;

    private static float FirstRowY { get; } = 790f;

    private static float RowStep { get; } = 330f;

    private static float ColStep { get; } = 350f;

    private static float CardWidth { get; } = 320f;

    private static float CardHeight { get; } = 290f;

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
        SfsWidgets.SheetHead(frame, SfsConfig.Collection, () => this.OnMenu());
        this.BuildStrip(frame, art);
        for (int piece = 0; piece < SfsStages.DecorCount; piece++)
        {
            this.BuildCard(frame, art, piece);
        }

        SfsWidgets.TabRail(frame, 2, () => this.OnMap(), () => this.OnRecipes(),
                           () => this.OnGarden(), () => this.OnRules());
    }

    /// <summary>The garden itself: the claimed pieces laid out along a terrace. With
    /// nothing planted it says so, in its own words, instead of showing a blank band.</summary>
    private void BuildStrip(RectTransform frame, SfsArt art)
    {
        RectTransform body = SfsWidgets.Sheet(frame, "Terrace", SfsConfig.CanvasHalf, StripY,
                                              StripWidth, StripHeight, 0.95f);
        int claimed = SfsStore.ClaimedCount();
        if (claimed <= 0)
        {
            SfsWidgets.LocalNote(body, "StripEmpty", 0f, 0f, StripWidth - 90f,
                                 SfsConfig.GardenEmpty, SfsConfig.BodySize, SfsPalette.Slate);
            return;
        }

        SfsWidgets.LocalNote(body, "StripCount", 0f, -StripHeight * 0.5f + 48f, StripWidth - 90f,
                             SfsText.OutOf(claimed, SfsStages.DecorCount) + " PIECES PLANTED",
                             SfsConfig.BodySize, SfsPalette.Leaf);
        int drawn = 0;
        for (int piece = 0; piece < SfsStages.DecorCount && drawn < 6; piece++)
        {
            if (!SfsStore.DecorClaimed(piece))
            {
                continue;
            }

            float x = (drawn - 2.5f) * 150f;
            RectTransform cell = SfsUi.Local(body, "Planted" + piece.ToString(), x, 48f, 112f, 112f);
            SfsUi.Picture(cell, art.Suit(SfsStages.DecorSuit(piece)), Color.white);
            drawn = drawn + 1;
        }
    }

    private void BuildCard(RectTransform frame, SfsArt art, int piece)
    {
        int row = piece / 3;
        int col = piece % 3;
        float x = SfsConfig.CanvasHalf + (col - 1) * ColStep;
        float y = FirstRowY + row * RowStep;
        bool owned = SfsStore.DecorClaimed(piece);
        bool pending = SfsStore.DecorPending(piece);
        RectTransform body = SfsWidgets.Sheet(frame, "Decor" + piece.ToString(), x, y,
                                              CardWidth, CardHeight, 0.96f);
        Color tint = Color.white;
        if (!owned)
        {
            tint = SfsPalette.Locked;
        }

        RectTransform thumb = SfsUi.Local(body, "Thumb", 0f, -42f, 118f, 118f);
        SfsUi.Picture(thumb, art.Suit(SfsStages.DecorSuit(piece)), tint);
        SfsWidgets.LocalNote(body, "Name", 0f, 48f, CardWidth - 36f, SfsStages.DecorName(piece),
                             SfsConfig.CaptionSize, this.NameInk(owned));
        SfsWidgets.LocalNote(body, "State", 0f, CardHeight * 0.5f - 44f, CardWidth - 36f,
                             this.StateWord(piece, owned, pending), SfsConfig.CaptionSize,
                             this.StateInk(owned, pending));
    }

    private Color NameInk(bool owned)
    {
        if (owned)
        {
            return SfsPalette.Plum;
        }

        return SfsPalette.Slate;
    }

    /// <summary>Planted, waiting on the rewards sheet, or still to be earned - and in the
    /// last case the condition itself, so a locked card says what to do about it.</summary>
    private string StateWord(int piece, bool owned, bool pending)
    {
        if (owned)
        {
            return "PLANTED";
        }

        if (pending)
        {
            return "READY TO CLAIM";
        }

        return SfsStages.DecorHint(piece);
    }

    private Color StateInk(bool owned, bool pending)
    {
        if (owned)
        {
            return SfsPalette.Leaf;
        }

        if (pending)
        {
            return SfsPalette.Berry;
        }

        return SfsPalette.Slate;
    }

    private void OnMenu()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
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
