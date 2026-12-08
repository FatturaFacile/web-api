// <copyright file="SwissEbillPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissEbill;

/// <summary>
/// Preflight, payment slip, XML building and schema validation of the eBill payload.
/// </summary>
public sealed class SwissEbillPayloadTests
{
    [Fact]
    public async Task Build_ProducesASchemaValidDocument()
    {
        var flow = new SwissEbillFlow();
        var data = await flow.Loader.LoadAsync(flow.Invoice.Id, default);

        var payload = await flow.Builder.BuildAsync(data, flow.Setting, "ref-1", default);

        Assert.Empty(EbillPayloadValidator.Violations(payload.Xml));
        XNamespace ns = EbillPayloadValidator.NamespaceUri;
        var root = XDocument.Parse(payload.Xml).Root!;
        Assert.Equal("ref-1", root.Element(ns + "Header")!.Element(ns + "TransmissionId")!.Value);
        Assert.Equal("B2B", root.Element(ns + "Header")!.Element(ns + "Channel")!.Value);
        Assert.Equal("Widget <&>", root.Descendants(ns + "Description").Single().Value);
        Assert.Equal("108.10", root.Descendants(ns + "Gross").Single().Value);
        Assert.Equal((SwissEbillFlow.BillerId, SwissEbillFlow.Recipient, null), (payload.BillerId, payload.RecipientId, payload.PdfSha256));
        Assert.Equal(64, payload.XmlSha256.Length);
    }

    [Fact]
    public async Task Build_EmbedsTheCourtesyPdfWhenOneIsRendered()
    {
        var flow = new SwissEbillFlow();
        var content = Encoding.ASCII.GetBytes("%PDF-1.7");
        _ = flow.Pdfs.Setup(p => p.RenderAsync(It.IsAny<EbillInvoiceData>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EbillCourtesyPdf(content, "invoice.pdf"));
        flow.Setting.SetDelivery(enabled: true, autoSend: false, attachCourtesyPdf: true, flow.Setting.DefaultEbinterfaceVersion);
        var data = await flow.Loader.LoadAsync(flow.Invoice.Id, default);

        var payload = await flow.Builder.BuildAsync(data, flow.Setting, "ref-1", default);

        Assert.Equal(content.Length, payload.PdfSizeBytes);
        Assert.Contains("EmbeddedDocument", payload.Xml, StringComparison.Ordinal);
        Assert.Contains(payload.PdfSha256!, payload.Xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Build_RefusesAnOversizedPayload()
    {
        var flow = new SwissEbillFlow();
        flow.Eb.Options.MaxPayloadBytes = 10;
        var data = await flow.Loader.LoadAsync(flow.Invoice.Id, default);

        var error = await Assert.ThrowsAsync<EbillPayloadInvalidException>(() => flow.Builder.BuildAsync(data, flow.Setting, "ref-1", default));

        Assert.Equal("payload_too_large", Assert.Single(error.Violations).Code);
    }

    [Fact]
    public async Task Preflight_ReportsEveryMissingFact()
    {
        var flow = new SwissEbillFlow();
        var invoice = new Invoice(Guid.CreateVersion7(), "X", InvoiceTypes.Standard, new DateOnly(2026, 1, 1), "USD");
        var data = new EbillInvoiceData(invoice, [], Tenant: null, Contact: null, Address: null);

        var codes = EbillPreflight.Violations(data, setting: null).Select(v => v.Code).ToList();
        var error = await Assert.ThrowsAsync<EbillPayloadInvalidException>(async () => await flow.Builder.BuildAsync(data, flow.Setting, "r", default));

        Assert.Equal(
            ["ebill_disabled", "invoice_not_issued", "currency_unsupported", "due_date_missing", "lines_missing", "biller_uid_missing", "biller_iban_missing", "recipient_missing"],
            codes);
        Assert.NotEmpty(error.Violations);
    }

    [Fact]
    public void Preflight_ChecksTheRecipientTheRatesAndTheSetting()
    {
        var flow = new SwissEbillFlow();
        var tenant = new Tenant("T", "T AG", "CH", "CHF");
        tenant.SetFiscalIdentifiers(fiscalCode: null, vatNumber: null, "nonsense");
        tenant.ChangeIban("CH9300762011623852957");
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.RecordEbillDirectory(recipientId: null, "not_enrolled", "b2b_enterprise", flow.Eb.Now);
        flow.Setting.SetIssuer(issuerName: null, "123");
        var data = new EbillInvoiceData(flow.Invoice, [new InvoiceItem(flow.Invoice.Id, "A", 1m, 1m, 22m)], tenant, contact, Address: null);

        var codes = EbillPreflight.Violations(data, flow.Setting).Select(v => v.Code).ToList();
        flow.Setting.SetIssuer(issuerName: null, billerId: null);
        var missing = EbillPreflight.Violations(data, flow.Setting).Select(v => v.Code).ToList();

        Assert.Equal(
            ["biller_id_invalid", "vat_rate_unsupported", "biller_uid_invalid", "qr_bill_invalid", "recipient_ebill_id_missing", "recipient_not_enrolled", "recipient_uid_missing", "recipient_name_missing", "recipient_address_missing"],
            codes);
        Assert.Contains("biller_id_missing", missing);
    }

    [Theory]
    [InlineData("QRR", "CH4431999123000889012", null, "QRR")]
    [InlineData("SCOR", "CH4431999123000889012", "CH9300762011623852957", "SCOR")]
    [InlineData("NON", null, "CH9300762011623852957", "NON")]
    public void PaymentSlip_FollowsTheAccountsOfTheTenant(string preferred, string? qrIban, string? iban, string expected)
    {
        var flow = new SwissEbillFlow();
        flow.Tenant.ChangeQrIban(qrIban);
        flow.Tenant.ChangeIban(iban);
        flow.Tenant.ChangeQrrPrefix("12");
        flow.Tenant.ChangeDefaultReferenceType(preferred);

        var slip = EbillPaymentSlipResolver.Resolve(flow.Tenant, flow.Invoice)!;

        Assert.Equal(expected, slip.ReferenceType);
        Assert.Equal(("Bahnhofstrasse 1", "8001", "Zurich", "CH"), (slip.Street, slip.PostalCode, slip.City, slip.Country));
    }

    [Fact]
    public void PaymentSlip_ReadsCombinedAddressLinesAndRefusesAForeignAccount()
    {
        var flow = new SwissEbillFlow();
        var tenant = new Tenant("T", "T AG", "CH", "CHF");
        tenant.ChangeIban("CH9300762011623852957");
        var without = EbillPaymentSlipResolver.Resolve(tenant, flow.Invoice);
        var lines = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, System.Text.Json.JsonElement>>(
            """{"address_line_1":"Seestrasse 3","address_line_2":"8002 Zurich"}""")!;
        _ = tenant.UpdatePreferences("company", lines);
        var combined = EbillPaymentSlipResolver.Resolve(tenant, flow.Invoice)!;
        tenant.ChangeIban("DE89370400440532013000");
        var foreign = EbillPaymentSlipResolver.Resolve(tenant, flow.Invoice);

        Assert.Null(without);
        Assert.Equal(("Seestrasse 3", "8002", "Zurich"), (combined.Street, combined.PostalCode, combined.City));
        Assert.Null(foreign);
    }

    [Theory]
    [InlineData("<broken")]
    [InlineData("<a/>")]
    public void Validator_ReportsABrokenDocument(string xml) =>
        Assert.NotEmpty(EbillPayloadValidator.Violations(xml));

    [Fact]
    public async Task PdfStub_RendersNothing()
    {
        var flow = new SwissEbillFlow();
        var data = await flow.Loader.LoadAsync(flow.Invoice.Id, default);

        Assert.Null(await new UnavailableEbillCourtesyPdfRenderer().RenderAsync(data, default));
    }
}
