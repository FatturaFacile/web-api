// <copyright file="ListDriverValuesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Lists the values of an allocation driver by period, a page at a time.</summary>
/// <param name="DriverId">The driver.</param>
/// <param name="PeriodKey">The period to keep ("yyyy-MM"), or null for every period.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListDriverValuesQuery(Guid DriverId, string? PeriodKey, GridRequest Grid) : IQuery<GridResult<DriverValueDto>>;
