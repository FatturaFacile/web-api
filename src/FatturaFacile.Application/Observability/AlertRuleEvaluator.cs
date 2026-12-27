// <copyright file="AlertRuleEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Observability;

/// <summary>
/// Evaluates the enabled rules. A breach lasting the configured evaluations opens one incident per rule, reminds at most
/// once per cooldown while it is not acknowledged, and closes it when the value is back inside the threshold.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="incidents">The incidents.</param>
/// <param name="calculator">The figures.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AlertRuleEvaluator(
    IRepository<AlertRule> rules,
    IRepository<AlertIncident> incidents,
    WindowStatsCalculator calculator,
    AlertNotifier notifier,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IMapper mapper)
{
    /// <summary>Runs one evaluation round.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public async Task<AlertEvaluationSummary> EvaluateAsync(CancellationToken cancellationToken)
    {
        var summary = new AlertEvaluationSummary(0, 0, 0, 0, 0);
        var enabled = await rules.ListAsync(r => r.Enabled, cancellationToken).ConfigureAwait(false);
        var cache = new Dictionary<(Guid?, int), WindowStats>();
        var pending = new List<(AlertRule Rule, AlertIncident Incident, string Event)>();
        foreach (var rule in enabled.OrderBy(r => r.CreatedAt))
        {
            var scope = AlertMetrics.IsTenantScopable(rule.Metric) ? rule.TenantId : null;
            if (!cache.TryGetValue((scope, rule.WindowMinutes), out var stats))
            {
                stats = scope is { } tenant
                    ? await calculator.TenantAsync(tenant, rule.WindowMinutes, cancellationToken).ConfigureAwait(false)
                    : WindowStatsCalculator.Aggregate(await calculator.SnapshotsAsync(rule.WindowMinutes, cancellationToken).ConfigureAwait(false));
                cache[(scope, rule.WindowMinutes)] = stats;
            }

            rule.LastEvaluatedAt = clock.UtcNow;
            rules.Update(rule);
            if (!stats.HasData || stats.ValueOf(rule.Metric) is not { } value)
            {
                summary = summary with { Skipped = summary.Skipped + 1 };
                continue;
            }

            summary = await ApplyAsync(rule, value, summary with { Evaluated = summary.Evaluated + 1 }, pending, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // Notifications leave after the incidents are stored.
        foreach (var (rule, incident, what) in pending)
        {
            var channels = JsonSerializer.Deserialize<List<AlertChannelDto>>(rule.ChannelsJson) ?? [];
            if (channels.Count > 0)
            {
                _ = await notifier.NotifyAsync(channels, new AlertNotification(what, mapper.Map<AlertIncidentDto>(incident)), cancellationToken).ConfigureAwait(false);
            }
        }

        return summary;
    }

    private static bool CooledDown(DateTime? since, int minutes, DateTime now) => since is null || since.Value.AddMinutes(minutes) <= now;

    private async Task<AlertEvaluationSummary> ApplyAsync(
        AlertRule rule,
        double value,
        AlertEvaluationSummary summary,
        List<(AlertRule Rule, AlertIncident Incident, string Event)> pending,
        CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var found = await incidents.ListAsync(i => i.RuleId == rule.Id && i.Status != IncidentStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        var open = found.Count > 0 ? found[0] : null;
        if (!AlertOperators.Breaches(value, rule.Operator, rule.Threshold))
        {
            rule.BreachCount = 0;
            if (open is null)
            {
                return summary;
            }

            open.Status = IncidentStatuses.Resolved;
            open.ResolvedAt = now;
            open.ObservedValue = value;
            open.LastNotifiedAt = now;
            incidents.Update(open);
            pending.Add((rule, open, "resolved"));
            return summary with { Resolved = summary.Resolved + 1 };
        }

        rule.BreachCount = Math.Min(rule.BreachCount + 1, 1_000_000);
        if (rule.BreachCount < rule.ConsecutiveBreaches)
        {
            return summary;
        }

        if (open is not null)
        {
            open.ObservedValue = value;
            open.Occurrences++;
            incidents.Update(open);
            if (!string.Equals(open.Status, IncidentStatuses.Open, StringComparison.Ordinal) || !CooledDown(open.LastNotifiedAt, rule.CooldownMinutes, now))
            {
                return summary;
            }

            open.LastNotifiedAt = now;
            pending.Add((rule, open, "reminder"));
            return summary with { Reminders = summary.Reminders + 1 };
        }

        var incident = new AlertIncident
        {
            TenantId = rule.TenantId,
            RuleId = rule.Id,
            RunbookId = rule.RunbookId,
            Title = rule.Name,
            Metric = rule.Metric,
            Severity = rule.Severity,
            Component = rule.Component ?? AlertMetrics.DefaultComponent(rule.Metric),
            ObservedValue = value,
            Threshold = rule.Threshold,
            OpenedAt = now,
        };

        // A flapping rule that reopens inside its cooldown records the incident but stays quiet.
        if (CooledDown(rule.LastTriggeredAt, rule.CooldownMinutes, now))
        {
            incident.LastNotifiedAt = now;
            pending.Add((rule, incident, "opened"));
        }

        rule.LastTriggeredAt = now;
        await incidents.AddAsync(incident, cancellationToken).ConfigureAwait(false);
        return summary with { Opened = summary.Opened + 1 };
    }
}
