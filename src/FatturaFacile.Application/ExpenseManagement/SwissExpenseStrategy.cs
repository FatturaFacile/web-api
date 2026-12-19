// <copyright file="SwissExpenseStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The Swiss Spesenreglement rules: the TCS cost per kilometre, the daily limits and the VAT on receipts without recipient.</summary>
/// <param name="vehicleRates">The vehicle rates.</param>
public sealed class SwissExpenseStrategy(ExpenseVehicleRates vehicleRates) : IExpenseFiscalStrategy
{
    private const decimal DefaultMileageRate = 0.7000m;
    private const decimal DomesticDailyLimit = 120m;
    private const decimal InternationalDailyLimit = 180m;
    private const decimal ReceiptWithoutRecipientCeiling = 400m;
    private const int MileageScale = 4;

    /// <inheritdoc/>
    public string Jurisdiction => ExpenseJurisdictions.Switzerland;

    /// <inheritdoc/>
    public IReadOnlyList<string> NoticeCodes { get; } = ["ch_spesenreglement", "ch_tcs_mileage"];

    /// <inheritdoc/>
    public ExpenseLineAssessment AssessLine(ExpenseLineFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        List<ExpenseViolation> violations = [];
        var recoverable = 0m;
        if (facts.VatAmount > 0m)
        {
            var qualifies = facts.CategoryVatRecoverable
                && (facts.MerchantTaxId is not null || facts.AmountInBase <= ReceiptWithoutRecipientCeiling);
            if (qualifies)
            {
                recoverable = facts.VatAmount;
            }
            else
            {
                violations.Add(ExpenseViolations.Create("vat_not_recoverable", ExpenseSeverities.Warning));
            }
        }

        return new ExpenseLineAssessment(recoverable, facts.DeclaredTraceable, IsTaxableBenefit: false, violations);
    }

    /// <inheritdoc/>
    public Task<ExpenseResolvedMileageRate> ResolveMileageRateAsync(ExpenseMileageRateRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ResolveCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public ExpensePerDiemResult CalculatePerDiem(ExpensePerDiemFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var international = string.Equals(facts.DestinationType, ExpenseDestinationTypes.International, StringComparison.Ordinal);
        var limit = facts.PolicyDailyLimit ?? (international ? InternationalDailyLimit : DomesticDailyLimit);
        limit = string.Equals(facts.DestinationType, ExpenseDestinationTypes.Municipality, StringComparison.Ordinal) ? 0m : ExpenseMoney.Round(limit);
        var effective = ExpensePerDiemReductions.IsMixed(facts.Method)
            ? ExpensePerDiemReductions.Apply(limit, facts.MealsReimbursed, facts.LodgingReimbursed)
            : limit;
        return ExpensePerDiemReductions.Result(facts, limit, effective, ExpensePerDiemReductions.IsAnalytic(facts.Method) ? 0m : effective);
    }

    private async Task<ExpenseResolvedMileageRate> ResolveCoreAsync(ExpenseMileageRateRequest request, CancellationToken cancellationToken)
    {
        if (string.Equals(request.RequestedSource, ExpenseCalculationSources.ChTcs, StringComparison.Ordinal))
        {
            var row = await vehicleRates.FindAsync(ExpenseCalculationSources.ChTcs, request.VehicleClassCode, request.OnDate, request.AnnualKmBracket, cancellationToken).ConfigureAwait(false);
            if (row is not null)
            {
                return new ExpenseResolvedMileageRate(ExpenseCalculationSources.ChTcs, ExpenseMoney.Round(row.RatePerKm, MileageScale), row.Currency, row.RatePeriod, row.ValidFrom);
            }
        }

        return new ExpenseResolvedMileageRate(
            ExpenseCalculationSources.ChSpesenreglement,
            ExpenseMoney.Round(request.PolicyRatePerKm ?? DefaultMileageRate, MileageScale),
            "CHF",
            RatePeriod: null,
            EffectiveDate: null);
    }
}
