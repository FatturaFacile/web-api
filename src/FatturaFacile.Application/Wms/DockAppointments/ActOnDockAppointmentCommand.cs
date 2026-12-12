// <copyright file="ActOnDockAppointmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Moves a dock appointment along its life ("POST /api/v1/wms/dock-appointments/{id}/check-in|complete|cancel|no-show").
/// </summary>
/// <param name="AppointmentId">The appointment.</param>
/// <param name="Action">The step.</param>
public sealed record ActOnDockAppointmentCommand(Guid AppointmentId, DockAppointmentAction Action) : ICommand<DockAppointmentDto>, ITransactionalRequest;
