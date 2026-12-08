// <copyright file="InvoiceFiscalAccountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceFiscalAccountsTests
{
    private readonly InvoiceHarness _harness = new();

    [Fact]
    public async Task EnsureAsync_CreatesTheAccountsOfTheChargesOnce()
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "EUR");
        invoice.SetFiscalOptions(stampDutyApplied: true, stampDutyCharged: false, enasarcoEnabled: true, "single_mandate");
        invoice.RecordStampDuty(2m);
        invoice.RecordEnasarco(100m, 8.75m, 8.75m);

        await _harness.FiscalAccounts.EnsureAsync(invoice, CancellationToken.None);
        await _harness.FiscalAccounts.EnsureAsync(invoice, CancellationToken.None);

        Assert.Equal(
            [InvoiceFiscalAccounts.StampDutyPayableCode, InvoiceFiscalAccounts.EnasarcoExpenseCode, InvoiceFiscalAccounts.StampDutyExpenseCode],
            _harness.LedgerAccounts.Items.Select(a => a.AccountCode).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task EnsureAsync_CreatesNothingForAPlainDocument()
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "EUR");

        await _harness.FiscalAccounts.EnsureAsync(invoice, CancellationToken.None);

        Assert.Empty(_harness.LedgerAccounts.Items);
    }
}
