// <copyright file="CreateDockBookingLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to create dock booking link.</summary>
/// <param name="Id">The appointment.</param>
/// <param name="Send">Whether the link is also sent to the driver by SMS.</param>
public sealed record CreateDockBookingLinkCommand(Guid Id, bool Send) : ICommand<DockBookingLinkDto>, ITransactionalRequest;
