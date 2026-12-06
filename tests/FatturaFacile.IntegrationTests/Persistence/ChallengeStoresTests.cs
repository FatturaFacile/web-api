// <copyright file="ChallengeStoresTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Challenge;
using FatturaFacile.Infrastructure.Iam.Challenge;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class ChallengeStoresTests : IDisposable
{
    private readonly MemoryCache _cache = new(new MemoryCacheOptions());

    public void Dispose() => _cache.Dispose();

    [Fact]
    public async Task ChallengeStore_SavesFindsCountsAndForgets()
    {
        var store = new MemoryTwoFactorChallengeStore(_cache);
        var challenge = new TwoFactorChallenge(Guid.NewGuid(), null, ["totp"], UseCookies: false, DateTime.UtcNow.AddMinutes(5));

        await store.SaveAsync("hash", challenge, CancellationToken.None);
        var found = await store.FindAsync("hash", CancellationToken.None);
        var first = await store.RecordFailureAsync("hash", CancellationToken.None);
        var second = await store.RecordFailureAsync("hash", CancellationToken.None);
        await store.ForgetAsync("hash", CancellationToken.None);

        Assert.Equal(challenge, found);
        Assert.Equal(1, first);
        Assert.Equal(2, second);
        Assert.Null(await store.FindAsync("hash", CancellationToken.None));
        Assert.Equal(int.MaxValue, await store.RecordFailureAsync("hash", CancellationToken.None));
    }

    [Fact]
    public async Task ChallengeStore_DropsExpiredChallenges()
    {
        var store = new MemoryTwoFactorChallengeStore(_cache);

        await store.SaveAsync("old", new TwoFactorChallenge(Guid.NewGuid(), null, ["totp"], UseCookies: false, DateTime.UtcNow.AddMinutes(-1)), CancellationToken.None);

        Assert.Null(await store.FindAsync("old", CancellationToken.None));
    }

    [Fact]
    public async Task CodeStore_IssuesSixDigitsAndConsumesOnce()
    {
        var store = new MemoryOneTimeCodeStore(_cache);
        var user = Guid.NewGuid();

        var code = await store.IssueAsync(user, "email", TimeSpan.FromMinutes(1), CancellationToken.None);
        var wrongPurpose = await store.ConsumeAsync(user, "sms", code, CancellationToken.None);
        var wrongCode = await store.ConsumeAsync(user, "email", string.Equals(code, "000000", StringComparison.Ordinal) ? "111111" : "000000", CancellationToken.None);
        var first = await store.ConsumeAsync(user, "email", " " + code + " ", CancellationToken.None);
        var second = await store.ConsumeAsync(user, "email", code, CancellationToken.None);

        Assert.Equal(6, code.Length);
        Assert.False(wrongPurpose);
        Assert.False(wrongCode);
        Assert.True(first);
        Assert.False(second);
    }

    [Fact]
    public async Task CodeStore_ReplacesThePreviousCode()
    {
        var store = new MemoryOneTimeCodeStore(_cache);
        var user = Guid.NewGuid();

        var first = await store.IssueAsync(user, "sms", TimeSpan.FromMinutes(1), CancellationToken.None);
        var second = await store.IssueAsync(user, "sms", TimeSpan.FromMinutes(1), CancellationToken.None);

        Assert.True(await store.ConsumeAsync(user, "sms", second, CancellationToken.None) || string.Equals(first, second, StringComparison.Ordinal));
    }

    [Fact]
    public async Task DefaultTransports_DiscardOrRefuse()
    {
        await new LoggingSmsSender(NullLogger<LoggingSmsSender>.Instance).SendAsync("+41791234567", "code 123456", CancellationToken.None);

        Assert.False(await new UnavailablePushChallengeGateway().IsApprovedAsync(Guid.NewGuid(), Guid.NewGuid(), CancellationToken.None));
    }
}
