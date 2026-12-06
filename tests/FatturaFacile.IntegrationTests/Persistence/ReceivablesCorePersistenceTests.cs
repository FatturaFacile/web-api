// <copyright file="ReceivablesCorePersistenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class ReceivablesCorePersistenceTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);
    private static readonly DateTime Now = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Entities_MapToTheExpectedTablesAndColumns()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            AssertMapped<CustomerCreditProfile>(ctx, "customer_credit_profiles", (nameof(CustomerCreditProfile.CreditLimit), "credit_limit"), (nameof(CustomerCreditProfile.IsCreditHold), "is_credit_hold"));
            AssertMapped<CreditLimit>(ctx, "customer_credit_limits", (nameof(CreditLimit.GrantedLimit), "granted_limit"), (nameof(CreditLimit.ReactionPolicy), "reaction_policy"));
            AssertMapped<CustomerCreditOverride>(ctx, "customer_credit_overrides", (nameof(CustomerCreditOverride.CustomerId), "customer_id"), (nameof(CustomerCreditOverride.RevokedAt), "revoked_at"));
            AssertMapped<SalesOrderHold>(ctx, "sales_order_holds", (nameof(SalesOrderHold.SalesOrderId), "sales_order_id"), (nameof(SalesOrderHold.HoldReason), "hold_reason"));
            AssertMapped<CustomerLedgerEntry>(ctx, "customer_ledger_entries", (nameof(CustomerLedgerEntry.EntryNumber), "entry_number"), (nameof(CustomerLedgerEntry.BalanceAfter), "balance_after"));
            AssertMapped<ReceivableOpenItem>(ctx, "receivable_items", (nameof(ReceivableOpenItem.OpenAmount), "open_amount"), (nameof(ReceivableOpenItem.DueDate), "due_date"));
            AssertMapped<ReceivableSettlement>(ctx, "receivable_allocations", (nameof(ReceivableSettlement.SourceType), "source_type"), (nameof(ReceivableSettlement.ReversedAt), "reversed_at"));
            AssertMapped<CustomerStatementDispatch>(ctx, "customer_statement_dispatches", (nameof(CustomerStatementDispatch.Recipient), "recipient"), (nameof(CustomerStatementDispatch.PeriodFrom), "period_from"));
            AssertMapped<ReceivableProvisionPosting>(ctx, "receivable_provision_postings", (nameof(ReceivableProvisionPosting.TotalProvision), "total_provision"), (nameof(ReceivableProvisionPosting.AsOf), "as_of"));
            AssertMapped<ReceivableProvisionRate>(ctx, "receivable_provision_rates", (nameof(ReceivableProvisionRate.BucketKey), "bucket_key"), (nameof(ReceivableProvisionRate.RatePercent), "rate_percent"));
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task CreditEntities_AreStoredPerTenantAndRoundTrip()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB, customer, orderId) = await SeedCreditAsync(db);

        var loaded = await db.InTenantAsync(tenantA, async (ctx, _) => (
            await ctx.CustomerCreditProfiles.SingleAsync(),
            await ctx.CreditLimits.SingleAsync(),
            await ctx.CustomerCreditOverrides.SingleAsync(),
            await ctx.SalesOrderHolds.SingleAsync()));
        var hidden = await db.InTenantAsync(tenantB, async (ctx, _) =>
            await ctx.CustomerCreditProfiles.CountAsync() + await ctx.CreditLimits.CountAsync() + await ctx.CustomerCreditOverrides.CountAsync() + await ctx.SalesOrderHolds.CountAsync());

        var (profile, limit, creditOverride, hold) = loaded;
        Assert.Equal((customer, 500m, 12.5m, 2, CreditStatuses.Hold, true, "over"), (profile.CustomerId, profile.CreditLimit, profile.OverdueAmount, profile.OverdueInvoicesCount, profile.CreditStatus, profile.IsCreditHold, profile.HoldReason));
        Assert.Equal((customer, "CHF", 2000m, 1000m, 80m, 30, "block_order"), (limit.CustomerId, limit.Currency, limit.GrantedLimit, limit.InsuredLimit, limit.CoveragePercentage, limit.MaxOverdueDays, limit.ReactionPolicy));
        Assert.Equal((customer, "order", "Key account", Now.AddDays(3)), (creditOverride.CustomerId, creditOverride.Scope, creditOverride.Reason, creditOverride.ExpiresAt));
        Assert.Equal((orderId, CreditStatuses.HoldTypeCreditLimit, "Over limit", true), (hold.SalesOrderId, hold.HoldType, hold.HoldReason, hold.IsActive));
        Assert.Equal(0, hidden);
    }

    [Fact]
    public async Task ReceivableEntities_AreStoredPerTenantAndRoundTrip()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB, customer, itemId) = await SeedReceivablesAsync(db);

        var loaded = await db.InTenantAsync(tenantA, async (ctx, _) => (
            await ctx.CustomerLedgerEntries.SingleAsync(),
            await ctx.ReceivableItems.SingleAsync(),
            await ctx.ReceivableAllocations.SingleAsync(),
            await ctx.CustomerStatementDispatches.SingleAsync(),
            await ctx.ReceivableProvisionPostings.SingleAsync(),
            await ctx.ReceivableProvisionRates.SingleAsync()));
        var hidden = await db.InTenantAsync(tenantB, async (ctx, _) =>
            await ctx.CustomerLedgerEntries.CountAsync() + await ctx.ReceivableItems.CountAsync() + await ctx.ReceivableAllocations.CountAsync()
            + await ctx.CustomerStatementDispatches.CountAsync() + await ctx.ReceivableProvisionPostings.CountAsync() + await ctx.ReceivableProvisionRates.CountAsync());

        var (entry, item, allocation, dispatch, posting, rate) = loaded;
        Assert.Equal((customer, "CLE-1", CustomerLedgerEntry.TypeInvoice, 100m, 40m, CustomerLedgerEntry.StatusPartiallyCleared), (entry.CustomerId, entry.EntryNumber, entry.EntryType, entry.DebitAmount, entry.ClearedAmount, entry.Status));
        Assert.Equal((customer, 100m, 60m, "partially_paid", Day.AddDays(30)), (item.CustomerId, item.OriginalAmount, item.OpenAmount, item.Status, item.DueDate));
        Assert.Equal((itemId, "payment", 40m, "REF", false), (allocation.ReceivableItemId, allocation.SourceType, allocation.Amount, allocation.SourceReference, allocation.IsReversed));
        Assert.Equal((customer, "a@b.ch", CustomerStatementDispatch.StatusQueued), (dispatch.CustomerId, dispatch.Recipient, dispatch.Status));
        Assert.Equal((150.5m, 100m, "[]"), (posting.TotalProvision, posting.PreviousProvision, posting.Breakdown));
        Assert.Equal(("1_30", 7.5m), (rate.BucketKey, rate.RatePercent));
        Assert.Equal(0, hidden);
    }

    [Fact]
    public async Task SoftDeletedHoldsAndSettlementsDisappearFromTheQueries()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, _, _, _) = await SeedCreditAsync(db);

        var counts = await db.InTenantAsync(tenantA, async (ctx, _) =>
        {
            ctx.SalesOrderHolds.Remove(await ctx.SalesOrderHolds.SingleAsync());
            ctx.CreditLimits.Remove(await ctx.CreditLimits.SingleAsync());
            var saved = await ctx.SaveChangesAsync();
            return (saved, await ctx.SalesOrderHolds.CountAsync(), await ctx.CreditLimits.CountAsync(), await ctx.CustomerCreditProfiles.CountAsync());
        });

        Assert.Equal((2, 0, 0, 1), counts);
    }

    private static void AssertMapped<TEntity>(ApplicationDbContext ctx, string table, params (string Property, string Column)[] columns)
    {
        var entity = ctx.Model.FindEntityType(typeof(TEntity))!;
        Assert.Equal(table, entity.GetTableName());
        foreach (var (property, column) in columns)
        {
            Assert.Equal(column, entity.FindProperty(property)!.GetColumnName());
        }
    }

    private static async Task<(Guid TenantA, Guid TenantB, Guid Customer, Guid OrderId)> SeedCreditAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        var customer = Guid.Empty;
        var orderId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            var contact = NewCustomer(tenantA);
            ctx.Contacts.Add(contact);
            customer = contact.Id;
            var order = new SalesOrder(customer, "SO-2026-0001", Day, "EUR");
            order.AssignTenant(tenantA);
            ctx.SalesOrders.Add(order);
            orderId = order.Id;

            var profile = new CustomerCreditProfile(customer);
            profile.AssignTenant(tenantA);
            profile.SetLimit(500m, evaluatedBy: null);
            profile.ApplyEvaluation(new CreditEvaluation(10m, 20m, 30m, 12.5m, 2, 40, CreditStatuses.Hold, CreditStatuses.RiskHigh, true, "over"), Now);
            ctx.CustomerCreditProfiles.Add(profile);

            var limit = new CreditLimit(customer, "EUR", 1m, Day);
            limit.Apply(new CreditLimitTerms("CHF", 2000m, 1000m, "Insurer", "P-1", 80m, 30, 50m, CreditReactionPolicy.BlockOrder, Day, null, true, null));
            limit.AssignTenant(tenantA);
            ctx.CreditLimits.Add(limit);

            var creditOverride = new CustomerCreditOverride(customer, "order", "Key account", Guid.NewGuid());
            creditOverride.ExpireAt(Now.AddDays(3));
            creditOverride.AssignTenant(tenantA);
            ctx.CustomerCreditOverrides.Add(creditOverride);

            var hold = new SalesOrderHold(orderId, CreditStatuses.HoldTypeCreditLimit, "Over limit", Now);
            hold.AssignTenant(tenantA);
            ctx.SalesOrderHolds.Add(hold);
            _ = await ctx.SaveChangesAsync();
        });
        return (tenantA, tenantB, customer, orderId);
    }

    private static async Task<(Guid TenantA, Guid TenantB, Guid Customer, Guid ItemId)> SeedReceivablesAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        var customer = Guid.Empty;
        var itemId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            var contact = NewCustomer(tenantA);
            ctx.Contacts.Add(contact);
            customer = contact.Id;

            var entry = new CustomerLedgerEntry(customer, "CLE-1", Day, CustomerLedgerEntry.TypeInvoice);
            entry.AssignTenant(tenantA);
            entry.Fill(new CustomerLedgerEntryDetails(null, Day.AddDays(30), "INV-1", 100m, 0m, 100m, "EUR", 1m, "note"));
            entry.Clear(40m, Now);
            ctx.CustomerLedgerEntries.Add(entry);

            var item = new ReceivableOpenItem(customer, null, 1);
            item.AssignTenant(tenantA);
            item.Describe(customer, ReceivableOpenItem.DocumentInvoice, "INV-1", "EUR", 100m, Day, Day.AddDays(30));
            item.ApplyBalance(60m, ReceivableStatus.PartiallyPaid, Day);
            ctx.ReceivableItems.Add(item);
            itemId = item.Id;

            var allocation = new ReceivableSettlement(itemId, "payment", ReceivableSettlement.OriginManual, 40m, Day);
            allocation.Record(null, "REF", "notes", null);
            allocation.AssignTenant(tenantA);
            ctx.ReceivableAllocations.Add(allocation);

            var dispatch = new CustomerStatementDispatch(customer, Day, Day.AddDays(30), "a@b.ch", "en");
            dispatch.AssignTenant(tenantA);
            ctx.CustomerStatementDispatches.Add(dispatch);

            var posting = new ReceivableProvisionPosting(Day, "EUR", 150.5m, 100m);
            posting.SetBreakdown("[]");
            posting.AssignTenant(tenantA);
            ctx.ReceivableProvisionPostings.Add(posting);

            var rate = new ReceivableProvisionRate("1_30", 7.5m);
            rate.AssignTenant(tenantA);
            ctx.ReceivableProvisionRates.Add(rate);
            _ = await ctx.SaveChangesAsync();
        });
        return (tenantA, tenantB, customer, itemId);
    }

    private static Contact NewCustomer(Guid tenant)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(LegalTypes.Company, "Acme", null, null);
        contact.AssignTenant(tenant);
        return contact;
    }
}
