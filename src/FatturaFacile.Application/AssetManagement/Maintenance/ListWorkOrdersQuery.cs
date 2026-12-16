// <copyright file="ListWorkOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Lists the work orders, latest scheduled first.</summary>
/// <param name="Status">Only this status, if given.</param>
/// <param name="AssetId">Only this asset, if given.</param>
/// <param name="MaintenanceType">Only this maintenance type, if given.</param>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListWorkOrdersQuery(string? Status, string? AssetId, string? MaintenanceType, GridRequest Grid) : IQuery<GridResult<MaintenanceWorkOrderDto>>;
