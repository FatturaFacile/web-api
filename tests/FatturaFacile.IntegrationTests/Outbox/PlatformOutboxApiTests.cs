// <copyright file="PlatformOutboxApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>The dead-letter queue and the event catalog over HTTP.</summary>
/// <param name="factory">The API under test.</param>
public sealed class PlatformOutboxApiTests(OutboxApiFactory factory) : IClassFixture<OutboxApiFactory>
{
    private const string DeadLetters = "/api/v1/platform/outbox/dead-letters";

    private const string Catalog = "/api/v1/platform/events/catalog";

    [Fact]
    public async Task DeadLetters_AreListedForTheTenantWithALocalizedStatus()
    {
        var world = await factory.SeedCatalogWorldAsync("OutboxList");
        var own = await AddDeadLetterAsync(world.Tenant);
        _ = await AddDeadLetterAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        owner.DefaultRequestHeaders.Add("X-Language-Code", "de-CH");

        using var listed = await owner.GetAtAsync(DeadLetters);
        using var filtered = await owner.GetAtAsync($"{DeadLetters}?event_type={CrmLeadCreated.Name}");
        using var byAggregate = await owner.GetAtAsync($"{DeadLetters}?aggregate_id={Guid.CreateVersion7()}");
        using var values = await owner.GetAtAsync($"{DeadLetters}?grid_values=event_type");

        var row = Assert.Single((await listed.DataAsync()).EnumerateArray().ToList());
        Assert.Equal(own, row.GetProperty("id").GetGuid());
        Assert.Equal(("DeadLetter", "Unzustellbar"), (row.GetProperty("status").GetString(), row.GetProperty("status_label").GetString()));
        Assert.Equal(0, (await filtered.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await byAggregate.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Replay_QueuesOnlyTheDeadLettersOfTheTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("OutboxReplay");
        var own = await AddDeadLetterAsync(world.Tenant);
        var foreign = await AddDeadLetterAsync(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var hidden = await owner.PostJsonAsync($"{DeadLetters}/replay", new { message_ids = new[] { foreign } });
        using var empty = await owner.PostJsonAsync($"{DeadLetters}/replay", new { });
        using var replayed = await owner.PostJsonAsync($"{DeadLetters}/replay", new { all = true });

        var problem = await hidden.DataOrProblemAsync();
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal("outbox.deadLetterNotFound", problem.GetProperty("code").GetString());
        Assert.Equal("outbox.deadLetterNotFound", problem.GetProperty("message_key").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("message").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var refused = await empty.DataOrProblemAsync();
        Assert.Equal("outbox.validation.selectionRequired", refused.GetProperty("message_keys").GetProperty("message_ids")[0].GetString());
        Assert.False(string.IsNullOrWhiteSpace(refused.GetProperty("errors").GetProperty("message_ids")[0].GetString()));
        Assert.Equal(1, (await replayed.DataAsync()).GetProperty("replayed").GetInt32());
        var messages = await MessagesAsync(own, foreign);
        Assert.Equal((OutboxMessageStatus.Pending, 0, 1), (messages[own].Status, messages[own].Attempts, messages[own].ReplayCount));
        Assert.Equal(OutboxMessageStatus.DeadLetter, messages[foreign].Status);
    }

    [Fact]
    public async Task Endpoints_AreForOwnersAndAdministrators()
    {
        var world = await factory.SeedCatalogWorldAsync("OutboxAccess");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var list = await reader.GetAtAsync(DeadLetters);
        using var replay = await reader.PostJsonAsync($"{DeadLetters}/replay", new { all = true });
        using var catalog = await reader.GetAtAsync(Catalog);
        using var unauthenticated = await anonymous.GetAtAsync(DeadLetters);

        Assert.All(new[] { list, replay, catalog }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task Replay_CanBeNarrowedByEventTypeOrAggregate()
    {
        var world = await factory.SeedCatalogWorldAsync("OutboxReplayNarrow");
        var first = await AddDeadLetterAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var byType = await owner.PostJsonAsync($"{DeadLetters}/replay", new { event_type = InvoiceIssued.Name });
        var second = await AddDeadLetterAsync(world.Tenant);
        var aggregate = (await MessagesAsync(second))[second].AggregateId;
        using var byAggregate = await owner.PostJsonAsync($"{DeadLetters}/replay", new { aggregate_id = aggregate });

        Assert.Equal(1, (await byType.DataAsync()).GetProperty("replayed").GetInt32());
        Assert.Equal(1, (await byAggregate.DataAsync()).GetProperty("replayed").GetInt32());
        var messages = await MessagesAsync(first, second);
        Assert.All(messages.Values, m => Assert.Equal(OutboxMessageStatus.Pending, m.Status));
    }

    [Fact]
    public async Task Catalog_ListsAndShowsThePublishedVersions()
    {
        var world = await factory.SeedCatalogWorldAsync("OutboxCatalog");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var listed = await owner.GetAtAsync(Catalog);
        using var shown = await owner.GetAtAsync($"{Catalog}/{InvoiceIssued.Name}/versions/1");
        using var unknown = await owner.GetAtAsync($"{Catalog}/{InvoiceIssued.Name}/versions/9");
        using var invalid = await owner.GetAtAsync($"{Catalog}/{InvoiceIssued.Name}/versions/0");

        var entries = (await listed.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(EventContracts.All.Count, entries.Count);
        Assert.All(entries, e => Assert.False(string.IsNullOrWhiteSpace(e.GetProperty("title").GetString())));
        Assert.Equal(InvoiceIssued.Name, (await shown.DataAsync()).GetProperty("schema").GetProperty("x-event-type").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("event.schema.notFound", (await unknown.DataOrProblemAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("outbox.validation.version", (await invalid.DataOrProblemAsync()).GetProperty("message_keys").GetProperty("version")[0].GetString());
    }

    [Fact]
    public async Task ValuesThatCannotBeRead_AreRefusedWithALocalizedMessageAndItsKey()
    {
        var world = await factory.SeedCatalogWorldAsync("OutboxBinding");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        owner.DefaultRequestHeaders.Add("X-Language-Code", "de-CH");

        using var listed = await owner.GetAtAsync($"{DeadLetters}?aggregate_id=not-a-uuid");
        using var replayed = await owner.PostJsonAsync($"{DeadLetters}/replay", new { message_ids = new[] { "not-a-uuid" } });

        var query = await listed.DataOrProblemAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, listed.StatusCode);
        Assert.Equal("Der Wert ist ungültig.", query.GetProperty("errors").GetProperty("aggregate_id")[0].GetString());
        Assert.Equal("outbox.validation.value", query.GetProperty("message_keys").GetProperty("aggregate_id")[0].GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, replayed.StatusCode);
        var body = await replayed.DataOrProblemAsync();
        Assert.All(body.GetProperty("message_keys").EnumerateObject(), f => Assert.Equal("outbox.validation.value", f.Value[0].GetString()));
        Assert.NotEmpty(body.GetProperty("message_keys").EnumerateObject());
    }

    private Task<Guid> AddDeadLetterAsync(Guid tenant) => factory.InGlobalScopeAsync(async context =>
    {
        var now = DateTime.UtcNow;
        var message = new OutboxMessage
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenant,
            AggregateId = Guid.CreateVersion7(),
            EventType = InvoiceIssued.Name,
            EventVersion = 1,
            Payload = "{}",
            OccurredAt = now,
            CreatedAt = now,
            NextAttemptAt = now,
            Sequence = now.Ticks,
            Status = OutboxMessageStatus.DeadLetter,
            Attempts = 6,
            LastError = "boom",
            DeadLetteredAt = now,
        };
        _ = context.OutboxMessages.Add(message);
        _ = await context.SaveChangesAsync();
        return message.Id;
    });

    private Task<Dictionary<Guid, OutboxMessage>> MessagesAsync(params Guid[] ids) => factory.InGlobalScopeAsync(context =>
        context.OutboxMessages.IgnoreQueryFilters().AsNoTracking().Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id));
}
