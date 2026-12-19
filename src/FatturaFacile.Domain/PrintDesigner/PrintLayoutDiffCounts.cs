// <copyright file="PrintLayoutDiffCounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The elements that differ between two versions of a layout.</summary>
/// <param name="Added">The elements only in the newer version.</param>
/// <param name="Removed">The elements only in the older version.</param>
/// <param name="Changed">The elements in both versions with different content.</param>
public sealed record PrintLayoutDiffCounts(int Added, int Removed, int Changed);
