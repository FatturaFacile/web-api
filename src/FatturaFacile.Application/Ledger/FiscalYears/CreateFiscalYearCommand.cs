// <copyright file="CreateFiscalYearCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Creates a fiscal year in the active tenant (Laravel "StoreFiscalYearRequest"); the year starts open and has no periods.
/// </summary>
public sealed record CreateFiscalYearCommand : ICommand<FiscalYearDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the year code.
    /// </summary>
    public Optional<string?> YearCode { get; init; }

    /// <summary>
    /// Gets the first day of the year.
    /// </summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>
    /// Gets the last day of the year, after the first one.
    /// </summary>
    public Optional<DateOnly?> EndDate { get; init; }
}
