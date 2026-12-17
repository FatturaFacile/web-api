// <copyright file="ConditionRuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>The fields a client may send for a condition rule.</summary>
public abstract record ConditionRuleFields
{
    /// <summary>Gets the asset, only when creating.</summary>
    public Optional<Guid?> AssetId { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the parameter.</summary>
    public Optional<string?> ParameterCode { get; init; }

    /// <summary>Gets the unit.</summary>
    public Optional<string?> Unit { get; init; }

    /// <summary>Gets the direction.</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the warning threshold.</summary>
    public Optional<decimal?> WarningThreshold { get; init; }

    /// <summary>Gets the critical threshold.</summary>
    public Optional<decimal?> CriticalThreshold { get; init; }

    /// <summary>Gets the maintenance plan.</summary>
    public Optional<Guid?> PlanId { get; init; }

    /// <summary>Gets a value indicating whether a critical reading opens a work order.</summary>
    public Optional<bool?> AutoWorkOrder { get; init; }

    /// <summary>Gets the hours between two automatic work orders.</summary>
    public Optional<int?> CooldownHours { get; init; }

    /// <summary>Gets a value indicating whether the rule is watched.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Writes the sent fields on a rule; the asset is not touched.</summary>
    /// <param name="rule">The rule.</param>
    public void ApplyTo(Domain.QualityMaintenance.QmcConditionRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        rule.Name = Name.Value ?? rule.Name;
        rule.ParameterCode = ParameterCode.Value ?? rule.ParameterCode;
        rule.Unit = Unit.HasValue ? Unit.Value : rule.Unit;
        rule.Direction = Direction.Value ?? rule.Direction;
        rule.WarningThreshold = WarningThreshold.Value ?? rule.WarningThreshold;
        rule.CriticalThreshold = CriticalThreshold.Value ?? rule.CriticalThreshold;
        rule.PlanId = PlanId.HasValue ? PlanId.Value : rule.PlanId;
        rule.AutoWorkOrder = AutoWorkOrder.Value ?? rule.AutoWorkOrder;
        rule.CooldownHours = CooldownHours.Value ?? rule.CooldownHours;
        rule.IsActive = IsActive.Value ?? rule.IsActive;
    }
}
