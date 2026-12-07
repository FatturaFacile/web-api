// <copyright file="ScanQrBillCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.PassiveInvoices;

public sealed class ScanQrBillCommandHandlerTests
{
    private readonly PassiveInvoicesHarness _harness = new();

    [Fact]
    public async Task Scan_RecordsTheBillAsAReceivedDocumentOfANewSupplier()
    {
        var payload = QrBillPayload.Build();

        var result = await _harness.ScanHandler().Handle(new ScanQrBillCommand(payload, 100.005m, 1.1m), CancellationToken.None);

        Assert.True(result.Created);
        var scan = result.Scan;
        var expected = ("Robert Schneider AG", QrBillPayload.QrIban, true, "QRR", QrBillPayload.QrReference, QrBillPayload.QrReference, 1949.75m, "CHF", false);
        var actual = (scan.Creditor, scan.QrIban, scan.IsQrIban, scan.ReferenceType, scan.Reference, scan.ScorReference, scan.Amount, scan.Currency, scan.Duplicate);
        Assert.Equal(expected, actual);
        var invoice = Assert.Single(_harness.Invoices.Added);
        Assert.Equal(invoice.Id, scan.Id);
        Assert.Equal("QR-" + QrBillPayload.QrReference, invoice.InvoiceNumber);
        Assert.Equal(SalesFixtures.Today, invoice.Date);
        Assert.Equal(_harness.TenantId, invoice.TenantId);
        Assert.Equal((1949.75m, 100.01m, 1849.74m, 1.1m), (invoice.TotalAmount, invoice.TotalTax, invoice.TotalNet, invoice.ExchangeRate));
        Assert.Equal(payload, invoice.QrRawPayload);
        Assert.NotNull(invoice.DocumentHash);
        var supplier = Assert.Single(_harness.Contacts.Added);
        Assert.Equal((ContactTypes.Supplier, "CH", "Robert Schneider AG", QrBillPayload.QrIban), (supplier.Type, supplier.Country, supplier.CompanyName, supplier.QrIban));
        Assert.Equal(supplier.Id, invoice.SupplierId);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Scan_ReusesTheSupplierWithTheSameName()
    {
        var existing = _harness.AddSupplier("Robert Schneider AG");

        _ = await _harness.ScanHandler().Handle(new ScanQrBillCommand(QrBillPayload.Build(), null, null), CancellationToken.None);

        Assert.Equal(existing.Id, Assert.Single(_harness.Invoices.Added).SupplierId);
        Assert.Empty(_harness.Contacts.Added);
    }

    [Fact]
    public async Task Scan_WithoutTaxTotalTreatsTheWholeAmountAsNet()
    {
        _ = await _harness.ScanHandler().Handle(new ScanQrBillCommand(QrBillPayload.Build(), null, null), CancellationToken.None);

        var invoice = Assert.Single(_harness.Invoices.Added);
        Assert.Equal((0m, 1949.75m), (invoice.TotalTax, invoice.TotalNet));
        Assert.Null(invoice.ExchangeRate);
    }

    [Fact]
    public async Task Scan_ABillWithoutAReferenceOrAnAmountGetsAHashBasedNumberAndAZeroTotal()
    {
        var payload = QrBillPayload.Build(QrBillPayload.Iban, "NON", string.Empty, amount: string.Empty, message: string.Empty);

        var result = await _harness.ScanHandler().Handle(new ScanQrBillCommand(payload, null, null), CancellationToken.None);

        var invoice = Assert.Single(_harness.Invoices.Added);
        Assert.Matches("^QR-[0-9A-F]{16}$", invoice.InvoiceNumber);
        Assert.Equal(0m, invoice.TotalAmount);
        Assert.Equal((string.Empty, 0m, false), (result.Scan.Reference, result.Scan.Amount, result.Scan.IsQrIban));
        Assert.Null(Assert.Single(_harness.Contacts.Added).QrIban);
    }

    [Theory]
    [InlineData("ch", "CH")]
    [InlineData("DE", "DE")]
    [InlineData("D3", "CH")]
    public async Task Scan_TakesTheCountryOfTheCreditorOrDefaultsToSwitzerland(string country, string expected)
    {
        _ = await _harness.ScanHandler().Handle(new ScanQrBillCommand(QrBillPayload.Build(country: country), null, null), CancellationToken.None);

        Assert.Equal(expected, Assert.Single(_harness.Contacts.Added).Country);
    }

    [Fact]
    public async Task Scan_TruncatesAVeryLongCreditorName()
    {
        var result = await _harness.ScanHandler().Handle(new ScanQrBillCommand(QrBillPayload.Build(name: new string('N', 300)), null, null), CancellationToken.None);

        Assert.Equal(Contact.CompanyNameMaxLength, result.Scan.Creditor.Length);
    }

    [Fact]
    public async Task Scan_AnAlreadyRecordedBillIsReportedAsADuplicate()
    {
        var payload = QrBillPayload.Build();
        _ = await _harness.ScanHandler().Handle(new ScanQrBillCommand(payload, null, null), CancellationToken.None);

        var again = await _harness.ScanHandler().Handle(new ScanQrBillCommand(payload, null, null), CancellationToken.None);

        Assert.False(again.Created);
        Assert.True(again.Scan.Duplicate);
        Assert.Equal(_harness.Invoices.Items[0].Id, again.Scan.Id);
        _ = Assert.Single(_harness.Invoices.Added);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Scan_ABillThatBreaksTheStandardIsRefusedWithTheErrorList()
    {
        var exception = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            _harness.ScanHandler().Handle(new ScanQrBillCommand(QrBillPayload.Build(currency: "USD", trailer: "X"), null, null), CancellationToken.None));

        Assert.Equal(SwissQrBillParser.InvalidPayloadCode, exception.Code);
        Assert.Contains("invalid_currency", (IReadOnlyList<string>)exception.Parameters["errors"]!);
        Assert.Empty(_harness.Invoices.Added);
    }

    [Fact]
    public async Task Scan_TextThatIsNotAQrBillIsRefused() =>
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.ScanHandler().Handle(new ScanQrBillCommand("hello", null, null), CancellationToken.None));

    [Fact]
    public async Task Scan_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.ScanHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public void Validator_AcceptsAPayloadWithOptionalNumbers()
    {
        var validator = new ScanQrBillCommandValidator();

        Assert.True(validator.Validate(new ScanQrBillCommand("x", null, null)).IsValid);
        Assert.True(validator.Validate(new ScanQrBillCommand("x", 0m, 0.000001m)).IsValid);
    }

    [Fact]
    public void Validator_RequiresThePayloadAndBoundsTheNumbers()
    {
        var validator = new ScanQrBillCommandValidator();

        var result = validator.Validate(new ScanQrBillCommand(string.Empty, -1m, 0m));

        Assert.Equal(["exchange_rate", "qr_payload", "total_tax"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Scan_BooksTheBillInTheLedgerAndKeepsTheEntry()
    {
        var entry = Guid.NewGuid();
        _harness.Journal
            .Setup(j => j.PostAsync(It.IsAny<PassiveInvoice>(), It.Is<IReadOnlyList<PassiveInvoiceLine>>(l => l.Count == 0), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entry);

        _ = await _harness.ScanHandler().Handle(new ScanQrBillCommand(QrBillPayload.Build(), null, null), CancellationToken.None);

        Assert.Equal(entry, Assert.Single(_harness.Invoices.Added).GlJournalEntryId);
    }
}
