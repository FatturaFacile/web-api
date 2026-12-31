// <copyright file="SpecPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The period of a report: a preset, or two days.</summary>
/// <param name="Preset">The preset.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record SpecPeriod(string? Preset, DateOnly? From, DateOnly? To);
