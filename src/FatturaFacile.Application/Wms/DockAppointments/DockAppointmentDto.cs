// <copyright file="DockAppointmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// A carrier slot on a dock door (Laravel "DockAppointmentResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="DockDoorId">The door.</param>
/// <param name="WarehouseId">The warehouse of the door.</param>
/// <param name="CarrierName">The carrier name.</param>
/// <param name="Reference">The reference of the carrier or the order.</param>
/// <param name="Direction">The direction.</param>
/// <param name="StartsAt">The start of the slot.</param>
/// <param name="EndsAt">The end of the slot.</param>
/// <param name="Status">The status.</param>
/// <param name="CheckedInAt">When the carrier checked in.</param>
/// <param name="CompletedAt">When the carrier was done.</param>
/// <param name="CrossDockOrderId">The cross-dock order the slot serves.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Door">The door summary.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was last changed.</param>
public sealed record DockAppointmentDto(
    Guid Id,
    Guid DockDoorId,
    Guid WarehouseId,
    string CarrierName,
    string? Reference,
    string Direction,
    DateTime StartsAt,
    DateTime EndsAt,
    string Status,
    DateTime? CheckedInAt,
    DateTime? CompletedAt,
    Guid? CrossDockOrderId,
    string? Notes,
    DockAppointmentDoorDto? Door,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
