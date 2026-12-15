// <copyright file="PickingWaveLocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>The floor position of a bin, for the route map.</summary>
/// <param name="BinId">The bin.</param>
/// <param name="BinCode">The code.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="ZoneCode">The zone.</param>
/// <param name="Aisle">The aisle.</param>
/// <param name="X">Across the aisles, in meters.</param>
/// <param name="Y">Along the aisle, in meters.</param>
/// <param name="Z">The height, in meters.</param>
public sealed record PickingWaveLocationDto(Guid BinId, string BinCode, string Barcode, string ZoneCode, string Aisle, double X, double Y, double Z);
