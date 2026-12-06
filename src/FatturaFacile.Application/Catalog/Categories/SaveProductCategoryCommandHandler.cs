// <copyright file="SaveProductCategoryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.Categories;

/// <summary>
/// Handles <see cref="SaveProductCategoryCommand"/>.
/// </summary>
/// <param name="categories">The category repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveProductCategoryCommandHandler(IRepository<ProductCategory> categories, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveProductCategoryCommand, ProductCategoryDto>
{
    /// <inheritdoc/>
    public Task<ProductCategoryDto> Handle(SaveProductCategoryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductCategoryDto> HandleCoreAsync(SaveProductCategoryCommand command, CancellationToken cancellationToken)
    {
        ProductCategory category;
        if (command.Id is { } id)
        {
            category = await categories.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(ProductCategory), id);
            if (command.Name.HasValue)
            {
                category.Rename(command.Name.Value!);
            }
        }
        else
        {
            category = new ProductCategory(command.Name.Value!);
            await categories.AddAsync(category, cancellationToken).ConfigureAwait(false);
        }

        if (command.ParentId.HasValue)
        {
            category.MoveUnder(command.ParentId.Value);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProductCategoryDto>(category);
    }
}
