// <copyright file="PeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>A period.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record PeriodDto(DateOnly From, DateOnly To);
