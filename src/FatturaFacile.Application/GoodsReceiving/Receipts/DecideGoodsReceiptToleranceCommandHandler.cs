// <copyright file="DecideGoodsReceiptToleranceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Handles <see cref="DecideGoodsReceiptToleranceCommand"/>: only a buyer other than the receiver decides, and only on a receipt held
/// for the tolerance (403 otherwise). An authorisation turns the blocked lines into "approved_override".
/// </summary>
/// <param name="book">The receipt book.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="views">The view builder.</param>
/// <param name="context">The caller and the clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideGoodsReceiptToleranceCommandHandler(
    GoodsReceiptBook book,
    GoodsReceivingAccess access,
    GoodsReceiptViewBuilder views,
    FulfilmentContext context,
    IUnitOfWork unitOfWork) : IRequestHandler<DecideGoodsReceiptToleranceCommand, GoodsReceiptDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(DecideGoodsReceiptToleranceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoodsReceiptDto> HandleCoreAsync(DecideGoodsReceiptToleranceCommand command, CancellationToken cancellationToken)
    {
        var user = context.UserId ?? throw new UnauthenticatedException();
        var receipt = await book.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureAsync(receipt, a => command.Approve ? a.ApproveTolerance : a.RejectTolerance, cancellationToken).ConfigureAwait(false);
        var notes = command.Notes.Value!.Trim();
        if (command.Approve)
        {
            foreach (var line in await book.LinesAsync(receipt.Id, cancellationToken).ConfigureAwait(false))
            {
                line.AuthorizeOverride();
                book.Update(line);
            }

            receipt.ApproveTolerance(user, notes, context.UtcNow);
        }
        else
        {
            receipt.RejectTolerance(user, notes, context.UtcNow);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.BuildAsync([receipt], withLines: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
