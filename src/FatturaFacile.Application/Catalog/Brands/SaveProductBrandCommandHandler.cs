// <copyright file="SaveProductBrandCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.Brands;

/// <summary>
/// Handles <see cref="SaveProductBrandCommand"/>; the tenant stamp and the audit columns are set when the unit of work
/// saves.
/// </summary>
/// <param name="brands">The brand repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveProductBrandCommandHandler(IRepository<ProductBrand> brands, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveProductBrandCommand, ProductBrandDto>
{
    /// <inheritdoc/>
    public Task<ProductBrandDto> Handle(SaveProductBrandCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductBrandDto> HandleCoreAsync(SaveProductBrandCommand command, CancellationToken cancellationToken)
    {
        ProductBrand brand;
        if (command.Id is { } id)
        {
            brand = await brands.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(ProductBrand), id);
            if (command.Name.HasValue)
            {
                brand.Rename(command.Name.Value!);
            }
        }
        else
        {
            brand = new ProductBrand(command.Name.Value!);
            await brands.AddAsync(brand, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProductBrandDto>(brand);
    }
}
