// <copyright file="CreateDockBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to create dock booking.</summary>
/// <param name="PurchaseOrderId">The purchase order id.</param>
/// <param name="Input">The input.</param>
public sealed record CreateDockBookingCommand(Guid? PurchaseOrderId, DockBookingInput Input) : ICommand<DockAppointmentDto>, ITransactionalRequest;
