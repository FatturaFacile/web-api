// <copyright file="OaiServiceRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.UnitTests.OpenApiInvoice;

/// <summary>Callback parsing, payload rules of stores, cashiers and the Annuaire, and the calls.</summary>
public sealed class OaiServiceRulesTests
{
    /// <summary>The event comes from the body, the custom echo, a header or the shape of the document.</summary>
    /// <param name="json">The body.</param>
    /// <param name="header">The header.</param>
    /// <param name="name">The expected event.</param>
    /// <param name="resource">The expected resource.</param>
    [Theory]
    [InlineData(/*lang=json,strict*/ """{"event":"receipt"}""", null, "receipt", "receipt")]
    [InlineData(/*lang=json,strict*/ """{"custom":"{\"event\":\"supplier-invoice\"}"}""", null, "supplier-invoice", "invoice")]
    [InlineData(/*lang=json,strict*/ """{"custom":"broken"}""", "formal-agreement", "formal-agreement", "configuration")]
    [InlineData(/*lang=json,strict*/ """{"data":{"items":[],"status":"failed"}}""", null, "receipt-error", "receipt")]
    [InlineData(/*lang=json,strict*/ """{"items":[],"status":"ready"}""", null, "receipt", "receipt")]
    [InlineData(/*lang=json,strict*/ """{"state":"x","direction":"incoming"}""", null, "supplier-invoice", "invoice")]
    [InlineData(/*lang=json,strict*/ """{"state":"x"}""", null, "customer-invoice", "invoice")]
    [InlineData("{}", null, "unknown", "other")]
    public void Delivery_FindsTheEvent(string json, string? header, string name, string resource)
    {
        var delivery = OaiWebhookDelivery.Parse(JsonNode.Parse(json)!.AsObject(), header);

        Assert.Equal(name, delivery.Event);
        Assert.Equal(resource, delivery.Resource);
    }

    /// <summary>The fingerprint ignores member order; stored payloads carry no credentials.</summary>
    [Fact]
    public void Delivery_FingerprintAndPayload()
    {
        var setting = Guid.NewGuid();
        var first = OaiWebhookDelivery.Parse(JsonNode.Parse("""{"event":"receipt","data":{"id":"r","a":1,"api_token":"t","headers":{"X-Webhook-Secret":"s"}}}""")!.AsObject(), null);
        var second = OaiWebhookDelivery.Parse(JsonNode.Parse("""{"data":{"headers":{"X-Webhook-Secret":"s"},"api_token":"t","a":1,"id":"r"},"event":"receipt"}""")!.AsObject(), null);

        Assert.Equal(first.Fingerprint(setting), second.Fingerprint(setting));
        Assert.NotEqual(first.Fingerprint(setting), first.Fingerprint(Guid.NewGuid()));
        Assert.Equal("r", first.RemoteId);
        Assert.DoesNotContain("\"t\"", first.StoredPayload(), StringComparison.Ordinal);
        Assert.DoesNotContain("\"s\"", first.StoredPayload(), StringComparison.Ordinal);
    }

    /// <summary>A body must be an object without repeated members at any depth.</summary>
    /// <param name="json">The body.</param>
    /// <param name="accepted">Whether it is read.</param>
    [Theory]
    [InlineData("", true)]
    [InlineData(/*lang=json,strict*/ """{"a":{"b":1}}""", true)]
    [InlineData(/*lang=json,strict*/ """{"a":{"b":1,"b":2}}""", false)]
    [InlineData("[1]", false)]
    [InlineData("{", false)]
    public void Delivery_ReadsStrictly(string json, bool accepted) =>
        Assert.Equal(accepted, OaiWebhookDelivery.Read(System.Text.Encoding.UTF8.GetBytes(json)) is not null);

    /// <summary>A formal agreement is merged into the stored registration.</summary>
    [Fact]
    public void Delivery_MergesTheFormalAgreement()
    {
        var delivery = OaiWebhookDelivery.Parse(JsonNode.Parse("""{"event":"formal-agreement","data":{"fiscal_id":"F","status":"signed"}}""")!.AsObject(), null);

        var merged = JsonNode.Parse(delivery.MergeFormalAgreement(/*lang=json,strict*/ """{"siren":"1","formal_agreement":{"id":"a"}}"""))!;

        Assert.Equal("1", merged["siren"]!.GetValue<string>());
        Assert.Equal("a", merged["formal_agreement"]!["id"]!.GetValue<string>());
        Assert.Equal("signed", merged["formal_agreement"]!["status"]!.GetValue<string>());
        Assert.Null(merged["formal_agreement"]!["fiscal_id"]);
    }

    /// <summary>The store, cashier and Annuaire payloads are checked by member.</summary>
    [Fact]
    public void Validators_ReportTheMembers()
    {
        var store = new UpdateOaiStoreCommandValidator().Validate(new UpdateOaiStoreCommand(Guid.NewGuid(), "s", JsonNode.Parse("""{"cash_registers":[{"cr_id":5}]}""")!.AsObject()));
        var register = new UpdateOaiCashRegisterCommandValidator().Validate(new UpdateOaiCashRegisterCommand(Guid.NewGuid(), "s", "c", null));
        var cashier = new CreateOaiCashierCommandValidator().Validate(new CreateOaiCashierCommand("x", null, new string('1', 41)));
        var annuaire = new UpdateOaiAnnuaireCommandValidator().Validate(new UpdateOaiAnnuaireCommand(Guid.NewGuid(), []));

        Assert.Equal(["cash_registers.0.cr_id", "cash_registers.0.label"], store.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal("label", Assert.Single(register.Errors).PropertyName);
        Assert.Equal(3, cashier.Errors.Count);
        Assert.Equal(["company", "proof_of_authority", "signatory"], annuaire.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>Identifiers are escaped and never appear in the logged path.</summary>
    [Fact]
    public void Calls_HideIdentifiers()
    {
        var call = OaiGatewayRequest.UpdateCashRegister("1/2", "s t", "c", []);
        var cashier = OaiGatewayRequest.GetCashier("a?b");

        Assert.Equal("/IT-configurations/1%2F2/stores/s%20t/cash_registers/c", call.Path);
        Assert.Equal("/IT-configurations/{id}/stores/{id}/cash_registers/{id}", call.LogPath);
        Assert.Equal("/IT-cashiers/a%3Fb", cashier.Path);
        Assert.Equal("/IT-cashiers/{id}", cashier.LogPath);
        Assert.Equal("/FR-configurations/{id}/annuaire", OaiGatewayRequest.DeleteAnnuaire("9").LogPath);
    }

    /// <summary>A cashier answer keeps what it leaves out.</summary>
    [Fact]
    public void Cashier_KeepsKnownMembers()
    {
        var row = new OaiCashier { RemoteId = "1", Name = "n", Email = "e@a.example" };

        OaiCashiers.Apply(row, JsonNode.Parse("""{"status":"active"}""")!.AsObject());

        Assert.Equal("n", row.Name);
        Assert.Equal("active", row.Status);
    }
}
