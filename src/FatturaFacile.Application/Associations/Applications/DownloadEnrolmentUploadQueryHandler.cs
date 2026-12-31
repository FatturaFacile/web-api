// <copyright file="DownloadEnrolmentUploadQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Handles <see cref="DownloadEnrolmentUploadQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="uploads">The uploads.</param>
/// <param name="files">The files.</param>
public sealed class DownloadEnrolmentUploadQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationEnrolmentUpload> uploads,
    IAssociationFileStore files)
    : IRequestHandler<DownloadEnrolmentUploadQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(DownloadEnrolmentUploadQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(DownloadEnrolmentUploadQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var upload = await uploads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Upload not found.");
        var content = await files.ReadAsync(upload.Path, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("File not found.");
        return new AssociationFileDto(content, upload.MimeType ?? "application/octet-stream", upload.OriginalName);
    }
}
