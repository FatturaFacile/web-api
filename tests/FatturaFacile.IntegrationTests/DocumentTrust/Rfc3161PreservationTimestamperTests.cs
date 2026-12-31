// <copyright file="Rfc3161PreservationTimestamperTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Text;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Infrastructure.DocumentTrust;
using FatturaFacile.IntegrationTests.Networking;

namespace FatturaFacile.IntegrationTests.DocumentTrust;

/// <summary>The time stamp client of the preservation archive against a scripted authority.</summary>
public sealed class Rfc3161PreservationTimestamperTests
{
    private static readonly byte[] Digest = SHA256.HashData("content"u8);
    private static readonly string Hash = Convert.ToHexStringLower(Digest);
    private static readonly PreservationTimestampAuthority Authority = new("https://tsa.example.test/stamp", "user", "pw");

    [Fact]
    public async Task Stamp_SendsAnAuthenticatedQueryOfTheHash()
    {
        string? authorization = null;
        string? contentType = null;
        string? accept = null;
        byte[]? query = null;
        var handler = new AsyncHandler(async (request, token) =>
        {
            authorization = request.Headers.Authorization?.ToString();
            contentType = request.Content!.Headers.ContentType?.MediaType;
            accept = request.Headers.Accept.ToString();
            query = await request.Content.ReadAsByteArrayAsync(token);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([0x30, 0x00]) };
        });

        _ = await Assert.ThrowsAsync<PreservationTimestampException>(() => Stamper(handler).StampAsync(Hash, Authority, default));

        Assert.True(Rfc3161TimestampRequest.TryDecode(query!, out var sent, out _));
        Assert.Equal(Digest, sent.GetMessageHash().ToArray());
        Assert.Equal("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("user:pw")), authorization);
        Assert.Equal("application/timestamp-query", contentType);
        Assert.Equal("application/timestamp-reply", accept);
    }

    [Theory]
    [InlineData(null, null, false)]
    [InlineData("", "", false)]
    [InlineData("user", null, true)]
    [InlineData(null, "pw", true)]
    public async Task Stamp_SendsCredentialsOnlyWhenThereAreSome(string? user, string? password, bool authorized)
    {
        var sent = false;
        var handler = new AsyncHandler((request, _) =>
        {
            sent = request.Headers.Authorization is not null;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([0x30, 0x00]) });
        });

        _ = await Assert.ThrowsAsync<PreservationTimestampException>(() =>
            Stamper(handler).StampAsync(Hash, Authority with { Username = user, Password = password }, default));

        Assert.Equal(authorized, sent);
    }

    [Theory]
    [InlineData("zz", "https://tsa.example.test/")]
    [InlineData("abcd", "https://tsa.example.test/")]
    [InlineData(null, "http://tsa.example.test/")]
    [InlineData(null, "not an address")]
    public async Task Stamp_RefusesABadHashOrAddress(string? hash, string url)
    {
        var handler = new AsyncHandler((_, _) => throw new InvalidOperationException("Nothing may be sent."));

        _ = await Assert.ThrowsAsync<PreservationTimestampException>(() => Stamper(handler).StampAsync(hash ?? Hash, Authority with { Url = url }, default));
    }

    [Theory]
    [InlineData("status")]
    [InlineData("garbage")]
    [InlineData("transport")]
    [InlineData("timeout")]
    public async Task Stamp_AFailedAnswerIsATimeStampFailure(string failure)
    {
        var handler = new AsyncHandler((_, _) => failure switch
        {
            "status" => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)),
            "garbage" => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2, 3]) }),
            "transport" => throw new HttpRequestException("no route"),
            _ => throw new TaskCanceledException("too slow"),
        });

        var thrown = await Assert.ThrowsAsync<PreservationTimestampException>(() => Stamper(handler).StampAsync(Hash, Authority, default));

        Assert.Equal("The time stamp service did not return a valid time stamp.", thrown.Message);
    }

    [Fact]
    public async Task Stamp_ACancelledCallStaysCancelled()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Stamper(AsyncHandler.Silent()).StampAsync(Hash, Authority, cancelled.Token));
    }

    private static Rfc3161PreservationTimestamper Stamper(HttpMessageHandler handler) => new(new HttpClient(handler));
}
