// <copyright file="PecEdgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Connection;
using FatturaFacile.Infrastructure.Sdi;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Sdi;

/// <summary>
/// The PEC mail protocols with broken servers, and the probe against hosts that do not answer.
/// </summary>
public sealed class PecEdgeTests
{
    [Fact]
    public async Task Smtp_GivesUpOnClosedOrEndlessReplies()
    {
        Assert.False(await SmtpAsync());
        Assert.False(await SmtpAsync("220 " + new string('x', 5000)));
        Assert.False(await SmtpAsync([.. Enumerable.Repeat("220-more", 201)]));
        Assert.False(await SmtpAsync("220", "250"));
        Assert.True(await SmtpAsync("220", "250-first", "250", "334 a", "334 b", "235"));
        Assert.False(await SmtpAsync("220", "250", "334", "535"));
        Assert.False(await SmtpAsync("220", "250", "334", "334", "535"));
    }

    [Fact]
    public async Task StartTls_CanBeRefused_AndRunsTheHandshake()
    {
        var upgraded = 0;
        await using var plain = new ScriptedStream("220 ready", "250 ok", "502 no");
        await using var unused = new ScriptedStream();
        await using var accepted = new ScriptedStream("220 ready", "250 ok", "220 go");
        await using var silent = new ScriptedStream("502 no");
        await using var imap = new ScriptedStream("* OK ready", "a0 NO");

        Assert.False(await PecProtocol.SmtpLoginAsync(new PecChannel(plain, unused), "user", "secret", default));
        var channel = new PecChannel(accepted, silent, _ =>
        {
            upgraded++;
            return Task.CompletedTask;
        });
        Assert.False(await PecProtocol.SmtpLoginAsync(channel, "user", "secret", default));
        Assert.False(await PecProtocol.ImapOpenInboxAsync(new PecChannel(imap, unused), "user", "secret", default));

        Assert.Equal(1, upgraded);
        Assert.False(channel.NeedsUpgrade);
    }

    [Fact]
    public async Task Imap_GivesUpOnClosedOrEndlessReplies()
    {
        Assert.False(await ImapAsync());
        Assert.False(await ImapAsync("* OK ready"));
        Assert.False(await ImapAsync(["* OK ready", .. Enumerable.Repeat("* noise", 201)]));
        Assert.False(await ImapAsync("* OK ready", "a1 OK", "a2 NO"));
        Assert.True(await ImapAsync("* OK ready", "* capability", "a1 ok", "a2 OK"));
    }

    [Theory]
    [InlineData("127.0.0.1", 587)]
    [InlineData("127.0.0.1", 465)]
    [InlineData("host.invalid", 587)]
    public async Task Probe_ReportsAHostThatCannotBeReached(string host, int port)
    {
        var probe = Probe();

        Assert.False(await probe.CanSendAsync(new PecEndpoint(host, port, "user", "secret"), default));
    }

    [Fact]
    public async Task Probe_RefusesAnImpossibleName_AndHonoursCancellation()
    {
        var probe = Probe();
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        Assert.False(await probe.CanReceiveAsync(new PecEndpoint(new string('a', 300), 143, "user", "secret"), default));
        Assert.False(await probe.CanReceiveAsync(new PecEndpoint("127.0.0.1", 143, "user", "sec\nret"), default));
        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => probe.CanReceiveAsync(new PecEndpoint("127.0.0.1", 993, "user", "secret"), cancelled.Token));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => probe.CanSendAsync(null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => probe.CanReceiveAsync(null!, default));
    }

    private static PecMailboxProbe Probe() => new(Options.Create(new SdiOptions { AllowPrivateMailHosts = true }));

    private static async Task<bool> SmtpAsync(params string[] lines)
    {
        await using var stream = new ScriptedStream(lines);
        return await PecProtocol.SmtpLoginAsync(new PecChannel(stream), "user", "secret", default);
    }

    private static async Task<bool> ImapAsync(params string[] lines)
    {
        await using var stream = new ScriptedStream(lines);
        return await PecProtocol.ImapOpenInboxAsync(new PecChannel(stream), "user", "secret", default);
    }
}
