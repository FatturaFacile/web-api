// <copyright file="DssMetaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>What the overview was computed for.</summary>
/// <param name="Currency">The reporting currency.</param>
/// <param name="Period">The period.</param>
/// <param name="Comparison">The baseline.</param>
/// <param name="Fx">The rates.</param>
/// <param name="LegalEntities">The selected legal entities.</param>
public sealed record DssMetaDto(string Currency, DssPeriodDto Period, DssComparisonDto Comparison, DssFxDto Fx, IReadOnlyList<Guid> LegalEntities);
