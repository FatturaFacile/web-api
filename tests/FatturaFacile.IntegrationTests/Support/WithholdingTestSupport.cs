// <copyright file="WithholdingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the withholding settlement HTTP tests: the route, suppliers, and supplier invoices that carry a withholding together
/// with their payments.
/// </summary>
public static class WithholdingTestSupport
{
    /// <summary>
    /// The route of the withholding settlements.
    /// </summary>
    public const string WithholdingSettlementsRoot = Root + "/withholding-settlements";

    /// <summary>
    /// Adds a supplier (a contact) to a tenant.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="name">The name.</param>
    /// <returns>The identifier of the supplier.</returns>
    public static Task<Guid> AddWithholdingSupplierAsync(this ApiFactory factory, Guid tenantId, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.AddContactAsync(tenantId, name, ContactTypes.Supplier);
    }

    /// <summary>
    /// Adds a supplier invoice of 1000 net and 220 VAT with a withholding of 200 (the amount due is 1020), and a payment of it.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="paidAt">The day of the payment.</param>
    /// <param name="paid">The amount paid to the supplier.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="type">The type of the withholding.</param>
    /// <returns>A task that completes when the invoice and the payment are saved.</returns>
    public static Task AddWithholdingPaymentAsync(this ApiFactory factory, Guid tenantId, Guid supplier, DateOnly paidAt, decimal paid, string number = "FT-1", string type = "RT01")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new PassiveInvoice(supplier, number, new DateOnly(2026, 2, 20));
            invoice.AssignTenant(tenantId);
            invoice.SetKind("TD01", "EUR");
            invoice.SetAmounts(1220m, 1000m, 220m, 0m, 0m, 200m);
            ctx.PassiveInvoices.Add(invoice);
            var withholding = new PassiveInvoiceWithholding(invoice.Id, supplier, type, 20m, 200m);
            withholding.SetDetails("A", 1000m, 2026);
            withholding.AssignTenant(tenantId);
            ctx.PassiveInvoiceWithholdings.Add(withholding);
            var payment = new SupplierPayment(invoice.Id, paid, paidAt, SupplierPayment.PaymentType);
            payment.AssignTenant(tenantId);
            ctx.SupplierPayments.Add(payment);
            return await ctx.SaveChangesAsync();
        });
    }
}
