// <copyright file="DebtJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The jurisdictions of the dunning module: Swiss (Art. 104 CO) and Italian (D.Lgs. 231/2002).</summary>
public static class DebtJurisdictions
{
    /// <summary>Switzerland.</summary>
    public const string Switzerland = "CH";

    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>Gets every jurisdiction.</summary>
    public static IReadOnlyList<string> All { get; } = [Switzerland, Italy];
}
