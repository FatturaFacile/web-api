// <copyright file="DeleteGoodsReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Handles <see cref="DeleteGoodsReceiptCommand"/>: only a draft can be deleted (403 otherwise).
/// </summary>
/// <param name="book">The receipt book.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteGoodsReceiptCommandHandler(
    GoodsReceiptBook book,
    GoodsReceivingAccess access,
    IRepository<GoodsReceivingReceipt> receipts,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteGoodsReceiptCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteGoodsReceiptCommand command, CancellationToken cancellationToken)
    {
        var receipt = await book.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureAsync(receipt, a => a.Delete, cancellationToken).ConfigureAwait(false);
        await book.PurgeAsync(receipt.Id, cancellationToken).ConfigureAwait(false);
        receipts.Remove(receipt);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
