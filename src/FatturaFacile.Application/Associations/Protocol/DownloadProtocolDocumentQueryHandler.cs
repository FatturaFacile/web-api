// <copyright file="DownloadProtocolDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>Handles <see cref="DownloadProtocolDocumentQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="entries">The protocol entries.</param>
/// <param name="files">The private file store.</param>
public sealed class DownloadProtocolDocumentQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProtocolEntry> entries,
    IAssociationFileStore files)
    : IRequestHandler<DownloadProtocolDocumentQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(DownloadProtocolDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(DownloadProtocolDocumentQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var entry = await entries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Protocol entry not found.");
        var content = (entry.Path is { Length: > 0 } path ? await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) : null)
            ?? throw AssociationErrors.NotFound("File not found.");
        return new AssociationFileDto(content, entry.MimeType ?? "application/octet-stream", entry.OriginalName ?? entry.Number);
    }
}
