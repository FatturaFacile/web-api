// <copyright file="ListRefurbishedItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Lists the refurbished and B-stock items, the newest first ("GET /api/v1/returns/refurbished-items").
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, column filters).</param>
/// <param name="Grade">Only the items with this grade.</param>
public sealed record ListRefurbishedItemsQuery(GridRequest Grid, string? Grade) : IQuery<GridResult<RefurbishedItemDto>>;
