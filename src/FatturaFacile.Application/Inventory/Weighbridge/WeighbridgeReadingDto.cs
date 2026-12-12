// <copyright file="WeighbridgeReadingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// A reading of a weighbridge device.
/// </summary>
/// <param name="Id">The reading.</param>
/// <param name="DeviceCode">The device.</param>
/// <param name="WeightKg">The weight in kg.</param>
/// <param name="IsStable">Whether the weight was stable.</param>
/// <param name="ReadAt">When it was read (UTC).</param>
/// <param name="CreatedAt">When it was stored.</param>
public sealed record WeighbridgeReadingDto(Guid Id, string DeviceCode, decimal WeightKg, bool IsStable, DateTime ReadAt, DateTime? CreatedAt);
