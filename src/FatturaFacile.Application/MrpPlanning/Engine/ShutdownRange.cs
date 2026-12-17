// <copyright file="ShutdownRange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>A closure of one supplier calendar or of all of them.</summary>
/// <param name="SupplierKey">The supplier calendar, or null for every supplier.</param>
/// <param name="Start">The first day.</param>
/// <param name="End">The last day.</param>
public sealed record ShutdownRange(
    string? SupplierKey,
    DateOnly Start,
    DateOnly End);
