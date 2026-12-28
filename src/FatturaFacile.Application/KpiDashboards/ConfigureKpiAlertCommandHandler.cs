// <copyright file="ConfigureKpiAlertCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Handles <see cref="ConfigureKpiAlertCommand"/>.</summary>
/// <param name="session">The request context.</param>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConfigureKpiAlertCommandHandler(
    KpiSession session,
    IRepository<KpiThresholdRule> rules,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ConfigureKpiAlertCommand, KpiThresholdRuleDto>
{
    private const int DefaultCooldown = 1440;

    /// <inheritdoc/>
    public Task<KpiThresholdRuleDto> Handle(ConfigureKpiAlertCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<KpiThresholdRuleDto> HandleCoreAsync(ConfigureKpiAlertCommand request, CancellationToken cancellationToken)
    {
        var comparison = request.Operator.Value!;
        var warning = request.WarningValue.Value;
        var critical = request.CriticalValue.Value;

        // The critical boundary is the stricter one: lower for "<", higher for ">".
        if (warning is { } w && critical is { } c && (comparison[0] == '<' ? c > w : c < w))
        {
            throw KpiErrors.ThresholdOrder();
        }

        KpiThresholdRule rule;
        if (request.RuleId.Value is { } id)
        {
            rule = await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } found && found.TenantId == session.TenantId
                ? found
                : throw KpiErrors.RuleNotFound();
            rules.Update(rule);
        }
        else
        {
            rule = new KpiThresholdRule();
            rule.AssignTenant(session.TenantId);
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }

        rule.KpiCode = request.KpiCode.Value!;
        rule.Operator = comparison;
        rule.WarningValue = warning;
        rule.CriticalValue = critical;
        rule.ChannelsJson = JsonSerializer.Serialize((request.Channels.Value ?? [KpiVocabulary.InApp]).Distinct(StringComparer.Ordinal));
        rule.CooldownMinutes = request.CooldownMinutes.Value ?? DefaultCooldown;
        rule.IsActive = request.IsActive.Value ?? true;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<KpiThresholdRuleDto>(rule);
    }
}
