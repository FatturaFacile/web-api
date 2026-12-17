// <copyright file="AttachInspectionEvidenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Application.Quality.Evidence;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Handles <see cref="AttachInspectionEvidenceCommand"/>.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="planBook">The control plan book.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="measurements">The measurements.</param>
/// <param name="store">The file store.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AttachInspectionEvidenceCommandHandler(
    InspectionBook book,
    ControlPlanBook planBook,
    IRepository<QualityInspection> inspections,
    IRepository<QualityInspectionMeasurement> measurements,
    IQualityEvidenceStore store,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<AttachInspectionEvidenceCommand, InspectionDto>
{
    /// <inheritdoc />
    public Task<InspectionDto> Handle(AttachInspectionEvidenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionDto> HandleCoreAsync(AttachInspectionEvidenceCommand request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var parameters = await planBook.ParametersAsync(inspection.ControlPlanId, cancellationToken).ConfigureAwait(false);
        var parameter = parameters.FirstOrDefault(p => p.Id == request.ParameterId.Value) ?? throw InspectionErrors.ParameterNotInPlan();
        if (parameter.CheckType is not (QualityInspectionVocabulary.PhotoCheck or QualityInspectionVocabulary.DocumentCheck))
        {
            throw InspectionErrors.ParameterTakesNoFile();
        }

        var sample = request.SampleIndex.Value ?? 1;
        if (sample > Math.Max(1, inspection.SampleSize))
        {
            throw InspectionErrors.SampleOutOfRange();
        }

        var file = request.File!;
        var path = $"{inspection.TenantId:N}/inspections/{inspection.Id:N}/{Guid.CreateVersion7():N}.{EvidenceFormats.Extension(file.FileName)}";
        await store.SaveAsync(path, file.Content, cancellationToken).ConfigureAwait(false);

        var recorded = (await book.MeasurementsAsync(inspection, cancellationToken).ConfigureAwait(false)).ToList();
        var measurement = recorded.Find(m => m.ParameterId == parameter.Id && m.SampleIndex == sample);
        if (measurement is null)
        {
            measurement = new QualityInspectionMeasurement { InspectionId = inspection.Id, ParameterId = parameter.Id, SampleIndex = sample };
            await measurements.AddAsync(measurement, cancellationToken).ConfigureAwait(false);
            recorded.Add(measurement);
        }
        else
        {
            measurements.Update(measurement);
        }

        measurement.Passed = true;
        measurement.Note = request.Note.Value;
        measurement.AttachmentPath = path;
        measurement.AttachmentName = EvidenceFormats.SafeName(file.FileName);
        measurement.AttachmentMime = EvidenceFormats.MimeTypeOf(file.FileName);

        if (string.Equals(inspection.Status, QualityInspectionVocabulary.Pending, StringComparison.Ordinal))
        {
            inspection.Status = QualityInspectionVocabulary.InProgress;
            inspection.InspectorId ??= currentUser.UserId;
            inspection.InspectedAt ??= clock.UtcNow;
            inspections.Update(inspection);
        }

        await book.AuditAsync("QI_EVIDENCE_ADDED", inspection, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeDetailAsync(inspection, recorded, cancellationToken).ConfigureAwait(false);
    }
}
