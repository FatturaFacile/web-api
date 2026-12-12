// <copyright file="GetDockAppointmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Reads a dock appointment ("GET /api/v1/wms/dock-appointments/{id}").
/// </summary>
/// <param name="AppointmentId">The appointment.</param>
public sealed record GetDockAppointmentQuery(Guid AppointmentId) : IQuery<DockAppointmentDto>;
