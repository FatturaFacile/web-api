// <copyright file="CalculateSwissVatPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Calculates (or recalculates) the Swiss VAT return of a period ("POST /api/v1/swiss-vat/returns/calculate"). The fields mirror
/// the Laravel "CalculateSwissVatReturnRequest"; without sales and purchase lines the VAT postings of the general ledger are used.
/// </summary>
public sealed record CalculateSwissVatPeriodCommand : ICommand<SwissVatDeclarationDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public int? FiscalYear { get; init; }

    /// <summary>
    /// Gets the period type; the reporting frequency of the configuration when empty.
    /// </summary>
    public string? PeriodType { get; init; }

    /// <summary>
    /// Gets the number of the period in the year.
    /// </summary>
    public int? PeriodNumber { get; init; }

    /// <summary>
    /// Gets the accounting method; the one of the configuration when empty.
    /// </summary>
    public string? AccountingMethod { get; init; }

    /// <summary>
    /// Gets the consideration basis; the one of the configuration when empty.
    /// </summary>
    public string? ConsiderationBasis { get; init; }

    /// <summary>
    /// Gets the sales lines that replace the output VAT postings of the ledger.
    /// </summary>
    public IReadOnlyList<SwissVatSaleLineData>? SalesLines { get; init; }

    /// <summary>
    /// Gets the purchase lines that replace the input VAT postings of the ledger.
    /// </summary>
    public IReadOnlyList<SwissVatPurchaseLineData>? PurchaseLines { get; init; }

    /// <summary>
    /// Gets the other flows (non-taxable turnover, deductions, transfers), sent like sales lines.
    /// </summary>
    public IReadOnlyList<SwissVatSaleLineData>? OtherFlows { get; init; }

    /// <summary>
    /// Gets the reductions of the consideration reported in box 235.
    /// </summary>
    public decimal? ReductionsBox235 { get; init; }
}
