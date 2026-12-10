// <copyright file="CreateProductVariantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Handles <see cref="CreateProductVariantCommand"/>; an unknown parent (or a variant) is a 404.
/// </summary>
/// <param name="factory">The variant factory.</param>
/// <param name="products">The product repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateProductVariantCommandHandler(ProductVariantFactory factory, IRepository<CatalogProduct> products, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProductVariantCommand, ProductVariantDto>
{
    /// <inheritdoc/>
    public Task<ProductVariantDto> Handle(CreateProductVariantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductVariantDto> HandleCoreAsync(CreateProductVariantCommand command, CancellationToken cancellationToken)
    {
        var parent = await factory.GetParentAsync(command.ParentId, cancellationToken).ConfigureAwait(false);
        var attributes = VariantAttributes.Options(command.Attributes.Value);
        var options = new VariantBuildOptions
        {
            DiscontinueOnZeroStock = VariantAttributes.Flag(command.DiscontinueOnZeroStock, command.Attributes.Value) ?? false,
        };
        var overrides = new VariantOverrides(command.Sku.Value, command.Price.Value, command.Barcode.Value, command.IsActive.Value, command.MinStock.Value);

        var variant = await factory.BuildAsync(parent, attributes, options, overrides, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal), cancellationToken).ConfigureAwait(false);
        await products.AddAsync(variant, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ProductVariantDto.From(variant, stock: 0m);
    }
}
