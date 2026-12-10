// <copyright file="DownloadPayslipCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Handles <see cref="DownloadPayslipCommand"/>: a document of someone else or one that is not published is a 404, a document whose
/// file is gone a 404 with its own code; the read receipt is recorded only when the file is served.
/// </summary>
/// <param name="receipts">The finder of the own documents and the read receipts.</param>
/// <param name="files">The file store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DownloadPayslipCommandHandler(PayslipReadReceipts receipts, IPayslipFileStore files, IUnitOfWork unitOfWork)
    : IRequestHandler<DownloadPayslipCommand, PayslipFile>
{
    /// <summary>The code of the problem of a document whose file is missing.</summary>
    public const string DocumentMissingCode = "document_missing";

    /// <inheritdoc/>
    public Task<PayslipFile> Handle(DownloadPayslipCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayslipFile> HandleCoreAsync(DownloadPayslipCommand request, CancellationToken cancellationToken)
    {
        var document = await receipts.RequireOwnAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var content = await files.ReadAsync(document.FilePath, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(DocumentMissingCode, "The document file is not available.", parameters: null);
        await receipts.MarkReadAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PayslipFile(content, document.Title + ".pdf");
    }
}
