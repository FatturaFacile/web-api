// <copyright file="PrintOrientations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The orientations of a sheet.</summary>
public static class PrintOrientations
{
    /// <summary>Portrait.</summary>
    public const string Portrait = "portrait";

    /// <summary>Landscape.</summary>
    public const string Landscape = "landscape";

    /// <summary>Gets every orientation.</summary>
    public static IReadOnlyList<string> All { get; } = [Portrait, Landscape];
}
