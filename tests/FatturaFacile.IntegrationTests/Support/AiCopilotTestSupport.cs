// <copyright file="AiCopilotTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the records the accounting copilot, the knowledge index and the predictive insights read.
/// </summary>
public static class AiCopilotTestSupport
{
    /// <summary>The IBAN of the master data of a supplier.</summary>
    public const string MasterIban = "CH93 0076 2011 6238 5295 7";

    /// <summary>An IBAN that differs from <see cref="MasterIban"/>.</summary>
    public const string SwappedIban = "CH44 3199 9123 0008 8901 2";

    /// <summary>Seeds an expense account, a Swiss VAT code and a cost center.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>A task that completes when the lists are saved.</returns>
    public static Task SeedCodingListsAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var account = new LedgerAccount("6500", "Office supplies", LedgerAccountTypes.Expense, NormalBalances.Debit);
            account.AssignTenant(tenantId);
            var vat = new LedgerVatCode("MWST81", "Standard rate", "CH", 8.1m);
            vat.AssignTenant(tenantId);
            var center = new CostCenter("CC1", "Sales");
            center.AssignTenant(tenantId);
            _ = context.Add(account);
            _ = context.Add(vat);
            _ = context.Add(center);
            return await context.SaveChangesAsync();
        });
    }

    /// <summary>Seeds an unpaid invoice of a new customer and an unmatched bank movement that pays it.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="amount">The amount of the invoice and of the movement.</param>
    /// <returns>The invoice.</returns>
    public static async Task<Guid> SeedPayableInvoiceAsync(this ApiFactory factory, Guid tenantId, string number, decimal amount)
    {
        var customer = await factory.AddContactAsync(tenantId, "Rossi SA");
        return await factory.InGlobalScopeAsync(async context =>
        {
            var invoice = NewInvoice(customer, number, amount, new DateOnly(2026, 6, 1), tenantId);
            _ = context.Add(invoice);
            var statement = new BankStatement(BankingVocabulary.Camt053, "CH9300762011623852957", new DateOnly(2026, 6, 2), "CHF");
            statement.AssignTenant(tenantId);
            _ = context.Add(statement);
            var line = new BankStatementLine(statement.Id, 1, new DateOnly(2026, 6, 2), BankingVocabulary.Credit, amount, "CHF", "dedupe-" + Guid.NewGuid().ToString("N"));
            line.AssignTenant(tenantId);
            line.SetDetails(reference: null, qrReference: null, "Payment " + number + " Rossi SA", counterpartName: null, counterpartIban: null, entryReference: null, feeAmount: 0m);
            _ = context.Add(line);
            _ = await context.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>Seeds an invoice with a free text note.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="notes">The note.</param>
    /// <returns>The invoice.</returns>
    public static async Task<Guid> SeedNotedInvoiceAsync(this ApiFactory factory, Guid tenantId, string number, string notes)
    {
        var customer = await factory.AddContactAsync(tenantId, "Noted SA");
        return await factory.InGlobalScopeAsync(async context =>
        {
            var invoice = NewInvoice(customer, number, 10m, new DateOnly(2026, 6, 1), tenantId);
            invoice.SetNotes(notes);
            _ = context.Add(invoice);
            _ = await context.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>Seeds a received invoice whose payment IBAN differs from the master data of its supplier.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The invoice.</returns>
    public static async Task<Guid> SeedSwappedIbanInvoiceAsync(this ApiFactory factory, Guid tenantId)
    {
        var supplier = await factory.AddContactAsync(tenantId, "Supplier SA", ContactTypes.Supplier, configure: c => c.SetBanking(MasterIban, qrIban: null));
        return await factory.InGlobalScopeAsync(async context =>
        {
            var invoice = new PassiveInvoice(supplier, "SUP-1", DateOnly.FromDateTime(DateTime.UtcNow));
            invoice.SetAmounts(100m, 100m, 0m, 0m, 0m, 0m);
            invoice.SetSource(documentHash: null, sdiFileName: null, xmlPayload: null, "SPC\n0200\n1\n" + SwappedIban + "\nS");
            invoice.AssignTenant(tenantId);
            _ = context.Add(invoice);
            _ = await context.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>Seeds a regular customer who ordered often in the earlier quarter and once recently.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The customer.</returns>
    public static async Task<Guid> SeedLostCustomerAsync(this ApiFactory factory, Guid tenantId)
    {
        var customer = await factory.AddContactAsync(tenantId, "Lost SA");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            foreach (var (number, daysAgo) in new[] { ("L-1", 150), ("L-2", 130), ("L-3", 110), ("L-4", 10) })
            {
                var invoice = NewInvoice(customer, number, 100m, today.AddDays(-daysAgo), tenantId);
                invoice.SetDueDate(today.AddDays(30));
                _ = context.Add(invoice);
            }

            return await context.SaveChangesAsync();
        });
        return customer;
    }

    /// <summary>Counts the audit trail entries of a company for an event.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="eventType">The event.</param>
    /// <returns>The number of entries.</returns>
    public static Task<int> CountAuditAsync(this ApiFactory factory, Guid tenantId, string eventType)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(context =>
            Task.FromResult(context.Set<AiAuditTrail>().IgnoreQueryFilters().Count(t => t.TenantId == tenantId && t.EventType == eventType)));
    }

    private static Invoice NewInvoice(Guid customer, string number, decimal amount, DateOnly date, Guid tenantId)
    {
        var invoice = new Invoice(customer, number, InvoiceTypes.Standard, date, "CHF");
        invoice.AssignTenant(tenantId);
        invoice.SetTotals(amount, 0m, amount, 0m, amount);
        return invoice;
    }
}
