// <copyright file="CreateCategoryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Handles <see cref="CreateCategoryCommand"/> (Laravel "AssetCatalogController::storeCategory").</summary>
/// <param name="categories">The categories.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCategoryCommandHandler(IRepository<AssetCategory> categories, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateCategoryCommand, AssetCategoryDto>
{
    /// <inheritdoc/>
    public Task<AssetCategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetCategoryDto> HandleCoreAsync(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new AssetCategory();
        CategoryRules.Apply(category, request);
        await categories.AddAsync(category, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetCategoryDto>(category);
    }
}
