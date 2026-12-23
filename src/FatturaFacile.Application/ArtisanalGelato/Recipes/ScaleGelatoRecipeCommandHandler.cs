// <copyright file="ScaleGelatoRecipeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Handles <see cref="ScaleGelatoRecipeCommand"/>.
/// </summary>
/// <param name="recipes">The balanced recipes repository.</param>
/// <param name="recipeLines">The recipe lines repository.</param>
public sealed class ScaleGelatoRecipeCommandHandler(
    IRepository<GelatoBalancedRecipe> recipes,
    IRepository<GelatoRecipeLine> recipeLines)
    : IRequestHandler<ScaleGelatoRecipeCommand, GelatoScaledRecipeDto>
{
    /// <inheritdoc/>
    public Task<GelatoScaledRecipeDto> Handle(ScaleGelatoRecipeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoScaledRecipeDto> HandleCoreAsync(ScaleGelatoRecipeCommand request, CancellationToken cancellationToken)
    {
        var batchWeightGrams = request.BatchWeightGrams.Value!.Value;
        var recipe = await recipes.GetByIdAsync(request.RecipeId, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.RecipeNotFound();

        var lines = await recipeLines.ListAsync(l => l.RecipeId == recipe.Id, cancellationToken).ConfigureAwait(false);
        var total = lines.Sum(l => l.Grams);
        if (total <= 0m)
        {
            throw ArtisanalGelatoErrors.RuleViolation("The recipe has no positive line weights to scale.");
        }

        var factor = batchWeightGrams / total;
        var scaledLines = lines
            .OrderBy(l => l.Position)
            .Select(l => new GelatoScaledLineDto
            {
                IngredientId = l.IngredientId,
                SubRecipeId = l.SubRecipeId,
                Grams = GelatoMath.Round(l.Grams * factor, 2),
            }).ToList();

        return new GelatoScaledRecipeDto
        {
            BatchWeightGrams = batchWeightGrams,
            Factor = GelatoMath.Round(factor, 6),
            Lines = scaledLines,
            Cost = GelatoMath.Round(recipe.FoodCostPerKg * batchWeightGrams / 1000m, 2),
        };
    }
}
