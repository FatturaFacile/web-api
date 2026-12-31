// <copyright file="DockPortalBookingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The carrier booking page.</summary>
/// <param name="Appointment">The appointment.</param>
/// <param name="Warehouse">The warehouse.</param>
/// <param name="Date">The date.</param>
/// <param name="Slots">The slots.</param>
/// <param name="ExpiresAt">The expires at.</param>
/// <param name="Confirmed">The confirmed.</param>
/// <param name="Languages">The languages.</param>
public sealed record DockPortalBookingDto(
    DockPortalAppointmentDto Appointment, DockPortalWarehouseDto Warehouse, DateOnly Date, IReadOnlyList<DockPortalSlotDto> Slots, DateTime? ExpiresAt, bool Confirmed, IReadOnlyList<string> Languages);
