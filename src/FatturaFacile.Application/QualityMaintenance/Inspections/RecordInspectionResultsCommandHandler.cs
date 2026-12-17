// <copyright file="RecordInspectionResultsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Instruments;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Records and evaluates results; overdue, quarantined and retired instruments are refused.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="results">The results.</param>
/// <param name="instruments">The instruments.</param>
/// <param name="records">The non-conformity book, used for the company date.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordInspectionResultsCommandHandler(
    InspectionBook book,
    IRepository<QmcInspection> inspections,
    IRepository<QmcInspectionResult> results,
    IRepository<QualityInstrument> instruments,
    NonconformityBook records,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordInspectionResultsCommand, InspectionDto>
{
    /// <inheritdoc/>
    public Task<InspectionDto> Handle(RecordInspectionResultsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionDto> HandleCoreAsync(RecordInspectionResultsCommand request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var inputs = request.Results.Value!;
        var shared = request.InstrumentId.Value;
        await CheckInstrumentsAsync(inputs.Select(x => x.InstrumentId).Append(shared), cancellationToken).ConfigureAwait(false);

        var rows = (await book.ResultsAsync(inspection.Id, cancellationToken).ConfigureAwait(false))
            .ToDictionary(x => x.CharacteristicCode, StringComparer.Ordinal);
        foreach (var input in inputs)
        {
            if (!rows.TryGetValue(input.CharacteristicCode!, out var row))
            {
                throw QmcErrors.UnknownCharacteristic(input.CharacteristicCode!);
            }

            var outcome = ToleranceEvaluator.Evaluate(row, input);
            row.MeasuredValue = string.Equals(row.InspectionType, QmcVocabulary.Quantitative, StringComparison.Ordinal) ? input.MeasuredValue : null;
            row.DefectCount = string.Equals(row.InspectionType, QmcVocabulary.Attribute, StringComparison.Ordinal) ? input.DefectCount : null;
            row.QualitativeResult = string.Equals(row.InspectionType, QmcVocabulary.Qualitative, StringComparison.Ordinal) ? input.QualitativeResult : null;
            row.Outcome = outcome;
            row.InstrumentId = input.InstrumentId ?? shared;
            row.MeasuredAt = outcome is null ? null : input.MeasuredAt ?? records.UtcNow;
            row.Notes = input.Notes;
            results.Update(row);
        }

        inspection.Status = QmcVocabulary.InProgress;
        inspection.InspectorId ??= records.UserId;
        inspection.InspectedAt ??= records.UtcNow;
        inspection.InstrumentId = shared ?? inspection.InstrumentId;
        inspections.Update(inspection);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(inspection, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckInstrumentsAsync(IEnumerable<Guid?> ids, CancellationToken cancellationToken)
    {
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        foreach (var id in ids.OfType<Guid>().Distinct())
        {
            var instrument = await instruments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QmcErrors.InstrumentUnknown();
            var status = InstrumentBook.CalibrationStatus(instrument, today);
            if (status is not ("valid" or "due_soon"))
            {
                throw QmcErrors.InstrumentNotCalibrated(instrument.Code, status);
            }
        }
    }
}
