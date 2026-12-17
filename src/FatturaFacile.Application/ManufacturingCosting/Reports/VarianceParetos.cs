// <copyright file="VarianceParetos.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>The rankings by cause, work center, department and item.</summary>
/// <param name="Category">By cause.</param>
/// <param name="WorkCenter">By work center.</param>
/// <param name="Department">By department.</param>
/// <param name="Item">By item.</param>
public sealed record VarianceParetos(
    IReadOnlyList<ParetoEntry> Category,
    IReadOnlyList<ParetoEntry> WorkCenter,
    IReadOnlyList<ParetoEntry> Department,
    IReadOnlyList<ParetoEntry> Item);
