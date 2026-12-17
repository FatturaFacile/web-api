// <copyright file="DownloadEmployeeDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Handles <see cref="DownloadEmployeeDocumentQuery"/>.</summary>
/// <param name="access">The document access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DownloadEmployeeDocumentQueryHandler(DocumentAccess access, IUnitOfWork unitOfWork) : IRequestHandler<DownloadEmployeeDocumentQuery, EmployeeDocumentContent>
{
    /// <inheritdoc/>
    public Task<EmployeeDocumentContent> Handle(DownloadEmployeeDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDocumentContent> HandleCoreAsync(DownloadEmployeeDocumentQuery request, CancellationToken cancellationToken)
    {
        var document = await access.DocumentAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var content = await access.ReadAsync(document, cancellationToken).ConfigureAwait(false);
        await access.RecordReadAsync(document.EmployeeId, "exported", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new EmployeeDocumentContent(document.OriginalName, document.MimeType, content);
    }
}
