// <copyright file="GetCategoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Handles <see cref="GetCategoryQuery"/> (Laravel "AssetCatalogController::showCategory").</summary>
/// <param name="categories">The categories.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCategoryQueryHandler(IRepository<AssetCategory> categories, IMapper mapper)
    : IRequestHandler<GetCategoryQuery, AssetCategoryDto>
{
    /// <inheritdoc/>
    public Task<AssetCategoryDto> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetCategoryDto> HandleCoreAsync(GetCategoryQuery request, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.CategoryNotFound();
        return mapper.Map<AssetCategoryDto>(category);
    }
}
