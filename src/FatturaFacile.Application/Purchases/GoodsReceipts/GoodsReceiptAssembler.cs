// <copyright file="GoodsReceiptAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Builds the <see cref="GoodsReceiptDto"/> of a receipt with its lines.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GoodsReceiptAssembler(IRepository<GoodsReceiptItem> items, IMapper mapper)
{
    /// <summary>
    /// Loads the lines of a receipt and assembles its DTO.
    /// </summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt with its lines.</returns>
    public Task<GoodsReceiptDto> AssembleAsync(GoodsReceipt receipt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        return AssembleCoreAsync(receipt, cancellationToken);
    }

    private async Task<GoodsReceiptDto> AssembleCoreAsync(GoodsReceipt receipt, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.GoodsReceiptId == receipt.Id, cancellationToken).ConfigureAwait(false);
        var lines = rows.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id).Select(mapper.Map<GoodsReceiptItemDto>).ToList();
        return mapper.Map<GoodsReceiptDto>(receipt) with { Items = lines };
    }
}
