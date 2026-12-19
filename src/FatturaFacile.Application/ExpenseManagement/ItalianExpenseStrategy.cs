// <copyright file="ItalianExpenseStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The Italian nota spese rules: traceable payments (art. 51 TUIR), the ACI cost per kilometre and the trasferta limits.</summary>
/// <param name="vehicleRates">The vehicle rates.</param>
public sealed class ItalianExpenseStrategy(ExpenseVehicleRates vehicleRates) : IExpenseFiscalStrategy
{
    private const decimal DomesticLimit = 46.48m;
    private const decimal AbroadLimit = 77.47m;
    private const decimal AnalyticDomesticLimit = 15.49m;
    private const decimal AnalyticAbroadLimit = 25.82m;
    private const int MileageScale = 4;

    /// <inheritdoc/>
    public string Jurisdiction => ExpenseJurisdictions.Italy;

    /// <inheritdoc/>
    public IReadOnlyList<string> NoticeCodes { get; } = ["it_art51_tuir", "it_traceable_payment", "it_aci_tables", "it_per_diem_limits"];

    /// <inheritdoc/>
    public ExpenseLineAssessment AssessLine(ExpenseLineFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        List<ExpenseViolation> violations = [];
        var card = string.Equals(facts.PaymentMethod, ExpensePaymentMethods.CorporateCard, StringComparison.Ordinal);
        var traceable = card || facts.DeclaredTraceable;
        var taxable = false;
        if (!traceable && (facts.IsMeal || facts.IsLodging || facts.IsTransport))
        {
            taxable = true;
            violations.Add(ExpenseViolations.Create(
                "non_traceable_payment",
                facts.BlockNonTraceable ? ExpenseSeverities.Blocking : ExpenseSeverities.Warning,
                ("category", facts.CategoryCode)));
        }

        var recoverable = 0m;
        if (facts.VatAmount > 0m)
        {
            var hasTaxId = !string.IsNullOrEmpty(facts.MerchantTaxId);
            if (!hasTaxId)
            {
                violations.Add(ExpenseViolations.Create("missing_merchant_tax_id", ExpenseSeverities.Warning));
            }

            if (facts.CategoryVatRecoverable && traceable && hasTaxId)
            {
                recoverable = facts.VatAmount;
            }
            else
            {
                violations.Add(ExpenseViolations.Create("vat_not_recoverable", ExpenseSeverities.Warning));
            }
        }

        return new ExpenseLineAssessment(recoverable, traceable, taxable, violations);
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
        var abroad = string.Equals(facts.DestinationType, ExpenseDestinationTypes.International, StringComparison.Ordinal)
            || !string.Equals(facts.CountryCode, "IT", StringComparison.OrdinalIgnoreCase);
        var analytic = ExpensePerDiemReductions.IsAnalytic(facts.Method);
        var limit = Limit(analytic, abroad);
        if (string.Equals(facts.DestinationType, ExpenseDestinationTypes.Municipality, StringComparison.Ordinal))
        {
            limit = 0m;
        }

        var effective = ExpensePerDiemReductions.IsMixed(facts.Method)
            ? ExpensePerDiemReductions.Apply(limit, facts.MealsReimbursed, facts.LodgingReimbursed)
            : limit;
        return ExpensePerDiemReductions.Result(facts, limit, effective, analytic ? 0m : effective);
    }

    private static decimal Limit(bool analytic, bool abroad) => (analytic, abroad) switch
    {
        (true, true) => AnalyticAbroadLimit,
        (true, false) => AnalyticDomesticLimit,
        (false, true) => AbroadLimit,
        _ => DomesticLimit,
    };

    private async Task<ExpenseResolvedMileageRate> ResolveCoreAsync(ExpenseMileageRateRequest request, CancellationToken cancellationToken)
    {
        var row = await vehicleRates.FindAsync(ExpenseCalculationSources.ItAciTable, request.VehicleClassCode, request.OnDate, request.AnnualKmBracket, cancellationToken).ConfigureAwait(false)
            ?? throw ExpenseErrors.VehicleRateNotFound(request.VehicleClassCode);
        return new ExpenseResolvedMileageRate(ExpenseCalculationSources.ItAciTable, ExpenseMoney.Round(row.RatePerKm, MileageScale), row.Currency, row.RatePeriod, row.ValidFrom);
    }
}
