// <copyright file="SupplierRiskDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The risk of a supplier with the latest check of every kind.</summary>
/// <param name="Risk">The flag.</param>
/// <param name="Checks">The latest checks.</param>
public sealed record SupplierRiskDetailDto(SupplierRiskProfileDto Risk, IReadOnlyList<SupplierCheckDto> Checks);
