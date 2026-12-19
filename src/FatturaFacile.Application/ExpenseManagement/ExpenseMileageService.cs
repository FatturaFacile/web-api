// <copyright file="ExpenseMileageService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Works out the reimbursement of a mileage claim.</summary>
/// <param name="strategies">The fiscal strategies.</param>
/// <param name="policies">The policy evaluator.</param>
/// <param name="tenantContext">The company defaults.</param>
/// <param name="clock">The clock.</param>
public sealed class ExpenseMileageService(ExpenseStrategyRegistry strategies, ExpensePolicyEvaluator policies, ExpenseTenantContext tenantContext, TimeProvider clock)
{
    private const int Doubling = 2;

    /// <summary>Quotes a journey with the rate of the jurisdiction of the company.</summary>
    /// <param name="request">The journey.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    public Task<ExpenseMileageQuoteDto> QuoteAsync(QuoteMileageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return QuoteCoreAsync(request, cancellationToken);
    }

    /// <summary>Quotes a journey under the rules of a jurisdiction.</summary>
    /// <param name="request">The journey.</param>
    /// <param name="jurisdiction">The fiscal jurisdiction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    public Task<ExpenseMileageQuoteDto> QuoteAsync(QuoteMileageQuery request, string jurisdiction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(jurisdiction);
        return QuoteInAsync(request, jurisdiction, cancellationToken);
    }

    private async Task<ExpenseMileageQuoteDto> QuoteCoreAsync(QuoteMileageQuery request, CancellationToken cancellationToken)
    {
        var jurisdiction = await tenantContext.JurisdictionAsync(cancellationToken).ConfigureAwait(false);
        return await QuoteInAsync(request, jurisdiction, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ExpenseMileageQuoteDto> QuoteInAsync(QuoteMileageQuery request, string jurisdiction, CancellationToken cancellationToken)
    {
        var policy = await policies.PolicyForAsync(jurisdiction, cancellationToken).ConfigureAwait(false);
        var onDate = request.ExpenseDate ?? request.OnDate ?? DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var rate = await strategies.For(jurisdiction).ResolveMileageRateAsync(
            new ExpenseMileageRateRequest(request.VehicleClassCode!.Trim(), onDate, request.AnnualKmBracket, request.CalculationSource, policy?.Policy.MileageRatePerKm),
            cancellationToken).ConfigureAwait(false);
        var distance = ExpenseMoney.Round(request.DistanceKm!.Value);
        var totalKm = request.IsRoundTrip == true ? ExpenseMoney.Round(distance * Doubling) : distance;
        return new ExpenseMileageQuoteDto(
            rate.RatePerKm,
            totalKm,
            ExpenseMoney.Round(totalKm * rate.RatePerKm),
            rate.Source,
            rate.EffectiveDate,
            rate.RatePeriod,
            rate.Currency);
    }
}
