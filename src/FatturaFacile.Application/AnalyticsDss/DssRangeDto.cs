// <copyright file="DssRangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>A range of days.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record DssRangeDto(DateOnly From, DateOnly To);
