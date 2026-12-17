// <copyright file="DeleteEmployeeDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Handles <see cref="DeleteEmployeeDocumentCommand"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="access">The document access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteEmployeeDocumentCommandHandler(IRepository<EmployeeDocument> documents, DocumentAccess access, IUnitOfWork unitOfWork) : IRequestHandler<DeleteEmployeeDocumentCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteEmployeeDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteEmployeeDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await access.DocumentAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (EmployeeDocumentTypes.Versioned.Contains(document.DocumentType, StringComparer.Ordinal) && (document.Version > 1 || !document.IsCurrent))
        {
            throw HrErrors.DocumentHistoryImmutable();
        }

        documents.Remove(document);
        await access.AppendAsync("HR_DOCUMENT_DELETED", document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
