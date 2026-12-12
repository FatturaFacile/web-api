// <copyright file="ListItemProfilesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// Lists the active stock items with their logistic profile ("GET /api/v1/wms/packing/item-profiles").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and grid values.</param>
/// <param name="Search">Text found in the SKU or the name.</param>
/// <param name="Missing">When true, only the items without complete dimensions.</param>
public sealed record ListItemProfilesQuery(GridRequest Grid, string? Search, string? Missing) : IQuery<GridResult<ItemProfileDto>>;
