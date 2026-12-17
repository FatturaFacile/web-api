// <copyright file="ConditionReadingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>One reading sent by a client.</summary>
public sealed record ConditionReadingInput
{
    /// <summary>Gets the rule.</summary>
    public Guid? RuleId { get; init; }

    /// <summary>Gets the measured value.</summary>
    public decimal? Value { get; init; }

    /// <summary>Gets when it was measured.</summary>
    public DateTime? ReadAt { get; init; }

    /// <summary>Gets the origin.</summary>
    public string? Source { get; init; }
}
