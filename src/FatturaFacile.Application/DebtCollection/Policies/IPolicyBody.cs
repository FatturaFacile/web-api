// <copyright file="IPolicyBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>The fields of a dunning policy.</summary>
public interface IPolicyBody
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the jurisdiction.</summary>
    public Optional<string?> Jurisdiction { get; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; }

    /// <summary>Gets a value indicating whether the policy is the default.</summary>
    public Optional<bool?> IsDefault { get; }

    /// <summary>Gets a value indicating whether the policy is used.</summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>Gets the smallest overdue amount that is dunned.</summary>
    public Optional<decimal?> MinOverdueAmount { get; }

    /// <summary>Gets the interest basis.</summary>
    public Optional<string?> InterestBasis { get; }

    /// <summary>Gets the contractual annual rate in percent.</summary>
    public Optional<decimal?> ContractualRatePercent { get; }

    /// <summary>Gets the levels.</summary>
    public Optional<IReadOnlyList<PolicyLevelInput>?> Levels { get; }
}
