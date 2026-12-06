// <copyright file="DecideProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Approves or rejects a purchase order that waits for approval (the manual decision, four-eyes: the creator cannot approve).
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="Approve"><see langword="true"/> to approve, <see langword="false"/> to reject.</param>
/// <param name="Input">The optional request fields.</param>
public sealed record DecideProcurementOrderCommand(Guid Id, bool Approve, PurchaseOrderDecisionInput Input) : ICommand<PurchaseOrderDto>, ITransactionalRequest;
