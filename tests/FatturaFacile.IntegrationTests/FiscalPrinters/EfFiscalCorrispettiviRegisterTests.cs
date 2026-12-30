// <copyright file="EfFiscalCorrispettiviRegisterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Infrastructure.FiscalPrinters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.FiscalPrinters;

/// <summary>The daily takings rows that the Z closures of the printers write.</summary>
public sealed class EfFiscalCorrispettiviRegisterTests
{
    private static readonly DateOnly Day = new(2026, 3, 2);
    private static readonly DateTime ClosedAt = new(2026, 3, 2, 20, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Register_AddsUpThePrintersOfADayAndLeavesOtherSourcesAlone()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.CreateVersion7();

        var first = await RegisterAsync(db, tenant, Closure(4, ClosedAt), [new VatBreakdownRow(22m, null, 1, 100m, 22m, 122m), new VatBreakdownRow(10m, "N4", 2, 50m, 5m, 55m)]);
        var second = await RegisterAsync(db, tenant, Closure(1, closedAt: null), [new VatBreakdownRow(22m, null, 1, 10m, 2m, 12m)]);

        Assert.NotNull(first);
        Assert.Equal(first, second);
        var rows = await RowsAsync(db, tenant);
        var standard = rows.Single(r => r.TaxRate == 22m);
        var reduced = rows.Single(r => r.TaxRate == 10m);
        Assert.Equal(first, standard.Id);
        Assert.Equal((110m, 24m, 134m, 5), (standard.SalesNet, standard.SalesTax, standard.TotalGross, standard.DocumentCount));
        Assert.Equal(("fiscal_printers", "registered"), (standard.Gateway, standard.GatewayStatus));
        Assert.Equal(("N4", 0), (reduced.VatNature, reduced.DocumentCount));

        _ = await db.InTenantAsync(tenant, async (context, _) =>
        {
            context.Add(new DailyCorrispettivo(Day, 4m, string.Empty) { TotalNet = 7m });
            return await context.SaveChangesAsync();
        });

        var kept = await RegisterAsync(db, tenant, Closure(3, ClosedAt), [new VatBreakdownRow(4m, null, 3, 90m, 3.6m, 93.6m)]);

        var other = (await RowsAsync(db, tenant)).Single(r => r.TaxRate == 4m);
        Assert.Equal(other.Id, kept);
        Assert.Equal((7m, 0m, "none"), (other.TotalNet, other.TotalGross, other.Gateway));
    }

    [Fact]
    public async Task Register_WithoutRowsWritesNothing()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.CreateVersion7();

        var id = await RegisterAsync(db, tenant, Closure(0, ClosedAt), []);

        Assert.Null(id);
        Assert.Empty(await RowsAsync(db, tenant));
    }

    private static DailyCorrispettiviClosure Closure(int receipts, DateTime? closedAt) =>
        new() { ClosureDate = Day, ReceiptsCount = receipts, ClosedAt = closedAt };

    private static Task<Guid?> RegisterAsync(SqliteTestDatabase db, Guid tenant, DailyCorrispettiviClosure closure, IReadOnlyList<VatBreakdownRow> rows) =>
        db.InTenantAsync(tenant, async (context, _) =>
        {
            // The tenant row is not under test here.
            await context.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = OFF");
            var id = await new EfFiscalCorrispettiviRegister(context).RegisterAsync(closure, rows, default);
            await context.SaveChangesAsync();
            return id;
        });

    private static Task<List<DailyCorrispettivo>> RowsAsync(SqliteTestDatabase db, Guid tenant) =>
        db.InTenantAsync(tenant, (context, _) => context.Set<DailyCorrispettivo>().AsNoTracking().ToListAsync());
}
