// <copyright file="ListWipValuationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>Lists the valuation lines by kind and label.</summary>
/// <param name="Grid">The paging.</param>
/// <param name="FiscalYear">The year filter.</param>
/// <param name="Month">The month filter.</param>
/// <param name="Standard">The standard filter.</param>
public sealed record ListWipValuationsQuery(GridRequest Grid, int? FiscalYear, int? Month, string? Standard) : IQuery<GridResult<WipValuationDto>>;
