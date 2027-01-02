// <copyright file="AttachReimbursementProofCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Stores a proof of a reimbursement that is not paid yet.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="reimbursements">The reimbursements.</param>
/// <param name="attachments">The proofs.</param>
/// <param name="files">The private store.</param>
/// <param name="tenants">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AttachReimbursementProofCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationReimbursement> reimbursements,
    IRepository<AssociationReimbursementAttachment> attachments,
    IAssociationFileStore files,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AttachReimbursementProofCommand, ReimbursementAttachmentDto>
{
    /// <inheritdoc/>
    public Task<ReimbursementAttachmentDto> Handle(AttachReimbursementProofCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReimbursementAttachmentDto> HandleCoreAsync(AttachReimbursementProofCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var reimbursement = await reimbursements.GetByIdAsync(request.ReimbursementId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Reimbursement not found.");
        if (string.Equals(reimbursement.Status, ReimbursementRules.Paid, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.reimbursement_locked", "This reimbursement can no longer be changed.");
        }

        var content = request.Content!.Value;
        var (name, path) = AssociationInput.Upload(tenants.TenantId, "reimbursements", request.FileName);
        var row = new AssociationReimbursementAttachment
        {
            ReimbursementId = reimbursement.Id,
            OriginalName = name,
            Path = path,
            MimeType = request.ContentType,
            Size = content.Length,
        };
        await files.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
        await attachments.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReimbursementMapping.ToDto(row);
    }
}
