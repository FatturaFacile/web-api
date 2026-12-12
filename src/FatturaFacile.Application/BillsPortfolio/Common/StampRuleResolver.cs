// <copyright file="StampRuleResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// Finds the stamp duty rule of the country of the company (a company rule wins over the global one) and assesses a duty (Laravel
/// "StampRuleService"). Cheques owe no stamp duty.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class StampRuleResolver(IRepository<PortfolioStampRule> rules, IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    private const string DefaultCountry = "IT";

    /// <summary>Gets the country of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The country.</returns>
    public async Task<string> CountryAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return string.IsNullOrWhiteSpace(tenant?.Country) ? DefaultCountry : tenant.Country.ToUpperInvariant();
    }

    /// <summary>Assesses the stamp duty of an instrument.</summary>
    /// <param name="effectType">The kind of instrument.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="declared">The declared duty.</param>
    /// <param name="date">The issue date.</param>
    /// <param name="country">The country, or <see langword="null"/> for the company one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment.</returns>
    public async Task<StampAssessment> AssessAsync(string effectType, decimal amount, decimal? declared, DateOnly date, string? country, CancellationToken cancellationToken)
    {
        var where = country?.ToUpperInvariant() ?? await CountryAsync(cancellationToken).ConfigureAwait(false);
        PortfolioStampRule? rule = null;
        if (EffectTypes.BearsStampDuty(effectType))
        {
            var found = await rules.ListAsync(r => r.Country == where && r.EffectType == effectType && r.IsActive, cancellationToken).ConfigureAwait(false);
            rule = found.Where(r => r.IsValidOn(date)).OrderBy(r => r.TenantId is null).ThenByDescending(r => r.ValidFrom).FirstOrDefault();
        }

        var rate = rule?.RatePerMille ?? 0m;
        var unit = rule?.RoundingUnit ?? 0m;
        var expected = rule is null ? 0m : StampDutyCalculator.Expected(amount, rate, unit, rule.MinAmount);
        decimal? stated = declared is { } value ? StampDutyCalculator.Round(value) : null;
        return new StampAssessment(where, rate, unit, expected, stated, StampDutyCalculator.Assess(expected, stated), StampDutyCalculator.Shortfall(expected, stated), rule?.Id);
    }
}
