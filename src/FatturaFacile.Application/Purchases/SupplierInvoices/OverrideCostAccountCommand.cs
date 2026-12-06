// <copyright file="OverrideCostAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Overrides the cost account of a received document, or of some of its lines ("PUT
/// /api/v1/purchases/supplier-invoices/{id}/cost-account").
/// </summary>
/// <param name="Id">The document identifier.</param>
/// <param name="CostAccountId">The new cost account.</param>
/// <param name="LineIds">The lines to move (as sent); every line, and the document itself, when missing or empty.</param>
public sealed record OverrideCostAccountCommand(Guid Id, Guid? CostAccountId, IReadOnlyList<string>? LineIds) : ICommand<PassiveInvoiceDto>, ITransactionalRequest;
