// <copyright file="AllocationTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>One transfer a run would post.</summary>
public sealed record AllocationTransferDto
{
    /// <summary>Gets the rule.</summary>
    public Guid RuleId { get; init; }

    /// <summary>Gets the step of the rule.</summary>
    public int StepOrder { get; init; }

    /// <summary>Gets the source cost center.</summary>
    public Guid SourceCostCenterId { get; init; }

    /// <summary>Gets the type of the recipient.</summary>
    public string RecipientType { get; init; } = string.Empty;

    /// <summary>Gets the recipient.</summary>
    public Guid RecipientId { get; init; }

    /// <summary>Gets the driver.</summary>
    public string DriverType { get; init; } = string.Empty;

    /// <summary>Gets the weight of the recipient.</summary>
    public decimal DriverWeight { get; init; }

    /// <summary>Gets the amount moved.</summary>
    public decimal Amount { get; init; }
}
