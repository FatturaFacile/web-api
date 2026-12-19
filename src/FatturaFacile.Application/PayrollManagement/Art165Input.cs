// <copyright file="Art165Input.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The figures an Art. 165 TUIR statement is calculated from.</summary>
/// <param name="Regime">The regime of the worker.</param>
/// <param name="GrossChf">The gross income in CHF.</param>
/// <param name="SocialChf">The deductible Swiss social contributions in CHF.</param>
/// <param name="SwissTaxPaidChf">The Swiss tax paid in CHF.</param>
/// <param name="Rate">The CHF/EUR rate.</param>
public sealed record Art165Input(string Regime, decimal GrossChf, decimal SocialChf, decimal SwissTaxPaidChf, decimal Rate)
{
    /// <summary>Gets the other Italian income in euro.</summary>
    public decimal OtherIncomeEur { get; init; }

    /// <summary>Gets the Italian tax credits in euro.</summary>
    public decimal ItalianTaxCreditsEur { get; init; }

    /// <summary>Gets the theoretical withholding tax at 100 % in CHF.</summary>
    public decimal TheoreticalTax100Chf { get; init; }
}
