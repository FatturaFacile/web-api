// <copyright file="SectionFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Sections;

/// <summary>Revenues, costs and their difference.</summary>
/// <param name="Revenues">The revenues.</param>
/// <param name="Costs">The costs.</param>
/// <param name="Result">Revenues less costs.</param>
public sealed record SectionFiguresDto(decimal Revenues, decimal Costs, decimal Result);
