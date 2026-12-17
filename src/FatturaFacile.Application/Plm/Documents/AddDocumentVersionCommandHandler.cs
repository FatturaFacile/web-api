// <copyright file="AddDocumentVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Stores a new version; an approved document returns to draft.</summary>
/// <param name="documents">The documents.</param>
/// <param name="guard">The guard.</param>
/// <param name="vault">The vault.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class AddDocumentVersionCommandHandler(IRepository<TechnicalDocument> documents, DocumentGuard guard, DocumentVault vault, DocumentReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<AddDocumentVersionCommand, DocumentDto>
{
    /// <inheritdoc/>
    public Task<DocumentDto> Handle(AddDocumentVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentDto> HandleCoreAsync(AddDocumentVersionCommand request, CancellationToken cancellationToken)
    {
        var document = await guard.GetEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(document.Status, PlmVocabulary.DocumentInReview, StringComparison.Ordinal))
        {
            throw PlmErrors.DocumentInReview();
        }

        await vault.AddAsync(document, request.File!, request.ChangeNote.Value, cancellationToken).ConfigureAwait(false);
        if (string.Equals(document.Status, PlmVocabulary.DocumentApproved, StringComparison.Ordinal))
        {
            document.Status = PlmVocabulary.Draft;
            document.DecidedBy = null;
            document.DecidedAt = null;
            document.DecisionComment = null;
        }

        documents.Update(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
