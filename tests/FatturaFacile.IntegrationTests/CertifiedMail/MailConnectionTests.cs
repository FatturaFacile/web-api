// <copyright file="MailConnectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Infrastructure.CertifiedMail;

namespace FatturaFacile.IntegrationTests.CertifiedMail;

/// <summary>
/// The connection to a mail server and the IMAP commands over it, against a scripted server on the loopback interface.
/// </summary>
public sealed class MailConnectionTests
{
    [Fact]
    public async Task Lines_AreReadWithOrWithoutCarriageReturn_AndWritesAreSent()
    {
        using var server = new ScriptedMailServer(Encoding.Latin1.GetBytes("first\r\nsecond\n"));
        var closed = string.Empty;
        await using (var connection = await OpenAsync(server))
        {
            Assert.Equal("first", await connection.ReadLineAsync(default));
            Assert.Equal("second", await connection.ReadLineAsync(default));
            var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connection.ReadLineAsync(default));
            closed = error.Message;
            await connection.WriteLineAsync("NOOP", default);
            await connection.WriteAsync(Encoding.Latin1.GetBytes("raw"), default);
        }

        Assert.Equal("connection_unreachable", closed);
        Assert.Equal("NOOP\r\nraw", await server.ReceivedAsync());
    }

    [Fact]
    public async Task ALineWithoutEnd_IsRefused()
    {
        using var server = new ScriptedMailServer(Encoding.Latin1.GetBytes(new string('x', (1024 * 1024) + 1)));
        await using var connection = await OpenAsync(server);

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connection.ReadLineAsync(default));

        Assert.Equal("connection_unreachable", error.Message);
    }

    [Fact]
    public async Task Blocks_AreReadCompletely_EvenAcrossSeveralReads()
    {
        var payload = new string('a', 40_000);
        using var server = new ScriptedMailServer(Encoding.Latin1.GetBytes(payload + "tail\r\n"));
        await using var connection = await OpenAsync(server);

        var block = await connection.ReadBlockAsync(payload.Length, default);

        Assert.Equal(payload, Encoding.Latin1.GetString(block));
        Assert.Equal("tail", await connection.ReadLineAsync(default));
        Assert.Empty(await connection.ReadBlockAsync(0, default));
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData((62L * 1024 * 1024) + 1)]
    [InlineData(10L)]
    public async Task Blocks_OfAWrongLengthOrCutShort_AreRefused(long length)
    {
        using var server = new ScriptedMailServer(Encoding.Latin1.GetBytes("abc"));
        await using var connection = await OpenAsync(server);

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connection.ReadBlockAsync(length, default));

        Assert.Equal("connection_unreachable", error.Message);
    }

    [Fact]
    public async Task ImplicitTls_AgainstAPlainServer_Fails()
    {
        using var server = new ScriptedMailServer("* OK plain text");

        var error = await Record.ExceptionAsync(async () =>
        {
            await using var connection = await MailConnection.OpenAsync(ScriptedMailServer.Host, server.Port, implicitTls: true, default);
        });

        Assert.True(error is IOException or AuthenticationException, error?.ToString());
    }

    [Fact]
    public async Task ARefusedConnection_Fails()
    {
        int port;
        using (var server = new ScriptedMailServer())
        {
            port = server.Port;
        }

        _ = await Assert.ThrowsAnyAsync<SocketException>(() => MailConnection.OpenAsync(ScriptedMailServer.Host, port, implicitTls: false, default));
    }

    [Fact]
    public async Task Imap_LogsInSelectsSearchesAndFetches()
    {
        using var server = new ScriptedMailServer(
            "* OK ready",
            "A1 OK logged in",
            "* 3 EXISTS",
            "* OK [UIDVALIDITY 77] UIDs valid",
            "A2 OK [READ-WRITE] selected",
            "* SEARCH 9 3 5",
            "A3 ok searched",
            "* 1 FETCH (UID 5 BODY[] {5}",
            "hello)",
            "A4 OK fetched",
            "A5 OK fetched nothing",
            "A6 OK selected without validity",
            "A7 NO failed");
        await using (var connection = await OpenAsync(server))
        {
            var session = new ImapSession(connection);
            await session.LoginAsync(Settings("user\"name", "pa\\ss"), startTls: false, default);

            Assert.Equal(77, await session.SelectInboxAsync(default));
            Assert.Equal([5L, 9L], await session.SearchAsync(3, default));
            Assert.Equal("hello", Encoding.Latin1.GetString((await session.FetchAsync(5, default))!));
            Assert.Null(await session.FetchAsync(6, default));
            Assert.Null(await session.SelectInboxAsync(default));
            var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => session.SearchAsync(0, default));
            Assert.Equal("connection_unreachable", error.Message);
        }

        var sent = await server.ReceivedAsync();
        Assert.StartsWith("A1 LOGIN \"user\\\"name\" \"pa\\\\ss\"\r\nA2 SELECT INBOX\r\nA3 UID SEARCH UID 4:*\r\nA4 UID FETCH 5 BODY.PEEK[]\r\n", sent, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Imap_ARefusedLogin_IsReportedAsRefused()
    {
        using var server = new ScriptedMailServer("* OK ready", "A1 NO bad credentials");
        await using var connection = await OpenAsync(server);

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => new ImapSession(connection).LoginAsync(Settings(username: null, password: null), startTls: false, default));

        Assert.Equal("connection_refused", error.Message);
    }

    [Theory]
    [InlineData("a\r\nb")]
    [InlineData("a\nb")]
    [InlineData("a\0b")]
    public async Task Imap_CredentialsWithControlCharacters_AreNeverSent(string password)
    {
        using var server = new ScriptedMailServer("* OK ready");
        await using (var connection = await OpenAsync(server))
        {
            var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => new ImapSession(connection).LoginAsync(Settings("user", password), startTls: false, default));

            Assert.Equal("connection_refused", error.Message);
        }

        Assert.Empty(await server.ReceivedAsync());
    }

    [Fact]
    public async Task Imap_LoginRequiresSettings()
    {
        using var server = new ScriptedMailServer("* OK ready");
        await using var connection = await OpenAsync(server);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new ImapSession(connection).LoginAsync(null!, startTls: false, default));
    }

    private static Task<MailConnection> OpenAsync(ScriptedMailServer server) =>
        MailConnection.OpenAsync(ScriptedMailServer.Host, server.Port, implicitTls: false, default);

    private static MailboxSettings Settings(string? username, string? password) => new() { Username = username, Password = password };
}
