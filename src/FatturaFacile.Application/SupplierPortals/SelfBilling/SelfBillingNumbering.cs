// <copyright file="SelfBillingNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// The progressive numbering of the documents of an agreement. The counter lives on the agreement, which the caller has
/// locked, so two runs generated at the same moment never get the same number. With a yearly reset the counter restarts
/// at 1 in the first document of a new year; a document dated before the year of the series is refused.
/// </summary>
public static class SelfBillingNumbering
{
    /// <summary>The longest document number SDI accepts.</summary>
    public const int MaxLength = 20;

    /// <summary>Reserves the next number of the series.</summary>
    /// <param name="agreement">The locked agreement.</param>
    /// <param name="date">The document date.</param>
    /// <returns>The number, its year and its position.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A rule is broken.</exception>
    public static (string Number, int Year, int Sequence) Reserve(SelfBillingAgreement agreement, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        var year = date.Year;
        if (agreement.SeriesYear is { } last && year < last)
        {
            throw SelfBillingErrors.Rule("date_before_series_year", SelfBillingMessages.DateBeforeSeriesYear, ("year", last));
        }

        var sequence = agreement.SeriesYearlyReset && agreement.SeriesYear != year && agreement.SeriesYear is not null ? 1 : Math.Max(1, agreement.SeriesNextNumber);
        var number = Format(agreement, year, sequence);
        if (number.Length > MaxLength)
        {
            throw SelfBillingErrors.Rule("number_too_long", SelfBillingMessages.NumberTooLong, ("max", MaxLength));
        }

        agreement.SeriesNextNumber = sequence + 1;
        agreement.SeriesYear = year;
        return (number, year, sequence);
    }

    /// <summary>
    /// Gives the number of a run back when it was the last one handed out, so a document that was never issued leaves no
    /// gap.
    /// </summary>
    /// <param name="agreement">The locked agreement.</param>
    /// <param name="run">The run.</param>
    /// <returns>Whether the number went back to the series.</returns>
    public static bool Release(SelfBillingAgreement agreement, SelfBillingRun run)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(run);
        if (run.SequenceNumber is not { } sequence || agreement.SeriesYear != run.SequenceYear || agreement.SeriesNextNumber != sequence + 1)
        {
            return false;
        }

        agreement.SeriesNextNumber = sequence;
        return true;
    }

    /// <summary>The printed number.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="year">The year.</param>
    /// <param name="sequence">The position.</param>
    /// <returns>The number.</returns>
    public static string Format(SelfBillingAgreement agreement, int year, int sequence)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        var padded = sequence.ToString(CultureInfo.InvariantCulture).PadLeft(Math.Max(1, agreement.SeriesPadding), '0');
        return agreement.SeriesYearlyReset
            ? string.Create(CultureInfo.InvariantCulture, $"{agreement.SeriesPrefix}{year}/{padded}")
            : agreement.SeriesPrefix + "/" + padded;
    }
}
