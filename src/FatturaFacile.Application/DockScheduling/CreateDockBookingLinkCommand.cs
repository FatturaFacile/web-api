// <copyright file="CreateDockBookingLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to create dock booking link.</summary>
/// <param name="Id">The id.</param>
public sealed record CreateDockBookingLinkCommand(Guid Id) : ICommand<DockBookingLinkDto>, ITransactionalRequest;
