// <copyright file="EnasarcoYearService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sales.Fiscal;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The ENASARCO figures of the agent (the tenant): the limits of a year and what was already invoiced to a principal.
/// </summary>
/// <param name="limits">The annual limits (tenant and shared).</param>
/// <param name="parameters">The ENASARCO parameters of the tenant.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class EnasarcoYearService(
    IRepository<EnasarcoAnnualLimit> limits,
    IRepository<EnasarcoParameter> parameters,
    IRepository<Invoice> invoices,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
{
    /// <summary>The problem code of a year without figures.</summary>
    public const string NotConfigured = "enasarco_rate_not_configured";

    /// <summary>The first year of the reference figures (Laravel "withholding_recipients.agent.enasarco").</summary>
    private const int FirstReferenceYear = 2024;
    private const int LastReferenceYear = 2027;
    private const decimal ReferenceRate = 8.75m;
    private const string SingleMandate = "single_mandate";
    private const string MultiMandate = "multi_mandate";

    /// <summary>
    /// Gets the limits of a year: the tenant row of the annual limits, then the latest parameters not after the year, then
    /// the shared row of the year, then the reference figures.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The limits.</returns>
    /// <exception cref="FieldRuleViolationException">No figure exists for the year or an earlier one.</exception>
    public async Task<EnasarcoYearLimits> LimitsAsync(int year, CancellationToken cancellationToken)
    {
        var rows = await limits.ListAsync(l => l.Year == year, cancellationToken).ConfigureAwait(false);
        if (rows.FirstOrDefault(r => r.TenantId is not null) is { } own)
        {
            return From(own);
        }

        var agentType = await AgentTypeAsync(cancellationToken).ConfigureAwait(false);
        var candidates = await parameters.ListAsync(p => p.Year <= year && p.AgentType == agentType, cancellationToken).ConfigureAwait(false);
        if (candidates.OrderByDescending(p => p.Year).FirstOrDefault() is { } parameter)
        {
            var rate = Math.Round(parameter.RatePercent * parameter.AgentSharePercent / 100m, 2, MidpointRounding.AwayFromZero);
            return new EnasarcoYearLimits(rate, parameter.MinimumContribution, parameter.AnnualCeiling);
        }

        return rows.Count > 0 ? From(rows[0]) : Reference(year, agentType);
    }

    /// <summary>
    /// Gets the limits an issued document uses (Laravel "EnasarcoParameter::resolve"): the parameters of the company for
    /// exactly that year and mandate type, else the reference figures of the years Laravel seeds. Unlike
    /// <see cref="LimitsAsync"/> an earlier year is never reused.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="agentType">The mandate type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The limits, or <see langword="null"/> when none are configured.</returns>
    public async Task<EnasarcoYearLimits?> EmissionLimitsAsync(int year, string agentType, CancellationToken cancellationToken)
    {
        var rows = await parameters.ListAsync(p => p.Year == year && p.AgentType == agentType, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            var rate = Math.Round(rows[0].RatePercent * rows[0].AgentSharePercent / 100m, 2, MidpointRounding.AwayFromZero);
            return new EnasarcoYearLimits(rate, rows[0].MinimumContribution, rows[0].AnnualCeiling);
        }

        return year is >= FirstReferenceYear and <= LastReferenceYear && EnasarcoAgentTypes.IsValid(agentType)
            ? Reference(year, agentType)
            : null;
    }

    /// <summary>Sums the commissions and contributions invoiced to a principal in a year; credit notes subtract.</summary>
    /// <param name="contactId">The principal; <see langword="null"/> gives zero.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The commissions and the contributions.</returns>
    public async Task<(decimal Commissions, decimal Contributions)> YearToDateAsync(Guid? contactId, int year, CancellationToken cancellationToken)
    {
        if (contactId is not { } principal)
        {
            return (0m, 0m);
        }

        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var rows = await invoices.ListAsync(i => i.ContactId == principal && i.Date >= first && i.Date <= last, cancellationToken).ConfigureAwait(false);
        var commissions = rows.Sum(i => Signed(i, i.EnasarcoCommissions ?? i.EnasarcoBase ?? 0m));
        var contributions = rows.Sum(i => Signed(i, i.EnasarcoAmount));
        return (commissions, contributions);
    }

    private static EnasarcoYearLimits Reference(int year, string agentType)
    {
        var single = string.Equals(agentType, SingleMandate, StringComparison.Ordinal);
        var minimum = single ? 878m : 439m;
        var ceiling = single ? 46000m : 28000m;
        return year < FirstReferenceYear
            ? throw new FieldRuleViolationException(
                NotConfigured,
                "enasarco",
                string.Create(System.Globalization.CultureInfo.InvariantCulture, $"No ENASARCO rate is configured for {year}."),
                new Dictionary<string, object?>(StringComparer.Ordinal) { [nameof(year)] = year })
            : new EnasarcoYearLimits(ReferenceRate, minimum, ceiling);
    }

    private static decimal Signed(Invoice invoice, decimal amount) => invoice.IsCreditNote ? -amount : amount;

    private static EnasarcoYearLimits From(EnasarcoAnnualLimit row) => new(row.Rate, row.AnnualMinimum, row.AnnualMaximumCommission);

    private async Task<string> AgentTypeAsync(CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        return tenant?.Settings is { } settings && settings.TryGetValue("enasarco_agent_type", out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()!
            : MultiMandate;
    }
}
