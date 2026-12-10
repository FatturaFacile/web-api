// <copyright file="UpdateProductVariantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Handles <see cref="UpdateProductVariantCommand"/>; an unknown product (or one that is not a variant) is a 404.
/// </summary>
/// <param name="factory">The variant factory.</param>
/// <param name="stock">The stock reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateProductVariantCommandHandler(ProductVariantFactory factory, ProductStockReader stock, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProductVariantCommand, ProductVariantDto>
{
    /// <inheritdoc/>
    public Task<ProductVariantDto> Handle(UpdateProductVariantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductVariantDto> HandleCoreAsync(UpdateProductVariantCommand command, CancellationToken cancellationToken)
    {
        var variant = await factory.GetVariantAsync(command.VariantId, cancellationToken).ConfigureAwait(false);

        if (command.Sku.HasValue)
        {
            variant.ChangeSku(command.Sku.Value!);
        }

        if (command.Barcode.HasValue)
        {
            variant.SetBarcode(command.Barcode.Value);
        }

        if (command.IsActive.HasValue)
        {
            variant.SetActive(command.IsActive.Value ?? false);
        }

        if (command.MinStock.HasValue)
        {
            variant.SetMinStock(command.MinStock.Value);
        }

        if (command.Price.HasValue)
        {
            variant.SetSalePrice(ProductVariantFactory.RoundPrice(command.Price.Value ?? 0m));
        }

        var flag = VariantAttributes.Flag(command.DiscontinueOnZeroStock, command.Attributes.Value);
        if (command.Attributes.HasValue || flag is not null)
        {
            var options = command.Attributes.HasValue ? VariantAttributes.Options(command.Attributes.Value) : variant.OptionAttributes;
            variant.SetVariantAttributes(options, flag ?? variant.DiscontinueOnZeroStock);
            if (command.Attributes.HasValue)
            {
                var parent = await factory.GetParentAsync(variant.ParentId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
                variant.Rename(ProductVariantFactory.NameFor(parent, options));
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ProductVariantDto.From(variant, await stock.QuantityOfAsync(variant.Id, cancellationToken).ConfigureAwait(false));
    }
}
