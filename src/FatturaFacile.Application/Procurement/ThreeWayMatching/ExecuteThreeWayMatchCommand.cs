// <copyright file="ExecuteThreeWayMatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Matches a supplier invoice against a purchase order and a goods receipt (Laravel "ThreeWayMatchController::execute").
/// </summary>
/// <param name="PurchaseOrderId">The purchase order.</param>
/// <param name="PurchaseReceiptId">The goods receipt of the order.</param>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="InvoiceTotalAmount">The net amount to use when the invoice states none.</param>
public sealed record ExecuteThreeWayMatchCommand(Guid? PurchaseOrderId, Guid? PurchaseReceiptId, Guid? PassiveInvoiceId, decimal? InvoiceTotalAmount)
    : ICommand<ThreeWayMatchLogDto>, ITransactionalRequest;
