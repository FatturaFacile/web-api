// <copyright file="OeeTargetsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>The targets of a work center, in percent.</summary>
public sealed record OeeTargetsDto
{
    /// <summary>Gets the effectiveness target.</summary>
    public decimal Oee { get; init; }

    /// <summary>Gets the availability target.</summary>
    public decimal? Availability { get; init; }

    /// <summary>Gets the performance target.</summary>
    public decimal? Performance { get; init; }

    /// <summary>Gets the quality target.</summary>
    public decimal? Quality { get; init; }
}
