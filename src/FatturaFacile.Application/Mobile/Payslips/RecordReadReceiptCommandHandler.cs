// <copyright file="RecordReadReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Handles <see cref="RecordReadReceiptCommand"/>: a document of someone else or one that is not published is a 404.
/// </summary>
/// <param name="receipts">The finder of the own documents and the read receipts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordReadReceiptCommandHandler(PayslipReadReceipts receipts, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordReadReceiptCommand, ReadReceiptDto>
{
    /// <inheritdoc/>
    public Task<ReadReceiptDto> Handle(RecordReadReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReadReceiptDto> HandleCoreAsync(RecordReadReceiptCommand request, CancellationToken cancellationToken)
    {
        var document = await receipts.RequireOwnAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await receipts.MarkReadAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ReadReceiptDto(document.Id, document.ReadAt);
    }
}
