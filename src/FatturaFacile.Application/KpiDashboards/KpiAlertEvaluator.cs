// <copyright file="KpiAlertEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>
/// Evaluates the rules of an indicator against its value (in the accounting currency). One alert is raised per rule and
/// severity until the cooldown ends.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="alerts">The breaches.</param>
/// <param name="session">The request context.</param>
/// <param name="logger">The logger.</param>
public sealed partial class KpiAlertEvaluator(
    IRepository<KpiThresholdRule> rules,
    IRepository<KpiThresholdAlert> alerts,
    KpiSession session,
    ILogger<KpiAlertEvaluator> logger)
{
    /// <summary>The severity of a value, the critical boundary checked first.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="value">The value.</param>
    /// <returns>The severity and the boundary crossed, or <see langword="null"/>.</returns>
    public static (string Severity, decimal Threshold)? Severity(KpiThresholdRule rule, decimal value)
    {
        ArgumentNullException.ThrowIfNull(rule);
        bool Crosses(decimal boundary) => rule.Operator switch
        {
            "<" => value < boundary,
            "<=" => value <= boundary,
            ">" => value > boundary,
            _ => value >= boundary,
        };
        if (rule.CriticalValue is { } critical && Crosses(critical))
        {
            return (KpiVocabulary.Critical, critical);
        }

        return rule.WarningValue is { } warning && Crosses(warning) ? (KpiVocabulary.Warning, warning) : null;
    }

    /// <summary>Raises the new breaches of an indicator; the caller saves them.</summary>
    /// <param name="kpi">The indicator.</param>
    /// <param name="value">The value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The breaches raised now.</returns>
    public Task<IReadOnlyList<KpiWidgetAlertDto>> EvaluateAsync(KpiDefinition kpi, decimal? value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(kpi);
        return EvaluateAsyncCoreAsync(kpi, value, cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "KPI threshold push queued for {Kpi} ({Severity}): {DeepLink}")]
    private static partial void LogPushQueued(ILogger logger, string kpi, string severity, string deepLink);

    private async Task<IReadOnlyList<KpiWidgetAlertDto>> EvaluateAsyncCoreAsync(KpiDefinition kpi, decimal? value, CancellationToken cancellationToken)
    {
        if (value is not { } observed)
        {
            return [];
        }

        List<KpiWidgetAlertDto> raised = [];
        var code = kpi.Code;
        var now = session.Now;
        foreach (var rule in await rules.ListAsync(r => r.KpiCode == code && r.IsActive, cancellationToken).ConfigureAwait(false))
        {
            if (Severity(rule, observed) is not { } breach)
            {
                continue;
            }

            var ruleId = rule.Id;
            var severity = breach.Severity;
            if (await alerts.AnyAsync(a => a.RuleId == ruleId && a.Severity == severity && a.CooldownUntil > now, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var alert = new KpiThresholdAlert
            {
                RuleId = ruleId,
                KpiCode = code,
                Severity = severity,
                ObservedValue = observed,
                ThresholdValue = breach.Threshold,
                Status = KpiVocabulary.Open,
                ChannelsJson = rule.ChannelsJson,
                TriggeredAt = now,
                CooldownUntil = now.AddMinutes(rule.CooldownMinutes),
            };
            alert.AssignTenant(session.TenantId);
            await alerts.AddAsync(alert, cancellationToken).ConfigureAwait(false);
            if (logger.IsEnabled(LogLevel.Information) && rule.ChannelsJson.Contains('"' + KpiVocabulary.Push + '"', StringComparison.Ordinal))
            {
                var link = KpiMappingProfile.DeepLink(code);
                LogPushQueued(logger, code, severity, link);
            }

            raised.Add(new KpiWidgetAlertDto(severity, observed, breach.Threshold));
        }

        return raised;
    }
}
