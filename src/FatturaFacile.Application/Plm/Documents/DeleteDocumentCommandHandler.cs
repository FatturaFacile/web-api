// <copyright file="DeleteDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Deletes a document.</summary>
/// <param name="documents">The documents.</param>
/// <param name="guard">The guard.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class DeleteDocumentCommandHandler(IRepository<TechnicalDocument> documents, DocumentGuard guard, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDocumentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await guard.GetEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(document.Status, PlmVocabulary.DocumentApproved, StringComparison.Ordinal))
        {
            throw PlmErrors.DocumentApprovedCannotDelete();
        }

        documents.Remove(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
