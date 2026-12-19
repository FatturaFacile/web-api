// <copyright file="ExpensePerDiemService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Works out the per-diem allowance of a trip.</summary>
/// <param name="strategies">The fiscal strategies.</param>
/// <param name="policies">The policy evaluator.</param>
/// <param name="tenantContext">The company defaults.</param>
public sealed class ExpensePerDiemService(ExpenseStrategyRegistry strategies, ExpensePolicyEvaluator policies, ExpenseTenantContext tenantContext)
{
    private const decimal MinutesPerHour = 60m;
    private const decimal HoursPerDay = 24m;
    private const decimal MinimumHours = 8m;

    /// <summary>Calculates the allowance of a trip with the rules of the jurisdiction of the company.</summary>
    /// <param name="request">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allowance.</returns>
    public Task<ExpensePerDiemPreviewDto> PreviewAsync(PreviewPerDiemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PreviewCoreAsync(request, cancellationToken);
    }

    /// <summary>Calculates an allowance under the rules of a jurisdiction.</summary>
    /// <param name="request">The trip.</param>
    /// <param name="jurisdiction">The fiscal jurisdiction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allowance.</returns>
    public Task<ExpensePerDiemPreviewDto> PreviewAsync(PreviewPerDiemQuery request, string jurisdiction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(jurisdiction);
        return PreviewInAsync(request, jurisdiction, cancellationToken);
    }

    private async Task<ExpensePerDiemPreviewDto> PreviewCoreAsync(PreviewPerDiemQuery request, CancellationToken cancellationToken)
    {
        var jurisdiction = await tenantContext.JurisdictionAsync(cancellationToken).ConfigureAwait(false);
        return await PreviewInAsync(request, jurisdiction, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ExpensePerDiemPreviewDto> PreviewInAsync(PreviewPerDiemQuery request, string jurisdiction, CancellationToken cancellationToken)
    {
        var policy = await policies.PolicyForAsync(jurisdiction, cancellationToken).ConfigureAwait(false);
        var start = request.TripStartAt!.Value;
        var end = request.TripEndAt!.Value;
        var hours = ExpenseMoney.Round((decimal)Math.Abs((end - start).TotalMinutes) / MinutesPerHour);
        var days = hours < MinimumHours ? 0m : Math.Ceiling(hours / HoursPerDay);
        var country = request.CountryCode!.Trim().ToUpperInvariant();
        var result = strategies.For(jurisdiction).CalculatePerDiem(new ExpensePerDiemFacts(
            country,
            request.DestinationType!,
            request.AllowanceMethod!,
            days,
            request.AllowanceRatePerDay,
            request.LodgingReimbursed == true,
            request.MealsReimbursed == true,
            policy?.Policy.PerDiemDailyLimit));
        return new ExpensePerDiemPreviewDto(
            country,
            request.DestinationType!,
            request.AllowanceMethod!,
            start,
            end,
            hours,
            days,
            result.RatePerDay,
            result.GrossAmount,
            result.DailyTaxFreeLimit,
            result.TaxFreeAmount,
            result.TaxableExcessAmount,
            result.Reductions,
            request.LodgingReimbursed == true,
            request.MealsReimbursed == true,
            result.Warnings);
    }
}
