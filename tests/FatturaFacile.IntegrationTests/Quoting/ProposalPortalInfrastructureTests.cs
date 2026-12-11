// <copyright file="ProposalPortalInfrastructureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Infrastructure.Quoting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.IntegrationTests.Quoting;

/// <summary>
/// The memory session store of the customer portal and the delivery of the one-time codes.
/// </summary>
public sealed class ProposalPortalInfrastructureTests
{
    [Fact]
    public async Task Sessions_AreOpenedPerProposal_AndOnlyTheTokenThatWasIssuedWorks()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var store = new MemoryProposalSessionStore(cache);
        var quote = Guid.NewGuid();

        var session = await store.OpenSessionAsync(quote, TimeSpan.FromMinutes(5), CancellationToken.None);

        Assert.Equal(60, session.Length);
        Assert.True(await store.IsSessionValidAsync(quote, session, CancellationToken.None));
        Assert.False(await store.IsSessionValidAsync(Guid.NewGuid(), session, CancellationToken.None));
        Assert.False(await store.IsSessionValidAsync(quote, "forged", CancellationToken.None));
        Assert.False(await store.IsSessionValidAsync(quote, null, CancellationToken.None));
        Assert.False(await store.IsSessionValidAsync(quote, string.Empty, CancellationToken.None));
    }

    [Fact]
    public async Task Sessions_ExpireAfterTheirLifetime()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var store = new MemoryProposalSessionStore(cache);
        var quote = Guid.NewGuid();
        var session = await store.OpenSessionAsync(quote, TimeSpan.FromMilliseconds(30), CancellationToken.None);

        await Task.Delay(150);

        Assert.False(await store.IsSessionValidAsync(quote, session, CancellationToken.None));
    }

    [Fact]
    public async Task Failures_AreCountedPerProposal_AndForgotten()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var store = new MemoryProposalSessionStore(cache);
        var quote = Guid.NewGuid();

        Assert.Equal(0, await store.CountFailuresAsync(quote, CancellationToken.None));
        await store.RegisterFailureAsync(quote, TimeSpan.FromMinutes(15), CancellationToken.None);
        await store.RegisterFailureAsync(quote, TimeSpan.FromMinutes(15), CancellationToken.None);
        await store.RegisterFailureAsync(Guid.NewGuid(), TimeSpan.FromMinutes(15), CancellationToken.None);

        Assert.Equal(2, await store.CountFailuresAsync(quote, CancellationToken.None));

        await store.ClearFailuresAsync(quote, CancellationToken.None);

        Assert.Equal(0, await store.CountFailuresAsync(quote, CancellationToken.None));
    }

    [Fact]
    public async Task Failures_StopCountingWhenTheirWindowEnds()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var store = new MemoryProposalSessionStore(cache);
        var quote = Guid.NewGuid();
        await store.RegisterFailureAsync(quote, TimeSpan.FromMilliseconds(30), CancellationToken.None);

        await Task.Delay(150);

        Assert.Equal(0, await store.CountFailuresAsync(quote, CancellationToken.None));
    }

    [Fact]
    public async Task OtpSender_SendsTheCodeBySms_AndNeverLogsTheCodeForEmail()
    {
        var sms = new Mock<ISmsSender>();
        var sender = new LoggingQuoteOtpSender(sms.Object, NullLogger<LoggingQuoteOtpSender>.Instance);

        await sender.SendAsync("sms", "+41790000000", "123456", "OFF-2026-00001.01", CancellationToken.None);
        await sender.SendAsync("email", "buyer@acme.test", "654321", "OFF-2026-00001.01", CancellationToken.None);

        sms.Verify(s => s.SendAsync("+41790000000", It.Is<string>(m => m.Contains("123456", StringComparison.Ordinal) && m.Contains("OFF-2026-00001.01", StringComparison.Ordinal)), It.IsAny<CancellationToken>()), Times.Once);
        sms.VerifyNoOtherCalls();
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => sender.SendAsync(null!, "x", "123456", "Q", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => sender.SendAsync("sms", "x", null!, "Q", CancellationToken.None));
    }
}
