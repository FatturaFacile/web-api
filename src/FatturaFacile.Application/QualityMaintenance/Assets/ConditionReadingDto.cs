// <copyright file="ConditionReadingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>A value measured against a condition rule.</summary>
public sealed record ConditionReadingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the rule.</summary>
    public Guid RuleId { get; init; }

    /// <summary>Gets the rule name.</summary>
    public string? RuleName { get; init; }

    /// <summary>Gets the parameter.</summary>
    public string? ParameterCode { get; init; }

    /// <summary>Gets the unit.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the value.</summary>
    public string Value { get; init; } = string.Empty;

    /// <summary>Gets when it was measured.</summary>
    public DateTime ReadAt { get; init; }

    /// <summary>Gets the evaluation.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the work order.</summary>
    public Guid? WorkOrderId { get; init; }

    /// <summary>Gets the origin.</summary>
    public string Source { get; init; } = string.Empty;
}
