// <copyright file="PickingTaskSlotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>The cart compartment of a pick stop.</summary>
/// <param name="Id">The compartment.</param>
/// <param name="SlotCode">The code.</param>
/// <param name="Barcode">The barcode.</param>
public sealed record PickingTaskSlotDto(Guid Id, string SlotCode, string? Barcode);
