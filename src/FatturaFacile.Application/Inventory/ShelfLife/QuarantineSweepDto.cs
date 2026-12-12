// <copyright file="QuarantineSweepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// What an expired-lot quarantine sweep did.
/// </summary>
/// <param name="Lots">The lots that were set apart.</param>
/// <param name="QuantityMoved">The quantity moved to the scrap area.</param>
/// <param name="ReservationsReleased">The reservations that were released.</param>
/// <param name="PickLinesReleased">The pending pick stops that were cancelled.</param>
public sealed record QuarantineSweepDto(int Lots, [property: FixedScaleDecimal(4)] decimal QuantityMoved, int ReservationsReleased, int PickLinesReleased);
