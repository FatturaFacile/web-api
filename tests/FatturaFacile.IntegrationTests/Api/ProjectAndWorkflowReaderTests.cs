// <copyright file="ProjectAndWorkflowReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProjectAndWorkflowReaderTests
{
    [Fact]
    public void Portfolio_ReadsTheFilterAndKeepsAnUnknownIdUnmatched()
    {
        var contact = Guid.NewGuid();
        var filter = ProjectDeliveryPayload.Filter(new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["status"] = "open",
            ["contact_id"] = contact.ToString("D"),
            ["portfolio_id"] = "x",
            ["has_public_codes"] = "true",
            ["from"] = "2031-02-03",
            ["to"] = "x",
        }));
        var none = ProjectDeliveryPayload.Filter(new QueryCollection());

        Assert.Equal(("open", contact, Guid.Empty, true), (filter.Status, filter.ContactId, filter.PortfolioId, filter.HasPublicCodes));
        Assert.Equal((new DateOnly(2031, 2, 3), null), (filter.From, filter.To));
        Assert.Equal((null, null, false, null), (none.Status, none.ContactId, none.HasPublicCodes, none.From));
    }

    [Fact]
    public void Baseline_TakesItsNameFromTheBodyWhenSent()
    {
        var project = Guid.NewGuid();

        Assert.Equal("b", ProjectDeliveryPayload.Baseline(project, Json(/*lang=json,strict*/ """{ "name": "b" }""")).Name);
        Assert.Null(ProjectDeliveryPayload.Baseline(project, body: null).Name);
    }

    [Theory]
    [InlineData("""{}""", false)]
    [InlineData("""{ "context_snapshot": [] }""", false)]
    [InlineData("""{ "context_snapshot": { "a": 1 } }""", true)]
    [InlineData("""{ "context_snapshot": [ 1 ] }""", true)]
    public async Task WorkflowStart_TreatsAnEmptyListAsNoContext(string body, bool sent)
    {
        var command = await WorkflowInstancePayload.ReadStartAsync(Json(body), new AcceptAllValidator<StartWorkflowInstanceCommand>(), CancellationToken.None);

        Assert.Equal(sent, command.ContextJson.HasValue);
    }

    [Fact]
    public async Task WorkflowDecision_LeavesAHeaderKeyToTheMiddleware()
    {
        var body = Json(/*lang=json,strict*/ """{ "idempotency_key": "k", "signature_payload": { "a": 1 } }""");
        var plain = new DefaultHttpContext();
        var keyed = new DefaultHttpContext();
        keyed.Request.Headers["Idempotency-Key"] = "h";

        var read = await Decide(body, plain.Request);
        var header = await Decide(Json("{}"), keyed.Request);

        Assert.Equal(("k", true), (read.IdempotencyKey, read.SignaturePayloadJson.HasValue));
        Assert.Null(header.IdempotencyKey);
        Assert.False(header.SignaturePayloadJson.HasValue);
    }

    private static Task<DecideWorkflowStepCommand> Decide(JsonElement body, HttpRequest request) =>
        WorkflowInstancePayload.ReadDecisionAsync(Guid.NewGuid(), body, request, new AcceptAllValidator<DecideWorkflowStepCommand>(), CancellationToken.None);
}
