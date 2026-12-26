// <copyright file="OaiRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.UnitTests.OpenApiInvoice;

/// <summary>Redaction, error mapping, bindings, mirroring, payload rules and the queue window.</summary>
public sealed class OaiRulesTests
{
    /// <summary>Credentials and personal data are hidden at every depth; long texts are cut.</summary>
    [Fact]
    public void Redact_HidesSecretsAndPersonalData()
    {
        var source = JsonNode.Parse("""{"receipts_authentication":{"taxCode":"X","password":"p","pin":"1"},"list":[{"api_token":"t","label":"keep"}],"Email":"a@b.example","note":null}""")!.AsObject();
        source["long"] = new string('a', 500);

        var text = OaiRedactor.Redact(source)!.ToJsonString();

        Assert.DoesNotContain("a@b.example", text, StringComparison.Ordinal);
        Assert.Contains("\"password\":\"[redacted]\"", text, StringComparison.Ordinal);
        Assert.Contains("\"api_token\":\"[redacted]\"", text, StringComparison.Ordinal);
        Assert.Contains("keep", text, StringComparison.Ordinal);
        Assert.DoesNotContain(new string('a', 401), text, StringComparison.Ordinal);
        Assert.Null(OaiRedactor.Redact(null));
    }

    /// <summary>Remote statuses map to stable codes and HTTP statuses.</summary>
    /// <param name="remote">The remote status.</param>
    /// <param name="code">The code.</param>
    /// <param name="status">The answered status.</param>
    [Theory]
    [InlineData(0, "gateway_unreachable", 503)]
    [InlineData(401, "gateway_unauthorized", 422)]
    [InlineData(402, "gateway_payment_required", 422)]
    [InlineData(403, "gateway_forbidden", 422)]
    [InlineData(404, "gateway_not_found", 404)]
    [InlineData(409, "gateway_conflict", 409)]
    [InlineData(422, "gateway_rejected", 422)]
    [InlineData(424, "gateway_dependency_failed", 422)]
    [InlineData(429, "gateway_rate_limited", 429)]
    [InlineData(500, "gateway_unavailable", 502)]
    public void FromReply_Maps(int remote, string code, int status)
    {
        var exception = OaiErrors.FromReply(new OaiGatewayReply(remote, null, 1, 1));

        Assert.Equal(code, exception.Code);
        Assert.Equal(status, exception.Status);
    }

    /// <summary>A 200 answer with "success": false is a failure.</summary>
    [Fact]
    public void Reply_SuccessFlagWins()
    {
        var reply = new OaiGatewayReply(200, new JsonObject { ["success"] = false, ["error"] = "E9" }, 1, 1);

        Assert.False(reply.IsSuccess);
        Assert.Equal("E9", reply.ErrorMessage);
        Assert.Equal("E9", reply.ErrorCode);
        Assert.Empty(reply.Record);
        Assert.Empty(reply.Records());
    }

    /// <summary>Bindings carry the secret until redacted.</summary>
    [Fact]
    public void Callbacks_BuildAndRedact()
    {
        var bindings = OaiCallbackBindings.Build("FR", "https://api.example/hook", "s3cret", 2);
        var none = OaiCallbackBindings.Build("WW", "https://api.example/hook", "s3cret", 2);

        Assert.Equal(3, bindings.Count);
        Assert.Empty(none);
        Assert.Contains("s3cret", bindings.ToJsonString(), StringComparison.Ordinal);
        Assert.DoesNotContain("s3cret", OaiCallbackBindings.Redact(bindings).ToJsonString(), StringComparison.Ordinal);
    }

    /// <summary>A member left out of an answer keeps the stored value.</summary>
    [Fact]
    public void Mirror_KeepsKnownMembers()
    {
        var row = new OaiCompanyConfiguration { FiscalId = "1", Name = "Known", Email = "k@e.example" };

        OaiConfigurationMirror.Apply(row, JsonNode.Parse("""{"id":"r1","receipts":true,"address":{"city":"Bern"},"stores":[]}""")!.AsObject(), DateTime.UnixEpoch);
        OaiConfigurationMirror.Apply(row, JsonNode.Parse("""{"legal_storage":false,"active":false}""")!.AsObject(), DateTime.UnixEpoch);

        Assert.Equal("Known", row.Name);
        Assert.Equal("r1", row.RemoteId);
        Assert.False(row.Active);
        Assert.Contains("receipts", row.FlagsJson, StringComparison.Ordinal);
        Assert.Contains("legal_storage", row.FlagsJson, StringComparison.Ordinal);
        Assert.Contains("Bern", row.AddressJson, StringComparison.Ordinal);
    }

    /// <summary>Country requirements are reported by dotted path.</summary>
    [Fact]
    public void BodyRules_ReportPaths()
    {
        List<string> failed = [];
        var rules = new OaiBodyRules((path, _) => failed.Add(path));
        var body = JsonNode.Parse("""{"receipts":"yes","merchant_address":{},"stores":[{"cash_registers":[{}]}],"receipts_authentication":{},"api_configurations":[{"event":"nope","callback":{"url":"http://x","method":"PUT","retry":99}}]}""")!.AsObject();

        rules.Italian(body, creating: true);
        rules.Addresses(body, "IT", creating: true);
        rules.Callbacks(body, "IT");
        rules.Addresses([], "FR", creating: true);

        foreach (var path in new[] { "receipts", "stores.0.label", "stores.0.cash_registers.0.label", "receipts_authentication.pin", "merchant_address.province", "api_configurations.0.event", "api_configurations.0.callback.url", "api_configurations.0.callback.method", "api_configurations.0.callback.retry", "address" })
        {
            Assert.Contains(path, failed);
        }
    }

    /// <summary>The window is the last five minutes of the Italian day.</summary>
    [Fact]
    public void QueueWindow_FollowsRome()
    {
        Assert.True(OaiReceiptQueueWindow.Describe(new DateTime(2026, 1, 10, 22, 57, 0, DateTimeKind.Utc)).Active);
        Assert.False(OaiReceiptQueueWindow.Describe(new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc)).Active);
    }
}
