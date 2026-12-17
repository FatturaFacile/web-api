// <copyright file="OeeLossDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>The minutes of one of the six big losses.</summary>
public sealed record OeeLossDto
{
    /// <summary>Gets the minutes lost.</summary>
    public double Minutes { get; init; }

    /// <summary>Gets the factor hit.</summary>
    public string Factor { get; init; } = string.Empty;
}
