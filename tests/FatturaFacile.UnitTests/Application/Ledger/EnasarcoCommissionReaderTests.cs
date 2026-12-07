// <copyright file="EnasarcoCommissionReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class EnasarcoCommissionReaderTests
{
    private static readonly DateOnly From = new(2026, 1, 1);
    private static readonly DateOnly To = new(2026, 3, 31);

    private readonly EnasarcoHarness _harness = new();

    [Fact]
    public async Task ReadAsync_AddsUpTheInvoicesOfAnAgentAndSubtractsTheCreditNotes()
    {
        var agent = Guid.NewGuid();
        _ = _harness.AddInvoice(agent, new DateOnly(2026, 2, 10), 1000m);
        _ = _harness.AddInvoice(agent, new DateOnly(2026, 3, 31), 500m);
        _ = _harness.AddInvoice(agent, new DateOnly(2026, 3, 6), 100m, creditNote: true);

        var rows = await _harness.Reader.ReadAsync(From, To, CancellationToken.None);

        var row = Assert.Single(rows);
        Assert.Equal((agent, 3, 1400m), (row.ContactId, row.Documents, row.Commissions));
    }

    [Fact]
    public async Task ReadAsync_IgnoresOtherWithholdingTypesAndOtherDates()
    {
        _ = _harness.AddInvoice(Guid.NewGuid(), new DateOnly(2026, 2, 10), 1000m, type: "RT01");
        _ = _harness.AddInvoice(Guid.NewGuid(), new DateOnly(2025, 12, 31), 1000m);
        _ = _harness.AddInvoice(Guid.NewGuid(), new DateOnly(2026, 4, 1), 1000m);

        var rows = await _harness.Reader.ReadAsync(From, To, CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public async Task ReadAsync_GroupsBySupplier()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        _ = _harness.AddInvoice(first, new DateOnly(2026, 2, 10), 100m);
        _ = _harness.AddInvoice(second, new DateOnly(2026, 2, 11), 200m);

        var rows = await _harness.Reader.ReadAsync(From, To, CancellationToken.None);

        Assert.Equal([100m, 200m], rows.OrderBy(r => r.Commissions).Select(r => r.Commissions));
        Assert.Equal(2, rows.Count);
    }
}
