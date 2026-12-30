// <copyright file="OaiDocumentRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.UnitTests.OpenApiInvoice;

#pragma warning disable JSON002 // The request bodies are JSON literals on purpose.

/// <summary>Rules of the receipts and invoices: validation, payloads, mirrors and the XML reader.</summary>
public sealed class OaiDocumentRulesTests
{
    /// <summary>Receipts and e-receipts have their own rules.</summary>
    /// <param name="kind">The URL segment.</param>
    /// <param name="json">The body.</param>
    /// <param name="failures">The failing paths.</param>
    [Theory]
    [InlineData("receipt", """{"fiscal_id":"F","cash_payment_amount":1,"items":[{"quantity":1,"description":"d","unit_price":-2,"vat_rate_code":"N1"}]}""", "")]
    [InlineData("receipt", "{}", "cash_payment_amount,fiscal_id,items")]
    [InlineData(
        "receipt",
        """{"fiscal_id":"F","cash_payment_amount":-1,"lottery_code":"x","tags":[1],"items":[{"quantity":0,"unit_price":"a","vat_rate_code":"99"}]}""",
        "cash_payment_amount,items.0.description,items.0.quantity,items.0.unit_price,items.0.vat_rate_code,lottery_code,tags")]
    [InlineData("e-receipt", """{"fiscal_id":"F","items":[{"quantity":"1.5","description":"d","unit_price":"2.50"}]}""", "")]
    [InlineData(
        "e-receipt",
        """{"fiscal_id":"F","type":"void","discount":"1.234","invoice_issuing":"yes","items":[{"quantity":"1.2345","description":"d","unit_price":-1}]}""",
        "discount,invoice_issuing,items.0.quantity,items.0.unit_price,type")]
    public void Receipt_Validation(string kind, string json, string failures)
    {
        var result = new CreateOaiReceiptCommandValidator().Validate(new CreateOaiReceiptCommand(kind, Parse(json)));

        AssertFailures(failures, result.Errors.Select(e => e.PropertyName));
    }

    /// <summary>A return names positive quantities.</summary>
    /// <param name="kind">The URL segment.</param>
    /// <param name="json">The body.</param>
    /// <param name="failures">The failing paths.</param>
    [Theory]
    [InlineData("receipt", """{"items":[{"id":"a","quantity":1}]}""", "")]
    [InlineData("e-receipt", """{"items":[{"id":"a","quantity":0}]}""", "items.0.id,items.0.quantity")]
    [InlineData("receipt", """{"items":[]}""", "items")]
    public void Return_Validation(string kind, string json, string failures)
    {
        var command = new ReturnOaiReceiptItemsCommand(kind, Guid.NewGuid(), Parse(json));

        var result = new ReturnOaiReceiptItemsCommandValidator().Validate(command);

        AssertFailures(failures, result.Errors.Select(e => e.PropertyName));
    }

    /// <summary>A return sends texts for a receipt and numbers for an e-receipt, with the origin of the latter.</summary>
    [Fact]
    public void Return_Payload_DependsOnTheKind()
    {
        var body = Parse("""{"items":[{"id":"5","quantity":"2"}],"store_id":"s","cr_id":""}""");

        var receipt = OaiPayloadFields.ForReturn(OaiReceiptKinds.Receipt, body);
        var electronic = OaiPayloadFields.ForReturn(OaiReceiptKinds.EReceipt, body);

        Assert.Equal("""{"items":[{"id":"5","quantity":2}]}""", receipt.ToJsonString());
        Assert.Equal("""{"items":[{"id":5,"quantity":"2"}],"store_id":"s"}""", electronic.ToJsonString());
    }

    /// <summary>A short answer does not drop stored members of a receipt.</summary>
    [Fact]
    public void Receipt_Apply_KeepsKnownMembers()
    {
        var row = new OaiReceipt();
        var at = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);

        OaiReceipts.Apply(row, Parse("""{"id":"r","total_amount":"3.456","document_date":"2026-03-01T10:00:00+01:00","items":[{}],"is_voidable":true,"extra":1}"""), at);
        OaiReceipts.Apply(row, Parse("""{"id":"r","status":"ready"}"""), at);

        Assert.Equal(3.46m, row.TotalAmount);
        Assert.Equal(new DateTime(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc), row.DocumentDate);
        Assert.True(row.IsVoidable);
        Assert.Equal("ready", row.Status);
        Assert.Contains("\"extra\":1", row.PayloadJson, StringComparison.Ordinal);
        Assert.Equal("[{}]", row.ItemsJson);
    }

    /// <summary>An answer never blanks what an invoice knows, and a simulation stays one.</summary>
    [Fact]
    public void Invoice_Apply_KeepsKnownMembers()
    {
        var row = new OaiInvoice { State = OaiInvoiceStates.Queued, Simulated = true, DocumentNumber = "A" };
        var at = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);

        OaiInvoices.Apply(row, Parse("""{"state":"unknown","amount_including_tax":5,"details":{"invoice_date":"2026-02-03","external_status":"OK"}}"""), at);

        Assert.Equal(OaiInvoiceStates.Queued, row.State);
        Assert.Equal("A", row.DocumentNumber);
        Assert.Equal(5m, row.TotalAmountIncludingTax);
        Assert.Equal(new DateOnly(2026, 2, 3), row.IssueDate);
        Assert.Equal("OK", row.ExternalStatus);
        Assert.True(row.Simulated);
    }

    /// <summary>Only well formed FatturaPA documents without declarations are read.</summary>
    /// <param name="xml">The text.</param>
    /// <param name="code">The refusal.</param>
    [Theory]
    [InlineData("<!DOCTYPE a><a/>", "xml_forbidden_doctype")]
    [InlineData("<a>", "xml_not_well_formed")]
    [InlineData("<a/>", "xml_not_fattura")]
    public void FatturaXml_IsRefused(string xml, string code)
    {
        var refusal = Assert.Throws<OaiException>(() => OaiFatturaXml.Inspect(xml));

        Assert.Equal(code, refusal.Code);
    }

    /// <summary>A transmission needs both signature credentials, without control characters.</summary>
    [Fact]
    public void ItalianSend_Validation()
    {
        var validator = new SendOaiItalianInvoiceCommandValidator();

        var alone = validator.Validate(new SendOaiItalianInvoiceCommand("<a/>", null, null, "u", null));
        var broken = validator.Validate(new SendOaiItalianInvoiceCommand("<a/>", null, null, "u\r\nX", "p"));

        AssertFailures("SignaturePassword", alone.Errors.Select(e => e.PropertyName));
        AssertFailures("SignatureUser", broken.Errors.Select(e => e.PropertyName));
    }

    /// <summary>A foreign invoice needs its parties and lines; the worldwide endpoint needs their countries.</summary>
    /// <param name="country">The country.</param>
    /// <param name="json">The body.</param>
    /// <param name="failures">The failing paths.</param>
    [Theory]
    [InlineData("FR", "{}", "document_number,invoice_lines,issue_date,recipient,sender,total_amount_including_tax")]
    [InlineData(
        "WW",
        """{"document_number":"1","issue_date":"2026-01-01","type":"384","total_amount_including_tax":1,"sender":{"name":"a"},"recipient":{"name":"b","country":"IT"},"invoice_lines":[{}],"invoice_period":{}}""",
        "invoice_period.end_date,invoice_period.start_date,sender.country,type")]
    public void ForeignSend_Validation(string country, string json, string failures)
    {
        var command = new SendOaiForeignInvoiceCommand(country, Parse(json));

        var result = new SendOaiForeignInvoiceCommandValidator().Validate(command);

        AssertFailures(failures, result.Errors.Select(e => e.PropertyName));
    }

    private static JsonObject Parse(string json) => JsonNode.Parse(json)!.AsObject();

    private static void AssertFailures(string expected, IEnumerable<string> actual) => Assert.Equal(
        expected.Split(',', StringSplitOptions.RemoveEmptyEntries).Order(StringComparer.Ordinal),
        actual.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
}
