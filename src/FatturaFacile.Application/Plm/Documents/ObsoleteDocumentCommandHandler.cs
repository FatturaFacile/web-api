// <copyright file="ObsoleteDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Retires a document.</summary>
/// <param name="documents">The documents.</param>
/// <param name="guard">The guard.</param>
/// <param name="access">The access.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ObsoleteDocumentCommandHandler(IRepository<TechnicalDocument> documents, DocumentGuard guard, PlmApprovalAccess access, DocumentReader reader, ICurrentUserService currentUser, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ObsoleteDocumentCommand, DocumentDto>
{
    /// <inheritdoc/>
    public Task<DocumentDto> Handle(ObsoleteDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentDto> HandleCoreAsync(ObsoleteDocumentCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var document = await guard.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(document.Status, PlmVocabulary.DocumentApproved, StringComparison.Ordinal))
        {
            throw PlmErrors.DocumentNotApproved();
        }

        document.Status = PlmVocabulary.Obsolete;
        DocumentTrail.Append(document, "obsoleted", currentUser.UserId, clock.UtcNow);
        documents.Update(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
