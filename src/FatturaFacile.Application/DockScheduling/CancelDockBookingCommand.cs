// <copyright file="CancelDockBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to cancel dock booking.</summary>
/// <param name="Id">The id.</param>
/// <param name="Reason">The reason.</param>
public sealed record CancelDockBookingCommand(Guid Id, string? Reason) : ICommand<DockAppointmentDto>, ITransactionalRequest;
