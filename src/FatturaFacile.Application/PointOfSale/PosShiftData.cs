// <copyright file="PosShiftData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The completed sales of a shift.</summary>
/// <param name="Orders">The orders.</param>
/// <param name="Lines">Their lines.</param>
/// <param name="Payments">Their payments.</param>
/// <param name="Movements">The drawer movements.</param>
/// <param name="ParkedCount">The parked carts.</param>
public sealed record PosShiftData(
    IReadOnlyList<PosOrder> Orders,
    IReadOnlyList<PosOrderLine> Lines,
    IReadOnlyList<PosPaymentLine> Payments,
    IReadOnlyList<PosCashMovement> Movements,
    int ParkedCount);
