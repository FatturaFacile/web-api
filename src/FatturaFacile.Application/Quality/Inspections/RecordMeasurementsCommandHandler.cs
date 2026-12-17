// <copyright file="RecordMeasurementsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Handles <see cref="RecordMeasurementsCommand"/>; a failure raises a non-conformity.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="holds">The lot quarantine.</param>
/// <param name="planBook">The plan book.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="measurements">The measurements.</param>
/// <param name="records">The non-conformity book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordMeasurementsCommandHandler(
    InspectionBook book,
    InspectionLotHolds holds,
    ControlPlanBook planBook,
    IRepository<QualityInspection> inspections,
    IRepository<QualityInspectionMeasurement> measurements,
    NonconformityBook records,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordMeasurementsCommand, InspectionDto>
{
    /// <inheritdoc />
    public Task<InspectionDto> Handle(RecordMeasurementsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Is(QualityCheckParameter parameter, string type) => string.Equals(parameter.CheckType, type, StringComparison.Ordinal);

    private static void Apply(QualityInspectionMeasurement measurement, QualityCheckParameter parameter, MeasurementLine line)
    {
        decimal? value = null;
        var passed = line.Passed.Value;
        if (Is(parameter, QualityInspectionVocabulary.Quantitative))
        {
            value = line.MeasuredValue.Value ?? throw InspectionErrors.MeasuredValueRequired();
            passed = !(value < parameter.LowerLimit) && !(value > parameter.UpperLimit);
        }
        else if (Is(parameter, QualityInspectionVocabulary.PassFail))
        {
            passed = passed ?? throw InspectionErrors.PassFailRequired();
        }
        else
        {
            if (measurement.AttachmentPath is null && passed != false)
            {
                throw InspectionErrors.EvidenceFileRequired();
            }

            passed ??= true;
        }

        measurement.MeasuredValue = value;
        measurement.Passed = passed;
        measurement.Note = line.Note.Value ?? measurement.Note;
    }

    private async Task<InspectionDto> HandleCoreAsync(RecordMeasurementsCommand request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var parameters = (await planBook.ParametersAsync(inspection.ControlPlanId, cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var recorded = (await book.MeasurementsAsync(inspection, cancellationToken).ConfigureAwait(false)).ToDictionary(m => (m.ParameterId, m.SampleIndex));

        foreach (var line in request.Measurements.Value!)
        {
            if (!parameters.TryGetValue(line.ParameterId.Value!.Value, out var parameter))
            {
                throw InspectionErrors.ParameterNotInPlan();
            }

            var sample = line.SampleIndex.Value ?? 1;
            if (sample > Math.Max(1, inspection.SampleSize))
            {
                throw InspectionErrors.SampleOutOfRange();
            }

            if (recorded.TryGetValue((parameter.Id, sample), out var measurement))
            {
                Apply(measurement, parameter, line);
                measurements.Update(measurement);
            }
            else
            {
                measurement = new QualityInspectionMeasurement { InspectionId = inspection.Id, ParameterId = parameter.Id, SampleIndex = sample };
                Apply(measurement, parameter, line);
                await measurements.AddAsync(measurement, cancellationToken).ConfigureAwait(false);
                recorded.Add((parameter.Id, sample), measurement);
            }
        }

        inspection.Status = QualityInspectionVocabulary.InProgress;
        inspection.InspectorId ??= records.UserId;
        inspection.InspectedAt ??= records.UtcNow;
        if (request.Complete.Value == true)
        {
            await CompleteAsync(inspection, parameters, [.. recorded.Values], request.FailureTitle, cancellationToken).ConfigureAwait(false);
        }

        inspections.Update(inspection);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeDetailAsync(inspection, recorded.Values, cancellationToken).ConfigureAwait(false);
    }

    private async Task CompleteAsync(
        QualityInspection inspection,
        Dictionary<Guid, QualityCheckParameter> parameters,
        IReadOnlyList<QualityInspectionMeasurement> recorded,
        string failureTitle,
        CancellationToken cancellationToken)
    {
        var missing = parameters.Values.Where(p => recorded.All(m => m.ParameterId != p.Id)).OrderBy(p => p.Sequence).Select(p => p.Name).ToList();
        if (missing.Count > 0)
        {
            throw InspectionErrors.MeasurementsIncomplete(string.Join(", ", missing));
        }

        var failed = recorded.Where(m => m.Passed == false).ToList();
        var critical = failed.Exists(m => parameters.TryGetValue(m.ParameterId, out var p) && p.IsCritical);
        var failedUnits = failed.Select(m => m.SampleIndex).Distinct().Count();
        var accepted = !critical && failedUnits <= (inspection.AcceptNumber ?? 0);

        inspection.Status = QualityInspectionVocabulary.Completed;
        inspection.Result = accepted ? QualityInspectionVocabulary.Pass : QualityInspectionVocabulary.Fail;
        inspection.CompletedAt = records.UtcNow;
        inspection.BlocksRelease = !accepted;

        if (accepted)
        {
            await holds.ReleaseLotAsync(inspection, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var record = new QualityNonconformity
            {
                Title = failureTitle,
                Description = string.Create(CultureInfo.InvariantCulture, $"{inspection.Number}: {failedUnits}/{inspection.SampleSize}"),
                Source = string.Equals(inspection.TriggerStage, QualityInspectionVocabulary.InboundGoodsReceipt, StringComparison.Ordinal) ? "supplier" : "internal",
                Severity = critical ? QualityVocabulary.Critical : QualityVocabulary.Major,
                DetectedAt = await records.TodayAsync(cancellationToken).ConfigureAwait(false),
                DetectedBy = records.UserId,
                ContactId = inspection.SupplierId ?? inspection.CustomerId,
                ProductId = inspection.ProductId,
                StockLotId = inspection.LotId,
                LotNumber = inspection.LotCode,
                AffectedQuantity = inspection.LotQuantity,
                InspectionId = inspection.Id,
                SupplierId = inspection.SupplierId,
                CustomerId = inspection.CustomerId,
                SerialNumber = inspection.SerialNumber,
            };
            record.EnsureIdentity();
            await records.RegisterAsync(record, cancellationToken).ConfigureAwait(false);
            inspection.NonconformityId = record.Id;
        }

        await book.AuditAsync("QI_INSPECTION_COMPLETED", inspection, cancellationToken).ConfigureAwait(false);
    }
}
