// <copyright file="DeleteDockAppointmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Removes a dock appointment ("DELETE /api/v1/wms/dock-appointments/{id}"): a soft delete, refused once the carrier checked in.
/// </summary>
/// <param name="AppointmentId">The appointment.</param>
public sealed record DeleteDockAppointmentCommand(Guid AppointmentId) : ICommand<Unit>, ITransactionalRequest;
