// <copyright file="OaiReportingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.UnitTests.OpenApiInvoice;

/// <summary>Rules of the store actions and the French reporting, the mirrors and the calls.</summary>
public sealed class OaiReportingRulesTests
{
    /// <summary>Every action states which members it needs.</summary>
    /// <param name="action">The action.</param>
    /// <param name="json">The body.</param>
    /// <param name="failures">The failing paths.</param>
    [Theory]
    [InlineData("close", "{}", "")]
    [InlineData("emergency-report", /*lang=json,strict*/ """{"reason":"x"}""", "outage_started_at,reason")]
    [InlineData("offline-communication", /*lang=json,strict*/ """{"start_at":"2026-01-02","end_at":"2026-01-01"}""", "end_at")]
    [InlineData("offline-communication", /*lang=json,strict*/ """{"start_at":"soon"}""", "start_at,end_at")]
    [InlineData("inactivity-communication", /*lang=json,strict*/ """{"datetime":"2026-01-01","documents_count":-1,"entries":[]}""", "documents_count,entries")]
    [InlineData("inactivity-communication", /*lang=json,strict*/ """{"datetime":"2026-01-01","documents_count":0,"entries":[{}]}""", "entries.0.partial_amount")]
    public void StoreAction_Validation(string action, string json, string failures)
    {
        var command = new RunOaiStoreActionCommand("store-1", action, JsonNode.Parse(json)!.AsObject());

        var result = new RunOaiStoreActionCommandValidator().Validate(command);

        Assert.Equal(failures, string.Join(',', result.Errors.Select(e => e.PropertyName)));
    }

    /// <summary>A report reports failures by their dotted path.</summary>
    /// <param name="json">The body.</param>
    /// <param name="failures">The failing paths.</param>
    [Theory]
    [InlineData(/*lang=json,strict*/ """{"fiscal_id":"F","type_code":"RE","document_id":"D"}""", "")]
    [InlineData("{}", "fiscal_id,type_code,document_id")]
    [InlineData(
        /*lang=json,strict*/ """{"fiscal_id":"F","type_code":"IN","document_id":"D","issue_date":"1/1/2026","payment_report":{"b2c_payments":[{"date":"2026-01-01","amount":"x"}]}}""",
        "issue_date,payment_report.b2c_payments.0.amount,payment_report.b2c_payments.0.vat_amount")]
    [InlineData(
        /*lang=json,strict*/ """{"fiscal_id":"F","type_code":"IN","document_id":"D","transaction_report":{"b2bi_invoices":[{}]},"payment_report":[]}""",
        "transaction_report.b2bi_invoices.0.document_id,transaction_report.b2bi_invoices.0.issue_date,payment_report")]
    public void Ereport_Validation(string json, string failures)
    {
        var command = new CreateOaiEreportCommand(JsonNode.Parse(json)!.AsObject());

        var result = new CreateOaiEreportCommandValidator().Validate(command);

        Assert.Equal(
            failures.Split(',', StringSplitOptions.RemoveEmptyEntries).Order(StringComparer.Ordinal),
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>Store answers are merged into the matching store only.</summary>
    [Fact]
    public void StoreMirror_MergesTheMatchingStore()
    {
        var row = new OaiCompanyConfiguration { StoresJson = /*lang=json,strict*/ """[{"store_id":"a","label":"A"},{"store_id":"b"}]""" };

        OaiStoreMirror.Apply(row, "a", new JsonObject { ["status"] = "closed" });
        OaiStoreMirror.Apply(row, "missing", new JsonObject { ["status"] = "lost" });

        Assert.Equal(/*lang=json,strict*/ """[{"store_id":"a","label":"A","status":"closed"},{"store_id":"b"}]""", row.StoresJson);
    }

    /// <summary>Identifiers are escaped and kept out of the logged path.</summary>
    [Fact]
    public void Calls_HideIdentifiers()
    {
        var action = OaiGatewayRequest.StoreAction("a/b", OaiStoreActions.Close, []);
        var list = OaiGatewayRequest.ListEreports("F 1", state: null, type: null, kind: null, 100, 100);

        Assert.Equal("/IT-store/a%2Fb/close", action.Path);
        Assert.Equal("/IT-store/{id}/close", action.LogPath);
        Assert.Equal("/FR-ereporting?fiscal_id=F%201&skip=100&limit=100", list.Path);
        Assert.Equal("/FR-ereporting", list.LogPath);
    }
}
