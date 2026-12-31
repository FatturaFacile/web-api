// <copyright file="NetSalaryTariffReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Reads the withholding tax tariffs the company imported through the payroll module.</summary>
/// <param name="tariffs">The tariff rows.</param>
/// <param name="tenant">The current company.</param>
public sealed class NetSalaryTariffReader(IRepository<PayrollWithholdingTaxTariffRecord> tariffs, ITenantProvider tenant)
{
    private static readonly string[] BaseCodes = ["A0N", "A0Y"];

    /// <summary>Reads the rows a calculation may use.</summary>
    /// <param name="input">A valid input.</param>
    /// <param name="rules">The frontier rules of the year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows; none when the situation needs no tariff.</returns>
    public Task<NetSalaryTariff> ReadAsync(NetSalaryInput input, FrontierRules rules, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(rules);
        return ReadCoreAsync(input, rules, cancellationToken);
    }

    /// <summary>Lists the cantons whose tariff of a year was imported.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cantons with the first day of validity of their newest file.</returns>
    public async Task<IReadOnlyList<NetSalaryTariffDto>> ListAsync(int year, CancellationToken cancellationToken)
    {
        var (from, to) = YearRange(year);
        var tenantId = tenant.TenantId;

        // Every canton publishes the single tariff without children, with or without church tax: its rows are enough to list them.
        var rows = await tariffs.ListAsync(
            t => t.TenantId == tenantId && BaseCodes.Contains(t.TariffCode) && t.ValidFrom >= from && t.ValidFrom <= to,
            cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .GroupBy(r => r.Canton, StringComparer.Ordinal)
                .Select(g => new NetSalaryTariffDto(g.Key, g.Max(r => r.ValidFrom)))
                .OrderBy(t => t.Canton, StringComparer.Ordinal),
        ];
    }

    private static (DateOnly From, DateOnly To) YearRange(int year) => (new DateOnly(year, 1, 1), new DateOnly(year, 12, 31));

    private async Task<NetSalaryTariff> ReadCoreAsync(NetSalaryInput input, FrontierRules rules, CancellationToken cancellationToken)
    {
        if (string.Equals(input.Situation, NetSalarySituations.Resident, StringComparison.Ordinal) || input.ManualSourceRatePercent is not null)
        {
            return NetSalaryTariff.None;
        }

        var (from, to) = YearRange(input.Year.GetValueOrDefault());
        var canton = input.Canton;
        var codes = NetSalaryTariffCodes.Candidates(input, rules).ToList();
        var tenantId = tenant.TenantId;
        var fromStart = await tariffs.ListAsync(
            t => t.TenantId == tenantId && t.Canton == canton && codes.Contains(t.TariffCode) && t.ValidFrom >= from,
            cancellationToken).ConfigureAwait(false);
        List<PayrollWithholdingTaxTariffRecord> rows = [.. fromStart.Where(t => t.ValidFrom <= to)];
        var imported = rows.Count > 0 || await tariffs.AnyAsync(
            t => t.TenantId == tenantId && t.Canton == canton && t.ValidFrom >= from && t.ValidFrom <= to,
            cancellationToken).ConfigureAwait(false);
        return new NetSalaryTariff(rows, imported);
    }
}
