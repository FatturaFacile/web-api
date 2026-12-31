// <copyright file="TreasuryProposalTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the payment proposal tests: suppliers, payment terms, supplier invoices and a second user seeded straight into the database.
/// </summary>
public static class TreasuryProposalTestSupport
{
    /// <summary>
    /// Adds a supplier to a tenant.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="name">The company name.</param>
    /// <param name="iban">The IBAN of the supplier, if any.</param>
    /// <param name="paymentTermId">The payment term of the supplier, if any.</param>
    /// <returns>The identifier of the supplier.</returns>
    public static Task<Guid> AddBankedSupplierAsync(this ApiFactory factory, Guid tenantId, string name, string? iban, Guid? paymentTermId = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var supplier = new Contact(ContactTypes.Supplier, "IT");
            supplier.SetLegalProfile(LegalTypes.Company, name, null, null);
            supplier.SetBanking(iban, null);
            supplier.SetCommercialTerms(null, paymentTermId);
            supplier.AssignTenant(tenantId);
            ctx.Contacts.Add(supplier);
            await ctx.SaveChangesAsync();
            return supplier.Id;
        });
    }

    /// <summary>
    /// Adds a payment term with an early payment discount.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="code">The code.</param>
    /// <param name="percent">The discount percent.</param>
    /// <param name="days">The days after the invoice date the discount lasts.</param>
    /// <returns>The identifier of the term.</returns>
    public static Task<Guid> AddDiscountTermAsync(this ApiFactory factory, Guid tenantId, string code, decimal percent, int days)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var term = new PaymentTerm(code, "Term " + code);
            term.AssignTenant(tenantId);
            term.SetDiscount(percent, days);
            ctx.Set<PaymentTerm>().Add(term);
            await ctx.SaveChangesAsync();
            return term.Id;
        });
    }

    /// <summary>
    /// Adds an unpaid supplier invoice of 122 (100 plus VAT).
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="date">The invoice date.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="documentType">The SDI document type.</param>
    /// <param name="paid">The amount paid already.</param>
    /// <param name="qrPayload">The QR bill payload, if any.</param>
    /// <returns>The identifier of the invoice.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of a seeded invoice.")]
    public static Task<Guid> AddOpenInvoiceAsync(
        this ApiFactory factory,
        Guid tenantId,
        Guid supplierId,
        string number,
        DateOnly date,
        DateOnly dueDate,
        string currency = "EUR",
        string documentType = PassiveInvoiceStatuses.InvoiceDocumentType,
        decimal paid = 0m,
        string? qrPayload = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new PassiveInvoice(supplierId, number, date);
            invoice.AssignTenant(tenantId);
            invoice.SetKind(documentType, currency);
            invoice.SetTerms(dueDate, null);
            invoice.SetAmounts(122m, 100m, 22m, 0m, 0m, 0m);
            invoice.SetSource(null, "seed.xml", null, qrPayload);
            if (paid > 0m)
            {
                invoice.ApplyPaid(paid);
            }

            ctx.PassiveInvoices.Add(invoice);
            await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>
    /// Blocks an invoice from payment by sending it into approval.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <returns>A task that completes when the invoice is blocked.</returns>
    public static Task BlockInvoiceAsync(this ApiFactory factory, Guid invoiceId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = await ctx.PassiveInvoices.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == invoiceId);
            invoice!.StartApproval(null, null);
            await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>
    /// Adds an accountant to a tenant.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="email">The e-mail address.</param>
    /// <returns>The same address.</returns>
    public static Task<string> AddTreasuryApproverAsync(this ApiFactory factory, Guid tenantId, string email)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, user.Id, TenantRoles.Accountant);
            return email;
        });
    }
}
