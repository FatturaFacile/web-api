// <copyright file="ScorecardDefaultsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>What the creation of the default scorecard added.</summary>
public sealed record ScorecardDefaultsDto
{
    /// <summary>Gets the number of factors created.</summary>
    public int Factors { get; init; }

    /// <summary>Gets the number of rating bands created.</summary>
    public int Bands { get; init; }
}
