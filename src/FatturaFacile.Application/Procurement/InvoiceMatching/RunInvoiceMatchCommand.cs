// <copyright file="RunInvoiceMatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Matches one supplier invoice (Laravel "InvoiceMatchingController::run").
/// </summary>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="PurchaseOrderId">The purchase order to match with; found automatically when omitted.</param>
public sealed record RunInvoiceMatchCommand(Guid? PassiveInvoiceId, Guid? PurchaseOrderId) : ICommand<InvoiceMatchRunDto>, ITransactionalRequest;
