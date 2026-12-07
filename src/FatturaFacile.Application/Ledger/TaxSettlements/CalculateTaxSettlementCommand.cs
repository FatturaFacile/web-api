// <copyright file="CalculateTaxSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Calculates (or calculates again) the VAT settlement of a period (Laravel "TaxSettlementController@calculate"): the period is a fiscal
/// period, or a year and the number of the month, quarter or half.
/// </summary>
public sealed record CalculateTaxSettlementCommand : ICommand<VatSettlementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the fiscal period to settle.
    /// </summary>
    public Guid? FiscalPeriodId { get; init; }

    /// <summary>
    /// Gets the periodicity; the one of the VAT settings, or monthly, when empty.
    /// </summary>
    public string? PeriodType { get; init; }

    /// <summary>
    /// Gets the year.
    /// </summary>
    public int? Year { get; init; }

    /// <summary>
    /// Gets the number of the month, quarter or half.
    /// </summary>
    public int? Period { get; init; }
}
