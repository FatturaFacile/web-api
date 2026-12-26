// <copyright file="StatutoryProfileResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// Sizes the statutory events of a company from its history: the payslips of the last 12 months and the latest VAT settlements
/// (Swiss VAT returns when a Swiss company has no settlement). Values stated in the "forecasting" company setting override them.
/// </summary>
/// <param name="payslips">The payslips.</param>
/// <param name="settlements">The VAT settlements.</param>
/// <param name="swissReturns">The Swiss VAT returns.</param>
public sealed class StatutoryProfileResolver(
    IRepository<PayrollPayslip> payslips,
    IRepository<VatSettlement> settlements,
    IRepository<SwissVatReturn> swissReturns)
{
    /// <summary>The company setting that overrides the estimates.</summary>
    public const string SettingsKey = "forecasting";

    private const int VatSamples = 4;

    /// <summary>Builds the profile.</summary>
    /// <param name="tenant">The company.</param>
    /// <param name="today">Today.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile.</returns>
    public async Task<StatutoryProfile> ResolveAsync(Tenant? tenant, DateOnly today, CancellationToken cancellationToken)
    {
        var swiss = string.Equals(tenant?.Country, "CH", StringComparison.OrdinalIgnoreCase);
        var since = today.AddMonths(-12);
        var (year, month) = (since.Year, since.Month);
        var rows = await payslips.ListAsync(p => p.Year > year || (p.Year == year && p.Month >= month), cancellationToken).ConfigureAwait(false);
        var months = rows
            .GroupBy(p => (p.Year, p.Month))
            .Select(g => (Gross: g.Sum(p => p.GrossSalary), Contributions: g.Sum(p => p.EmployeeDeductions + p.EmployerContributions)))
            .ToList();
        var gross = months.Count == 0 ? 0m : months.Average(m => m.Gross);
        var contributions = months.Count == 0 ? 0m : months.Average(m => m.Contributions);
        var vat = await QuarterlyVatAsync(swiss, cancellationToken).ConfigureAwait(false);
        var profile = new StatutoryProfile
        {
            MonthlyPayroll = gross,
            MonthlyWithholdingAndContributions = swiss ? 0m : contributions,
            QuarterlyVat = vat,
            VatAdvance = swiss ? 0m : Math.Round(vat * 0.88m, 2, MidpointRounding.AwayFromZero),
            QuarterlySocialSecurity = swiss ? contributions * 3m : 0m,
            SocialSecurityReconciliation = swiss ? contributions * 12m * 0.05m : 0m,
        };
        return tenant?.Settings is { } settings && settings.TryGetValue(SettingsKey, out var overrides) ? Override(profile, overrides) : profile;
    }

    private static StatutoryProfile Override(StatutoryProfile profile, JsonElement values)
    {
        if (values.ValueKind != JsonValueKind.Object)
        {
            return profile;
        }

        decimal Amount(string name, decimal fallback) =>
            values.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number) ? number : fallback;

        bool Flag(string name, bool fallback) =>
            values.TryGetProperty(name, out var value) && value.ValueKind is JsonValueKind.True or JsonValueKind.False ? value.GetBoolean() : fallback;

        return new StatutoryProfile
        {
            MonthlyPayroll = Amount("monthly_payroll", profile.MonthlyPayroll),
            MonthlyWithholdingAndContributions = Amount("monthly_withholding_and_contributions", profile.MonthlyWithholdingAndContributions),
            QuarterlyVat = Amount("quarterly_vat", profile.QuarterlyVat),
            VatAdvance = Amount("vat_advance", profile.VatAdvance),
            AnnualIncomeTaxAdvance = Amount("annual_income_tax_advance", profile.AnnualIncomeTaxAdvance),
            QuarterlySocialSecurity = Amount("quarterly_social_security", profile.QuarterlySocialSecurity),
            SocialSecurityReconciliation = Amount("social_security_reconciliation", profile.SocialSecurityReconciliation),
            PaysThirteenthSalary = Flag("pays_thirteenth_salary", profile.PaysThirteenthSalary),
            PaysFourteenthSalary = Flag("pays_fourteenth_salary", profile.PaysFourteenthSalary),
            SwissThirteenthSalaryMonth = Amount("swiss_thirteenth_salary_month", profile.SwissThirteenthSalaryMonth) == 12m ? 12 : 11,
        };
    }

    private async Task<decimal> QuarterlyVatAsync(bool swiss, CancellationToken cancellationToken)
    {
        var rows = await settlements.ListAsync(s => s.PayableAmount > 0m, cancellationToken).ConfigureAwait(false);
        var amounts = rows.OrderByDescending(s => s.Year).ThenByDescending(s => s.Period).Take(VatSamples).Select(s => s.PayableAmount).ToList();
        if (amounts.Count == 0 && swiss)
        {
            var returns = await swissReturns.ListAsync(r => r.Box500PayableAmount > 0m, cancellationToken).ConfigureAwait(false);
            amounts = [.. returns.OrderByDescending(r => r.PeriodTo).Take(VatSamples).Select(r => r.Box500PayableAmount)];
        }

        return amounts.Count == 0 ? 0m : amounts.Average();
    }
}
