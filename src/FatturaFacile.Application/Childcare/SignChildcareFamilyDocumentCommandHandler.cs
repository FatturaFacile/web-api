// <copyright file="SignChildcareFamilyDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="SignChildcareFamilyDocumentCommand"/>.</summary>
/// <param name="family">The family behind the token.</param>
/// <param name="documents">The documents.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignChildcareFamilyDocumentCommandHandler(
    ChildcareFamilyAccess family,
    IRepository<ChildcareChildDocument> documents,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SignChildcareFamilyDocumentCommand, ChildcareFamilySignedDocumentDto>
{
    /// <inheritdoc/>
    public Task<ChildcareFamilySignedDocumentDto> Handle(SignChildcareFamilyDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareFamilySignedDocumentDto> HandleCoreAsync(SignChildcareFamilyDocumentCommand request, CancellationToken cancellationToken)
    {
        var guardian = await family.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var document = await documents.GetByIdAsync(request.DocumentId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        _ = await family.ChildAsync(guardian.Id, document.ChildId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(document.Status, ChildcareDocumentStatuses.SignedByGuardian, StringComparison.Ordinal))
        {
            throw ChildcareErrors.RuleViolation("childcare.already_signed", "The document is already signed.");
        }

        // The status is a concurrency token, so of two concurrent signatures one gets a conflict.
        document.Status = ChildcareDocumentStatuses.SignedByGuardian;
        document.SignedNameProtected = protector.Protect(request.SignedName!.Trim());
        document.SignedAt = timeProvider.GetUtcNow().UtcDateTime;
        document.SignedByContactId = guardian.Id;
        documents.Update(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ChildcareFamilySignedDocumentDto(document.Id, document.Status, document.SignedAt);
    }
}
