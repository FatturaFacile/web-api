// <copyright file="ListDepreciationRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Lists the depreciation runs, latest first (Laravel "DepreciationController::indexRuns").</summary>
/// <param name="LedgerType">The ledger type (or alias) to list, or <see langword="null"/> for all.</param>
/// <param name="Grid">The paging and column filters.</param>
public sealed record ListDepreciationRunsQuery(string? LedgerType, GridRequest Grid) : IQuery<GridResult<DepreciationRunDto>>;
