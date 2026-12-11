// <copyright file="CancelGoodsReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Handles <see cref="CancelGoodsReceiptCommand"/>: a posted receipt cannot be cancelled (403).
/// </summary>
/// <param name="book">The receipt book.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="views">The view builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelGoodsReceiptCommandHandler(
    GoodsReceiptBook book,
    GoodsReceivingAccess access,
    IRepository<GoodsReceivingReceipt> receipts,
    GoodsReceiptViewBuilder views,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelGoodsReceiptCommand, GoodsReceiptDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(CancelGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoodsReceiptDto> HandleCoreAsync(CancelGoodsReceiptCommand command, CancellationToken cancellationToken)
    {
        var receipt = await book.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureAsync(receipt, a => a.Cancel, cancellationToken).ConfigureAwait(false);
        receipt.Cancel();
        receipts.Update(receipt);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.BuildAsync([receipt], withLines: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
