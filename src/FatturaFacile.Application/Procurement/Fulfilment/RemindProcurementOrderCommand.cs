// <copyright file="RemindProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Sends a manual reminder about an overdue purchase order.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record RemindProcurementOrderCommand(Guid Id) : ICommand<PurchaseOrderReminderDto>, ITransactionalRequest;
