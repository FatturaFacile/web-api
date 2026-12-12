// <copyright file="ListScannerDevicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Lists the scanning devices ("GET /api/v1/wms/devices").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and grid values.</param>
/// <param name="WarehouseId">Only the devices of this warehouse.</param>
/// <param name="VendorDriver">Only the devices of this driver.</param>
/// <param name="Status">Only the devices in this status.</param>
/// <param name="Search">Text found in the name or the device id.</param>
public sealed record ListScannerDevicesQuery(GridRequest Grid, string? WarehouseId, string? VendorDriver, string? Status, string? Search) : IQuery<GridResult<ScannerDeviceDto>>;
