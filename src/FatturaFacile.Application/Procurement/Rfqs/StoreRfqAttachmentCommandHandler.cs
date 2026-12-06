// <copyright file="StoreRfqAttachmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="StoreRfqAttachmentCommand"/> (Laravel "RfqAttachmentStorageService::storeRfqAttachment").
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="storage">The file storage.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class StoreRfqAttachmentCommandHandler(
    RfqWorkspace workspace,
    IRepository<RfqAttachment> attachments,
    RfqFileStorage storage,
    ITenantProvider tenants)
    : IRequestHandler<StoreRfqAttachmentCommand, RfqAttachmentDto>
{
    /// <inheritdoc/>
    public Task<RfqAttachmentDto> Handle(StoreRfqAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var file = request.File ?? throw new ArgumentException("The command has no file.", nameof(request));
        return HandleCoreAsync(request, file, cancellationToken);
    }

    private async Task<RfqAttachmentDto> HandleCoreAsync(StoreRfqAttachmentCommand request, RfqFile file, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.RfqId, cancellationToken).ConfigureAwait(false);
        var stored = await storage.SaveAsync(RfqFileStorage.DirectoryOf(tenants.TenantId, rfq.Id), file, cancellationToken).ConfigureAwait(false);
        var attachment = new RfqAttachment(rfq.Id, stored.FileName, stored.MimeType, stored.SizeBytes, stored.Path, stored.Sha256);
        attachment.AssignTenant(tenants.TenantId);
        attachment.SetVisibility(request.IsVisibleToSuppliers);
        await attachments.AddAsync(attachment, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        return RfqAssembler.MapAttachment(attachment);
    }
}
