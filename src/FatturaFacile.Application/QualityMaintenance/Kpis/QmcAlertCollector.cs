// <copyright file="QmcAlertCollector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quality.Instruments;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Collects what needs attention now: calibrations, breakdowns, overdue CAPA and 8D and critical readings.</summary>
/// <param name="instruments">The instruments.</param>
/// <param name="orders">The work orders.</param>
/// <param name="capaActions">The CAPA actions.</param>
/// <param name="reports">The 8D reports.</param>
/// <param name="rules">The condition rules.</param>
/// <param name="readings">The condition readings.</param>
/// <param name="executor">The query executor.</param>
public sealed class QmcAlertCollector(
    IRepository<QualityInstrument> instruments,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QualityCapaAction> capaActions,
    IRepository<QmcEightDReport> reports,
    IRepository<QmcConditionRule> rules,
    IRepository<QmcConditionReading> readings,
    IQueryExecutor executor)
{
    private const int Limit = 100;

    /// <summary>Collects the alerts.</summary>
    /// <param name="today">The current day of the tenant.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>At most 100 alerts.</returns>
    public async Task<IReadOnlyList<QmcAlertDto>> CollectAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var alerts = new List<QmcAlertDto>();
        await AddCalibrationsAsync(alerts, today, cancellationToken).ConfigureAwait(false);
        await AddBreakdownsAsync(alerts, cancellationToken).ConfigureAwait(false);
        await AddOverdueAsync(alerts, today, cancellationToken).ConfigureAwait(false);
        await AddConditionsAsync(alerts, cancellationToken).ConfigureAwait(false);
        return [.. alerts.Take(Limit)];
    }

    private static QmcAlertDto Alert(string type, string severity, Guid id, string label, DateOnly? due) =>
        new() { Type = type, Severity = severity, LabelKey = "QMC.ALERT." + type, ReferenceId = id, ReferenceLabel = label, DueDate = due };

    private async Task AddCalibrationsAsync(List<QmcAlertDto> alerts, DateOnly today, CancellationToken cancellationToken)
    {
        var all = await instruments.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var overdue = all.Where(x => string.Equals(InstrumentBook.CalibrationStatus(x, today), "overdue", StringComparison.Ordinal));
        alerts.AddRange(overdue.Select(x => Alert("calibration_overdue", "high", x.Id, x.Code, x.NextDueOn)));
    }

    private async Task AddBreakdownsAsync(List<QmcAlertDto> alerts, CancellationToken cancellationToken)
    {
        var open = MaintenanceStatuses.Open;
        var query = orders.Query()
            .Where(x => x.MaintenanceType == "emergency" && open.Contains(x.Status) && (x.Priority == "critical" || x.Priority == "high"))
            .OrderBy(x => x.ScheduledDate)
            .Take(Limit);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        alerts.AddRange(rows.Select(x => Alert("breakdown_open", string.Equals(x.Priority, "critical", StringComparison.Ordinal) ? "critical" : "high", x.Id, x.WorkOrderNumber, x.ScheduledDate)));
    }

    private async Task AddOverdueAsync(List<QmcAlertDto> alerts, DateOnly today, CancellationToken cancellationToken)
    {
        var pending = QualityVocabulary.PendingActionStatuses;
        var capa = capaActions.Query().Where(x => pending.Contains(x.Status) && x.DueDate < today).OrderBy(x => x.DueDate).Take(Limit);
        var overdueCapa = await executor.ToListAsync(capa, cancellationToken).ConfigureAwait(false);
        alerts.AddRange(overdueCapa.Select(x => Alert("capa_overdue", "high", x.Id, x.Number, x.DueDate)));

        var active = QmcVocabulary.ActiveEightDStatuses;
        var late = reports.Query().Where(x => active.Contains(x.Status) && x.TargetDate < today).OrderBy(x => x.TargetDate).Take(Limit);
        var overdueReports = await executor.ToListAsync(late, cancellationToken).ConfigureAwait(false);
        alerts.AddRange(overdueReports.Select(x => Alert("eight_d_overdue", "high", x.Id, x.Number, x.TargetDate)));
    }

    private async Task AddConditionsAsync(List<QmcAlertDto> alerts, CancellationToken cancellationToken)
    {
        var watched = await executor.ToListAsync(rules.Query().Where(x => x.IsActive).OrderBy(x => x.Name).Take(Limit), cancellationToken).ConfigureAwait(false);
        foreach (var rule in watched)
        {
            var ruleId = rule.Id;
            var query = readings.Query().Where(x => x.RuleId == ruleId).OrderByDescending(x => x.ReadAt).ThenByDescending(x => x.CreatedAt).Take(1);
            var latest = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
            if (latest.Count > 0 && string.Equals(latest[0].Status, QmcConditionEvaluator.Critical, StringComparison.Ordinal))
            {
                alerts.Add(Alert("condition_critical", "critical", latest[0].Id, rule.Name, DateOnly.FromDateTime(latest[0].ReadAt)));
            }
        }
    }
}
