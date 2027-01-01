// <copyright file="ListSupplierRisksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists risk flags, the riskiest first.</summary>
/// <param name="Level">The level.</param>
/// <param name="MinLevel">This level and above.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListSupplierRisksQuery(string? Level, string? MinLevel, int? Page, int? PerPage) : IRequest<GridPagedResult<SupplierRiskProfileDto>>;
