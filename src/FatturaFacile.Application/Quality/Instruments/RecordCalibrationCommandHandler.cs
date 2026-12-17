// <copyright file="RecordCalibrationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Handles <see cref="RecordCalibrationCommand"/>.</summary>
/// <param name="book">The instrument book.</param>
/// <param name="instruments">The instruments.</param>
/// <param name="calibrations">The calibrations.</param>
/// <param name="records">The non-conformity book.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordCalibrationCommandHandler(InstrumentBook book, IRepository<QualityInstrument> instruments, IRepository<QualityCalibration> calibrations, NonconformityBook records, IMapper mapper, IUnitOfWork unitOfWork) : IRequestHandler<RecordCalibrationCommand, CalibrationDto>
{
    /// <inheritdoc/>
    public Task<CalibrationDto> Handle(RecordCalibrationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CalibrationDto> HandleCoreAsync(RecordCalibrationCommand request, CancellationToken cancellationToken)
    {
        var instrument = await book.RequireAsync(request.InstrumentId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(instrument.Status, QualityVocabulary.RetiredStatus, StringComparison.Ordinal))
        {
            throw QualityErrors.InstrumentRetired();
        }

        InstrumentRules.CheckConformity(request, instrument.Tolerance);
        var day = request.CalibratedOn.Value!.Value;
        var calibration = new QualityCalibration
        {
            InstrumentId = instrument.Id,
            CalibratedOn = day,
            NextDueOn = request.NextDueOn.Value ?? day.AddDays(instrument.CalibrationIntervalDays),
            Result = request.Result.Value!,
            AsFoundError = request.AsFoundError.Value,
            AsLeftError = request.AsLeftError.Value,
            Laboratory = request.Laboratory.Value,
            ExpandedUncertainty = request.ExpandedUncertainty.Value,
            CoverageFactor = request.CoverageFactor.Value,
            ReferenceStandard = request.ReferenceStandard.Value,
            TraceabilityReference = request.TraceabilityReference.Value,
            DecisionRule = request.DecisionRule.Value,
            CertificateNumber = request.CertificateNumber.Value,
            PerformedBy = records.UserId,
            Notes = request.Notes.Value,
        };
        var failed = string.Equals(calibration.Result, QualityVocabulary.OutOfTolerance, StringComparison.Ordinal);

        // A back-dated certificate is kept in the history without moving the due date.
        if (instrument.LastCalibratedOn is not { } last || day >= last)
        {
            instrument.LastCalibratedOn = day;
            instrument.NextDueOn = calibration.NextDueOn;
            instrument.Status = failed ? QualityVocabulary.QuarantinedStatus : QualityVocabulary.ActiveStatus;
            instruments.Update(instrument);
        }

        if (failed)
        {
            calibration.NonconformityId = await RaiseAsync(request, instrument.Code, day, cancellationToken).ConfigureAwait(false);
        }

        await calibrations.AddAsync(calibration, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["result"] = calibration.Result, ["next_due_on"] = calibration.NextDueOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) };
        await records.Journal.AuditAsync("QMS_INSTRUMENT_CALIBRATED", nameof(QualityCalibration), calibration.Id, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CalibrationDto>(calibration);
    }

    private async Task<Guid> RaiseAsync(RecordCalibrationCommand request, string code, DateOnly day, CancellationToken cancellationToken)
    {
        var date = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var record = new QualityNonconformity
        {
            Title = request.NonconformityTitle.Replace(":code", code, StringComparison.Ordinal),
            Description = request.NonconformityDescription.Replace(":code", code, StringComparison.Ordinal).Replace(":date", date, StringComparison.Ordinal),
            Source = "internal",
            Severity = QualityVocabulary.Major,
            DetectedAt = day,
            DetectedBy = records.UserId,
        };
        await records.RegisterAsync(record, cancellationToken).ConfigureAwait(false);
        return record.Id;
    }
}
