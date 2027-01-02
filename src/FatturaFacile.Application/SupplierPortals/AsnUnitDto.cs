// <copyright file="AsnUnitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// A pallet or box of a shipping notice.
/// </summary>
/// <param name="Id">The unit.</param>
/// <param name="Sscc">The serial shipping container code.</param>
/// <param name="UnitType">pallet or box.</param>
/// <param name="GrossWeightKg">The gross weight.</param>
/// <param name="Lines">The packed quantities.</param>
public sealed record AsnUnitDto(
    Guid Id,
    string Sscc,
    string UnitType,
    string? GrossWeightKg,
    IReadOnlyList<AsnUnitLineDto> Lines);
