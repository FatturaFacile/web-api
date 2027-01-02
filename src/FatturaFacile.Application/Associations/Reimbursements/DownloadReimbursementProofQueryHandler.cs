// <copyright file="DownloadReimbursementProofQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Reads a proof from the private store.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="attachments">The proofs.</param>
/// <param name="files">The private store.</param>
public sealed class DownloadReimbursementProofQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationReimbursementAttachment> attachments,
    IAssociationFileStore files)
    : IRequestHandler<DownloadReimbursementProofQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(DownloadReimbursementProofQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(DownloadReimbursementProofQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var row = await attachments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Attachment not found.");
        var content = await files.ReadAsync(row.Path, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("File not found.");
        return new AssociationFileDto(content, row.MimeType ?? "application/octet-stream", row.OriginalName);
    }
}
