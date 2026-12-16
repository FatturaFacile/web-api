// <copyright file="PolicyFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>The fields shared by the creation and the change of a dunning policy.</summary>
public abstract record PolicyFields : IPolicyBody
{
    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Jurisdiction { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Currency { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> CustomerId { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsDefault { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MinOverdueAmount { get; init; }

    /// <inheritdoc/>
    public Optional<string?> InterestBasis { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> ContractualRatePercent { get; init; }

    /// <inheritdoc/>
    public Optional<IReadOnlyList<PolicyLevelInput>?> Levels { get; init; }
}
