// <copyright file="ListGelatoIngredientsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Handles <see cref="ListGelatoIngredientsQuery"/>.
/// </summary>
/// <param name="ingredients">The technical ingredients repository.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class ListGelatoIngredientsQueryHandler(
    IRepository<GelatoTechnicalIngredient> ingredients,
    IMapper mapper)
    : IRequestHandler<ListGelatoIngredientsQuery, IReadOnlyList<GelatoIngredientDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GelatoIngredientDto>> Handle(ListGelatoIngredientsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<GelatoIngredientDto>> HandleCoreAsync(ListGelatoIngredientsQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<GelatoTechnicalIngredient> filtered = await ingredients.ListAsync(i => i.IsActive, cancellationToken).ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            var category = request.Category.Trim();
            filtered = filtered.Where(i => string.Equals(i.Category, category, StringComparison.Ordinal));
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var needle = request.Search.Trim();
            filtered = filtered.Where(i =>
                i.Code.Contains(needle, StringComparison.OrdinalIgnoreCase)
                || i.NameJson.Contains(needle, StringComparison.OrdinalIgnoreCase));
        }

        return
        [
            .. filtered
                .OrderBy(i => i.Category, StringComparer.Ordinal)
                .ThenBy(i => i.Code, StringComparer.Ordinal)
                .Take(500)
                .Select(mapper.Map<GelatoIngredientDto>),
        ];
    }
}
