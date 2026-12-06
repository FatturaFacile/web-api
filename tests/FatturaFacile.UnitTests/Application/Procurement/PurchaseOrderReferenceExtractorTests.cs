// <copyright file="PurchaseOrderReferenceExtractorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderReferenceExtractorTests
{
    private const string FatturaPa = "<p:FatturaElettronica><FatturaElettronicaBody><DatiGenerali><DatiOrdineAcquisto><RiferimentoNumeroLinea>1</RiferimentoNumeroLinea><IdDocumento>PO-2026-001</IdDocumento></DatiOrdineAcquisto></DatiGenerali></FatturaElettronicaBody></p:FatturaElettronica>";

    [Fact]
    public void Extract_ReadsTheOrderOfAFatturaPaDocument()
    {
        var references = PurchaseOrderReferenceExtractor.Extract(Invoice(FatturaPa, null));

        Assert.Contains(references, r => string.Equals(r.Value, "PO-2026-001", StringComparison.Ordinal));
    }

    [Fact]
    public void Extract_OfAnInvoiceWithoutDocuments_IsEmpty() =>
        Assert.Empty(PurchaseOrderReferenceExtractor.Extract(Invoice(null, null)));

    [Fact]
    public void Haystacks_NormalizeTheXmlAndTheOcrText()
    {
        var haystacks = PurchaseOrderReferenceExtractor.Haystacks(Invoice(FatturaPa, "po 2026/001"));

        Assert.Equal(2, haystacks.Count);
        Assert.Contains("PO2026001", haystacks[0].Text, StringComparison.Ordinal);
        Assert.Equal("PO2026001", haystacks[1].Text);
    }

    [Fact]
    public void Haystacks_OfAnInvoiceWithoutDocuments_IsEmpty() =>
        Assert.Empty(PurchaseOrderReferenceExtractor.Haystacks(Invoice(null, null)));

    [Fact]
    public void Guards_RejectNulls()
    {
        _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderReferenceExtractor.Extract(null!));
        _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderReferenceExtractor.Haystacks(null!));
    }

    private static PassiveInvoice Invoice(string? xml, string? ocr)
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "INV-1", new DateOnly(2026, 12, 1));
        invoice.SetSource(null, null, xml, ocr);
        return invoice;
    }
}
