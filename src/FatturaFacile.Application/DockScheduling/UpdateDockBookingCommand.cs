// <copyright file="UpdateDockBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to update dock booking.</summary>
/// <param name="Id">The id.</param>
/// <param name="Input">The input.</param>
/// <param name="Sent">The sent.</param>
public sealed record UpdateDockBookingCommand(Guid Id, DockBookingInput Input, IReadOnlySet<string> Sent) : ICommand<DockAppointmentDto>, ITransactionalRequest;
