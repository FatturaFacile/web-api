// <copyright file="CreateFiscalPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Creates a fiscal period in a fiscal year of the active tenant (Laravel "StoreFiscalPeriodRequest"); the period starts open.
/// </summary>
public sealed record CreateFiscalPeriodCommand : ICommand<FiscalPeriodDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the fiscal year of the period.
    /// </summary>
    public Optional<Guid?> FiscalYearId { get; init; }

    /// <summary>
    /// Gets the number of the period, from 1 to 13.
    /// </summary>
    public Optional<int?> PeriodNumber { get; init; }

    /// <summary>
    /// Gets the name of the period.
    /// </summary>
    public Optional<string?> PeriodName { get; init; }

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>
    /// Gets the last day of the period, after the first one.
    /// </summary>
    public Optional<DateOnly?> EndDate { get; init; }
}
