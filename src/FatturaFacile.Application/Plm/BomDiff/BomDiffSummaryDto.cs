// <copyright file="BomDiffSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>The number of components by result.</summary>
public sealed record BomDiffSummaryDto
{
    /// <summary>Gets the added.</summary>
    public int Added { get; init; }

    /// <summary>Gets the removed.</summary>
    public int Removed { get; init; }

    /// <summary>Gets the modified.</summary>
    public int Modified { get; init; }

    /// <summary>Gets the unchanged.</summary>
    public int Unchanged { get; init; }
}
