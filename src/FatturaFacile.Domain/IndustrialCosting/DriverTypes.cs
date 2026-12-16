// <copyright file="DriverTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The behaviour of a driver.</summary>
public static class DriverTypes
{
    /// <summary>A statistical key.</summary>
    public const string Statistical = "STATISTICAL";

    /// <summary>Gets all the kinds.</summary>
    public static IReadOnlyList<string> All { get; } = ["FIXED", "VARIABLE", Statistical];
}
