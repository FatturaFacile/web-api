// <copyright file="TreasuryRibaTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the Ri.Ba., reconciliation and liquidity tests: customers, company tax codes, cash pools and reads straight from the database.
/// </summary>
public static class TreasuryRibaTestSupport
{
    /// <summary>
    /// Adds a customer that can be collected by Ri.Ba.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="name">The company name.</param>
    /// <param name="iban">The IBAN of the customer, if any.</param>
    /// <param name="fiscalCode">The fiscal code, if any.</param>
    /// <param name="postalCode">The postal code of its address, or <see langword="null"/> for a customer without an address.</param>
    /// <returns>The identifier of the customer.</returns>
    public static Task<Guid> AddRibaCustomerAsync(this ApiFactory factory, Guid tenantId, string name, string? iban, string? fiscalCode = "RSSMRA80A01H501U", string? postalCode = "20121")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var customer = new Contact(ContactTypes.Customer, "IT");
            customer.SetLegalProfile(LegalTypes.Company, name, null, null);
            customer.SetFiscalIdentifiers(null, fiscalCode, null, null);
            customer.SetBanking(iban, null);
            customer.AssignTenant(tenantId);
            _ = ctx.Contacts.Add(customer);
            if (postalCode is not null)
            {
                var address = new ContactAddress(customer.Id, "Via Roma", postalCode, "Milano", "IT");
                address.SetLocation("Via Roma", "10", postalCode, "Milano", "MI", "IT");
                address.SetDefault(true);
                address.AssignTenant(tenantId);
                _ = ctx.Set<ContactAddress>().Add(address);
            }

            _ = await ctx.SaveChangesAsync();
            return customer.Id;
        });
    }

    /// <summary>
    /// Sets the VAT number and fiscal code of the company.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="vatNumber">The VAT number.</param>
    /// <param name="fiscalCode">The fiscal code.</param>
    /// <returns>A task that completes when the tenant is saved.</returns>
    public static Task SetCompanyTaxIdsAsync(this ApiFactory factory, Guid tenantId, string? vatNumber, string? fiscalCode)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Set<Tenant>().SingleAsync(t => t.Id == tenantId);
            tenant.SetFiscalIdentifiers(fiscalCode, vatNumber, null);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Adds a cash pool.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="headerBankAccountId">The header bank account.</param>
    /// <param name="currency">The currency of the pool.</param>
    /// <param name="floor">The balance an account keeps after a sweep.</param>
    /// <returns>The identifier of the pool.</returns>
    public static Task<Guid> AddCashPoolAsync(this ApiFactory factory, Guid tenantId, Guid headerBankAccountId, string currency, decimal floor)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var pool = new CashPool("Pool " + Guid.NewGuid().ToString("N")[..6], headerBankAccountId, currency, floor);
            pool.AssignTenant(tenantId);
            _ = ctx.Set<CashPool>().Add(pool);
            _ = await ctx.SaveChangesAsync();
            return pool.Id;
        });
    }

    /// <summary>
    /// Reads what a customer invoice has collected.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <returns>The paid total and the payment status.</returns>
    public static Task<(decimal TotalPaid, string PaymentStatus)> CollectedAsync(this ApiFactory factory, Guid invoiceId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = await ctx.Set<Invoice>().IgnoreQueryFilters().SingleAsync(i => i.Id == invoiceId);
            return (invoice.TotalPaid, invoice.PaymentStatus);
        });
    }

    /// <summary>
    /// Counts the collections recorded on an invoice.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <returns>The number of payments.</returns>
    public static Task<int> CountCollectionsAsync(this ApiFactory factory, Guid invoiceId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<InvoicePayment>().IgnoreQueryFilters().CountAsync(p => p.InvoiceId == invoiceId));
    }

    /// <summary>
    /// Reads the references of the payments of a batch.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="batchId">The batch.</param>
    /// <returns>The payments, by line number.</returns>
    public static Task<IReadOnlyList<PaymentLine>> PaymentLinesAsync(this ApiFactory factory, Guid batchId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
            (IReadOnlyList<PaymentLine>)await ctx.Set<PaymentLine>().IgnoreQueryFilters().Where(l => l.PaymentBatchId == batchId).OrderBy(l => l.LineNumber).ToListAsync());
    }
}
