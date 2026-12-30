// <copyright file="TaxVstRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalEngine.Rules;
using FatturaFacile.Domain.FiscalEngine;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Reads the rate and periods of the Verrechnungssteuer valid on a date; 35%, 30 days and 3 years without a rule.</summary>
/// <param name="lookup">The fiscal rules.</param>
public sealed class TaxVstRules(FiscalRuleLookup lookup)
{
    private const decimal FallbackRate = 35m;
    private const int FallbackPaymentDays = 30;
    private const int FallbackRefundYears = 3;

    /// <summary>Gets the rate percentage.</summary>
    /// <param name="on">The due date of the benefit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    public Task<decimal> RateAsync(DateOnly on, CancellationToken cancellationToken) =>
        ValueAsync(FiscalRuleTypes.WithholdingTax, "verrechnungssteuer", FallbackRate, on, cancellationToken);

    /// <summary>Gets the last day to declare and pay.</summary>
    /// <param name="dueDate">The due date of the benefit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deadline.</returns>
    public async Task<DateOnly> PaymentDeadlineAsync(DateOnly dueDate, CancellationToken cancellationToken)
    {
        var days = await ValueAsync(FiscalRuleTypes.Deadline, "verrechnungssteuer_declaration_days", FallbackPaymentDays, dueDate, cancellationToken).ConfigureAwait(false);
        return TaxVstCalculator.PaymentDeadline(dueDate, (int)days);
    }

    /// <summary>Gets the day the right to the refund expires.</summary>
    /// <param name="dueDate">The due date of the benefit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deadline.</returns>
    public async Task<DateOnly> ClaimDeadlineAsync(DateOnly dueDate, CancellationToken cancellationToken)
    {
        var years = await ValueAsync(FiscalRuleTypes.Deadline, "verrechnungssteuer_refund_years", FallbackRefundYears, dueDate, cancellationToken).ConfigureAwait(false);
        return TaxVstCalculator.ClaimDeadline(dueDate, (int)years);
    }

    private async Task<decimal> ValueAsync(string ruleType, string code, decimal fallback, DateOnly on, CancellationToken cancellationToken)
    {
        var rule = await lookup.FindAsync("CH", ruleType, code, on, cancellationToken).ConfigureAwait(false);
        return rule?.ValueDecimal ?? fallback;
    }
}
