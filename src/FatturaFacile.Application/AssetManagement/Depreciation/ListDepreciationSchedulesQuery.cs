// <copyright file="ListDepreciationSchedulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>Lists the depreciation schedules of an asset, ordered by ledger type and period.</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="LedgerType">The ledger type (or alias) to list, or <see langword="null"/> for all.</param>
/// <param name="Grid">The paging and column filters.</param>
public sealed record ListDepreciationSchedulesQuery(Guid AssetId, string? LedgerType, GridRequest Grid) : IQuery<GridResult<DepreciationScheduleDto>>;
