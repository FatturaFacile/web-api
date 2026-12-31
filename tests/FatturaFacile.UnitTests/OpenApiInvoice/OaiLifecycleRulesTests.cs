// <copyright file="OaiLifecycleRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.UnitTests.OpenApiInvoice;

#pragma warning disable JSON002 // The bodies are JSON literals on purpose.

/// <summary>Rules of the retry, the callbacks, the responses and the stored attachments.</summary>
public sealed class OaiLifecycleRulesTests
{
    /// <summary>Only a refusal tells that the document is not at the service.</summary>
    /// <param name="code">The error code.</param>
    /// <param name="refused">Whether it was refused.</param>
    [Theory]
    [InlineData("gateway_rejected", true)]
    [InlineData("token_missing", true)]
    [InlineData("gateway_rate_limited", true)]
    [InlineData("gateway_unreachable", false)]
    [InlineData("gateway_unavailable", false)]
    [InlineData("gateway_conflict", false)]
    [InlineData("transmission_interrupted", false)]
    [InlineData(null, false)]
    public void Delivery(string? code, bool refused) => Assert.Equal(refused, OaiDeliveryRules.WasRefused(code));

    /// <summary>A failed callback waits longer after every attempt and is given up at last.</summary>
    /// <param name="attempts">The attempts.</param>
    /// <param name="seconds">The age of the last one.</param>
    /// <param name="due">Whether it is due.</param>
    [Theory]
    [InlineData(1, 29, false)]
    [InlineData(1, 30, true)]
    [InlineData(2, 60, false)]
    [InlineData(4, 1800, true)]
    [InlineData(5, 100_000, false)]
    public void CallbackRetries(int attempts, int seconds, bool due)
    {
        var now = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);

        Assert.Equal(due, OaiCallbackRetries.IsDue(attempts, now.AddSeconds(-seconds), now));
    }

    /// <summary>The country of a callback comes from the echo or the details; signed addresses stay whole.</summary>
    [Fact]
    public void Delivery_CountryAndAddresses()
    {
        var address = "https://files.openapi.com/" + new string('a', 600);
        var french = OaiWebhookDelivery.Parse(JsonNode.Parse("""{"custom":{"country":"BE"},"data":{"id":"1","state":"NEW"}}""")!.AsObject(), null);
        var italian = OaiWebhookDelivery.Parse(JsonNode.Parse("""{"data":{"id":"1","details":{"sdi_status":"RC"}}}""")!.AsObject(), null);
        var signed = OaiWebhookDelivery.Parse(new JsonObject { ["downloadUrl"] = address }, null);

        Assert.Equal("BE", french.Country);
        Assert.Equal("IT", italian.Country);
        Assert.Null(signed.Country);
        Assert.Contains(address, signed.StoredPayload(), StringComparison.Ordinal);
    }

    /// <summary>A response keeps its filled members only and accepts the documented values.</summary>
    [Fact]
    public void Response_Validation()
    {
        var body = JsonNode.Parse("""{"status":"accepted","reason_code":null,"reason":"","extra":1}""")!.AsObject();
        var validator = new RespondOaiInvoiceCommandValidator();

        Assert.Equal(["status"], OaiPayloadFields.ForInvoiceResponse(body).Select(p => p.Key));
        Assert.True(validator.Validate(new RespondOaiInvoiceCommand(Guid.NewGuid(), body)).IsValid);
        Assert.False(validator.Validate(new RespondOaiInvoiceCommand(Guid.NewGuid(), [])).IsValid);
    }

    /// <summary>The imported XML is never kept in the call log, and file names are made safe.</summary>
    [Fact]
    public void RedactionAndFileNames()
    {
        var redacted = OaiRedactor.Redact(JsonNode.Parse("""{"invoice":"<x/>","details":{"sdi_id":"1"}}"""))!;

        Assert.Equal(OaiRedactor.Hidden, redacted["invoice"]!.GetValue<string>());
        Assert.Equal("1", redacted["details"]!["sdi_id"]!.GetValue<string>());
        Assert.Equal("a_b_1", OaiText.FileSlug("../A b/1.."));
    }

    /// <summary>A new answer keeps the files already fetched.</summary>
    [Fact]
    public void Apply_KeepsStoredAttachments()
    {
        var row = new OaiInvoice { AttachmentsJson = """[{"fileName":"a.pdf","fileSize":3,"stored_path":"p"}]""" };

        OaiInvoices.Apply(row, JsonNode.Parse("""{"attachments":[{"fileName":"a.pdf","fileSize":3},{"fileName":"b.pdf"}]}""")!.AsObject(), DateTime.UtcNow);

        var list = JsonNode.Parse(row.AttachmentsJson)!.AsArray();
        Assert.Equal("p", list[0]!["stored_path"]!.GetValue<string>());
        Assert.Null(list[1]!["stored_path"]);
    }
}
