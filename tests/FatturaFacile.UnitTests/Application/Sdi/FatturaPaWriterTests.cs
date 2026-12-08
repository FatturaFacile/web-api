// <copyright file="FatturaPaWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sdi.Invoices;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Sdi;

public sealed class FatturaPaWriterTests
{
    [Fact]
    public void Build_WritesAFileThatHonoursTheSchema()
    {
        var source = Source();

        var xml = FatturaPaWriter.Build(source, "00001");

        Assert.Empty(FatturaPaSchemaValidator.Errors(xml));
        Assert.Contains("<ProgressivoInvio>00001</ProgressivoInvio>", xml, StringComparison.Ordinal);
        Assert.Contains("<TipoDocumento>TD01</TipoDocumento>", xml, StringComparison.Ordinal);
        Assert.Contains("<FormatoTrasmissione>FPR12</FormatoTrasmissione>", xml, StringComparison.Ordinal);
        Assert.Contains("<CodiceDestinatario>ABC1234</CodiceDestinatario>", xml, StringComparison.Ordinal);
        Assert.Empty(SdiMasterDataRules.Errors(source));
    }

    [Fact]
    public void DocumentType_FollowsTheKindOfInvoice()
    {
        var deposit = Source();
        deposit.Invoice.MarkDeposit();
        var note = Source(type: InvoiceTypes.CreditNote);
        var administration = Source(sdiCode: "UFABCD");

        Assert.Equal("TD02", deposit.DocumentType);
        Assert.Equal("TD04", note.DocumentType);
        Assert.Equal("FPA12", administration.TransmissionFormat);
    }

    [Fact]
    public void NatureOf_DependsOnTheRateAndTheInvoice()
    {
        var plain = Source();
        var reverse = Source();
        reverse.Invoice.SetFiscalFlags("IT", false, true);
        var declared = Source();
        declared.Invoice.LinkDeclaration(Guid.CreateVersion7());

        Assert.Null(plain.NatureOf(22m));
        Assert.Null(plain.NatureOf(0m));
        Assert.Equal("N6.9", reverse.NatureOf(0m));
        Assert.Equal("N3.5", declared.NatureOf(0m));
    }

    [Fact]
    public void MasterDataRules_NameEveryMissingDatum()
    {
        var tenant = new Tenant("Acme", "Acme SA");
        var contact = new Contact(ContactTypes.Customer, "IT");
        var invoice = new Invoice(contact.Id, "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "EUR");
        var item = new InvoiceItem(invoice.Id, "Exempt", 1m, 10m, 0m);
        var source = new FatturaPaSource(invoice, tenant, contact) { Items = [item] };

        var errors = SdiMasterDataRules.Errors(source);

        Assert.Equal(7, errors.Count);
        Assert.Throws<FatturaFacile.Application.Exceptions.RequestValidationException>(() => SdiMasterDataRules.EnsureComplete(source));
    }

    [Fact]
    public void CertifiedMailRules_RefuseAdministrationsSdiMailboxesAndAPendingAddress()
    {
        var source = Source(sdiCode: "UFABCD");
        source.Contact.SetInvoicing("UFABCD", "sdi01@pec.fatturapa.it", null);
        source.Tenant.RecordSdiPecState(null, DateTime.UtcNow);

        Assert.Equal(3, SdiMasterDataRules.CertifiedMailErrors(source).Count);
        Assert.Empty(SdiMasterDataRules.CertifiedMailErrors(Source()));
    }

    private static FatturaPaSource Source(string type = InvoiceTypes.Standard, string sdiCode = "ABC1234")
    {
        var tenant = new Tenant("Acme", "Acme Srl");
        tenant.SetFiscalIdentifiers("RSSMRA80A01H501U", "IT12345678903", null);
        tenant.MergeSettings(new Dictionary<string, JsonElement>(StringComparer.Ordinal)
        {
            ["street"] = JsonSerializer.SerializeToElement("Via Roma 1"),
            ["postal_code"] = JsonSerializer.SerializeToElement("00100"),
            ["city"] = JsonSerializer.SerializeToElement("Roma"),
        });
        var contact = new Contact(ContactTypes.Customer, "IT");
        contact.SetLegalProfile(LegalTypes.Company, "Cliente Srl", null, null);
        contact.SetFiscalIdentifiers("IT12345678903", null, null, null);
        contact.SetInvoicing(sdiCode, null, null);
        var address = new ContactAddress(contact.Id, "Via Milano 2", "20100", "Milano", "IT");
        var invoice = new Invoice(contact.Id, "INV-1", type, new DateOnly(2026, 3, 1), "EUR");
        invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
        var item = new InvoiceItem(invoice.Id, "Widget", 2m, 50m, 22m);
        item.SetPosition(1);
        item.SetAmounts(0m, 100m);
        return new FatturaPaSource(invoice, tenant, contact) { Address = address, Items = [item] };
    }
}
