// <copyright file="DispatchAndOverviewPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.AiOrchestrator;
using FatturaFacile.Api.LiquidityPlanning;
using FatturaFacile.Application.AiOrchestrator.Dispatch;
using FatturaFacile.Application.AiOrchestrator.Rag;
using FatturaFacile.Application.AiOrchestrator.Telemetry;
using FatturaFacile.Application.LiquidityPlanning.Overview;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class DispatchAndOverviewPayloadTests
{
    [Fact]
    public async Task Dispatch_ReadsTheListsOnlyWhenSent()
    {
        var validator = new AcceptAllValidator<DispatchCommand>();

        var bare = await AiOrchestratorPayload.DispatchAsync(Json("{}"), validator, CancellationToken.None);
        var full = await AiOrchestratorPayload.DispatchAsync(
            Json(/*lang=json,strict*/ """{ "history": [ { "role": "user" } ], "images": [ { "mime_type": "image/png" } ], "entities": [ { "type": "iban" } ] }"""),
            validator,
            CancellationToken.None);

        Assert.Null(bare.History);
        Assert.Null(bare.Images);
        Assert.Null(bare.Entities);
        Assert.Single(full.History!);
        Assert.Single(full.Images!);
        Assert.Single(full.Entities!);
    }

    [Theory]
    [InlineData("""{}""", null)]
    [InlineData("""{ "metadata": {} }""", "")]
    [InlineData("""{ "metadata": { "a": 1 } }""", "a")]
    [InlineData("""{ "metadata": [ "x", "y" ] }""", "0,1")]
    public async Task Upsert_KeysAListOfMetadataByPosition(string body, string? keys)
    {
        var command = await AiOrchestratorPayload.UpsertAsync(Json(body), new AcceptAllValidator<UpsertRagEmbeddingCommand>(), CancellationToken.None);

        Assert.Equal(keys, command.Metadata is null ? null : string.Join(',', command.Metadata.Keys));
    }

    [Fact]
    public async Task Consumption_IgnoresBlankDays()
    {
        var validator = new AcceptAllValidator<GetConsumptionQuery>();

        var read = await AiOrchestratorPayload.ConsumptionAsync(Query(("from", "2031-02-03"), ("to", " ")), validator, CancellationToken.None);

        Assert.Equal(new DateOnly(2031, 2, 3), read.From.Value);
        Assert.False(read.To.HasValue);
    }

    [Fact]
    public async Task Overview_ReadsTheLeversFromBothSpellings()
    {
        var validator = new AcceptAllValidator<GetOverviewQuery>();

        var read = await LiquidityPlanningPayload.OverviewAsync(
            Query(("levers[collection_delay_days]", "3"), ("levers.capex_change_percent", "1.5"), ("locale", "en")),
            validator,
            CancellationToken.None);
        var bare = await LiquidityPlanningPayload.OverviewAsync(new QueryCollection(), validator, CancellationToken.None);

        Assert.Equal((3, 1.5m), (read.Levers.Value!.CollectionDelayDays.Value, read.Levers.Value.CapexChangePercent.Value));
        Assert.False(bare.Levers.HasValue);
    }

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));
}
