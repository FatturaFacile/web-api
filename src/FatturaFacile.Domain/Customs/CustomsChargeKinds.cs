// <copyright file="CustomsChargeKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>Whether a charge of a dossier costs or earns.</summary>
public static class CustomsChargeKinds
{
    /// <summary>A cost.</summary>
    public const string Cost = "cost";

    /// <summary>A revenue.</summary>
    public const string Revenue = "revenue";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Cost, Revenue];
}
