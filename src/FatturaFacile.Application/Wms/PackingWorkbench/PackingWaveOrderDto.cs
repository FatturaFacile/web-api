// <copyright file="PackingWaveOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The place of the packed order in its wave.
/// </summary>
/// <param name="Id">The wave order.</param>
/// <param name="ToteBarcode">The tote.</param>
/// <param name="CartSlotCode">The cart compartment.</param>
/// <param name="Status">The status of the order in the wave.</param>
public sealed record PackingWaveOrderDto(Guid Id, string ToteBarcode, string? CartSlotCode, string Status);
