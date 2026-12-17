// <copyright file="SubmitDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Submits a document.</summary>
/// <param name="documents">The documents.</param>
/// <param name="guard">The guard.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class SubmitDocumentCommandHandler(IRepository<TechnicalDocument> documents, DocumentGuard guard, DocumentReader reader, ICurrentUserService currentUser, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitDocumentCommand, DocumentDto>
{
    /// <inheritdoc/>
    public Task<DocumentDto> Handle(SubmitDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentDto> HandleCoreAsync(SubmitDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await guard.GetEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(document.Status, PlmVocabulary.Draft, StringComparison.Ordinal) || document.CurrentVersion < 1)
        {
            throw PlmErrors.DocumentNotDraft();
        }

        document.Status = PlmVocabulary.DocumentInReview;
        DocumentTrail.Append(document, "submitted", currentUser.UserId, clock.UtcNow);
        documents.Update(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
