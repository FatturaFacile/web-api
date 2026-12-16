// <copyright file="AllocationRuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>The fields of an allocation rule form (Laravel "AllocationRuleRequest").</summary>
public abstract record AllocationRuleFields
{
    /// <summary>Gets the name (up to 160 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the source cost center.</summary>
    public Optional<Guid?> SourceCostCenterId { get; init; }

    /// <summary>Gets the driver.</summary>
    public Optional<string?> DriverType { get; init; }

    /// <summary>Gets the step (1 to 99).</summary>
    public Optional<int?> StepOrder { get; init; }

    /// <summary>Gets the recipients (at least one).</summary>
    public Optional<IReadOnlyList<AllocationRecipientInput>?> Recipients { get; init; }

    /// <summary>Gets whether the rule takes part in the runs.</summary>
    public Optional<bool?> IsActive { get; init; }
}
