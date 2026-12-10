// <copyright file="ListProductVariantsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using MediatR;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Handles <see cref="ListProductVariantsQuery"/>; an unknown parent (or a variant) is a 404.
/// </summary>
/// <param name="factory">The variant factory.</param>
/// <param name="stock">The stock reader.</param>
public sealed class ListProductVariantsQueryHandler(ProductVariantFactory factory, ProductStockReader stock)
    : IRequestHandler<ListProductVariantsQuery, IReadOnlyList<ProductVariantDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ProductVariantDto>> Handle(ListProductVariantsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ProductVariantDto>> HandleCoreAsync(ListProductVariantsQuery query, CancellationToken cancellationToken)
    {
        _ = await factory.GetParentAsync(query.ParentId, cancellationToken).ConfigureAwait(false);
        var variants = await factory.VariantsOfAsync(query.ParentId, cancellationToken).ConfigureAwait(false);
        var levels = await stock.LevelsAsync([.. variants.Select(v => v.Id)], cancellationToken).ConfigureAwait(false);
        return [.. variants.Select(v => ProductVariantDto.From(v, levels.GetValueOrDefault(v.Id)))];
    }
}
