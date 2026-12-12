// <copyright file="ListPickingCartsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Lists the picking carts ("GET /api/v1/wms/picking/carts").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and grid values.</param>
/// <param name="WarehouseId">Only the carts of this warehouse.</param>
/// <param name="Status">Only the carts in this status.</param>
/// <param name="Search">Text found in the code or the barcode.</param>
public sealed record ListPickingCartsQuery(GridRequest Grid, string? WarehouseId, string? Status, string? Search) : IQuery<GridResult<PickingCartDto>>;
