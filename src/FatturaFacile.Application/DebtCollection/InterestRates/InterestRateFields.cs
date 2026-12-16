// <copyright file="InterestRateFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>The fields shared by the creation and the change of an interest rate period.</summary>
public abstract record InterestRateFields : IInterestRateBody
{
    /// <inheritdoc/>
    public Optional<string?> Jurisdiction { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Kind { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> BaseRatePercent { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MarkupPercent { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> EffectiveFrom { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> EffectiveTo { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
