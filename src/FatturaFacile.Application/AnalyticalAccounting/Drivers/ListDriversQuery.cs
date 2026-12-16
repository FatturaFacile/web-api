// <copyright file="ListDriversQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Lists the allocation drivers by code, a page at a time; the system drivers a company is missing are created first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListDriversQuery(GridRequest Grid) : IQuery<GridResult<DriverDto>>, ITransactionalRequest;
