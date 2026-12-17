// <copyright file="InstrumentBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Loads and describes measuring instruments.</summary>
/// <param name="instruments">The instruments.</param>
/// <param name="records">The non-conformity book, used for the company date.</param>
/// <param name="mapper">The mapper.</param>
public sealed class InstrumentBook(IRepository<QualityInstrument> instruments, NonconformityBook records, IMapper mapper)
{
    /// <summary>The days before the due date from which an instrument is reported as due soon.</summary>
    public const int DueSoonDays = 30;

    /// <summary>Gets the calibration status of an instrument on a day; never calibrated counts as overdue.</summary>
    /// <param name="instrument">The instrument.</param>
    /// <param name="today">The day.</param>
    /// <returns>valid, due_soon, overdue, quarantined or retired.</returns>
    public static string CalibrationStatus(QualityInstrument instrument, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        return instrument switch
        {
            { Status: not QualityVocabulary.ActiveStatus } => instrument.Status,
            { NextDueOn: null } => "overdue",
            { NextDueOn: { } due } when due < today => "overdue",
            { NextDueOn: { } due } when due <= today.AddDays(DueSoonDays) => "due_soon",
            _ => "valid",
        };
    }

    /// <summary>Loads an instrument.</summary>
    /// <param name="id">The instrument.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The instrument does not exist.</exception>
    public async Task<QualityInstrument> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await instruments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.InstrumentNotFound();

    /// <summary>Refuses a code used by another instrument.</summary>
    /// <param name="code">The code.</param>
    /// <param name="ignoreId">The instrument being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The code is taken.</exception>
    public async Task RequireFreeCodeAsync(string code, Guid? ignoreId, CancellationToken cancellationToken)
    {
        if (await instruments.AnyAsync(x => x.Code == code && x.Id != ignoreId, cancellationToken).ConfigureAwait(false))
        {
            throw QualityErrors.InstrumentCodeExists();
        }
    }

    /// <summary>Describes an instrument.</summary>
    /// <param name="instrument">The instrument.</param>
    /// <param name="today">The company date.</param>
    /// <returns>The description.</returns>
    public InstrumentDto Describe(QualityInstrument instrument, DateOnly today) =>
        mapper.Map<InstrumentDto>(instrument) with { CalibrationStatus = CalibrationStatus(instrument, today) };

    /// <summary>Describes an instrument as of today.</summary>
    /// <param name="instrument">The instrument.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public async Task<InstrumentDto> DescribeAsync(QualityInstrument instrument, CancellationToken cancellationToken) =>
        Describe(instrument, await records.TodayAsync(cancellationToken).ConfigureAwait(false));
}
