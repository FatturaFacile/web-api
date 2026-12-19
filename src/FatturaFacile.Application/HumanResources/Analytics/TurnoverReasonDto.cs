// <copyright file="TurnoverReasonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The people who left for a reason.</summary>
public sealed record TurnoverReasonDto
{
    /// <summary>Gets the reason.</summary>
    public string ReasonCode { get; init; } = string.Empty;

    /// <summary>Gets the number of exit interviews.</summary>
    public int Count { get; init; }
}
