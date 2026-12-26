// <copyright file="ConfigureKpiAlertCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Creates or updates a threshold rule.</summary>
public sealed record ConfigureKpiAlertCommand : IRequest<KpiThresholdRuleDto>
{
    /// <summary>Gets the rule to update.</summary>
    public Optional<Guid?> RuleId { get; init; }

    /// <summary>Gets the indicator.</summary>
    public Optional<string?> KpiCode { get; init; }

    /// <summary>Gets the operator.</summary>
    public Optional<string?> Operator { get; init; }

    /// <summary>Gets the warning boundary.</summary>
    public Optional<decimal?> WarningValue { get; init; }

    /// <summary>Gets the critical boundary.</summary>
    public Optional<decimal?> CriticalValue { get; init; }

    /// <summary>Gets the channels.</summary>
    public Optional<IReadOnlyList<string>?> Channels { get; init; }

    /// <summary>Gets the cooldown in minutes.</summary>
    public Optional<int?> CooldownMinutes { get; init; }

    /// <summary>Gets whether the rule is evaluated.</summary>
    public Optional<bool?> IsActive { get; init; }
}
