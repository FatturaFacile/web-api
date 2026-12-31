// <copyright file="EventSchemaSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>The catalog is seeded once per version, and a published version cannot change.</summary>
public sealed class EventSchemaSeederTests
{
    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task Seed_IsIdempotentAndDeterministic(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);

        await SeedAsync(host, EventSchemaDocument.ReadEmbedded());
        var rows = await RowsAsync(host);

        Assert.Equal(EventContracts.All.Count, rows.Count);
        Assert.All(rows, r => Assert.Equal(EventSchemaSeeder.DeterministicId(r.EventType, r.Version), r.Id));
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task Seed_UpdatesAnAnnotationAndAddsANewVersion(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        var published = EventSchemaDocument.ReadEmbedded()[0];

        await SeedAsync(host, [published with { Json = With(published.Json, "description", "Better words.") }, published with { Version = 2 }]);

        var rows = (await RowsAsync(host)).Where(r => string.Equals(r.EventType, published.EventType, StringComparison.Ordinal)).OrderBy(r => r.Version).ToList();
        Assert.Equal([1, 2], rows.Select(r => r.Version));
        Assert.Contains("Better words.", rows[0].SchemaJson, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task Seed_RefusesABreakingChangeOfAPublishedVersion(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        var published = EventSchemaDocument.ReadEmbedded()[0];

        var error = await Assert.ThrowsAsync<OutboxProblemException>(
            () => SeedAsync(host, [published with { Json = With(published.Json, "additionalProperties", false) }]));

        Assert.Equal(OutboxErrors.SchemaBreakingKey, error.Code);
        Assert.Equal(published.Json, (await RowsAsync(host)).Single(r => string.Equals(r.EventType, published.EventType, StringComparison.Ordinal)).SchemaJson);
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task Initialization_AppliedTwice_ChangesNothing(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        var first = await RowsAsync(host);

        await host.Services.InitializeDatabaseAsync();

        Assert.Equal(first.Select(r => (r.Id, r.SchemaJson)).Order(), (await RowsAsync(host)).Select(r => (r.Id, r.SchemaJson)).Order());
    }

    private static string With(string json, string keyword, JsonNode value)
    {
        var node = JsonNode.Parse(json)!.AsObject();
        node[keyword] = value;
        return node.ToJsonString();
    }

    private static Task<bool> SeedAsync(OutboxTestHost host, IReadOnlyList<EventSchemaDocument> documents) =>
        host.InTenantAsync(host.Tenant, async (context, _) =>
        {
            await new EventSchemaSeeder(context, host.Clock).SeedAsync(documents, CancellationToken.None);
            return true;
        });

    private static Task<List<EventSchema>> RowsAsync(OutboxTestHost host) =>
        host.InTenantAsync(host.Tenant, (context, _) => context.EventSchemas.AsNoTracking().ToListAsync());
}
