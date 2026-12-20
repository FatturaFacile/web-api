// <copyright file="PortalAppointmentTechnicianDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Technician summary attached to a portal appointment.
/// </summary>
/// <param name="Name">The technician name.</param>
/// <param name="Role">The technician role.</param>
public sealed record PortalAppointmentTechnicianDto(string? Name, string? Role);
