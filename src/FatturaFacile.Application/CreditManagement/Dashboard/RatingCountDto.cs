// <copyright file="RatingCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>The number of customers with a rating.</summary>
public sealed record RatingCountDto
{
    /// <summary>Gets the rating.</summary>
    public string Rating { get; init; } = string.Empty;

    /// <summary>Gets the number of customers whose latest score has the rating.</summary>
    public int Count { get; init; }
}
