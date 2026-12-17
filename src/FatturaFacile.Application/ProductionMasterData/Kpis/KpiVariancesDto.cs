// <copyright file="KpiVariancesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Kpis;

/// <summary>The variances of the orders closed in the window.</summary>
/// <param name="OrdersClosed">The count.</param>
/// <param name="Material">Material.</param>
/// <param name="Labor">Labor.</param>
/// <param name="Overhead">Overhead.</param>
/// <param name="Subcontract">Subcontracting.</param>
/// <param name="Total">Total.</param>
public sealed record KpiVariancesDto(int OrdersClosed, decimal Material, decimal Labor, decimal Overhead, decimal Subcontract, decimal Total);
