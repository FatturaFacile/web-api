// <copyright file="SbcPortalTransactionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.PortalTransactions;

/// <summary>
/// Listing rules of the portal transaction records: the grid columns and the order.
/// </summary>
public sealed class SbcPortalTransactionListing : ISbcListing<SbcPortalTransaction>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcPortalTransaction> Columns { get; } = new GridColumnMap<SbcPortalTransaction>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("ddt_invoice_id", e => e.DdtInvoiceId)
        .Add("transaction_code", e => e.TransactionCode)
        .Add("transaction_type", e => e.TransactionType)
        .Add("payment_provider", e => e.PaymentProvider)
        .Add("amount", e => e.Amount)
        .Add("currency", e => e.Currency)
        .Add("open_balance_after", e => e.OpenBalanceAfter)
        .Add("qr_bill_reference", e => e.QrBillReference)
        .Add("payment_reference", e => e.PaymentReference)
        .Add("support_subject", e => e.SupportSubject)
        .Add("support_status", e => e.SupportStatus)
        .Add("settled_at", e => e.SettledAt)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcPortalTransaction> Order(IQueryable<SbcPortalTransaction> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
