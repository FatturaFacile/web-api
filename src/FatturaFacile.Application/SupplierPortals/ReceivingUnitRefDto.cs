// <copyright file="ReceivingUnitRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The logistic unit that was scanned.
/// </summary>
/// <param name="Sscc">The code.</param>
/// <param name="UnitType">pallet or box.</param>
public sealed record ReceivingUnitRefDto(
    string Sscc,
    string UnitType);
