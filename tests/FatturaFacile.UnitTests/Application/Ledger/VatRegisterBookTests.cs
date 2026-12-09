// <copyright file="VatRegisterBookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatRegisterBookTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task BuildAsync_ListsTheSalesWithTheirTotalsAndTheCreditNotesAsNegatives()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        _ = await _harness.PostSaleCreditNoteAsync(new DateOnly(2026, 3, 12), 100m);
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 4, 10), 500m);

        var register = await _harness.Book.BuildAsync(VatRegisterTypes.Sales, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Equal([("2026-03-10", 1000m, 220m), ("2026-03-12", -100m, -22m)], register.Lines.Select(l => (l.PostingDate, l.TaxableAmount, l.VatAmount)));
        Assert.Equal((2, 900m, 198m), (register.Totals.Count, register.Totals.TaxableAmount, register.Totals.VatAmount));
        var line = register.Lines[0];
        Assert.Equal((_harness.OutputVat.Id, "2200", 22m, "standard"), (line.AccountId, line.AccountCode, line.VatRate, line.VatTreatment));
    }

    [Fact]
    public async Task BuildAsync_ListsThePurchasesFromTheInputAccounts()
    {
        _ = _harness.Configure();
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);
        _ = await _harness.PostPurchaseAsync(new DateOnly(2026, 3, 11), 500m);

        var register = await _harness.Book.BuildAsync(VatRegisterTypes.Purchases, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), CancellationToken.None);

        var line = Assert.Single(register.Lines);
        Assert.Equal((500m, 110m, _harness.InputVat.Id), (line.TaxableAmount, line.VatAmount, line.AccountId));
    }

    [Fact]
    public async Task BuildAsync_WithoutSettingsReadsTheStandardAccounts()
    {
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var register = await _harness.Book.BuildAsync(VatRegisterTypes.Sales, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Single(register.Lines);
        Assert.Equal((1, 1000m, 220m), (register.Totals.Count, register.Totals.TaxableAmount, register.Totals.VatAmount));
    }

    [Fact]
    public Task BuildAsync_RefusesAMissingType() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Book.BuildAsync(null!, default, default, CancellationToken.None));
}
