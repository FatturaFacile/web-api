// <copyright file="LiquidityAlertEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>
/// Evaluates the early-warning conditions of the baseline forecast and keeps the alerts in step (Laravel "AlertService::evaluate"):
/// a condition raises one alert, notified on the dashboard and by mail; the same condition does not notify again within the
/// cooldown window, and an alert whose condition is gone resolves itself. Acknowledged alerts stay visible until the condition ends.
/// </summary>
/// <param name="forecast">The forecast.</param>
/// <param name="alerts">The alerts.</param>
/// <param name="notifications">The notifications.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class LiquidityAlertEvaluator(
    ForecastService forecast,
    IRepository<LiquidityAlert> alerts,
    AlertNotifications notifications,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IMapper mapper)
{
    /// <summary>Evaluates the conditions now, raises, refreshes and resolves the alerts and sends the notifications due.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alerts open or acknowledged afterwards, newest first.</returns>
    public async Task<IReadOnlyList<LiquidityAlertDto>> EvaluateAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var core = await forecast.CoreAsync(levers: null, DateOnly.FromDateTime(now), cancellationToken).ConfigureAwait(false);
        var active = (await alerts.ListAsync(a => a.Status == LiquidityAlertStatuses.Open || a.Status == LiquidityAlertStatuses.Acknowledged, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.DetectedAt)
            .ToList();
        var raised = new HashSet<string>(StringComparer.Ordinal);
        foreach (var condition in AlertConditions.Of(core))
        {
            _ = raised.Add(condition.Fingerprint);
            var alert = active.Find(a => string.Equals(a.Fingerprint, condition.Fingerprint, StringComparison.Ordinal));
            if (alert is null)
            {
                alert = new LiquidityAlert { Type = condition.Type, Status = LiquidityAlertStatuses.Open, Fingerprint = condition.Fingerprint, DetectedAt = now };
                Refresh(alert, condition);
                await alerts.AddAsync(alert, cancellationToken).ConfigureAwait(false);
                active.Add(alert);
            }
            else
            {
                Refresh(alert, condition);
                alerts.Update(alert);
            }

            if (AlertNotifications.IsDue(alert, core.Settings, now))
            {
                await notifications.NotifyAsync(alert, condition, core.Settings, cancellationToken).ConfigureAwait(false);
                alert.LastNotifiedAt = now;
            }
        }

        foreach (var alert in active.Where(a => !raised.Contains(a.Fingerprint)))
        {
            alert.Status = LiquidityAlertStatuses.Resolved;
            alert.ResolvedAt = now;
            alerts.Update(alert);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. active.Where(a => !string.Equals(a.Status, LiquidityAlertStatuses.Resolved, StringComparison.Ordinal)).OrderByDescending(a => a.DetectedAt).Select(mapper.Map<LiquidityAlertDto>)];
    }

    private static void Refresh(LiquidityAlert alert, AlertCondition condition)
    {
        alert.Severity = condition.Severity;
        alert.TitleKey = condition.TitleKey;
        alert.MessageKey = condition.MessageKey;
        alert.ParamsJson = JsonSerializer.Serialize(condition.Params);
    }
}
