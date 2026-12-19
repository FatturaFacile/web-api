// <copyright file="TravelRateScopes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Travel;

/// <summary>The scopes of a per-diem rate.</summary>
public static class TravelRateScopes
{
    /// <summary>A trip inside the country.</summary>
    public const string Domestic = "domestic";

    /// <summary>A trip abroad.</summary>
    public const string Abroad = "abroad";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Domestic, Abroad];
}
