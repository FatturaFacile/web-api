// <copyright file="SubmitProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Submits a draft purchase order for approval: it waits for a decision when an approval matrix applies, else it is
/// approved at once.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record SubmitProcurementOrderCommand(Guid Id) : ICommand<PurchaseOrderDto>, ITransactionalRequest;
