// <copyright file="AccountingTemplateSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class AccountingTemplateSeederTests
{
    [Fact]
    public async Task Initialize_SeedsTheEightSystemTemplatesAsGlobalRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var templates = await ctx.Set<AccountingTemplate>().IgnoreQueryFilters().ToListAsync();

            Assert.Equal(SystemAccountingTemplates.All.Select(t => t.Code).Order(StringComparer.Ordinal), templates.Select(t => t.Code).Order(StringComparer.Ordinal));
            Assert.Equal(8, templates.Count);
            Assert.All(templates, t => Assert.Null(t.TenantId));
            Assert.All(templates, t => Assert.True(t.IsSystem));
            Assert.All(templates, t => Assert.True(t.IsActive));
            Assert.All(templates, t => Assert.True(t.Lines.Count >= 2));
        });
    }

    [Fact]
    public async Task Initialize_IsIdempotentAndRefreshesAChangedTemplate()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(async ctx =>
        {
            var template = await ctx.Set<AccountingTemplate>().IgnoreQueryFilters().SingleAsync(t => t.Code == "SELF_INVOICE");
            template.Apply(SystemAccountingTemplates.All.Single(t => string.Equals(t.Code, "SELF_INVOICE", StringComparison.Ordinal)) with { Category = "general", IsActive = false });
            await ctx.SaveChangesAsync();
        });

        await db.Services.InitializeDatabaseAsync();
        await db.Services.InitializeDatabaseAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var templates = await ctx.Set<AccountingTemplate>().IgnoreQueryFilters().ToListAsync();
            var selfInvoice = templates.Single(t => string.Equals(t.Code, "SELF_INVOICE", StringComparison.Ordinal));
            Assert.Equal(8, templates.Count);
            Assert.True(selfInvoice.IsActive);
            Assert.Equal("self_invoice", selfInvoice.Category);
        });
    }

    [Fact]
    public void SystemTemplates_AreBalancedInTheirDefinition()
    {
        Assert.All(SystemAccountingTemplates.All, t =>
        {
            Assert.Contains(t.Lines, l => string.Equals(l.Side, AccountingTemplateRules.Debit, StringComparison.Ordinal));
            Assert.Contains(t.Lines, l => string.Equals(l.Side, AccountingTemplateRules.Credit, StringComparison.Ordinal));
            Assert.Equal(AccountingTemplateRules.NameLocales.Order(StringComparer.Ordinal), t.Names.Keys.Order(StringComparer.Ordinal));
        });
    }
}
