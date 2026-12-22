// <copyright file="PortalAppointmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer-facing appointment DTO for GET /api/v1/portal/appointments/{token}.
/// </summary>
/// <param name="Id">The appointment identifier.</param>
/// <param name="AppointmentNumber">The appointment number.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="StartsAt">The start timestamp.</param>
/// <param name="EndsAt">The end timestamp.</param>
/// <param name="AllDay">Whether the appointment is all-day.</param>
/// <param name="Address">The site address.</param>
/// <param name="CustomerNotes">The customer-visible notes.</param>
/// <param name="Status">The status code.</param>
/// <param name="Technicians">The assigned technicians.</param>
/// <param name="IsCancelled">Whether the appointment is cancelled.</param>
public sealed record PortalAppointmentDto(
    Guid Id,
    string AppointmentNumber,
    string Title,
    string? Description,
    DateTime StartsAt,
    DateTime? EndsAt,
    bool AllDay,
    string? Address,
    string? CustomerNotes,
    string? Status,
    IReadOnlyList<PortalAppointmentTechnicianDto> Technicians,
    bool IsCancelled);
