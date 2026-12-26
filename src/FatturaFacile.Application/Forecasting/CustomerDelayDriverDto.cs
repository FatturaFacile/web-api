// <copyright file="CustomerDelayDriverDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>A customer whose delay weighs on the projection.</summary>
public sealed record CustomerDelayDriverDto
{
    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the open amount.</summary>
    public decimal OpenAmount { get; init; }

    /// <summary>Gets the expected delay in days.</summary>
    public int PredictedDelayDays { get; init; }

    /// <summary>Gets the risk tier.</summary>
    public string RiskTier { get; init; } = string.Empty;

    /// <summary>Gets the weight: the amount times the delay.</summary>
    public decimal Impact { get; init; }
}
