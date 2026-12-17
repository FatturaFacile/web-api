// <copyright file="DecideDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Records the decision of an approver.</summary>
/// <param name="documents">The documents.</param>
/// <param name="guard">The guard.</param>
/// <param name="access">The access.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class DecideDocumentCommandHandler(IRepository<TechnicalDocument> documents, DocumentGuard guard, PlmApprovalAccess access, DocumentReader reader, ICurrentUserService currentUser, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<DecideDocumentCommand, DocumentDto>
{
    /// <inheritdoc/>
    public Task<DocumentDto> Handle(DecideDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentDto> HandleCoreAsync(DecideDocumentCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var document = await guard.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(document.Status, PlmVocabulary.DocumentInReview, StringComparison.Ordinal))
        {
            throw PlmErrors.DocumentNotInReview();
        }

        var approve = string.Equals(request.Decision.Value, "approve", StringComparison.Ordinal);
        document.Status = approve ? PlmVocabulary.DocumentApproved : PlmVocabulary.Draft;
        document.DecidedBy = currentUser.UserId;
        document.DecidedAt = clock.UtcNow;
        document.DecisionComment = request.Comment.Value;
        DocumentTrail.Append(document, approve ? "approved" : "rejected", currentUser.UserId, clock.UtcNow, request.Comment.Value);
        documents.Update(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
