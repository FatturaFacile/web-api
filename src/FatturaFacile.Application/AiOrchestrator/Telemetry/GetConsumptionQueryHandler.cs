// <copyright file="GetConsumptionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Telemetry;

/// <summary>
/// Handles <see cref="GetConsumptionQuery"/> (Laravel "GetTenantAiTokenConsumptionAndCostHandler"): totals, budget utilisation, the
/// breakdown by capability, provider, model and status and the daily trend. Costs booked in another currency than the budget one are
/// converted; blocked calls count as invocations with zero tokens. The rows are folded in memory so that the portable (SQLite)
/// database needs no decimal aggregation.
/// </summary>
/// <param name="telemetry">The telemetry repository.</param>
/// <param name="policies">The policy repository.</param>
/// <param name="clock">The clock.</param>
public sealed class GetConsumptionQueryHandler(
    IRepository<AiInvocationTelemetry> telemetry,
    IRepository<TenantAiProviderRouting> policies,
    IDateTimeProvider clock)
    : IRequestHandler<GetConsumptionQuery, ConsumptionDto>
{
    /// <inheritdoc/>
    public Task<ConsumptionDto> Handle(GetConsumptionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Money(decimal amount) => amount.ToString("0.000000", CultureInfo.InvariantCulture);

    private static decimal Cost(AiInvocationTelemetry row, string currency) =>
        OrchestratorDefaults.Convert(row.EstimatedCost, row.Currency, currency);

    private static ConsumptionBreakdownDto Fold(IGrouping<string, AiInvocationTelemetry> group, string currency) => new(
        group.Key,
        group.Count(),
        group.Sum(r => (long)r.InputTokens),
        group.Sum(r => (long)r.OutputTokens),
        Money(group.Sum(r => Cost(r, currency))),
        group.Sum(r => r.PiiRedactedCount),
        currency);

    private static List<ConsumptionBreakdownDto> Breakdown(IEnumerable<AiInvocationTelemetry> rows, Func<AiInvocationTelemetry, string> key, string currency) =>
        [.. rows.GroupBy(key, StringComparer.Ordinal).Select(group => Fold(group, currency)).OrderByDescending(row => row.Invocations)];

    private static ConsumptionTotalsDto Totals(List<AiInvocationTelemetry> rows, string currency)
    {
        var timed = rows.Where(r => r.LatencyMs > 0).ToList();
        var hits = rows.Count(r => r.IsCacheHit);
        var input = rows.Sum(r => (long)r.InputTokens);
        var output = rows.Sum(r => (long)r.OutputTokens);
        return new ConsumptionTotalsDto(
            rows.Count,
            input,
            output,
            input + output,
            Money(rows.Sum(r => Cost(r, currency))),
            currency,
            timed.Count > 0 ? (int)Math.Round(timed.Sum(r => (long)r.LatencyMs) / (double)timed.Count, MidpointRounding.AwayFromZero) : 0,
            rows.Sum(r => r.PiiRedactedCount),
            hits,
            rows.Count > 0 ? Math.Round(hits * 100m / rows.Count, 2, MidpointRounding.AwayFromZero) : 0m);
    }

    private static ConsumptionDailyDto Day(ConsumptionBreakdownDto row) =>
        new(row.Key, row.Key, row.Invocations, row.InputTokens, row.OutputTokens, row.EstimatedCost, row.PiiRedactedCount, row.Currency);

    private static List<ConsumptionDailyDto> Daily(List<AiInvocationTelemetry> rows, string currency) =>
        [.. Breakdown(rows, r => (r.CreatedAt ?? default).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), currency).OrderBy(row => row.Key, StringComparer.Ordinal).Select(Day)];

    private async Task<ConsumptionDto> HandleCoreAsync(GetConsumptionQuery query, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var from = query.From.Value is { } first ? first.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) : monthStart;
        var to = query.To.Value is { } last ? last.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc) : now.Date.AddDays(1).AddTicks(-1);
        var policy = (await policies.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var currency = policy?.BudgetCurrency ?? BudgetCurrencies.Chf;
        var cap = policy?.MonthlyTokenBudgetCapAmount;
        var rows = (await telemetry.ListAsync(t => t.CreatedAt >= from && t.CreatedAt <= to, cancellationToken).ConfigureAwait(false)).ToList();
        var monthRows = await telemetry.ListAsync(t => t.CreatedAt >= monthStart, cancellationToken).ConfigureAwait(false);
        var spend = Math.Round(monthRows.Sum(r => Cost(r, currency)), 6, MidpointRounding.AwayFromZero);
        var capped = cap is > 0m;
        return new ConsumptionDto(
            new ConsumptionPeriodDto(from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            Totals(rows, currency),
            new ConsumptionBudgetDto(
                cap?.ToString("0.00", CultureInfo.InvariantCulture),
                currency,
                Money(spend),
                capped ? Math.Round(spend / cap!.Value * 100m, 2, MidpointRounding.AwayFromZero) : null,
                capped && spend >= cap!.Value,
                policy?.DegradeToLocalOnBudgetExceeded ?? true,
                policy?.DataResidencyMode ?? DataResidencyModes.CloudAllowed),
            Breakdown(rows, r => r.TaskCapability, currency),
            Breakdown(rows, r => r.ProviderUsed, currency),
            Breakdown(rows, r => r.ModelUsed, currency),
            Breakdown(rows, r => r.Status, currency),
            Daily(rows, currency));
    }
}
