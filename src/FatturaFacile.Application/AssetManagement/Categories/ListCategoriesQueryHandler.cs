// <copyright file="ListCategoriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Handles <see cref="ListCategoriesQuery"/> (Laravel "AssetCatalogController::categories").</summary>
/// <param name="categories">The categories.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCategoriesQueryHandler(IRepository<AssetCategory> categories, IMapper mapper)
    : IRequestHandler<ListCategoriesQuery, IReadOnlyList<AssetCategoryDto>>
{
    private const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<AssetCategoryDto>> Handle(ListCategoriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<AssetCategoryDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await categories.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(c => c.Code, StringComparer.Ordinal).Take(Limit).Select(mapper.Map<AssetCategoryDto>)];
    }
}
