// <copyright file="IdempotencyStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class IdempotencyStoreTests
{
    [Fact]
    public async Task Store_TracksTheLifecycleOfAKey()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var userId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx => userId = (await TestData.AddUserAsync(ctx, "idem@test.local")).Id);
        await using var scope = db.CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<IIdempotencyStore>();
        var record = new IdempotencyRecord(userId, tenantId: null, "key-1", "POST", "/api/v1/companies", "hash", DateTime.UtcNow.AddHours(1));

        Assert.Null(await store.FindAsync(userId, "key-1", CancellationToken.None));
        Assert.True(await store.TryBeginAsync(record, CancellationToken.None));
        Assert.False(await store.TryBeginAsync(new IdempotencyRecord(userId, tenantId: null, "key-1", "POST", "/x", "other", DateTime.UtcNow.AddHours(1)), CancellationToken.None));

        var pending = await store.FindAsync(userId, "key-1", CancellationToken.None);
        Assert.NotNull(pending);
        Assert.True(pending.IsInProgress);

        record.Complete(201, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["Location"] = "/x/1" }, "{}");
        await store.CompleteAsync(record, CancellationToken.None);
        var completed = await store.FindAsync(userId, "key-1", CancellationToken.None);
        Assert.Equal(201, completed!.ResponseStatus);
        Assert.Equal("/x/1", completed.ResponseHeaders["location"]);

        await store.RemoveAsync(record, CancellationToken.None);
        Assert.Null(await store.FindAsync(userId, "key-1", CancellationToken.None));
    }

    [Fact]
    public async Task Store_RejectsNullRecords()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await using var scope = db.CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<IIdempotencyStore>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => store.TryBeginAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => store.CompleteAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => store.RemoveAsync(null!, CancellationToken.None));
    }
}
