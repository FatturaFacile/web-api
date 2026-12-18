// <copyright file="DownloadOwnDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="DownloadOwnDocumentQuery"/>.</summary>
/// <param name="own">The own record.</param>
/// <param name="access">The document access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DownloadOwnDocumentQueryHandler(OwnEmployee own, DocumentAccess access, IUnitOfWork unitOfWork) : IRequestHandler<DownloadOwnDocumentQuery, EmployeeDocumentContent>
{
    /// <inheritdoc/>
    public Task<EmployeeDocumentContent> Handle(DownloadOwnDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDocumentContent> HandleCoreAsync(DownloadOwnDocumentQuery request, CancellationToken cancellationToken)
    {
        var id = (await own.GetAsync(cancellationToken).ConfigureAwait(false)).Id;
        var document = await access.DocumentAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (document.EmployeeId != id || !document.VisibleToEmployee)
        {
            throw HrErrors.DocumentNotFound();
        }

        var content = await access.ReadAsync(document, cancellationToken).ConfigureAwait(false);
        await access.RecordReadAsync(id, "exported", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new EmployeeDocumentContent(document.OriginalName, document.MimeType, content);
    }
}
