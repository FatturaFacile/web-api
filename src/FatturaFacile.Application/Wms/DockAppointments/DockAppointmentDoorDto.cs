// <copyright file="DockAppointmentDoorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// The door of a dock appointment.
/// </summary>
/// <param name="Id">The door.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
public sealed record DockAppointmentDoorDto(Guid Id, string Code, string? Name);
