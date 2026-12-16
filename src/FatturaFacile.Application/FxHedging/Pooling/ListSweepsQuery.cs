// <copyright file="ListSweepsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Lists the daily sweep journal of a pool, the newest day first.</summary>
/// <param name="PoolId">The pool.</param>
/// <param name="Date">The day to list, as sent; every day when it is left out.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListSweepsQuery(Guid PoolId, string? Date, GridRequest Grid) : IQuery<GridResult<SweepDto>>;
