// <copyright file="SalesRegisterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Analytics;

public sealed class SalesRegisterTests
{
    private static readonly DateOnly Today = ReceivablesAnalyticsHarness.Today;

    private readonly ReceivablesAnalyticsHarness _harness = new();
    private readonly Guid _acme;
    private readonly Guid _beta;

    public SalesRegisterTests()
    {
        _acme = _harness.AddCustomer("Acme", "CHE123456789").Id;
        _beta = _harness.AddCustomer("Beta").Id;
    }

    [Fact]
    public void DocumentTypeOf_RejectsANullInvoice() =>
        Assert.Throws<ArgumentNullException>(() => SalesRegisterBuilder.DocumentTypeOf(null!));

    [Fact]
    public void DocumentTypeOf_PrefersTheStoredTypeThenTheKindOfDocument()
    {
        var explicitType = _harness.AddInvoice(_acme, "INV-1");
        explicitType.MarkSelfInvoice("TD17", Guid.NewGuid(), null);
        var creditNote = _harness.AddInvoice(_acme, "CN-1", InvoiceTypes.CreditNote);
        var deposit = _harness.AddInvoice(_acme, "INV-2");
        deposit.MarkDeposit();
        var standard = _harness.AddInvoice(_acme, "INV-3");

        Assert.Equal(["TD17", "TD04", "TD02", "TD01"], new[] { explicitType, creditNote, deposit, standard }.Select(SalesRegisterBuilder.DocumentTypeOf));
    }

    [Fact]
    public async Task Handle_NullRequestThrowsAndAnEmptyPeriodHasNoRows()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.RegisterHandler().Handle(null!, CancellationToken.None));

        var register = await _harness.RegisterHandler().Handle(new GetSalesRegisterQuery("2026-06-01", "2026-06-30"), CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 30)), (register.From, register.To));
        Assert.Empty(register.Documents);
        Assert.Empty(register.Totals);
    }

    [Fact]
    public async Task Register_ListsThePostedInvoicesInDateAndNumberOrder()
    {
        Seed();

        var register = await Run();

        Assert.Equal(["INV-R1", "INV-R2", "CN-R3", "INV-R4", "INV-R5"], register.Documents.Select(d => d.InvoiceNumber));
        Assert.Equal(["TD01", "TD01", "TD04", "TD02", "TD17"], register.Documents.Select(d => d.DocumentType));
        Assert.All(register.Documents, d => Assert.Null(d.JournalEntryId));
    }

    [Fact]
    public async Task Register_ShowsTheCustomerAndTheFigures()
    {
        Seed();

        var register = await Run();

        var first = register.Documents[0];
        Assert.Equal((_acme, "Acme", "CHE123456789", "EUR"), (first.CustomerId, first.CustomerName, first.CustomerVatNumber, first.Currency));
        Assert.Equal((100m, 22m, 122m, 1m), (first.TotalNet, first.TotalTax, first.TotalGross, first.ExchangeRate));
        Assert.Equal(Today.AddDays(-20), first.Date);
        var foreign = register.Documents[3];
        Assert.Equal(("USD", 0.92m, _beta), (foreign.Currency, foreign.ExchangeRate, foreign.CustomerId));
        Assert.Null(foreign.CustomerVatNumber);
    }

    [Fact]
    public async Task Register_SignsTheCreditNotesNegativeAndKeepsThemInTheTotals()
    {
        Seed();

        var register = await Run();

        var note = register.Documents[2];
        Assert.Equal((-50m, -11m, -61m), (note.TotalNet, note.TotalTax, note.TotalGross));
        var vat = Assert.Single(note.Vat);
        Assert.Equal((22m, -50m, -11m), (vat.Rate, vat.Taxable, vat.Tax));
    }

    [Fact]
    public async Task Register_ReadsThePerRateVatLinesFromThePostedEntry()
    {
        Seed();

        var register = await Run();

        var mixed = register.Documents[1];
        Assert.Equal([4m, 22m], mixed.Vat.Select(v => v.Rate));
        Assert.Equal([40m, 60m], mixed.Vat.Select(v => v.Taxable));
        Assert.Equal([1.6m, 13.2m], mixed.Vat.Select(v => v.Tax));
        Assert.Empty(register.Documents[3].Vat);
    }

    [Fact]
    public async Task Register_CountsTheOutputSideOfASelfInvoiceOnly()
    {
        var self = _harness.AddInvoice(_acme, "AF-1", gross: 122m, tax: 22m, date: Today.AddDays(-3));
        self.MarkSelfInvoice("TD16", Guid.NewGuid(), null);
        var entry = _harness.AddVatPosting(self, (22m, 100m, 22m));
        var input = new FatturaFacile.Domain.Ledger.JournalLine(entry.Id, self.Date, 2, Guid.NewGuid(), "VAT", 22m, 0m, "EUR", 1m, 22m, 0m);
        input.Vat(vatCodeId: null, 100m, 22m, 22m, treatment: null);
        _harness.JournalLines.Items.Add(input);

        var row = Assert.Single((await Run()).Documents);

        var vat = Assert.Single(row.Vat);
        Assert.Equal((22m, 100m, 22m), (vat.Rate, vat.Taxable, vat.Tax));
    }

    [Fact]
    public async Task Register_TotalsTheCurrenciesInOrderOfAppearance()
    {
        Seed();

        var register = await Run();

        Assert.Equal(["EUR", "USD"], register.Totals.Select(t => t.Currency));
        var eur = register.Totals[0];
        Assert.Equal((4, 180m, 25.8m, 205.8m), (eur.Documents, eur.TotalNet, eur.TotalTax, eur.TotalGross));
        var usd = register.Totals[1];
        Assert.Equal((1, 50m, 0m, 50m), (usd.Documents, usd.TotalNet, usd.TotalTax, usd.TotalGross));
    }

    [Fact]
    public async Task Register_LeavesOutProformasDraftsAndTheDaysOutsideThePeriod()
    {
        Seed();

        var register = await Run();

        Assert.DoesNotContain(register.Documents, d => d.InvoiceNumber.StartsWith("X-", StringComparison.Ordinal));
        Assert.Equal(5, register.Documents.Count);
    }

    [Fact]
    public async Task Register_IncludesTheBoundaryDays()
    {
        _ = _harness.AddInvoice(_acme, "INV-FROM", date: Today.AddDays(-30));
        _ = _harness.AddInvoice(_acme, "INV-TO", date: Today);

        var register = await Run();

        Assert.Equal(["INV-FROM", "INV-TO"], register.Documents.Select(d => d.InvoiceNumber));
    }

    [Fact]
    public async Task Register_CanBeFilteredByDocumentType()
    {
        Seed();

        var invoices = await Run("TD01");
        var notes = await Run(" TD04 ");
        var all = await Run(" ");
        var none = await Run("TD20");

        Assert.Equal(["INV-R1", "INV-R2"], invoices.Documents.Select(d => d.InvoiceNumber));
        Assert.Equal(["CN-R3"], notes.Documents.Select(d => d.InvoiceNumber));
        Assert.Equal(5, all.Documents.Count);
        Assert.Empty(none.Documents);
        Assert.Empty(none.Totals);
    }

    [Fact]
    public async Task Register_WithAnUnknownCustomer_LeavesTheNamesEmpty()
    {
        _ = _harness.AddInvoice(Guid.NewGuid(), "INV-GHOST", date: Today.AddDays(-3));

        var row = Assert.Single((await Run()).Documents);

        Assert.Null(row.CustomerName);
        Assert.Null(row.CustomerVatNumber);
    }

    private Task<SalesRegisterDto> Run(string? type = null) =>
        _harness.RegisterHandler().Handle(
            new GetSalesRegisterQuery(Today.AddDays(-30).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), type),
            CancellationToken.None);

    private void Seed()
    {
        var plain = _harness.AddInvoice(_acme, "INV-R1", gross: 122m, tax: 22m, date: Today.AddDays(-20));
        _ = _harness.AddVatPosting(plain, (22m, 100m, 22m));
        var mixed = _harness.AddInvoice(_acme, "INV-R2", gross: 114.8m, tax: 14.8m, date: Today.AddDays(-20));
        _ = _harness.AddVatPosting(mixed, (22m, 36m, 7.92m), (22m, 24m, 5.28m), (4m, 40m, 1.6m));
        var note = _harness.AddInvoice(_beta, "CN-R3", InvoiceTypes.CreditNote, gross: 61m, tax: 11m, date: Today.AddDays(-10));
        _ = _harness.AddVatPosting(note, (22m, 50m, 11m));
        var deposit = _harness.AddInvoice(_beta, "INV-R4", gross: 50m, tax: 0m, date: Today.AddDays(-5), currency: "USD");
        deposit.MarkDeposit();
        deposit.SetExchangeRate(0.92m, "manual");
        var self = _harness.AddInvoice(_acme, "INV-R5", gross: 30m, tax: 0m, date: Today.AddDays(-2));
        self.MarkSelfInvoice("TD17", Guid.NewGuid(), null);
        _ = _harness.AddInvoice(_acme, "X-PRO", InvoiceTypes.Proforma, date: Today.AddDays(-4));
        _ = _harness.AddInvoice(_acme, "X-DRAFT", status: InvoiceStatuses.Draft, date: Today.AddDays(-4));
        _ = _harness.AddInvoice(_acme, "X-OLD", date: Today.AddDays(-31));
        _ = _harness.AddInvoice(_acme, "X-NEW", date: Today.AddDays(1));
    }
}
