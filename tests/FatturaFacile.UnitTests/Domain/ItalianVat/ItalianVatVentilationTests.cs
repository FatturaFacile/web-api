// <copyright file="ItalianVatVentilationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.UnitTests.Domain.ItalianVat;

public sealed class ItalianVatVentilationTests
{
    private static readonly ItalianVatVentilationContent Content = new(122m, "[1]", "[2]", 100m, 22m);

    [Fact]
    public void Constructor_KeepsTheFigures()
    {
        var at = new DateTime(2026, 2, 10, 8, 0, 0, DateTimeKind.Utc);
        var tenant = Guid.CreateVersion7();

        var ventilation = new ItalianVatVentilation(new DateOnly(2026, 2, 10), Content, at);
        ventilation.AssignTenant(tenant);

        Assert.Equal((new DateOnly(2026, 2, 10), 122m, "[1]", "[2]"), (ventilation.EntryDate, ventilation.GrossTakings, ventilation.PurchaseBasisJson, ventilation.BreakdownJson));
        Assert.Equal((100m, 22m, at, tenant), (ventilation.TotalTaxable, ventilation.TotalVat, ventilation.RegisteredAt, ventilation.TenantId));
    }

    [Fact]
    public void Constructor_RefusesUnusableContent()
    {
        var day = new DateOnly(2026, 2, 10);

        Assert.Throws<ArgumentNullException>(() => new ItalianVatVentilation(day, null!, DateTime.UtcNow));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItalianVatVentilation(day, Content with { GrossTakings = -1m }, DateTime.UtcNow));
        Assert.Throws<ArgumentException>(() => new ItalianVatVentilation(day, Content with { PurchaseBasisJson = " " }, DateTime.UtcNow));
        Assert.Throws<ArgumentException>(() => new ItalianVatVentilation(day, Content with { BreakdownJson = string.Empty }, DateTime.UtcNow));
    }
}
