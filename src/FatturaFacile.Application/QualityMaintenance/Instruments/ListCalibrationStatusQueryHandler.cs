// <copyright file="ListCalibrationStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Quality.Instruments;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Instruments;

/// <summary>Handles <see cref="ListCalibrationStatusQuery"/>.</summary>
/// <param name="instruments">The instruments.</param>
/// <param name="records">The non-conformity book, used for the company date.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCalibrationStatusQueryHandler(IRepository<QualityInstrument> instruments, NonconformityBook records, IGridQuery gridQuery) : IRequestHandler<ListCalibrationStatusQuery, GridResult<CalibrationStatusDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CalibrationStatusDto>> Handle(ListCalibrationStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<QualityInstrument> Select(IQueryable<QualityInstrument> query, string? status, DateOnly today)
    {
        var horizon = today.AddDays(InstrumentBook.DueSoonDays);
        return status switch
        {
            "out_of_service" => query.Where(x => x.Status != QualityVocabulary.ActiveStatus),
            "overdue" => query.Where(x => x.Status == QualityVocabulary.ActiveStatus && (x.NextDueOn == null || x.NextDueOn < today)),
            "due_soon" => query.Where(x => x.Status == QualityVocabulary.ActiveStatus && x.NextDueOn >= today && x.NextDueOn <= horizon),
            "calibrated" => query.Where(x => x.Status == QualityVocabulary.ActiveStatus && x.NextDueOn > horizon),
            _ => query,
        };
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<QualityInstrument> Search(IQueryable<QualityInstrument> query, string term) =>
        query.Where(x => x.Code.ToLower().Contains(term) || x.Name.ToLower().Contains(term));

    private static CalibrationStatusDto Describe(QualityInstrument instrument, DateOnly today) => new()
    {
        Id = instrument.Id,
        Code = instrument.Code,
        Name = instrument.Name,
        SerialNumber = instrument.SerialNumber,
        Location = instrument.Location,
        InstrumentStatus = instrument.Status,
        CalibrationStatus = InstrumentBook.CalibrationStatus(instrument, today) switch
        {
            "valid" => "calibrated",
            "due_soon" => "due_soon",
            "overdue" => "overdue",
            _ => "out_of_service",
        },
        DaysToDue = instrument.NextDueOn is { } due ? due.DayNumber - today.DayNumber : null,
        CalibrationIntervalDays = instrument.CalibrationIntervalDays,
        LastCalibratedOn = instrument.LastCalibratedOn,
        NextDueOn = instrument.NextDueOn,
    };

    private async Task<GridResult<CalibrationStatusDto>> HandleCoreAsync(ListCalibrationStatusQuery request, CancellationToken cancellationToken)
    {
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var query = Select(instruments.Query(), request.Status, today);
        if (request.Search is { } search)
        {
            query = Search(query, search.Trim().ToLowerInvariant());
        }

        var ordered = query.OrderBy(x => x.NextDueOn != null).ThenBy(x => x.NextDueOn).ThenBy(x => x.Code);
        var result = await gridQuery.ExecuteAsync(ordered, InstrumentListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(x => Describe(x, today));
    }
}
