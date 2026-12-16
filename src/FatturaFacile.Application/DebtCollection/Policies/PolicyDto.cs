// <copyright file="PolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>A dunning policy with its levels.</summary>
public sealed record PolicyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the currency the policy is limited to.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the customer the policy is written for.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets a value indicating whether the policy is the default of its jurisdiction.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets a value indicating whether the policy is used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the smallest overdue amount that is dunned.</summary>
    public decimal MinOverdueAmount { get; init; }

    /// <summary>Gets the day-count basis of the interest.</summary>
    public string InterestBasis { get; init; } = string.Empty;

    /// <summary>Gets the contractual annual rate in percent.</summary>
    public decimal? ContractualRatePercent { get; init; }

    /// <summary>Gets the levels, from the lowest.</summary>
    public IReadOnlyList<PolicyLevelDto> Levels { get; init; } = [];
}
