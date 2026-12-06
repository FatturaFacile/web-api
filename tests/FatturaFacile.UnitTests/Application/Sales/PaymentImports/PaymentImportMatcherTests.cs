// <copyright file="PaymentImportMatcherTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.PaymentImports;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.PaymentImports;

public sealed class PaymentImportMatcherTests
{
    private readonly PaymentImportsHarness _harness = new();

    [Fact]
    public Task Find_RequiresACredit() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Matcher.FindAsync(null!, CancellationToken.None));

    [Fact]
    public async Task Find_FindsTheInvoiceNumberedInTheRemittanceText()
    {
        _harness.Invoices.AddInvoice("INV-2026-0001");
        var wanted = _harness.Invoices.AddInvoice("INV-2026-0002");

        var found = await _harness.Matcher.FindAsync(Credit("Payment of INV-2026-0002, thanks", null), CancellationToken.None);

        Assert.Equal(wanted.Id, found!.Id);
    }

    [Fact]
    public async Task Find_FindsTheInvoiceNumberedInTheReference()
    {
        var wanted = _harness.Invoices.AddInvoice("INV-2026-0003");

        var found = await _harness.Matcher.FindAsync(Credit(null, "INV-2026-0003"), CancellationToken.None);

        Assert.Equal(wanted.Id, found!.Id);
    }

    [Fact]
    public async Task Find_PrefersTheOldestInvoiceWhenSeveralNumbersAppear()
    {
        _harness.Invoices.AddInvoice("INV-B", date: SalesFixtures.Today);
        var oldest = _harness.Invoices.AddInvoice("INV-A", date: SalesFixtures.Today.AddDays(-9));

        var found = await _harness.Matcher.FindAsync(Credit("INV-B INV-A", null), CancellationToken.None);

        Assert.Equal(oldest.Id, found!.Id);
    }

    [Fact]
    public async Task Find_IgnoresPaidInvoicesProformasAndCreditNotes()
    {
        var paid = _harness.Invoices.AddInvoice("INV-PAID");
        paid.ApplyCollected(paid.TotalGross);
        _harness.Invoices.AddInvoice("PRO-1", InvoiceTypes.Proforma);
        _harness.Invoices.AddInvoice("CN-1", InvoiceTypes.CreditNote);

        Assert.Null(await _harness.Matcher.FindAsync(Credit("INV-PAID PRO-1 CN-1", null), CancellationToken.None));
    }

    [Fact]
    public async Task Find_ReturnsNothingWithoutTextOrWithoutAMatch()
    {
        _harness.Invoices.AddInvoice("INV-1");

        Assert.Null(await _harness.Matcher.FindAsync(Credit(null, null), CancellationToken.None));
        Assert.Null(await _harness.Matcher.FindAsync(Credit("unrelated", null), CancellationToken.None));
    }

    private static CamtCredit Credit(string? remittance, string? reference) =>
        new("hash", null, 10m, "EUR", null, reference, remittance, null, 0m, null);
}
