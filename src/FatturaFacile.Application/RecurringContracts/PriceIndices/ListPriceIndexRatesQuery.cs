// <copyright file="ListPriceIndexRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.PriceIndices;

/// <summary>
/// Lists the published price index values as a grid page, newest month first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="IndexType">The index to keep, or null.</param>
/// <param name="Period">The month to keep, or null.</param>
public sealed record ListPriceIndexRatesQuery(GridRequest Grid, string? IndexType, string? Period) : IQuery<GridResult<PriceIndexRateDto>>;
