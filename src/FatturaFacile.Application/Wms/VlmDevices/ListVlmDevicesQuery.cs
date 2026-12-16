// <copyright file="ListVlmDevicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Lists the vertical lift modules ("GET /api/v1/wms/vlm/devices"), by code.
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and grid values.</param>
/// <param name="WarehouseId">Only the lifts of this warehouse.</param>
/// <param name="Vendor">Only the lifts of this maker.</param>
/// <param name="Status">Only the lifts in this status.</param>
/// <param name="IsActive">Only the lifts switched on or off ("true", "false", "1" or "0").</param>
/// <param name="Search">Text found in the code or the name.</param>
public sealed record ListVlmDevicesQuery(GridRequest Grid, string? WarehouseId, string? Vendor, string? Status, string? IsActive, string? Search) : IQuery<GridResult<VlmDeviceDto>>;
