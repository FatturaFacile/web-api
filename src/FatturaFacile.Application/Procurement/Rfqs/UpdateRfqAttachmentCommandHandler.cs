// <copyright file="UpdateRfqAttachmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="UpdateRfqAttachmentCommand"/>.
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="finder">The attachment finder.</param>
/// <param name="attachments">The attachment repository.</param>
public sealed class UpdateRfqAttachmentCommandHandler(RfqWorkspace workspace, RfqAttachmentFinder finder, IRepository<RfqAttachment> attachments)
    : IRequestHandler<UpdateRfqAttachmentCommand, RfqAttachmentDto>
{
    /// <inheritdoc/>
    public Task<RfqAttachmentDto> Handle(UpdateRfqAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqAttachmentDto> HandleCoreAsync(UpdateRfqAttachmentCommand request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.RfqId, cancellationToken).ConfigureAwait(false);
        var attachment = await finder.RequireAsync(rfq.Id, request.AttachmentId, supplierVisibleOnly: false, cancellationToken).ConfigureAwait(false);
        attachment.SetVisibility(request.IsVisibleToSuppliers ?? attachment.IsVisibleToSuppliers);
        attachments.Update(attachment);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        return RfqAssembler.MapAttachment(attachment);
    }
}
