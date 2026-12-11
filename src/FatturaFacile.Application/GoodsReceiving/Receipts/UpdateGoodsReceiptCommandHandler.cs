// <copyright file="UpdateGoodsReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Handles <see cref="UpdateGoodsReceiptCommand"/>: only a draft can be changed (403 otherwise); its lines are replaced.
/// </summary>
/// <param name="book">The receipt book.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="writer">The receipt writer.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="views">The view builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGoodsReceiptCommandHandler(
    GoodsReceiptBook book,
    GoodsReceivingAccess access,
    GoodsReceiptWriter writer,
    IRepository<GoodsReceivingReceipt> receipts,
    GoodsReceiptViewBuilder views,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateGoodsReceiptCommand, GoodsReceiptDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(UpdateGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoodsReceiptDto> HandleCoreAsync(UpdateGoodsReceiptCommand command, CancellationToken cancellationToken)
    {
        var receipt = await book.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureAsync(receipt, a => a.Update, cancellationToken).ConfigureAwait(false);
        await book.PurgeAsync(receipt.Id, cancellationToken).ConfigureAwait(false);
        await writer.WriteAsync(receipt, command.Body, cancellationToken).ConfigureAwait(false);
        receipts.Update(receipt);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.BuildAsync([receipt], withLines: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
