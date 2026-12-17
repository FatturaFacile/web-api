// <copyright file="ConditionRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>A condition monitoring rule.</summary>
public sealed record ConditionRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string? AssetCode { get; init; }

    /// <summary>Gets the asset name.</summary>
    public string? AssetName { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the parameter.</summary>
    public string ParameterCode { get; init; } = string.Empty;

    /// <summary>Gets the unit.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the warning threshold.</summary>
    public string WarningThreshold { get; init; } = string.Empty;

    /// <summary>Gets the critical threshold.</summary>
    public string CriticalThreshold { get; init; } = string.Empty;

    /// <summary>Gets the maintenance plan.</summary>
    public Guid? PlanId { get; init; }

    /// <summary>Gets a value indicating whether a critical reading opens a work order.</summary>
    public bool AutoWorkOrder { get; init; }

    /// <summary>Gets the hours between two automatic work orders.</summary>
    public int CooldownHours { get; init; }

    /// <summary>Gets a value indicating whether the rule is watched.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets when the rule last opened a work order.</summary>
    public DateTime? LastTriggeredAt { get; init; }
}
