// <copyright file="DeleteProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Deletes a draft purchase order (the record is kept as deleted).
/// </summary>
/// <param name="Id">The order.</param>
public sealed record DeleteProcurementOrderCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
