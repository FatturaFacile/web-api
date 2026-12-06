// <copyright file="CancelProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Cancels a purchase order before any receipt: the budget commitment and the agreement consumption are released.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="Reason">The reason of the cancellation, or <see langword="null"/> for the default reason.</param>
public sealed record CancelProcurementOrderCommand(Guid Id, string? Reason) : ICommand<PurchaseOrderDto>, ITransactionalRequest;
