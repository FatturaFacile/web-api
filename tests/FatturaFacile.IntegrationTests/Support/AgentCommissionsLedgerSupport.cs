// <copyright file="AgentCommissionsLedgerSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds invoices, payments and bank lines for the commission ledger tests, and reads the ledger back. The test tenants
/// account in "CHF".
/// </summary>
public static class AgentCommissionsLedgerSupport
{
    /// <summary>The accounting currency of the test tenants.</summary>
    public const string Currency = "CHF";

    /// <summary>Seeds an invoice with one line per amount, issued unless a draft is asked for.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="contact">The customer.</param>
    /// <param name="agent">The sales representative on the invoice.</param>
    /// <param name="date">The date of the invoice.</param>
    /// <param name="lines">The net amount of every line.</param>
    /// <param name="options">Further choices of the invoice.</param>
    /// <returns>The invoice and its lines.</returns>
    public static Task<SeededAgentInvoice> SeedAgentInvoiceAsync(
        this ApiFactory factory,
        Guid tenant,
        Guid contact,
        Guid? agent,
        DateOnly date,
        decimal[] lines,
        AgentInvoiceOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(lines);
        var choices = options ?? new AgentInvoiceOptions();
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var net = lines.Sum();
            var gross = choices.Gross ?? net;
            var number = choices.Number ?? ((choices.Draft ? "DRAFT-" : "INV-") + Guid.NewGuid().ToString("N")[..8]);
            var invoice = new Invoice(contact, number, choices.Type, date, choices.Currency);
            invoice.AssignTenant(tenant);
            invoice.SetTotals(net, 0m, net, gross - net, gross);
            invoice.SetSources(null, choices.Order, null, null, choices.Related);
            if (!choices.Draft)
            {
                invoice.Approve();
                invoice.Issue(DateTime.UtcNow, null);
            }

            _ = ctx.Invoices.Add(invoice);
            ctx.Entry(invoice).Property(nameof(Invoice.SalesRepId)).CurrentValue = agent;
            var items = new List<Guid>();
            var position = 0;
            foreach (var amount in lines)
            {
                var item = new InvoiceItem(invoice.Id, "Line", 1m, amount, 0m);
                item.AssignTenant(tenant);
                item.SetPosition(++position);
                item.SetAmounts(0m, amount);
                item.SetProduct(choices.Product);
                _ = ctx.InvoiceItems.Add(item);
                items.Add(item.Id);
            }

            _ = await ctx.SaveChangesAsync();
            return new SeededAgentInvoice(invoice.Id, number, items);
        });
    }

    /// <summary>Records a payment on an invoice.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="invoice">The invoice.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="line">The bank statement line the payment is matched to, when any.</param>
    /// <returns>The payment.</returns>
    public static Task<Guid> AddPaymentAsync(this ApiFactory factory, Guid tenant, Guid invoice, decimal amount, Guid? line = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var payment = new InvoicePayment(invoice, amount, new DateOnly(2026, 4, 1));
            payment.AssignTenant(tenant);
            payment.LinkStatementLine(line);
            _ = ctx.InvoicePayments.Add(payment);
            _ = await ctx.SaveChangesAsync();
            return payment.Id;
        });
    }

    /// <summary>Adds a bank statement line for a collection, reconciled with the invoice or not.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="invoice">The invoice.</param>
    /// <param name="amount">The amount of the line.</param>
    /// <param name="reconciled">Whether the line is reconciled.</param>
    /// <returns>The line.</returns>
    public static Task<Guid> AddBankLineAsync(this ApiFactory factory, Guid tenant, Guid invoice, decimal amount, bool reconciled)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var statement = new BankStatement(BankingVocabulary.Camt053, "CH9300762011623852957", new DateOnly(2026, 4, 2), Currency);
            statement.AssignTenant(tenant);
            _ = ctx.Set<BankStatement>().Add(statement);
            var line = new BankStatementLine(statement.Id, 1, new DateOnly(2026, 4, 2), BankingVocabulary.Credit, amount, Currency, "dedupe-" + Guid.NewGuid().ToString("N"));
            line.AssignTenant(tenant);
            if (reconciled)
            {
                line.MatchDocument(BankingVocabulary.InvoiceMatch, invoice, amount, null);
            }

            _ = ctx.Set<BankStatementLine>().Add(line);
            _ = await ctx.SaveChangesAsync();
            return line.Id;
        });
    }

    /// <summary>Reconciles a bank statement line with an invoice, or undoes the reconciliation.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="line">The line.</param>
    /// <param name="invoice">The invoice.</param>
    /// <param name="reconciled">Whether the line becomes reconciled.</param>
    /// <returns>A task that completes when the line is saved.</returns>
    public static Task SetReconciledAsync(this ApiFactory factory, Guid line, Guid invoice, bool reconciled)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<BankStatementLine>().IgnoreQueryFilters().SingleAsync(l => l.Id == line);
            if (reconciled)
            {
                row.MatchDocument(BankingVocabulary.InvoiceMatch, invoice, row.Amount, null);
            }
            else
            {
                row.Unmatch();
            }

            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Sets the status of an invoice, whatever its state machine allows (to void it).</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="invoice">The invoice.</param>
    /// <param name="status">The status.</param>
    /// <returns>A task that completes when the invoice is saved.</returns>
    public static Task SetInvoiceStatusAsync(this ApiFactory factory, Guid invoice, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Invoices.IgnoreQueryFilters().SingleAsync(i => i.Id == invoice);
            ctx.Entry(row).Property(nameof(Invoice.Status)).CurrentValue = status;
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Reads the ledger of a company, the entries by creation.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <returns>The entries.</returns>
    public static Task<IReadOnlyList<CommissionEntry>> LedgerOfAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rows = await ctx.Set<CommissionEntry>().IgnoreQueryFilters().Where(e => e.TenantId == tenant && e.DeletedAt == null).ToListAsync();
            return (IReadOnlyList<CommissionEntry>)[.. rows.OrderBy(e => e.Id.ToString(), StringComparer.Ordinal)];
        });
    }

    /// <summary>Reads the movements of a company, by creation.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <returns>The movements.</returns>
    public static Task<IReadOnlyList<EntryMovement>> MovementsOfAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rows = await ctx.Set<EntryMovement>().IgnoreQueryFilters().Where(e => e.TenantId == tenant && e.DeletedAt == null).ToListAsync();
            return (IReadOnlyList<EntryMovement>)[.. rows.OrderBy(e => e.Id.ToString(), StringComparer.Ordinal)];
        });
    }

    /// <summary>Marks an entry as settled by a number of statements, as the next slice does.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="entry">The entry.</param>
    /// <param name="settled">The amount settled.</param>
    /// <returns>A task that completes when the entry is saved.</returns>
    public static Task SettleEntryAsync(this ApiFactory factory, Guid entry, decimal settled)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<CommissionEntry>().IgnoreQueryFilters().SingleAsync(e => e.Id == entry);
            row.RecordSettled(settled);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }
}
