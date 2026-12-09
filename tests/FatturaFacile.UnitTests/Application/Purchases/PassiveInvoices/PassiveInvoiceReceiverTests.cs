// <copyright file="PassiveInvoiceReceiverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.PassiveInvoices;

public sealed class PassiveInvoiceReceiverTests
{
    private readonly PassiveInvoicesHarness _harness = new();

    [Fact]
    public async Task Receive_RegistersTheDocumentItsLinesItsWithholdingsAndTheTimelineEvent()
    {
        var lines = FatturaPaXml.Line(1, "Consulting", 1m, 100m, 100m, 22m, "<DataInizioPeriodo>2026-01-01</DataInizioPeriodo><DataFinePeriodo>2026-03-31</DataFinePeriodo>");
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-1", dueDate: "2026-07-10", extraGeneral: FatturaPaXml.Withholding(), lines: lines));

        var results = await _harness.Receiver.ReceiveAsync(xml, "invoice.xml", CancellationToken.None);

        var received = Assert.Single(results);
        Assert.False(received.Duplicate);
        var invoice = received.Invoice;
        Assert.Equal(_harness.TenantId, invoice.TenantId);
        Assert.Equal("F-1", invoice.InvoiceNumber);
        Assert.Equal(122m, invoice.TotalAmount);
        Assert.Equal(20m, invoice.WithholdingTaxAmount);
        Assert.Equal("invoice.xml", invoice.SdiFileName);
        Assert.Equal(xml, invoice.XmlPayload);
        Assert.Equal(new DateOnly(2026, 7, 10), invoice.DueDate);
        Assert.Equal(/*lang=json,strict*/ """[{"type":"RT01","amount":"20.00","rate":"20.00","reason":"A","taxable":"100.00"}]""", invoice.Withholdings);
        Assert.Equal(PassiveInvoiceReceiver.HashOf(invoice.SupplierId, FatturaPaReader.Parse(xml).Documents[0]), invoice.DocumentHash);

        var supplier = Assert.Single(_harness.Contacts.Added);
        Assert.Equal(ContactTypes.Supplier, supplier.Type);
        Assert.Equal("Fornitore SRL", supplier.CompanyName);
        Assert.Equal(FatturaPaXml.SupplierVat, supplier.VatNumber);
        Assert.Equal(supplier.Id, invoice.SupplierId);

        var line = Assert.Single(_harness.Lines.Added);
        Assert.Equal((invoice.Id, 1, "Consulting"), (line.PassiveInvoiceId, line.LineNumber, line.Description));
        Assert.Equal(new DateOnly(2026, 3, 31), line.CompetenceEndDate);
        var withholding = Assert.Single(_harness.Withholdings.Added);
        Assert.Equal((supplier.Id, "RT01", "A", 100m, 2026), (withholding.SupplierId, withholding.Type, withholding.Reason, withholding.TaxableAmount, withholding.WithheldYear));
        _harness.Events.Verify(e => e.RecordAsync(DocumentTypes.PassiveInvoice, invoice.Id, "received", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Receive_WithoutWithholdingsStoresNoJson()
    {
        var results = await _harness.Receiver.ReceiveAsync(FatturaPaXml.File(FatturaPaXml.Document()), null, CancellationToken.None);

        Assert.Null(results[0].Invoice.Withholdings);
        Assert.Empty(_harness.Withholdings.Added);
    }

    [Theory]
    [InlineData("12345678901")]
    [InlineData("IT12345678901")]
    public async Task Receive_ReusesTheSupplierWithTheSameVatNumber(string stored)
    {
        var supplier = _harness.AddSupplier("Known", vat: stored);

        var results = await _harness.Receiver.ReceiveAsync(FatturaPaXml.File(FatturaPaXml.Document()), null, CancellationToken.None);

        Assert.Equal(supplier.Id, results[0].Invoice.SupplierId);
        Assert.Empty(_harness.Contacts.Added);
    }

    [Fact]
    public async Task Receive_FindsTheSupplierByFiscalCodeWhenTheFileHasNoVatNumber()
    {
        var supplier = _harness.AddSupplier("Mario Rossi", fiscalCode: "RSSMRA80A01H501U");
        var xml = FatturaPaXml.File(FatturaPaXml.Document(), supplierVat: null, supplierFiscalCode: "RSSMRA80A01H501U");

        var results = await _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None);

        Assert.Equal(supplier.Id, results[0].Invoice.SupplierId);
    }

    [Fact]
    public async Task Receive_CreatesTheSupplierWithoutIdentifiersFromTheNameOnly()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document(), supplierVat: null, supplierFiscalCode: null);

        var results = await _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None);

        var supplier = Assert.Single(_harness.Contacts.Added);
        Assert.Equal("Fornitore SRL", supplier.CompanyName);
        Assert.Null(supplier.VatNumber);
        Assert.Equal(supplier.Id, results[0].Invoice.SupplierId);
    }

    [Fact]
    public async Task Receive_NamesTheNewSupplierByItsVatNumberWhenTheFileHasNoName()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document(), supplierName: string.Empty);

        _ = await _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None);

        Assert.Equal(FatturaPaXml.SupplierVat, Assert.Single(_harness.Contacts.Added).CompanyName);
    }

    [Fact]
    public async Task Receive_TruncatesAVeryLongSupplierName()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document(), supplierName: $"<Denominazione>{new string('A', 300)}</Denominazione>");

        _ = await _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None);

        Assert.Equal(Contact.CompanyNameMaxLength, Assert.Single(_harness.Contacts.Added).CompanyName!.Length);
    }

    [Theory]
    [InlineData(ContactTypes.Client)]
    [InlineData(ContactTypes.Customer)]
    public async Task Receive_TurnsACustomerIntoACustomerAndSupplier(string type)
    {
        var contact = _harness.AddSupplier("Both", type: type, vat: FatturaPaXml.SupplierVat);

        _ = await _harness.Receiver.ReceiveAsync(FatturaPaXml.File(FatturaPaXml.Document()), null, CancellationToken.None);

        Assert.Equal(ContactTypes.Both, contact.Type);
    }

    [Fact]
    public async Task Receive_KeepsTheTypeOfAnExistingSupplier()
    {
        var contact = _harness.AddSupplier("Known", type: ContactTypes.Both, vat: FatturaPaXml.SupplierVat);

        _ = await _harness.Receiver.ReceiveAsync(FatturaPaXml.File(FatturaPaXml.Document()), null, CancellationToken.None);

        Assert.Equal(ContactTypes.Both, contact.Type);
    }

    [Theory]
    [InlineData("01234567890", null)]
    [InlineData("IT01234567890", null)]
    [InlineData("99999999999", PassiveInvoicesHarness.TenantFiscalCode)]
    public async Task Receive_AcceptsAFileAddressedToTheCompany(string vat, string? fiscalCode)
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document(), recipientVat: vat, recipientFiscalCode: fiscalCode);

        var results = await _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None);

        Assert.Single(results);
    }

    [Theory]
    [InlineData("99999999999", null)]
    [InlineData(null, "OTHER")]
    [InlineData(null, null)]
    public async Task Receive_RefusesAFileAddressedToAnotherCompany(string? vat, string? fiscalCode)
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document(), recipientVat: vat, recipientFiscalCode: fiscalCode);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None));

        Assert.Equal(PassiveInvoiceReceiver.RecipientMismatchMessage, Assert.Single(exception.Errors["file"]));
        Assert.Empty(_harness.Invoices.Added);
    }

    [Fact]
    public async Task Receive_RefusesAnUnknownTenant()
    {
        _harness.Tenants.Items.Clear();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Receiver.ReceiveAsync(FatturaPaXml.File(FatturaPaXml.Document()), null, CancellationToken.None));
    }

    [Fact]
    public async Task Receive_RefusesARequestWithoutAnActiveTenant()
    {
        _harness.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Receiver.ReceiveAsync(FatturaPaXml.File(FatturaPaXml.Document()), null, CancellationToken.None));
    }

    [Fact]
    public async Task Receive_ReturnsTheStoredDocumentAsADuplicateTheSecondTime()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-1"));

        var first = await _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None);
        var second = await _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None);

        Assert.False(first[0].Duplicate);
        Assert.True(second[0].Duplicate);
        Assert.Same(first[0].Invoice, second[0].Invoice);
        _ = Assert.Single(_harness.Invoices.Added);
    }

    [Fact]
    public async Task Receive_FindsAPreviouslyDeletedDocumentThroughTheHashLookup()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-1"));
        var supplier = _harness.AddSupplier("Known", vat: FatturaPaXml.SupplierVat);
        var hash = PassiveInvoiceReceiver.HashOf(supplier.Id, FatturaPaReader.Parse(xml).Documents[0]);
        var deleted = _harness.AddInvoice(supplier.Id, "F-1", hash: hash);
        _harness.Invoices.Items.Remove(deleted);
        _harness.Hashes.Setup(h => h.FindAsync(hash, It.IsAny<CancellationToken>())).ReturnsAsync(deleted);

        var results = await _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None);

        Assert.True(results[0].Duplicate);
        Assert.Same(deleted, results[0].Invoice);
        Assert.Empty(_harness.Invoices.Added);
    }

    [Fact]
    public async Task Receive_RegistersOnceTheDocumentsRepeatedInTheSameFile()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-1") + FatturaPaXml.Document("F-1") + FatturaPaXml.Document("F-2"));

        var results = await _harness.Receiver.ReceiveAsync(xml, null, CancellationToken.None);

        Assert.Equal([false, true, false], results.Select(r => r.Duplicate));
        Assert.Equal(2, _harness.Invoices.Added.Count);
    }

    [Fact]
    public async Task Receive_StoresACreditNoteAsASupplierCreditNote()
    {
        var results = await _harness.Receiver.ReceiveAsync(FatturaPaXml.File(FatturaPaXml.Document("NC-1", type: "TD04")), null, CancellationToken.None);

        Assert.True(results[0].Invoice.IsCreditNote);
    }

    [Fact]
    public async Task Receive_AppliesTheCostRulesOfTheSupplier()
    {
        var supplier = _harness.AddSupplier("Known", vat: FatturaPaXml.SupplierVat);
        var keywordAccount = Guid.NewGuid();
        var genericAccount = Guid.NewGuid();
        _harness.CostRules.Items.Add(new SupplierCostRule(supplier.Id, "consult", keywordAccount));
        _harness.CostRules.Items.Add(new SupplierCostRule(supplier.Id, null, genericAccount));
        var lines = FatturaPaXml.Line(1, "Consulting", 1m, 60m, 60m, 22m) + FatturaPaXml.Line(2, "Travel", 1m, 40m, 40m, 22m);

        var results = await _harness.Receiver.ReceiveAsync(FatturaPaXml.File(FatturaPaXml.Document(lines: lines)), null, CancellationToken.None);

        Assert.Equal(genericAccount, results[0].Invoice.CostAccountId);
        Assert.Equal(PassiveInvoiceStatuses.CostSourceRule, results[0].Invoice.CostAccountSource);
        Assert.Equal([keywordAccount, genericAccount], _harness.Lines.Added.OrderBy(l => l.LineNumber).Select(l => l.CostAccountId!.Value));
    }

    [Fact]
    public void HashOf_IsStableAndDependsOnTheSupplierAndTheDocument()
    {
        var supplier = Guid.NewGuid();
        var document = FatturaPaReader.Parse(FatturaPaXml.File(FatturaPaXml.Document("F-1"))).Documents[0];

        var hash = PassiveInvoiceReceiver.HashOf(supplier, document);

        Assert.Equal(hash, PassiveInvoiceReceiver.HashOf(supplier, document));
        Assert.Equal(64, hash.Length);
        Assert.NotEqual(hash, PassiveInvoiceReceiver.HashOf(Guid.NewGuid(), document));
        Assert.NotEqual(hash, PassiveInvoiceReceiver.HashOf(supplier, document with { Total = 1m }));
    }

    [Fact]
    public void Sha256_ReturnsTheLowerCaseHexadecimalDigest() =>
        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", PassiveInvoiceReceiver.Sha256("abc"));

    [Fact]
    public async Task NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => PassiveInvoiceReceiver.Sha256(null!));
        Assert.Throws<ArgumentNullException>(() => PassiveInvoiceReceiver.HashOf(Guid.Empty, null!));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Receiver.ReceiveAsync(null!, null, CancellationToken.None));
    }

    [Fact]
    public async Task Receive_AFileThatIsNotFatturaPaFails()
    {
        var exception = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Receiver.ReceiveAsync("<Other/>", null, CancellationToken.None));

        Assert.Equal(FatturaPaReader.InvalidFileCode, exception.Code);
    }

    [Fact]
    public async Task Receive_BooksTheDocumentInTheLedgerAndKeepsTheEntry()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-7"));
        var entry = Guid.NewGuid();
        _harness.Journal
            .Setup(j => j.PostAsync(It.IsAny<PassiveInvoice>(), It.IsAny<IReadOnlyList<PassiveInvoiceLine>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entry);

        var results = await _harness.Receiver.ReceiveAsync(xml, "invoice.xml", CancellationToken.None);

        Assert.Equal(entry, Assert.Single(results).Invoice.GlJournalEntryId);
        _harness.Journal.Verify(j => j.PostAsync(It.IsAny<PassiveInvoice>(), It.Is<IReadOnlyList<PassiveInvoiceLine>>(l => l.Count == 1), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Receive_ADocumentThatBooksNothingStaysWithoutAnEntry()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-8"));

        var results = await _harness.Receiver.ReceiveAsync(xml, "invoice.xml", CancellationToken.None);

        Assert.Null(Assert.Single(results).Invoice.GlJournalEntryId);
    }
}
