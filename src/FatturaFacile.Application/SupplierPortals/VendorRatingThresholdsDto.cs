// <copyright file="VendorRatingThresholdsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The lowest score of each tier.</summary>
/// <param name="A">Tier A.</param>
/// <param name="B">Tier B.</param>
/// <param name="C">Tier C.</param>
public sealed record VendorRatingThresholdsDto(string A, string B, string C);
