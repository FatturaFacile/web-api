// <copyright file="ListItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Lists the items.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Search">A part of the code or name.</param>
/// <param name="ItemType">The item type.</param>
/// <param name="Active">The active flag.</param>
public sealed record ListItemsQuery(GridRequest Grid, string? Search, string? ItemType, bool? Active) : IQuery<GridResult<ItemDto>>;
