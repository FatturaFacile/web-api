// <copyright file="AgentCommissionsStatementSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Plants the ledger of an agent and reads back what the statements changed.
/// </summary>
public static class AgentCommissionsStatementSupport
{
    /// <summary>Plants an invoice of a customer and a ledger entry on it, accrued and released in full on a day.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="agentProfile">The agent profile.</param>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <param name="baseAmount">The net amount of the invoice line.</param>
    /// <param name="commission">The commission.</param>
    /// <param name="day">The day of the invoice and of the accrual.</param>
    /// <returns>The entry.</returns>
    public static Task<Guid> SeedLedgerEntryAsync(
        this ApiFactory factory,
        Guid tenant,
        Guid agentProfile,
        string invoiceNumber,
        decimal baseAmount,
        decimal commission,
        DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(null, "Cantina " + invoiceNumber, null, null);
            contact.AssignTenant(tenant);
            _ = ctx.Add(contact);
            var invoice = new Invoice(contact.Id, invoiceNumber, InvoiceTypes.Standard, day, "CHF");
            invoice.AssignTenant(tenant);
            _ = ctx.Invoices.Add(invoice);
            var entry = new CommissionEntry(agentProfile, EntryRoles.Primary, invoice.Id, Guid.CreateVersion7(), AccrualBases.Invoiced, "CHF", day) { Rate = 10m };
            entry.AssignTenant(tenant);
            entry.SetAmounts(baseAmount, commission);
            entry.ApplyEligibility(0m, commission, 1m, 1m, EntryStatuses.Eligible);
            _ = ctx.Add(entry);
            var movement = new EntryMovement(entry.Id, MovementKinds.Accrual, commission, day, note: null);
            movement.AssignTenant(tenant);
            _ = ctx.Add(movement);
            _ = await ctx.SaveChangesAsync();
            return entry.Id;
        });
    }

    /// <summary>Reads a ledger entry.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="entry">The entry.</param>
    /// <returns>The entry as stored.</returns>
    public static Task<CommissionEntry> EntryAsync(this ApiFactory factory, Guid entry)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<CommissionEntry>().IgnoreQueryFilters().SingleAsync(e => e.Id == entry));
    }

    /// <summary>Lowers the eligible amount of an entry, as an undone bank reconciliation does.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="entry">The entry.</param>
    /// <param name="eligible">The new eligible amount.</param>
    /// <returns>A task that completes when the entry is saved.</returns>
    public static Task LowerEligibleAsync(this ApiFactory factory, Guid entry, decimal eligible)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<CommissionEntry>().IgnoreQueryFilters().SingleAsync(e => e.Id == entry);
            row.ApplyEligibility(row.CreditedAmount, eligible, 0.5m, 0.5m, EntryStatuses.PartiallyEligible);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Sets or removes the e-mail address of a sales representative.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="representative">The sales representative.</param>
    /// <param name="email">The address, or <see langword="null"/> to remove it.</param>
    /// <returns>A task that completes when the representative is saved.</returns>
    public static Task SetEmailAsync(this ApiFactory factory, Guid representative, string? email)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<SalesRepresentative>().IgnoreQueryFilters().SingleAsync(r => r.Id == representative);
            row.SetContact(email, null, null);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Reads the yearly balance of an agent.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="agentProfile">The agent profile.</param>
    /// <param name="year">The year.</param>
    /// <returns>The balance, or <see langword="null"/> when there is none.</returns>
    public static Task<AgentYearBalance?> BalanceAsync(this ApiFactory factory, Guid agentProfile, int year)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<AgentYearBalance>().IgnoreQueryFilters().SingleOrDefaultAsync(b => b.AgentProfileId == agentProfile && b.Year == year));
    }

    /// <summary>Draws up the statement of an agent for a period.</summary>
    /// <param name="client">The client.</param>
    /// <param name="agent">The agent profile.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <returns>The statement as the API answers.</returns>
    public static Task<JsonElement> GenerateStatementAsync(this HttpClient client, string agent, string start = "2026-01-01", string end = "2026-03-31")
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.CreateAsync(AgentCommissionsTestSupport.Root + "/statements", new { agent_profile_id = agent, period_start = start, period_end = end });
    }
}
