// <copyright file="GetCertificateFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Evidence;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>Handles <see cref="GetCertificateFileQuery"/>.</summary>
/// <param name="certificates">The certificates.</param>
/// <param name="store">The file store.</param>
public sealed class GetCertificateFileQueryHandler(IRepository<QualityCertificate> certificates, IQualityEvidenceStore store)
    : IRequestHandler<GetCertificateFileQuery, CertificateDownload>
{
    /// <inheritdoc />
    public Task<CertificateDownload> Handle(GetCertificateFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CertificateDownload> HandleCoreAsync(GetCertificateFileQuery request, CancellationToken cancellationToken)
    {
        var certificate = await certificates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw InspectionErrors.CertificateNotFound();
        var content = await store.ReadAsync(certificate.FilePath, cancellationToken).ConfigureAwait(false) ?? throw InspectionErrors.CertificateNotFound();
        return new CertificateDownload(certificate.Number + ".pdf", content);
    }
}
