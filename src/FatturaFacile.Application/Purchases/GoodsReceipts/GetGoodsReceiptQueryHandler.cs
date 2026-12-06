// <copyright file="GetGoodsReceiptQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Handles <see cref="GetGoodsReceiptQuery"/>.
/// </summary>
/// <param name="receipts">The receipt repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetGoodsReceiptQueryHandler(IRepository<GoodsReceipt> receipts, GoodsReceiptAssembler assembler) : IRequestHandler<GetGoodsReceiptQuery, GoodsReceiptDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(GetGoodsReceiptQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<GoodsReceiptDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var receipt = await receipts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(GoodsReceipt), id);
        return await assembler.AssembleAsync(receipt, cancellationToken).ConfigureAwait(false);
    }
}
