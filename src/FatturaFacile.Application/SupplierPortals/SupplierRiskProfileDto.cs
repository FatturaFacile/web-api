// <copyright file="SupplierRiskProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The risk flag of a supplier.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="Level">The level.</param>
/// <param name="Score">The points.</param>
/// <param name="Reasons">The reasons.</param>
/// <param name="EvaluatedAt">Calculation time.</param>
public sealed record SupplierRiskProfileDto(Guid Id, Guid SupplierId, string? SupplierName, string Level, int Score, IReadOnlyList<SupplierRiskReasonDto> Reasons, DateTime? EvaluatedAt);
