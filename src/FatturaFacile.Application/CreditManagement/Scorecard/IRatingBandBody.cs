// <copyright file="IRatingBandBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>The fields of a rating band.</summary>
public interface IRatingBandBody
{
    /// <summary>Gets the rating code.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the lowest score.</summary>
    public Optional<decimal?> MinScore { get; }

    /// <summary>Gets the highest score.</summary>
    public Optional<decimal?> MaxScore { get; }

    /// <summary>Gets the risk level.</summary>
    public Optional<string?> RiskLevel { get; }

    /// <summary>Gets the multiplier of the quarterly turnover.</summary>
    public Optional<decimal?> LimitMultiplier { get; }

    /// <summary>Gets the ceiling of the proposed limit.</summary>
    public Optional<decimal?> LimitCeiling { get; }
}
