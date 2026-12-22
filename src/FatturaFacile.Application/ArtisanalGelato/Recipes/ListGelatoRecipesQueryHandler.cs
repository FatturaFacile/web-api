// <copyright file="ListGelatoRecipesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Handles <see cref="ListGelatoRecipesQuery"/>.
/// </summary>
/// <param name="recipes">The balanced recipes repository.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class ListGelatoRecipesQueryHandler(
    IRepository<GelatoBalancedRecipe> recipes,
    IMapper mapper)
    : IRequestHandler<ListGelatoRecipesQuery, IReadOnlyList<GelatoRecipeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GelatoRecipeDto>> Handle(ListGelatoRecipesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<GelatoRecipeDto>> HandleCoreAsync(ListGelatoRecipesQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<GelatoBalancedRecipe> filtered = await recipes.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(request.Kind))
        {
            var kind = request.Kind.Trim();
            filtered = filtered.Where(r => string.Equals(r.Kind, kind, StringComparison.Ordinal));
        }

        return
        [
            .. filtered
                .OrderBy(r => r.Code, StringComparer.Ordinal)
                .Take(500)
                .Select(mapper.Map<GelatoRecipeDto>),
        ];
    }
}
