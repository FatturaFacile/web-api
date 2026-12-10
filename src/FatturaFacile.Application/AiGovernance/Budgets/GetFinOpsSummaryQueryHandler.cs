// <copyright file="GetFinOpsSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Handles <see cref="GetFinOpsSummaryQuery"/>. The costs of the ledger are converted to the currency of the company with the
/// reference rate.
/// </summary>
/// <param name="logs">The register.</param>
/// <param name="tenants">The companies.</param>
/// <param name="catalogue">The budgets.</param>
/// <param name="calculator">The consumption calculator.</param>
/// <param name="users">The user directory.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class GetFinOpsSummaryQueryHandler(
    IRepository<AiAuditLog> logs,
    IRepository<Tenant> tenants,
    BudgetCatalogue catalogue,
    BudgetUsageCalculator calculator,
    IUserDirectory users,
    IQueryExecutor executor,
    ITenantProvider tenant,
    IDateTimeProvider clock)
    : IRequestHandler<GetFinOpsSummaryQuery, FinOpsSummaryDto>
{
    private const int CostDecimals = 4;
    private const int PercentDecimals = 2;

    /// <inheritdoc/>
    public Task<FinOpsSummaryDto> Handle(GetFinOpsSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsBlocked(string status) =>
        new[] { AuditStatuses.BlockedBudget, AuditStatuses.BlockedOptOut, AuditStatuses.BlockedSovereigntyPolicy }.Contains(status, StringComparer.Ordinal);

    private static decimal Percent(int part, int whole) => Math.Round(part / (decimal)whole * 100m, PercentDecimals, MidpointRounding.AwayFromZero);

    private static FinOpsTrafficDto Traffic(IReadOnlyList<AuditRow> audit)
    {
        var routed = audit.Count(a => a.Routed);
        var sovereign = audit.Count(a => a.Routed && a.Sovereign);
        return new FinOpsTrafficDto(
            routed,
            sovereign,
            routed - sovereign,
            routed == 0 ? 100m : Percent(sovereign, routed),
            routed == 0 ? 0m : Percent(routed - sovereign, routed));
    }

    private static FinOpsTotalsDto Totals(IReadOnlyList<LedgerUsageRow> rows, string currency)
    {
        var inputTokens = rows.Sum(r => r.InputTokens);
        var outputTokens = rows.Sum(r => r.OutputTokens);
        var cost = rows.Sum(r => AiGovernanceDefaults.Convert(r.EstimatedCost, r.Currency, currency));
        return new FinOpsTotalsDto(inputTokens + outputTokens, inputTokens, outputTokens, Math.Round(cost, CostDecimals, MidpointRounding.AwayFromZero), rows.Count);
    }

    private static List<FinOpsBucketDto> Breakdown(IReadOnlyList<LedgerUsageRow> rows, string currency, Func<LedgerUsageRow, string?> key)
    {
        var buckets = new List<FinOpsBucketDto>();
        foreach (var group in rows.GroupBy(r => key(r) ?? string.Empty, StringComparer.Ordinal))
        {
            var cost = group.Sum(r => AiGovernanceDefaults.Convert(r.EstimatedCost, r.Currency, currency));
            buckets.Add(new FinOpsBucketDto(group.Key.Length == 0 ? null : group.Key, group.Sum(r => r.TotalTokens), Math.Round(cost, CostDecimals, MidpointRounding.AwayFromZero), group.Count()));
        }

        return [.. buckets.OrderByDescending(b => b.Tokens)];
    }

    private async Task<FinOpsSummaryDto> HandleCoreAsync(GetFinOpsSummaryQuery request, CancellationToken cancellationToken)
    {
        var period = AiGovernanceDefaults.ResolvePeriod(request.Period, clock.UtcNow);
        var currency = await CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var rows = await calculator.LoadAsync(period, cancellationToken).ConfigureAwait(false);
        var start = AiGovernanceDefaults.PeriodStart(period);
        var end = start.AddMonths(1);
        var audit = await executor.ToListAsync(
            logs.Query().Where(l => l.CreatedAt >= start && l.CreatedAt < end).Select(l => new AuditRow(l.ProviderUsed != null, l.IsSovereignRoute, l.Status, l.PiiEntitiesDetectedCount)),
            cancellationToken).ConfigureAwait(false);
        var pending = await logs.CountAsync(l => l.HitlStatus == HitlStatuses.Pending, cancellationToken).ConfigureAwait(false);
        var budgets = await catalogue.AllAsync(cancellationToken).ConfigureAwait(false);
        var byUser = await NamedAsync(Breakdown(rows, currency, r => r.UserId?.ToString("D")), cancellationToken).ConfigureAwait(false);
        return new FinOpsSummaryDto(
            period,
            currency,
            Totals(rows, currency),
            audit.Sum(a => (long)a.Pii),
            Traffic(audit),
            audit.Count(a => IsBlocked(a.Status)),
            pending,
            Breakdown(rows, currency, r => r.FeatureCode),
            Breakdown(rows, currency, r => r.DepartmentId?.ToString("D")),
            byUser,
            Breakdown(rows, currency, r => r.ModelName),
            [.. budgets.Select(budget => BudgetDto.From(budget, BudgetUsageCalculator.Usage(budget, rows)))]);
    }

    private async Task<IReadOnlyList<FinOpsBucketDto>> NamedAsync(List<FinOpsBucketDto> buckets, CancellationToken cancellationToken)
    {
        var named = new List<FinOpsBucketDto>(buckets.Count);
        foreach (var bucket in buckets)
        {
            string? name = null;
            if (Guid.TryParse(bucket.Key, out var id))
            {
                name = (await users.FindAsync(id, cancellationToken).ConfigureAwait(false))?.Name;
            }

            named.Add(bucket with { UserName = name });
        }

        return named;
    }

    private async Task<string> CurrencyAsync(CancellationToken cancellationToken)
    {
        var company = tenant.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var currency = (company?.DefaultCurrency ?? string.Empty).ToUpperInvariant();
        return AiTokenBudget.Currencies.Contains(currency, StringComparer.Ordinal) ? currency : AiGovernanceDefaults.FallbackCurrency;
    }

    private sealed record AuditRow(bool Routed, bool Sovereign, string Status, int Pii);
}
