// <copyright file="ReceiveAndImportHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.PassiveInvoices;

public sealed class ReceiveAndImportHandlersTests
{
    private readonly PassiveInvoicesHarness _harness = new();

    [Fact]
    public async Task Receive_ReturnsOneEntryPerDocumentAndSavesOnce()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-1") + FatturaPaXml.Document("F-2"));

        var result = await _harness.ReceiveHandler().Handle(new ReceivePassiveInvoiceCommand("file.xml", xml), CancellationToken.None);

        Assert.Equal(["F-1", "F-2"], result.Select(r => r.Invoice.InvoiceNumber));
        Assert.All(result, r => Assert.False(r.Duplicate));
        Assert.All(result, r => Assert.Equal("Fornitore SRL", r.Invoice.SupplierName));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Receive_FlagsTheDocumentsAlreadyReceived()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-1"));
        _ = await _harness.ReceiveHandler().Handle(new ReceivePassiveInvoiceCommand("file.xml", xml), CancellationToken.None);

        var again = await _harness.ReceiveHandler().Handle(new ReceivePassiveInvoiceCommand("file.xml", xml), CancellationToken.None);

        Assert.True(Assert.Single(again).Duplicate);
    }

    [Fact]
    public async Task Receive_AFileForAnotherCompanyIsRefused()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document(), recipientVat: "99999999999");

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.ReceiveHandler().Handle(new ReceivePassiveInvoiceCommand("file.xml", xml), CancellationToken.None));
    }

    [Fact]
    public async Task Receive_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.ReceiveHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Import_SummarizesTheFirstDocumentAndTheCount()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-1", total: 122m) + FatturaPaXml.Document("F-2"));

        var result = await _harness.ImportHandler().Handle(new ImportSdiPassiveInvoiceCommand("file.xml", xml), CancellationToken.None);

        Assert.True(result.Created);
        Assert.Equal(("F-1", 122m, "Fornitore SRL", false, 2), (result.Summary.InvoiceNumber, result.Summary.TotalAmount, result.Summary.Supplier, result.Summary.Duplicate, result.Summary.Documents));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Import_ADocumentAlreadyReceivedIsNotCreatedAgain()
    {
        var xml = FatturaPaXml.File(FatturaPaXml.Document("F-1"));
        _ = await _harness.ImportHandler().Handle(new ImportSdiPassiveInvoiceCommand("file.xml", xml), CancellationToken.None);

        var again = await _harness.ImportHandler().Handle(new ImportSdiPassiveInvoiceCommand("file.xml", xml), CancellationToken.None);

        Assert.False(again.Created);
        Assert.True(again.Summary.Duplicate);
    }

    [Fact]
    public async Task Import_ADocumentOfAnUnknownSupplierLeavesTheNameEmpty()
    {
        var orphan = _harness.AddInvoice(Guid.NewGuid(), "F-1");
        _harness.Hashes.Setup(h => h.FindAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(orphan);

        var result = await _harness.ImportHandler().Handle(new ImportSdiPassiveInvoiceCommand("file.xml", FatturaPaXml.File(FatturaPaXml.Document("F-1"))), CancellationToken.None);

        Assert.Null(result.Summary.Supplier);
        Assert.False(result.Created);
    }

    [Fact]
    public async Task Import_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.ImportHandler().Handle(null!, CancellationToken.None));
}
