// <copyright file="VerifyAcademyCertificateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Academy.Certificates;

/// <summary>
/// Handles <see cref="VerifyAcademyCertificateQuery"/>. It reads across tenants on purpose: the verifier has no account.
/// </summary>
/// <param name="certificates">The certificates of every tenant.</param>
/// <param name="tracks">The tracks of the shared catalogue.</param>
/// <param name="tenantTracks">The tracks of every tenant, for a certificate of a tenant track.</param>
public sealed class VerifyAcademyCertificateQueryHandler(
    ICrossTenantReader<AcademyCertificate> certificates,
    IRepository<AcademyLearningTrack> tracks,
    ICrossTenantReader<AcademyLearningTrack> tenantTracks)
    : IRequestHandler<VerifyAcademyCertificateQuery, AcademyCertificateVerificationDto>
{
    /// <inheritdoc/>
    public Task<AcademyCertificateVerificationDto> Handle(VerifyAcademyCertificateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AcademyCertificateVerificationDto> HandleCoreAsync(VerifyAcademyCertificateQuery query, CancellationToken cancellationToken)
    {
        var code = query.CertificateCode.Trim().ToUpperInvariant();
        var found = await certificates.ListAsync(c => c.CertificateCode == code, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            throw AcademyErrors.Certificate();
        }

        var certificate = found[0];
        var track = await tracks.GetByIdAsync(certificate.TrackId, cancellationToken).ConfigureAwait(false);
        if (track is null)
        {
            var owned = await tenantTracks
                .ListAsync(t => t.Id == certificate.TrackId && t.TenantId == certificate.TenantId, cancellationToken)
                .ConfigureAwait(false);
            track = owned.Count > 0 ? owned[0] : throw AcademyErrors.Certificate();
        }

        return new AcademyCertificateVerificationDto(
            Valid: true,
            certificate.CertificateCode,
            certificate.HolderName,
            track.Code,
            track.Text("title", AcademyLocales.FromInput(query.Locale)),
            certificate.TotalXp,
            certificate.IssuedAt);
    }
}
