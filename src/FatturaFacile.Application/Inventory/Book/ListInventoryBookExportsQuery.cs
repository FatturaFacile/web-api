// <copyright file="ListInventoryBookExportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Lists the stored exports of the inventory book, newest first (grid protocol).
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Year">The fiscal year to limit the list to.</param>
public sealed record ListInventoryBookExportsQuery(GridRequest Grid, int? Year) : IQuery<GridResult<InventoryBookExportDto>>;
