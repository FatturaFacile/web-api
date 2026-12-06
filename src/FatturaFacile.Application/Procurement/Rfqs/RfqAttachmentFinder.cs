// <copyright file="RfqAttachmentFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Finds an attachment of an RFQ.
/// </summary>
/// <param name="attachments">The attachment repository.</param>
public sealed class RfqAttachmentFinder(IRepository<RfqAttachment> attachments)
{
    /// <summary>
    /// Finds a tracked attachment of an RFQ.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="attachmentId">The attachment.</param>
    /// <param name="supplierVisibleOnly">Whether only an attachment the suppliers can see counts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked attachment.</returns>
    /// <exception cref="EntityNotFoundException">The RFQ has no such attachment (404).</exception>
    public Task<RfqAttachment> RequireAsync(Guid rfqId, Guid attachmentId, bool supplierVisibleOnly, CancellationToken cancellationToken) =>
        RequireCoreAsync(rfqId, attachmentId, supplierVisibleOnly, cancellationToken);

    private static bool IsAvailable(RfqAttachment attachment, Guid rfqId, bool supplierVisibleOnly) =>
        attachment.RfqId == rfqId && (!supplierVisibleOnly || attachment.IsVisibleToSuppliers);

    private async Task<RfqAttachment> RequireCoreAsync(Guid rfqId, Guid attachmentId, bool supplierVisibleOnly, CancellationToken cancellationToken)
    {
        var attachment = await attachments.GetByIdAsync(attachmentId, cancellationToken).ConfigureAwait(false);
        return attachment is not null && IsAvailable(attachment, rfqId, supplierVisibleOnly)
            ? attachment
            : throw EntityNotFoundException.For(nameof(RfqAttachment), attachmentId);
    }
}
