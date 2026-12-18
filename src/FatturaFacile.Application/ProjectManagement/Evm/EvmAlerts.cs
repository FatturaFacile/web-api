// <copyright file="EvmAlerts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>
/// Opens and resolves the earned value threshold alerts of a project and its WBS nodes (CPI below 0.90, SPI below 0.90, budget
/// absorption above 80 percent) and hands every newly opened breach to the notifier. The state of every node and metric is
/// stored, so a breach is notified once when it opens, again only when it worsens from warning to critical, and once more
/// when it was resolved and breaches anew.
/// </summary>
/// <param name="states">The alert states.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="clock">The clock.</param>
public sealed class EvmAlerts(IRepository<PrjEvmAlertState> states, IProjectEvmAlertNotifier notifier, TimeProvider clock)
{
    private static readonly string[] Metrics = ["cpi", "spi", "absorption"];

    /// <summary>Checks the nodes against the thresholds.</summary>
    /// <param name="project">The project.</param>
    /// <param name="nodes">The project and its nodes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of alerts notified.</returns>
    public Task<int> EvaluateAsync(PrjProject project, IReadOnlyList<AlertNode> nodes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(nodes);
        return EvaluateCoreAsync(project, nodes, cancellationToken);
    }

    private async Task<int> EvaluateCoreAsync(PrjProject project, IReadOnlyList<AlertNode> nodes, CancellationToken cancellationToken)
    {
        var known = (await states.ListAsync(s => s.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
            .ToDictionary(s => (s.NodeKey, s.Metric));
        var now = clock.GetUtcNow().UtcDateTime;
        var notified = 0;
        foreach (var node in nodes)
        {
            var key = node.WbsNodeId is { } id ? id.ToString("D") : "project";
            var breaches = FinancialEvm.Breaches(node.CostPerformanceIndex, node.SchedulePerformanceIndex, node.Absorption).ToDictionary(b => b.Metric, StringComparer.Ordinal);
            foreach (var metric in Metrics)
            {
                _ = known.TryGetValue((key, metric), out var state);
                if (!breaches.TryGetValue(metric, out var breach))
                {
                    Resolve(state, now);
                    continue;
                }

                var isNew = state?.IsOpen != true;
                var escalated = state is { IsOpen: true } && string.Equals(state.Severity, "warning", StringComparison.Ordinal) && string.Equals(breach.Severity, "critical", StringComparison.Ordinal);
                var saved = state ?? new PrjEvmAlertState { ProjectId = project.Id, WbsNodeId = node.WbsNodeId, Metric = metric, NodeKey = key };
                saved.Severity = breach.Severity;
                saved.MetricValue = breach.Value;
                saved.Threshold = breach.Threshold;
                saved.IsOpen = true;
                saved.OpenedAt = isNew ? now : saved.OpenedAt;
                saved.ResolvedAt = null;
                if (isNew || escalated)
                {
                    await notifier.NotifyAsync(new ProjectEvmAlert(project.Id, project.ProjectNumber, node.WbsNodeId, node.Label, metric, breach.Value, breach.Threshold, breach.Severity), cancellationToken).ConfigureAwait(false);
                    saved.LastNotifiedAt = now;
                    notified++;
                }

                await SaveAsync(project, saved, state is null, cancellationToken).ConfigureAwait(false);
            }
        }

        return notified;
    }

    private void Resolve(PrjEvmAlertState? state, DateTime now)
    {
        if (state is not { IsOpen: true })
        {
            return;
        }

        state.IsOpen = false;
        state.ResolvedAt = now;
        states.Update(state);
    }

    private async Task SaveAsync(PrjProject project, PrjEvmAlertState state, bool isNew, CancellationToken cancellationToken)
    {
        if (!isNew)
        {
            states.Update(state);
            return;
        }

        state.AssignCompany(project.CompanyId);
        await states.AddAsync(state, cancellationToken).ConfigureAwait(false);
    }
}
