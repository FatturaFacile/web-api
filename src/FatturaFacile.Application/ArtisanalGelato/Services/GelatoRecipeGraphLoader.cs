// <copyright file="GelatoRecipeGraphLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Loads recipe graphs and explodes sub-recipes into raw ingredient lines for the balancing and ganache engines.
/// </summary>
/// <param name="recipes">The balanced recipes repository.</param>
/// <param name="recipeLines">The recipe lines repository.</param>
/// <param name="ingredients">The technical ingredients repository.</param>
public sealed class GelatoRecipeGraphLoader(
    IRepository<GelatoBalancedRecipe> recipes,
    IRepository<GelatoRecipeLine> recipeLines,
    IRepository<GelatoTechnicalIngredient> ingredients)
{
    private const string DraftKey = "__draft__";

    /// <summary>
    /// Loads and explodes the given draft lines into raw ingredient lines with effective grams and composition.
    /// </summary>
    /// <param name="lines">The draft recipe lines.</param>
    /// <param name="selfId">The optional identifier of the recipe being edited, to prevent direct self-reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exploded ingredient lines.</returns>
    public Task<IReadOnlyList<GelatoEngineLine>> LoadEngineLinesAsync(
        IReadOnlyList<GanacheLineInput> lines,
        Guid? selfId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return LoadEngineLinesCoreAsync(lines, selfId, cancellationToken);
    }

    /// <summary>
    /// Loads and explodes the given draft lines into raw ingredient lines for the balancing engine.
    /// </summary>
    /// <param name="lines">The draft recipe lines.</param>
    /// <param name="selfId">The optional identifier of the recipe being edited, to prevent direct self-reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exploded balancing lines.</returns>
    public Task<IReadOnlyList<GelatoBalancingLine>> LoadBalancingLinesAsync(
        IReadOnlyList<GanacheLineInput> lines,
        Guid? selfId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return LoadBalancingLinesCoreAsync(lines, selfId, cancellationToken);
    }

    /// <summary>
    /// Loads the recipe graph and ingredient nodes for the given draft lines.
    /// </summary>
    /// <param name="lines">The draft recipe lines.</param>
    /// <param name="selfId">The optional identifier of the recipe being edited.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipe graph and ingredient lookup.</returns>
    public Task<(IReadOnlyDictionary<string, GelatoExplosionRecipeNode> Recipes, IReadOnlyDictionary<Guid, GelatoExplosionIngredientNode> Ingredients)> LoadFullGraphAsync(
        IReadOnlyList<GanacheLineInput> lines,
        Guid? selfId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return LoadFullGraphCoreAsync(lines, selfId, cancellationToken);
    }

    private async Task<(IReadOnlyDictionary<string, GelatoExplosionRecipeNode> Recipes, IReadOnlyDictionary<Guid, GelatoExplosionIngredientNode> Ingredients)> LoadFullGraphCoreAsync(
        IReadOnlyList<GanacheLineInput> lines,
        Guid? selfId,
        CancellationToken cancellationToken)
    {
        var (graph, ingredientNodes) = await LoadGraphAsync(lines, selfId, cancellationToken).ConfigureAwait(false);
        return (graph, ingredientNodes);
    }

    private async Task<IReadOnlyList<GelatoBalancingLine>> LoadBalancingLinesCoreAsync(
        IReadOnlyList<GanacheLineInput> lines,
        Guid? selfId,
        CancellationToken cancellationToken)
    {
        var (recipeGraph, ingredientNodes) = await LoadGraphAsync(lines, selfId, cancellationToken).ConfigureAwait(false);
        var total = lines.Sum(l => l.Grams);
        var exploded = GelatoRecipeExploder.Explode(DraftKey, recipeGraph, ingredientNodes);

        var result = new List<GelatoBalancingLine>(exploded.Ingredients.Count);
        foreach (var row in exploded.Ingredients)
        {
            var ing = ingredientNodes[row.IngredientId];
            result.Add(new GelatoBalancingLine(
                row.IngredientId,
                row.Grams * total,
                ing.Pod,
                ing.Pac,
                ing.MilkFatPercent,
                ing.OtherFatPercent,
                ing.SlngPercent,
                ing.TotalSolidsPercent,
                ing.WaterPercent,
                ing.FiberPercent,
                ing.CostPerKg));
        }

        return result;
    }

    private async Task<IReadOnlyList<GelatoEngineLine>> LoadEngineLinesCoreAsync(
        IReadOnlyList<GanacheLineInput> lines,
        Guid? selfId,
        CancellationToken cancellationToken)
    {

        var (recipeGraph, ingredientNodes) = await LoadGraphAsync(lines, selfId, cancellationToken).ConfigureAwait(false);
        var total = lines.Sum(l => l.Grams);
        var exploded = GelatoRecipeExploder.Explode(DraftKey, recipeGraph, ingredientNodes);

        var result = new List<GelatoEngineLine>(exploded.Ingredients.Count);
        foreach (var row in exploded.Ingredients)
        {
            var ing = ingredientNodes[row.IngredientId];
            result.Add(new GelatoEngineLine(
                row.IngredientId,
                row.Grams * total,
                ing.WaterPercent,
                ing.SugarPercent,
                ing.SoluteClass));
        }

        return result;
    }

    private async Task<(Dictionary<string, GelatoExplosionRecipeNode> Recipes, Dictionary<Guid, GelatoExplosionIngredientNode> Ingredients)> LoadGraphAsync(
        IReadOnlyList<GanacheLineInput> lines,
        Guid? selfId,
        CancellationToken cancellationToken)
    {
        var draftLines = lines.Select(l => new GelatoExplosionRecipeLineNode(l.IngredientId, l.SubRecipeId, l.Grams)).ToList();
        var graph = new Dictionary<string, GelatoExplosionRecipeNode>(StringComparer.Ordinal)
        {
            [DraftKey] = new GelatoExplosionRecipeNode(IsDefrosted: false, draftLines),
        };

        var pending = lines.Where(l => l.SubRecipeId.HasValue).Select(l => l.SubRecipeId!.Value).ToList();
        if (selfId is { } id && pending.Contains(id))
        {
            throw ArtisanalGelatoErrors.RuleViolation("A recipe cannot contain itself.");
        }

        while (pending.Count > 0)
        {
            var batch = pending.Distinct().Where(subId => !graph.ContainsKey(subId.ToString())).ToList();
            pending.Clear();
            if (batch.Count == 0)
            {
                break;
            }

            var foundRecipes = (await recipes.ListAsync(r => batch.Contains(r.Id), cancellationToken).ConfigureAwait(false))
                .ToDictionary(r => r.Id);

            foreach (var subId in batch)
            {
                if (!foundRecipes.ContainsKey(subId))
                {
                    throw ArtisanalGelatoErrors.UnknownSubRecipe(subId);
                }
            }

            var subLines = (await recipeLines.ListAsync(l => batch.Contains(l.RecipeId), cancellationToken).ConfigureAwait(false))
                .OrderBy(l => l.Position)
                .GroupBy(l => l.RecipeId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var subId in batch)
            {
                var rows = subLines.TryGetValue(subId, out var list)
                    ? list.ConvertAll(l => new GelatoExplosionRecipeLineNode(l.IngredientId, l.SubRecipeId, l.Grams))
                    : [];
                graph[subId.ToString()] = new GelatoExplosionRecipeNode(foundRecipes[subId].IsDefrosted, rows);
                pending.AddRange(rows.Select(r => r.SubRecipeId).OfType<Guid>());
            }
        }

        var ingredientIds = graph.Values
            .SelectMany(r => r.Lines)
            .Select(l => l.IngredientId)
            .OfType<Guid>()
            .Distinct()
            .ToList();

        var ingredientNodes = new Dictionary<Guid, GelatoExplosionIngredientNode>();
        if (ingredientIds.Count > 0)
        {
            var loaded = await ingredients.ListAsync(i => ingredientIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
            foreach (var ing in loaded)
            {
                ingredientNodes[ing.Id] = new GelatoExplosionIngredientNode(
                    ing.Id,
                    ArtisanalGelatoJson.ReadStringList(ing.AllergensJson),
                    ing.IsVegan,
                    ing.IsDefrosted,
                    ing.WaterPercent,
                    ing.SugarPercent,
                    ing.SoluteClass)
                {
                    Name = ArtisanalGelatoJson.ReadStringMap(ing.NameJson),
                    Pod = ing.Pod,
                    Pac = ing.Pac,
                    MilkFatPercent = ing.MilkFatPercent,
                    OtherFatPercent = ing.OtherFatPercent,
                    SlngPercent = ing.SlngPercent,
                    TotalSolidsPercent = ing.TotalSolidsPercent,
                    FiberPercent = ing.FiberPercent,
                    CostPerKg = ing.CostPerKg,
                };
            }
        }

        foreach (var ingId in ingredientIds)
        {
            if (!ingredientNodes.ContainsKey(ingId))
            {
                throw ArtisanalGelatoErrors.UnknownIngredient(ingId);
            }
        }

        return (graph, ingredientNodes);
    }
}
