// <copyright file="GelatoRecipeExploder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Recursively explodes a recipe graph into raw ingredients, computing proportional weights,
/// canonical allergens, dietary flags and defrosted status.
/// </summary>
public static class GelatoRecipeExploder
{
    private const int MaxDepth = 8;

    /// <summary>Explodes the specified root recipe.</summary>
    /// <param name="rootKey">The root recipe key.</param>
    /// <param name="recipes">The recipe graph keyed by recipe key.</param>
    /// <param name="ingredients">The ingredient lookup keyed by ingredient identifier.</param>
    /// <returns>The exploded recipe summary.</returns>
    /// <exception cref="BusinessRuleViolationException">Thrown when a cycle, excessive nesting or missing reference is detected.</exception>
    public static GelatoExplodedRecipe Explode(
        string rootKey,
        IReadOnlyDictionary<string, GelatoExplosionRecipeNode> recipes,
        IReadOnlyDictionary<Guid, GelatoExplosionIngredientNode> ingredients)
    {
        ArgumentNullException.ThrowIfNull(rootKey);
        ArgumentNullException.ThrowIfNull(recipes);
        ArgumentNullException.ThrowIfNull(ingredients);

        var weights = new Dictionary<Guid, decimal>();
        var defrosted = false;
        Walk(rootKey, 1.0m, recipes, weights, [], ref defrosted);

        var sorted = weights.OrderByDescending(kvp => kvp.Value).ToList();
        var total = sorted.Sum(kvp => kvp.Value);
        var rows = new List<GelatoExplodedIngredient>(sorted.Count);
        var allergenSet = new HashSet<string>(StringComparer.Ordinal);
        var vegan = true;

        foreach (var (ingredientId, grams) in sorted)
        {
            if (!ingredients.TryGetValue(ingredientId, out var ingredient))
            {
                throw ArtisanalGelatoErrors.UnknownIngredient(ingredientId);
            }

            foreach (var allergen in ingredient.Allergens)
            {
                _ = allergenSet.Add(allergen);
            }

            vegan = vegan && ingredient.IsVegan;
            defrosted = defrosted || ingredient.IsDefrosted;
            var percent = total > 0m ? GelatoMath.Round(grams / total * 100m, 2) : 0m;
            rows.Add(new GelatoExplodedIngredient(ingredientId, GelatoMath.Round(grams, 3), percent));
        }

        var allergens = GelatoAllergenCatalog.Codes.Where(allergenSet.Contains).ToList();
        return new GelatoExplodedRecipe(
            rows,
            allergens,
            !allergenSet.Contains("gluten"),
            !allergenSet.Contains("milk"),
            vegan,
            defrosted);
    }

    private static void Walk(
        string recipeKey,
        decimal grams,
        IReadOnlyDictionary<string, GelatoExplosionRecipeNode> recipes,
        Dictionary<Guid, decimal> weights,
        List<string> path,
        ref bool defrosted)
    {
        if (path.Contains(recipeKey, StringComparer.Ordinal))
        {
            throw ArtisanalGelatoErrors.RuleViolation($"A recipe cannot contain itself (cycle through {recipeKey}).");
        }

        if (path.Count >= MaxDepth)
        {
            throw ArtisanalGelatoErrors.RuleViolation("Sub-recipes are nested too deeply.");
        }

        if (!recipes.TryGetValue(recipeKey, out var recipe))
        {
            throw ArtisanalGelatoErrors.RuleViolation($"Unknown recipe {recipeKey}.");
        }

        defrosted = defrosted || recipe.IsDefrosted;
        var total = recipe.Lines.Sum(l => l.Grams);
        if (total <= 0m)
        {
            return;
        }

        var nextPath = new List<string>(path) { recipeKey };
        foreach (var line in recipe.Lines)
        {
            var share = grams * line.Grams / total;
            if (line.SubRecipeId is { } subId)
            {
                Walk(subId.ToString(), share, recipes, weights, nextPath, ref defrosted);
            }
            else if (line.IngredientId is { } ingId)
            {
                weights[ingId] = weights.GetValueOrDefault(ingId) + share;
            }
        }
    }
}
