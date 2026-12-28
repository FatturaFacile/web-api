// <copyright file="DownloadCertificateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Handles <see cref="DownloadCertificateQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="files">The file store.</param>
public sealed class DownloadCertificateQueryHandler(AssociationCapabilityGate gate, IRepository<AssociationMedicalCertificate> certificates, IAssociationFileStore files) : IRequestHandler<DownloadCertificateQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(DownloadCertificateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(DownloadCertificateQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireHealthAsync(cancellationToken).ConfigureAwait(false);
        var certificate = await certificates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Certificate not found.");
        var content = certificate.Path is null ? null : await files.ReadAsync(certificate.Path, cancellationToken).ConfigureAwait(false);
        return content is null
            ? throw AssociationErrors.NotFound("Certificate file not found.")
            : new AssociationFileDto(content, certificate.MimeType ?? "application/octet-stream", certificate.OriginalName ?? "certificate");
    }
}
