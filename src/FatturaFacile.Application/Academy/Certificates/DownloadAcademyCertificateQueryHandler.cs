// <copyright file="DownloadAcademyCertificateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Repositories;
using MediatR;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;

namespace FatturaFacile.Application.Academy.Certificates;

/// <summary>
/// Handles <see cref="DownloadAcademyCertificateQuery"/>. The wording comes from the translated texts of the track.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="tracks">The tracks.</param>
/// <param name="encoder">The QR code encoder.</param>
public sealed class DownloadAcademyCertificateQueryHandler(
    AcademyLearner learner,
    IRepository<AcademyCertificate> certificates,
    IRepository<AcademyLearningTrack> tracks,
    IQrCodeEncoder encoder)
    : IRequestHandler<DownloadAcademyCertificateQuery, AcademyCertificateFile>
{
    /// <inheritdoc/>
    public Task<AcademyCertificateFile> Handle(DownloadAcademyCertificateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AcademyCertificateFile> HandleCoreAsync(DownloadAcademyCertificateQuery query, CancellationToken cancellationToken)
    {
        var tenantId = learner.RequireTenantId();
        var userId = learner.RequireUserId();
        var found = await certificates
            .ListAsync(c => c.TenantId == tenantId && c.UserId == userId && c.TrackId == query.TrackId, cancellationToken)
            .ConfigureAwait(false);
        if (found.Count == 0)
        {
            throw AcademyErrors.NotCompleted();
        }

        var certificate = found[0];
        var track = await tracks.GetByIdAsync(certificate.TrackId, cancellationToken).ConfigureAwait(false) ?? throw AcademyErrors.Track();
        var locale = learner.Locale(query.Locale);
        var address = query.VerificationBaseAddress + Uri.EscapeDataString(certificate.CertificateCode);
        CertificateLine[] lines =
        [
            new(track.Text("certificate_heading", locale), 34, 505),
            new(track.Text("certificate_awarded_to", locale), 15, 462),
            new(certificate.HolderName, 26, 424),
            new(track.Text("certificate_body", locale), 15, 388),
            new(track.Text("title", locale), 26, 348),
            new(string.Create(CultureInfo.InvariantCulture, $"{certificate.IssuedAt:yyyy-MM-dd} · XP {certificate.TotalXp}"), 15, 314),
            new(track.Text("certificate_verify_label", locale), 13, 138),
            new(certificate.CertificateCode, 13, 114),
            new(address, 11, 92),
        ];
        var content = AcademyCertificatePdfWriter.Write(lines, encoder.Encode(address));
        return new AcademyCertificateFile(content, $"academy-certificate-{certificate.CertificateCode}.pdf");
    }
}
