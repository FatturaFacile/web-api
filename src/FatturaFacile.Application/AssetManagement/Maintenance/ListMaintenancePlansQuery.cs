// <copyright file="ListMaintenancePlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Lists the maintenance plans by next due date.</summary>
/// <param name="AssetId">Only the plans of this asset, if given.</param>
/// <param name="Active">Only the active plans when true.</param>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListMaintenancePlansQuery(string? AssetId, string? Active, GridRequest Grid) : IQuery<GridResult<MaintenancePlanDto>>;
