// <copyright file="LedgerEntryFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Ledger;

/// <summary>The filters of the analytical ledger (Laravel "AnalyticalLedgerController@index"); the values were validated.</summary>
public sealed record LedgerEntryFilter
{
    /// <summary>Gets the first posting date.</summary>
    public string? DateFrom { get; init; }

    /// <summary>Gets the last posting date.</summary>
    public string? DateTo { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public string? FiscalYear { get; init; }

    /// <summary>Gets the fiscal month.</summary>
    public string? FiscalMonth { get; init; }

    /// <summary>Gets the cost center.</summary>
    public string? CostCenterId { get; init; }

    /// <summary>Gets the job.</summary>
    public string? JobId { get; init; }

    /// <summary>Gets the nature.</summary>
    public string? NatureType { get; init; }

    /// <summary>Gets the source.</summary>
    public string? SourceType { get; init; }

    /// <summary>Gets the allocation run.</summary>
    public string? AllocationRunId { get; init; }

    /// <summary>Narrows a selection with the filters that were sent.</summary>
    /// <param name="query">The selection.</param>
    /// <returns>The narrowed selection.</returns>
    public IQueryable<ControllingLedgerEntry> Apply(IQueryable<ControllingLedgerEntry> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return ApplyReferences(ApplyPeriod(query));
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    private static int? Number(string? value) =>
        int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static Guid? Identifier(string? value) => Guid.TryParse(value, out var id) ? id : null;

    private IQueryable<ControllingLedgerEntry> ApplyPeriod(IQueryable<ControllingLedgerEntry> query)
    {
        if (Day(DateFrom) is { } first)
        {
            query = query.Where(e => e.PostingDate >= first);
        }

        if (Day(DateTo) is { } last)
        {
            query = query.Where(e => e.PostingDate <= last);
        }

        if (Number(FiscalYear) is { } year)
        {
            query = query.Where(e => e.FiscalYear == year);
        }

        if (Number(FiscalMonth) is { } month)
        {
            query = query.Where(e => e.FiscalMonth == month);
        }

        return query;
    }

    private IQueryable<ControllingLedgerEntry> ApplyReferences(IQueryable<ControllingLedgerEntry> query)
    {
        if (Identifier(CostCenterId) is { } center)
        {
            query = query.Where(e => e.CostCenterId == center);
        }

        if (Identifier(JobId) is { } job)
        {
            query = query.Where(e => e.JobId == job);
        }

        if (Identifier(AllocationRunId) is { } run)
        {
            query = query.Where(e => e.AllocationRunId == run);
        }

        if (!string.IsNullOrWhiteSpace(NatureType))
        {
            query = query.Where(e => e.NatureType == NatureType);
        }

        if (!string.IsNullOrWhiteSpace(SourceType))
        {
            query = query.Where(e => e.SourceType == SourceType);
        }

        return query;
    }
}
