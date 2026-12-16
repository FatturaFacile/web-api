// <copyright file="ListSyncRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>Lists the runs of the rate providers, the latest first.</summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListSyncRunsQuery(GridRequest Grid) : IQuery<GridResult<ExchangeRateSyncRunDto>>;
