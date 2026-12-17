// <copyright file="GenerateCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Evidence;
using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>Handles <see cref="GenerateCertificateCommand"/>.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="renderer">The renderer.</param>
/// <param name="store">The file store.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateCertificateCommandHandler(
    InspectionBook book,
    IRepository<QualityCertificate> certificates,
    CertificateRenderer renderer,
    IQualityEvidenceStore store,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    ITenantCalendar calendar,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<GenerateCertificateCommand, CertificateDto>
{
    private const string DefaultType = "3.1";

    /// <inheritdoc />
    public Task<CertificateDto> Handle(GenerateCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CertificateDto> HandleCoreAsync(GenerateCertificateCommand request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireAsync(request.InspectionId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(inspection.Status, QualityInspectionVocabulary.Completed, StringComparison.Ordinal)
            || inspection.Result is not (QualityInspectionVocabulary.Pass or QualityInspectionVocabulary.ConditionalPass))
        {
            throw InspectionErrors.InspectionNotReleased();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "COA-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await certificates.ListAsync(c => c.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        var certificate = new QualityCertificate
        {
            Number = ReturnsNumbering.Following(stem, used.Select(c => c.Number)),
            InspectionId = inspection.Id,
            CertificateType = request.CertificateType.Value ?? DefaultType,
            Locale = request.Locale.Value!,
            DeliveryNoteId = request.DeliveryNoteId.Value,
            GeneratedBy = currentUser.UserId,
            GeneratedAt = clock.UtcNow,
        };

        var measurements = await book.MeasurementsAsync(inspection, cancellationToken).ConfigureAwait(false);
        var content = await renderer.RenderAsync(certificate, inspection, measurements, cancellationToken).ConfigureAwait(false);
        certificate.FilePath = $"{inspection.TenantId:N}/certificates/{Guid.CreateVersion7():N}.pdf";
        certificate.FileSize = content.Length;
        await store.SaveAsync(certificate.FilePath, content, cancellationToken).ConfigureAwait(false);
        await certificates.AddAsync(certificate, cancellationToken).ConfigureAwait(false);
        await book.AuditAsync("QI_CERTIFICATE_GENERATED", inspection, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CertificateDto>(certificate);
    }
}
