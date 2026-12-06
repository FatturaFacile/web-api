// <copyright file="SalesPersistenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class SalesPersistenceTests
{
    [Fact]
    public async Task Entities_MapToTheExpectedTables()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            Assert.Equal("quotes", ctx.Model.FindEntityType(typeof(Quote))!.GetTableName());
            Assert.Equal("quote_items", ctx.Model.FindEntityType(typeof(QuoteItem))!.GetTableName());
            Assert.Equal("document_sequences", ctx.Model.FindEntityType(typeof(DocumentSequence))!.GetTableName());
            var events = ctx.Model.FindEntityType(typeof(DocumentEvent))!;
            Assert.Equal("document_events", events.GetTableName());
            Assert.Equal("event", events.FindProperty(nameof(DocumentEvent.EventName))!.GetColumnName());
            var unique = ctx.Model.FindEntityType(typeof(DocumentSequence))!.GetIndexes().Single(i => i.IsUnique);
            Assert.Equal(["TenantId", "DocumentType", "FiscalYear"], unique.Properties.Select(p => p.Name));
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task Sequence_CountsPerTenantTypeAndYear()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedTenantsAsync(db);

        var a1 = await db.InTenantAsync(tenantA, (_, sp) => Next(sp, DocumentTypes.Quote, 2026));
        var a2 = await db.InTenantAsync(tenantA, (_, sp) => Next(sp, DocumentTypes.Quote, 2026));
        var b1 = await db.InTenantAsync(tenantB, (_, sp) => Next(sp, DocumentTypes.Quote, 2026));
        var nextYear = await db.InTenantAsync(tenantA, (_, sp) => Next(sp, DocumentTypes.Quote, 2027));
        var invoice = await db.InTenantAsync(tenantA, (_, sp) => Next(sp, DocumentTypes.Invoice, 2026));

        Assert.Equal(("QT-2026-0001", 1), (a1.Number, a1.SequentialNumber));
        Assert.Equal("QT-2026-0002", a2.Number);
        Assert.Equal("QT-2026-0001", b1.Number);
        Assert.Equal("QT-2027-0001", nextYear.Number);
        Assert.Equal("INV-2026-0001", invoice.Number);
        Assert.Equal(2026, a1.FiscalYear);
    }

    [Fact]
    public async Task Sequence_RequiresATenantAndADocumentType()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => db.InTenantAsync(null, (_, sp) => Next(sp, DocumentTypes.Quote, 2026)));
        await Assert.ThrowsAsync<ArgumentException>(() => db.InTenantAsync(Guid.CreateVersion7(), (_, sp) => Next(sp, " ", 2026)));
    }

    private static Task<DocumentNumber> Next(IServiceProvider services, string type, int year) =>
        services.GetRequiredService<IDocumentSequence>().NextAsync(type, year, CancellationToken.None);

    private static async Task<(Guid TenantA, Guid TenantB)> SeedTenantsAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            _ = await ctx.SaveChangesAsync();
        });
        return (tenantA, tenantB);
    }
}
