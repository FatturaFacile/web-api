// <copyright file="GetGelatoRecipeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Handles <see cref="GetGelatoRecipeQuery"/>.
/// </summary>
/// <param name="recipes">The balanced recipes repository.</param>
/// <param name="recipeLines">The recipe lines repository.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class GetGelatoRecipeQueryHandler(
    IRepository<GelatoBalancedRecipe> recipes,
    IRepository<GelatoRecipeLine> recipeLines,
    IMapper mapper)
    : IRequestHandler<GetGelatoRecipeQuery, GelatoRecipeDto>
{
    /// <inheritdoc/>
    public Task<GelatoRecipeDto> Handle(GetGelatoRecipeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoRecipeDto> HandleCoreAsync(GetGelatoRecipeQuery request, CancellationToken cancellationToken)
    {
        var recipe = await recipes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.RecipeNotFound();

        var lines = await recipeLines.ListAsync(l => l.RecipeId == recipe.Id, cancellationToken).ConfigureAwait(false);
        var lineDtos = lines
            .OrderBy(l => l.Position)
            .Select(mapper.Map<GelatoRecipeLineDto>)
            .ToList();

        return mapper.Map<GelatoRecipeDto>(recipe) with { Lines = lineDtos };
    }
}
