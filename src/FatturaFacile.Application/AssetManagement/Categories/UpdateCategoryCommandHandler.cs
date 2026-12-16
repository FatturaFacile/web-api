// <copyright file="UpdateCategoryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Categories;

/// <summary>Handles <see cref="UpdateCategoryCommand"/> (Laravel "AssetCatalogController::updateCategory").</summary>
/// <param name="categories">The categories.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateCategoryCommandHandler(IRepository<AssetCategory> categories, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateCategoryCommand, AssetCategoryDto>
{
    /// <inheritdoc/>
    public Task<AssetCategoryDto> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetCategoryDto> HandleCoreAsync(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.CategoryNotFound();
        if (request.ParentId.Value == category.Id)
        {
            throw AssetManagementErrors.CategoryOwnParent();
        }

        CategoryRules.Apply(category, request);
        categories.Update(category);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetCategoryDto>(category);
    }
}
