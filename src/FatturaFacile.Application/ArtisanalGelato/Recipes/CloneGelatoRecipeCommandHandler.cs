// <copyright file="CloneGelatoRecipeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Handles <see cref="CloneGelatoRecipeCommand"/>.
/// </summary>
/// <param name="recipes">The balanced recipes repository.</param>
/// <param name="recipeLines">The recipe lines repository.</param>
/// <param name="saver">The recipe persistence service.</param>
public sealed class CloneGelatoRecipeCommandHandler(
    IRepository<GelatoBalancedRecipe> recipes,
    IRepository<GelatoRecipeLine> recipeLines,
    GelatoRecipeSaver saver)
    : IRequestHandler<CloneGelatoRecipeCommand, GelatoRecipeDto>
{
    /// <inheritdoc/>
    public Task<GelatoRecipeDto> Handle(CloneGelatoRecipeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoRecipeDto> HandleCoreAsync(CloneGelatoRecipeCommand request, CancellationToken cancellationToken)
    {
        var source = await recipes.GetByIdAsync(request.SourceRecipeId, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.RecipeNotFound();

        var lines = (await recipeLines.ListAsync(l => l.RecipeId == source.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Position)
            .Select(l => new GelatoRecipeLineInput(l.IngredientId, l.SubRecipeId, l.Grams))
            .ToList();

        var code = string.IsNullOrWhiteSpace(request.Code.Value)
            ? $"{source.Code}-COPY"
            : request.Code.Value.Trim();

        var sourceName = ArtisanalGelatoJson.ReadStringMap(source.NameJson);
        var clonedName = sourceName.ToDictionary(
            kvp => kvp.Key,
            kvp => $"{kvp.Value} (copy)",
            StringComparer.Ordinal);

        return await saver.SaveAsync(
            new GelatoRecipeSaveInput(
                Id: null,
                code,
                clonedName,
                source.Category,
                source.Kind,
                source.BatchWeightGrams,
                source.ServingPortionGrams,
                source.TubWeightGrams,
                source.OverrunPercent,
                source.IsDefrosted,
                lines),
            cancellationToken).ConfigureAwait(false);
    }
}
