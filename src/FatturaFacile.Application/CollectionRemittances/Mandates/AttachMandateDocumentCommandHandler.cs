// <copyright file="AttachMandateDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.CollectionRemittances;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Handles <see cref="AttachMandateDocumentCommand"/>; a draft then waits for its activation.</summary>
/// <param name="store">The mandate reader and rules.</param>
/// <param name="files">The private file store.</param>
/// <param name="time">The clock.</param>
public sealed class AttachMandateDocumentCommandHandler(MandateStore store, ITreasuryFileStore files, TimeProvider time)
    : IRequestHandler<AttachMandateDocumentCommand, MandateDto>
{
    /// <inheritdoc/>
    public Task<MandateDto> Handle(AttachMandateDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MandateDto> HandleCoreAsync(AttachMandateDocumentCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (MandateStatuses.IsClosed(mandate.Status))
        {
            throw CollectionErrors.MandateNotEditable(mandate.Status);
        }

        var document = request.Document!;
        var path = $"collection-remittances/mandates/{mandate.TenantId:N}/{mandate.Id:N}-{TreasuryUploadRules.SafeName(document.FileName)}";
        await files.SaveAsync(path, document.Content, cancellationToken).ConfigureAwait(false);
        mandate.SignedMandateDocumentPath = path;
        mandate.SignedMandateDocumentSha256 = Convert.ToHexStringLower(SHA256.HashData(document.Content.Span));
        mandate.SignedAt = request.SignedAt.Value ?? mandate.SignedAt ?? DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        if (string.Equals(mandate.Status, MandateStatuses.Draft, StringComparison.Ordinal))
        {
            mandate.Status = MandateStatuses.PendingSignature;
        }

        return await store.SaveAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
