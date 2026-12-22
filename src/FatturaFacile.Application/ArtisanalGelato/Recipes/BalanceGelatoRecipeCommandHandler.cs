// <copyright file="BalanceGelatoRecipeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Handles <see cref="BalanceGelatoRecipeCommand"/>.
/// </summary>
/// <param name="graphLoader">The recipe graph loader.</param>
/// <param name="ingredients">The technical ingredients repository.</param>
public sealed class BalanceGelatoRecipeCommandHandler(
    GelatoRecipeGraphLoader graphLoader,
    IRepository<GelatoTechnicalIngredient> ingredients)
    : IRequestHandler<BalanceGelatoRecipeCommand, GelatoBalanceResultDto>
{
    /// <inheritdoc/>
    public Task<GelatoBalanceResultDto> Handle(BalanceGelatoRecipeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoBalanceResultDto> HandleCoreAsync(BalanceGelatoRecipeCommand request, CancellationToken cancellationToken)
    {
        var category = request.Category.Value!;
        if (request.Targets.Value is null)
        {
            var draftLines = (request.Lines.Value ?? [])
                .Select(l => new GanacheLineInput(l.IngredientId, l.SubRecipeId, l.Grams))
                .ToList();
            var balancingLines = await graphLoader.LoadBalancingLinesAsync(draftLines, request.RecipeId.Value, cancellationToken).ConfigureAwait(false);
            var options = new GelatoBalancingOptions(
                OverrunPercent: request.OverrunPercent.Value ?? 0m,
                MixDensity: request.MixDensity.Value ?? GelatoRecipeBalancingEngine.DefaultMixDensityKgPerL,
                ServingPortionGrams: request.ServingPortionGrams.Value ?? 80m,
                TubWeightGrams: request.TubWeightGrams.Value ?? 2500m);

            return new GelatoBalanceResultDto
            {
                Mode = "preview",
                Metrics = GelatoRecipeBalancingEngine.Analyze(balancingLines, category, options),
            };
        }

        var pool = request.Pool.Value!;
        var poolIds = pool.Select(p => p.IngredientId!.Value).Distinct().ToList();
        var loaded = (await ingredients.ListAsync(i => poolIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(i => i.Id);

        var poolLines = new List<GelatoBalancingLine>(pool.Count);
        foreach (var item in pool)
        {
            var id = item.IngredientId!.Value;
            if (!loaded.TryGetValue(id, out var ing))
            {
                throw ArtisanalGelatoErrors.UnknownIngredient(id);
            }

            poolLines.Add(new GelatoBalancingLine(
                ing.Id,
                0m,
                ing.Pod,
                ing.Pac,
                ing.MilkFatPercent,
                ing.OtherFatPercent,
                ing.SlngPercent,
                ing.TotalSolidsPercent,
                ing.WaterPercent,
                ing.FiberPercent,
                ing.CostPerKg,
                item.MinGrams,
                item.MaxGrams));
        }

        var targetsInput = request.Targets.Value;
        var targets = new GelatoAutoBalanceTargets(
            targetsInput.Weight!.Value,
            targetsInput.Pod,
            targetsInput.Pac,
            targetsInput.TotalFat,
            targetsInput.Slng,
            targetsInput.TotalSolids);

        return GelatoAutoBalanceSolver.Solve(poolLines, targets, category);
    }
}
