// <copyright file="DeleteRfqAttachmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="DeleteRfqAttachmentCommand"/>.
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="finder">The attachment finder.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="storage">The file storage.</param>
public sealed class DeleteRfqAttachmentCommandHandler(RfqWorkspace workspace, RfqAttachmentFinder finder, IRepository<RfqAttachment> attachments, RfqFileStorage storage)
    : IRequestHandler<DeleteRfqAttachmentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRfqAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteRfqAttachmentCommand request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.RfqId, cancellationToken).ConfigureAwait(false);
        var attachment = await finder.RequireAsync(rfq.Id, request.AttachmentId, supplierVisibleOnly: false, cancellationToken).ConfigureAwait(false);
        await storage.DeleteAsync(attachment.StoragePath, cancellationToken).ConfigureAwait(false);
        attachments.Remove(attachment);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
