// <copyright file="PackingStationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// A packing station (Laravel "PackingStationResource").
/// </summary>
/// <param name="Id">The station.</param>
/// <param name="WarehouseId">The warehouse the station belongs to.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="ScaleMode">How the scale is read: "manual", "serial_bridge", "network_tcp" or "theoretical".</param>
/// <param name="ScaleEndpoint">The "host:port" of the network scale.</param>
/// <param name="LastScaleWeightKg">The last weight read, in kilograms.</param>
/// <param name="LastScaleAt">When the last weight was read.</param>
/// <param name="LabelPrinterName">The label printer.</param>
/// <param name="DocPrinterName">The document printer.</param>
/// <param name="IsActive">Whether the station is usable.</param>
/// <param name="Warehouse">The warehouse in brief.</param>
/// <param name="CreatedAt">When the station was created.</param>
/// <param name="UpdatedAt">When the station was last changed.</param>
public sealed record PackingStationDto(Guid Id, Guid WarehouseId, string Code, string Name, string ScaleMode, string? ScaleEndpoint, decimal? LastScaleWeightKg, DateTime? LastScaleAt, string? LabelPrinterName, string? DocPrinterName, bool IsActive, WmsRefDto? Warehouse, DateTime? CreatedAt, DateTime? UpdatedAt);
