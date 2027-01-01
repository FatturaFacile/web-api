// <copyright file="RescheduleDockBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to reschedule dock booking.</summary>
/// <param name="Id">The id.</param>
/// <param name="LoadingDockId">The loading dock id.</param>
/// <param name="ScheduledStartAt">The scheduled start at.</param>
public sealed record RescheduleDockBookingCommand(Guid Id, Guid? LoadingDockId, DateTime? ScheduledStartAt) : ICommand<DockAppointmentDto>, ITransactionalRequest;
