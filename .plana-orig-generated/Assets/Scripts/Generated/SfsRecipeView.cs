using UnityEngine;

/// <summary>
/// The recipe book: eight cards, unlocked by how many of each sweet the garden has ever
/// collected rather than by clearing a particular stage, so every finished tray moves at
/// least one of them along.
///
/// A card nobody has unlocked still has something to say - what it wants and how close the
/// tally is - so the page is never a wall of blanks, and the summary line at the top says
/// in words what the grid says in pictures.
/// </summary>
public sealed class SfsRecipeView : MonoBehaviour
{
    private static float SummaryY { get; } = 430f;

    private static float FirstRowY { get; } = 640f;

    private static float RowStep { get; } = 340f;

    private static float CardWidth { get; } = 490f;

    private static float CardHeight { get; } = 300f;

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
        SfsWidgets.SheetHead(frame, SfsConfig.RecipeBook, () => this.OnMenu());
        this.BuildSummary(frame);
        for (int recipe = 0; recipe < SfsStages.RecipeCount; recipe++)
        {
            this.BuildCard(frame, art, recipe);
        }

        SfsWidgets.TabRail(frame, 1, () => this.OnMap(), () => this.OnRecipes(),
                           () => this.OnGarden(), () => this.OnRules());
    }

    /// <summary>One line that carries the empty state as well as the count, so a book with
    /// nothing in it still explains itself.</summary>
    private void BuildSummary(RectTransform frame)
    {
        int found = SfsStore.RecipesFound();
        string line = SfsText.OutOf(found, SfsStages.RecipeCount) + " RECIPES DISCOVERED";
        Color ink = SfsPalette.Berry;
        if (found == 0)
        {
            line = SfsConfig.RecipeEmpty;
            ink = SfsPalette.Slate;
        }

        SfsWidgets.Pill(frame, "RecipeSummary", SfsConfig.CanvasHalf, SummaryY, 960f, 130f,
                        line, SfsConfig.BodySize, ink);
    }

    private void BuildCard(RectTransform frame, SfsArt art, int recipe)
    {
        int row = recipe / 2;
        int col = recipe % 2;
        float x = SfsConfig.HubTileLeftX;
        if (col == 1)
        {
            x = SfsConfig.HubTileRightX;
        }

        float y = FirstRowY + row * RowStep;
        bool found = SfsStore.RecipeFound(recipe);
        RectTransform body = SfsWidgets.Sheet(frame, "Recipe" + recipe.ToString(), x, y,
                                              CardWidth, CardHeight, 0.97f);
        if (found)
        {
            this.DressFound(body, art, recipe);
            return;
        }

        this.DressLocked(body, recipe);
    }

    private void DressFound(RectTransform body, SfsArt art, int recipe)
    {
        SfsWidgets.LocalNote(body, "Name", 0f, -CardHeight * 0.5f + 62f, CardWidth - 50f,
                             SfsStages.RecipeName(recipe), SfsConfig.BodySize, SfsPalette.Plum);
        for (int slot = 0; slot < 3; slot++)
        {
            RectTransform cell = SfsUi.Local(body, "Thumb" + slot.ToString(), (slot - 1) * 128f, 10f, 104f, 104f);
            SfsUi.Picture(cell, art.Suit(SfsStages.RecipeSuit(recipe, slot)), Color.white);
        }

        SfsWidgets.LocalNote(body, "Tag", 0f, CardHeight * 0.5f - 52f, CardWidth - 50f,
                             "DISCOVERED", SfsConfig.CaptionSize, SfsPalette.Leaf);
    }

    private void DressLocked(RectTransform body, int recipe)
    {
        SfsWidgets.LocalNote(body, "Name", 0f, -CardHeight * 0.5f + 66f, CardWidth - 50f,
                             SfsConfig.NotDiscovered, SfsConfig.BodySize, SfsPalette.Slate);
        SfsWidgets.LocalNote(body, "Hint", 0f, -6f, CardWidth - 50f,
                             SfsStages.RecipeHint(recipe), SfsConfig.CaptionSize, SfsPalette.Ink);
        int have = SfsStages.RecipeProgress(recipe, SfsStore.Tallies());
        int need = SfsStages.RecipeGate(recipe);
        SfsWidgets.LocalNote(body, "Count", 0f, 58f, CardWidth - 50f,
                             SfsText.OutOf(Mathf.Min(have, need), need), SfsConfig.BodySize,
                             SfsPalette.Berry);
        SfsWidgets.LocalRail(body, "Rail", 0f, CardHeight * 0.5f - 46f, CardWidth - 90f, 24f,
                             this.Share(have, need), SfsPalette.Pink);
    }

    private float Share(int have, int need)
    {
        if (need <= 0)
        {
            return 0f;
        }

        return Mathf.Clamp01((float)have / (float)need);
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
    }

    private void OnGarden()
    {
        SfsApp app = SfsApp.Instance;
        if (app != null)
        {
            app.OpenGarden();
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
