// <copyright file="MesDeclaredDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The declared pieces of a phase.</summary>
public sealed record MesDeclaredDto
{
    /// <summary>Gets the good pieces.</summary>
    public string GoodQuantity { get; init; } = "0.0000";

    /// <summary>Gets the scrapped pieces.</summary>
    public string ScrapQuantity { get; init; } = "0.0000";
}
