// <copyright file="PickingCartSlotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// A compartment of a picking cart.
/// </summary>
/// <param name="Id">The compartment.</param>
/// <param name="SlotNumber">The position, from 1.</param>
/// <param name="SlotCode">The code.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="CurrentWaveOrderId">The wave order being carried, if any.</param>
public sealed record PickingCartSlotDto(Guid Id, int SlotNumber, string SlotCode, string Barcode, Guid? CurrentWaveOrderId);
