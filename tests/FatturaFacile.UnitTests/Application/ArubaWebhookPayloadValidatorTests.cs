// <copyright file="ArubaWebhookPayloadValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the fields of each endpoint of the Aruba webhook.</summary>
public sealed class ArubaWebhookPayloadValidatorTests
{
    private readonly ArubaWebhookPayloadValidator _validator = new();

    /// <summary>A complete call of each endpoint is valid.</summary>
    [Fact]
    public void CompleteCalls_AreValid()
    {
        var invoice = Account();
        invoice["sdiIdentification"] = "S1";
        invoice["sdiInvoiceFileName"] = "a.xml";
        invoice["invoiceXmlBase64"] = "PGEvPg==";
        invoice["sdiMetadataFileName"] = "m.xml";
        invoice["metadataXmlBase64"] = "PG0vPg==";
        var notification = Account();
        notification["inOut"] = "in";
        notification["notifyType"] = "RC";
        notification["sdiIdentification"] = "S1";
        notification["notifyFileName"] = "n.xml";
        notification["notifyXmlBase64"] = "PG4vPg==";
        notification["notificationDate"] = "2026-03-01T10:00:00+01:00";
        var sent = Account();
        sent["invoiceFileName"] = "a.xml";
        sent["sdiIdentification"] = null;
        sent["status"] = "Inviata";
        var failed = Account();
        failed["invoiceFileName"] = "a.xml";
        failed["sdiIdentification"] = "S1";
        failed["status"] = "Errore Elaborazione";
        failed["errorDescription"] = "Broken";
        failed["updateDate"] = "2026-03-01";
        var usage = new Dictionary<string, string?>(StringComparer.Ordinal) { ["username"] = "u", ["maxSpaceKB"] = "1000.5", ["usedSpaceKB"] = "0" };

        Assert.True(_validator.Validate(new ArubaWebhookPayload(ArubaWebhookEndpoints.CreateInvoice, invoice)).IsValid);
        Assert.True(_validator.Validate(new ArubaWebhookPayload(ArubaWebhookEndpoints.CreateNotification, notification)).IsValid);
        Assert.True(_validator.Validate(new ArubaWebhookPayload(ArubaWebhookEndpoints.UpdateInvoiceStatus, sent)).IsValid);
        Assert.True(_validator.Validate(new ArubaWebhookPayload(ArubaWebhookEndpoints.UpdateInvoiceStatus, failed)).IsValid);
        Assert.True(_validator.Validate(new ArubaWebhookPayload(ArubaWebhookEndpoints.UpdateUsage, usage)).IsValid);
    }

    /// <summary>Every rule that is broken is reported under the name of the field of the call.</summary>
    [Fact]
    public void BrokenCalls_ReportTheFields()
    {
        var empty = new Dictionary<string, string?>(StringComparer.Ordinal);
        var tooLong = Account();
        tooLong["countryCode"] = "ITA";
        tooLong["vatCode"] = new string('1', 31);
        tooLong["fiscalCode"] = new string('A', 31);
        tooLong["inOut"] = "up";
        tooLong["notifyType"] = new string('N', 21);

        var invoice = Fields(ArubaWebhookEndpoints.CreateInvoice, empty);
        var notification = Fields(ArubaWebhookEndpoints.CreateNotification, tooLong);
        var status = Fields(ArubaWebhookEndpoints.UpdateInvoiceStatus, empty);
        var usage = Fields(ArubaWebhookEndpoints.UpdateUsage, new Dictionary<string, string?>(StringComparer.Ordinal) { ["maxSpaceKB"] = "9999999999999", ["usedSpaceKB"] = "x" });

        Assert.Contains("username", invoice);
        Assert.Contains("sdiInvoiceFileName", invoice);
        Assert.Contains("invoiceXmlBase64", invoice);
        Assert.Contains("countryCode", notification);
        Assert.Contains("vatCode", notification);
        Assert.Contains("fiscalCode", notification);
        Assert.Contains("inOut", notification);
        Assert.Contains("notifyType", notification);
        Assert.Contains("status", status);
        Assert.Contains("sdiIdentification", status);
        Assert.Contains("maxSpaceKB", usage);
        Assert.Contains("usedSpaceKB", usage);
    }

    private static Dictionary<string, string?> Account() => new(StringComparer.Ordinal)
    {
        ["username"] = "u",
        ["countryCode"] = "IT",
        ["vatCode"] = "01234567890",
        ["fiscalCode"] = "RSSMRA80A01H501U",
    };

    private List<string> Fields(string endpoint, Dictionary<string, string?> values) =>
        [.. _validator.Validate(new ArubaWebhookPayload(endpoint, values)).Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
}
