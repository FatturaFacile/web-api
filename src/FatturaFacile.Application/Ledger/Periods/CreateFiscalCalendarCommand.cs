// <copyright file="CreateFiscalCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Creates a fiscal calendar of the active company (needs "finance.year.close").
/// </summary>
public sealed record CreateFiscalCalendarCommand : ICommand<FiscalCalendarDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the ledger; the statutory one without it.</summary>
    public string? LedgerType { get; init; }

    /// <summary>Gets the shape.</summary>
    public string? CalendarType { get; init; }

    /// <summary>Gets the month in which a year starts; January without it.</summary>
    public int? StartMonth { get; init; }

    /// <summary>Gets the weekday that ends a week-based period (0 is Sunday); Saturday without it.</summary>
    public int? WeekEndDay { get; init; }

    /// <summary>Gets whether a week-based year ends on the last such weekday of its month; true without it.</summary>
    public bool? EndsOnLastWeekdayOfMonth { get; init; }

    /// <summary>Gets whether a year has an adjustment period.</summary>
    public bool? HasSpecialPeriod { get; init; }
}
