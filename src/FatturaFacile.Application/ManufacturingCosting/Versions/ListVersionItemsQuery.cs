// <copyright file="ListVersionItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Lists the item summaries of a version.</summary>
/// <param name="Id">The version.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="Search">Part of the item code or name.</param>
public sealed record ListVersionItemsQuery(Guid Id, GridRequest Grid, string? Search) : IQuery<GridResult<ItemBreakdownDto>>;
