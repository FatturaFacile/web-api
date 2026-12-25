// <copyright file="DssPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The period of the filter.</summary>
/// <param name="Preset">The preset.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record DssPeriodDto(string Preset, DateOnly From, DateOnly To);
