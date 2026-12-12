// <copyright file="ListDockAppointmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Lists the dock appointments by start, filtered by warehouse, door, direction, status, period and search (Laravel
/// "DockAppointmentController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="WarehouseId">The warehouse, as sent.</param>
/// <param name="DockDoorId">The door, as sent.</param>
/// <param name="Direction">The direction.</param>
/// <param name="Status">The status.</param>
/// <param name="From">The first day (Y-m-d) the slot starts on.</param>
/// <param name="To">The last day (Y-m-d) the slot starts on.</param>
/// <param name="Search">Part of the carrier name or the reference.</param>
public sealed record ListDockAppointmentsQuery(GridRequest Grid, string? WarehouseId, string? DockDoorId, string? Direction, string? Status, string? From, string? To, string? Search)
    : IQuery<GridResult<DockAppointmentDto>>;
