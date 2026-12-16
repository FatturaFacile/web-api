// <copyright file="IInterestRateBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>The fields of an interest rate period.</summary>
public interface IInterestRateBody
{
    /// <summary>Gets the jurisdiction.</summary>
    public Optional<string?> Jurisdiction { get; }

    /// <summary>Gets the kind of rate.</summary>
    public Optional<string?> Kind { get; }

    /// <summary>Gets the base rate in percent per year.</summary>
    public Optional<decimal?> BaseRatePercent { get; }

    /// <summary>Gets the markup in percent.</summary>
    public Optional<decimal?> MarkupPercent { get; }

    /// <summary>Gets the first day of the period.</summary>
    public Optional<DateOnly?> EffectiveFrom { get; }

    /// <summary>Gets the last day of the period.</summary>
    public Optional<DateOnly?> EffectiveTo { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
