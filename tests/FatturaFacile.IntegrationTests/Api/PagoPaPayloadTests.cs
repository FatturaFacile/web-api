// <copyright file="PagoPaPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Api.PagoPa;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class PagoPaPayloadTests
{
    [Fact]
    public void Reconcile_NamesTheFlowByTheRouteOrByTheBody()
    {
        var flow = Guid.NewGuid();
        var line = Guid.NewGuid();
        var body = Json($$"""{ "bank_statement_line_id": "{{line}}", "fdr_flow_id": "{{flow}}" }""");

        var routed = PagoPaPayload.Reconcile(flow, body: null, namedInBody: false);
        var unnamed = PagoPaPayload.Reconcile(flow, body, namedInBody: false);
        var named = PagoPaPayload.Reconcile(flowId: null, body, namedInBody: true);
        var list = PagoPaPayload.Reconcile(flowId: null, Json("[]"), namedInBody: true);

        Assert.Equal((flow, null), (routed.FlowId, routed.BankStatementLineId));
        Assert.Equal((flow, line), (unnamed.FlowId, unnamed.BankStatementLineId));
        Assert.Equal((flow, line), (named.FlowId, named.BankStatementLineId));
        Assert.Null(list.FlowId);
        _ = Assert.Throws<RequestValidationException>(() => PagoPaPayload.Reconcile(flowId: null, Json(/*lang=json,strict*/ """{ "fdr_flow_id": "x" }"""), namedInBody: true));
    }

    [Fact]
    public async Task Ingest_ReadsAJsonBodyAndRefusesAnOversizedPayload()
    {
        var command = await Ingest(Typed(/*lang=json,strict*/ """{ "payload": "<a/>", "format": "xml" }"""));
        var tooLong = $$"""{ "payload": "{{new string('a', 2_000_001)}}" }""";

        Assert.Equal(("<a/>", "xml"), (command.Payload, command.Format));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Ingest(Typed(tooLong)));
    }

    [Fact]
    public async Task Ingest_ReadsTheUploadedFileUnlessAPayloadWasSent()
    {
        var uploaded = await Ingest(Form("receipt.XML", 3));
        var typed = await Ingest(Form("receipt.xml", 3, ("payload", "typed")));
        var without = await Ingest(Form(name: null, 0));

        Assert.Equal("aaa", uploaded.Payload);
        Assert.Equal("typed", typed.Payload);
        Assert.Null(without.Payload);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Ingest(Form("receipt.pdf", 3)));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Ingest(Form("receipt.xml", (5120 * 1024) + 1)));
    }

    private static Task<IngestPagoPaRtReceiptCommand> Ingest(HttpRequest request) =>
        PagoPaPayload.IngestAsync(
            request,
            (config, format, payload) => new IngestPagoPaRtReceiptCommand(config, format, payload),
            new AcceptAllValidator<IngestPagoPaRtReceiptCommand>(),
            CancellationToken.None);

    private static HttpRequest Typed(string json)
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = "application/json";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        return context.Request;
    }

    private static HttpRequest Form(string? name, int length, params (string Key, string Value)[] fields)
    {
        var context = new DefaultHttpContext();
        var files = new FormFileCollection();
        if (name is not null)
        {
            var bytes = new byte[length];
            bytes.AsSpan().Fill((byte)'a');
            files.Add(new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", name));
        }

        context.Request.ContentType = "multipart/form-data; boundary=x";
        context.Request.Form = new FormCollection(fields.ToDictionary(f => f.Key, f => new StringValues(f.Value), StringComparer.Ordinal), files);
        return context.Request;
    }
}
