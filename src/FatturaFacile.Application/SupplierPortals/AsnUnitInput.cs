// <copyright file="AsnUnitInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// A pallet or box of a notice.
/// </summary>
/// <param name="Sscc">The serial shipping container code.</param>
/// <param name="UnitType">The kind of unit: pallet or box.</param>
/// <param name="GrossWeightKg">The gross weight in kilograms.</param>
/// <param name="Lines">The packed quantities.</param>
public sealed record AsnUnitInput(
    string? Sscc,
    string? UnitType,
    decimal? GrossWeightKg,
    IReadOnlyList<AsnUnitLineInput>? Lines);
