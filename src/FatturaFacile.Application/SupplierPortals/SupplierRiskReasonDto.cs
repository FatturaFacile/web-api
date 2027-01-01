// <copyright file="SupplierRiskReasonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Why a risk flag has its points.</summary>
/// <param name="Code">The reason.</param>
/// <param name="Points">The points.</param>
/// <param name="Detail">What it refers to.</param>
public sealed record SupplierRiskReasonDto(string Code, int Points, string? Detail);
