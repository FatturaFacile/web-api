// <copyright file="GetProductVariantQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using MediatR;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Handles <see cref="GetProductVariantQuery"/>; an unknown product (or one that is not a variant) is a 404.
/// </summary>
/// <param name="factory">The variant factory.</param>
/// <param name="stock">The stock reader.</param>
public sealed class GetProductVariantQueryHandler(ProductVariantFactory factory, ProductStockReader stock)
    : IRequestHandler<GetProductVariantQuery, ProductVariantDto>
{
    /// <inheritdoc/>
    public Task<ProductVariantDto> Handle(GetProductVariantQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductVariantDto> HandleCoreAsync(GetProductVariantQuery query, CancellationToken cancellationToken)
    {
        var variant = await factory.GetVariantAsync(query.VariantId, cancellationToken).ConfigureAwait(false);
        return ProductVariantDto.From(variant, await stock.QuantityOfAsync(variant.Id, cancellationToken).ConfigureAwait(false));
    }
}
