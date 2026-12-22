// <copyright file="GelatoRecipeSaver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Persists a balanced gelato recipe, recomputes its physico-chemical vector and replaces its lines.
/// </summary>
/// <param name="recipes">The balanced recipes repository.</param>
/// <param name="recipeLines">The recipe lines repository.</param>
/// <param name="graphLoader">The recipe graph loader.</param>
/// <param name="tenantProvider">The active tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class GelatoRecipeSaver(
    IRepository<GelatoBalancedRecipe> recipes,
    IRepository<GelatoRecipeLine> recipeLines,
    GelatoRecipeGraphLoader graphLoader,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork,
    IMapper mapper)
{
    /// <summary>Creates or replaces a recipe and returns the persisted DTO with lines.</summary>
    /// <param name="input">The recipe save parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The persisted recipe DTO with its lines.</returns>
    public Task<GelatoRecipeDto> SaveAsync(
        GelatoRecipeSaveInput input,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return SaveCoreAsync(input, cancellationToken);
    }

    private async Task<GelatoRecipeDto> SaveCoreAsync(
        GelatoRecipeSaveInput input,
        CancellationToken cancellationToken)
    {
        var id = input.Id;
        var trimmedCode = input.Code.Trim();
        var tenantId = tenantProvider.TenantId;
        var duplicates = await recipes.ListAsync(
            r => r.TenantId == tenantId && r.Code == trimmedCode && (id == null || r.Id != id.Value),
            cancellationToken).ConfigureAwait(false);
        if (duplicates.Count > 0)
        {
            throw ArtisanalGelatoErrors.RecipeCodeTaken();
        }

        var lines = input.Lines;
        var draftInputs = lines.Select(l => new GanacheLineInput(l.IngredientId, l.SubRecipeId, l.Grams)).ToList();
        var options = new GelatoBalancingOptions(
            OverrunPercent: input.OverrunPercent ?? 0m,
            ServingPortionGrams: input.ServingPortionGrams ?? 80m,
            TubWeightGrams: input.TubWeightGrams ?? 2500m);

        var (graph, ingredients) = await graphLoader.LoadFullGraphAsync(draftInputs, id, cancellationToken).ConfigureAwait(false);
        var exploded = GelatoRecipeExploder.Explode("__draft__", graph, ingredients);
        var totalGrams = lines.Sum(l => l.Grams);
        var balancingLines = exploded.Ingredients
            .Select(row =>
            {
                var ing = ingredients[row.IngredientId];
                return new GelatoBalancingLine(
                    row.IngredientId,
                    row.Grams * totalGrams,
                    ing.Pod,
                    ing.Pac,
                    ing.MilkFatPercent,
                    ing.OtherFatPercent,
                    ing.SlngPercent,
                    ing.TotalSolidsPercent,
                    ing.WaterPercent,
                    ing.FiberPercent,
                    ing.CostPerKg);
            })
            .ToList();

        var metrics = GelatoRecipeBalancingEngine.Analyze(balancingLines, input.Category, options);

        GelatoBalancedRecipe recipe;
        if (id is { } existingId)
        {
            recipe = await recipes.GetByIdAsync(existingId, cancellationToken).ConfigureAwait(false)
                ?? throw ArtisanalGelatoErrors.RecipeNotFound();
            recipes.Update(recipe);
        }
        else
        {
            recipe = new GelatoBalancedRecipe();
            await recipes.AddAsync(recipe, cancellationToken).ConfigureAwait(false);
        }

        recipe.Code = trimmedCode;
        recipe.NameJson = ArtisanalGelatoJson.Serialize(input.Name);
        recipe.Category = input.Category;
        recipe.Kind = input.Kind;
        recipe.BatchWeightGrams = input.BatchWeightGrams ?? totalGrams;
        recipe.ServingPortionGrams = options.ServingPortionGrams;
        recipe.TubWeightGrams = options.TubWeightGrams;
        recipe.IsDefrosted = exploded.Defrosted || (input.IsDefrosted ?? false);
        recipe.CalculatedPodPercent = metrics.Pod;
        recipe.CalculatedPacIndex = metrics.Pac;
        recipe.MilkFatPercent = metrics.MilkFatPercent;
        recipe.OtherFatPercent = metrics.OtherFatPercent;
        recipe.SlngPercent = metrics.SlngPercent;
        recipe.SlngMaxSafeThreshold = metrics.SlngMaxSafeThreshold;
        recipe.TotalSolidsPercent = metrics.TotalSolidsPercent;
        recipe.IdealServingTempCelsius = metrics.IdealServingTempCelsius;
        recipe.OverrunPercent = options.OverrunPercent;
        recipe.FoodCostPerKg = metrics.Cost.CostPerKg;
        recipe.MetricsJson = ArtisanalGelatoJson.Serialize(metrics);
        recipe.AllergensJson = ArtisanalGelatoJson.Serialize(exploded.Allergens);
        recipe.DietaryJson = ArtisanalGelatoJson.Serialize(new Dictionary<string, bool>(StringComparer.Ordinal)
        {
            ["gluten_free"] = exploded.GlutenFree,
            ["lactose_free"] = exploded.LactoseFree,
            ["vegan"] = exploded.Vegan,
        });

        var existingLines = await recipeLines.ListAsync(l => l.RecipeId == recipe.Id, cancellationToken).ConfigureAwait(false);
        foreach (var existing in existingLines)
        {
            recipeLines.Remove(existing);
        }

        var savedLines = new List<GelatoRecipeLine>(lines.Count);
        for (var i = 0; i < lines.Count; i++)
        {
            var line = new GelatoRecipeLine
            {
                RecipeId = recipe.Id,
                IngredientId = lines[i].IngredientId,
                SubRecipeId = lines[i].SubRecipeId,
                Grams = lines[i].Grams,
                Position = i,
            };
            await recipeLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            savedLines.Add(line);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return mapper.Map<GelatoRecipeDto>(recipe) with
        {
            Lines = [.. savedLines.Select(mapper.Map<GelatoRecipeLineDto>)],
        };
    }
}
