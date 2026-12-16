// <copyright file="AllocationRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>An overhead allocation rule (Laravel "AllocationRuleResource").</summary>
public sealed record AllocationRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the source cost center.</summary>
    public Guid SourceCostCenterId { get; init; }

    /// <summary>Gets the driver.</summary>
    public string DriverType { get; init; } = string.Empty;

    /// <summary>Gets the step.</summary>
    public int StepOrder { get; init; }

    /// <summary>Gets the recipients.</summary>
    public IReadOnlyList<AllocationRecipientDto> Recipients { get; init; } = [];

    /// <summary>Gets a value indicating whether the rule takes part in the runs.</summary>
    public bool IsActive { get; init; }
}
