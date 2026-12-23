// <copyright file="IntrastatChannelTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014
using System.Net;
using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Infrastructure.Intrastat;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The transmission channels.</summary>
public sealed class IntrastatChannelTests
{
    private static readonly byte[] Content = Encoding.ASCII.GetBytes("ABC\r\n");

    /// <summary>The sandbox gives a deterministic test protocol and refuses what is not ASCII with CR LF records.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sandbox_AnswersWithATestProtocol()
    {
        var sandbox = new IntrastatSandboxChannel();

        var first = await sandbox.TransmitAsync("F.I01", Content, CancellationToken.None);
        var second = await sandbox.TransmitAsync("F.I01", Content, CancellationToken.None);

        Assert.Equal(first.ProtocolNumber, second.ProtocolNumber);
        Assert.StartsWith("SBX", first.ProtocolNumber, StringComparison.Ordinal);
        Assert.Equal(15, first.ProtocolNumber!.Length);
        await Assert.ThrowsAsync<UpstreamFailureException>(() => sandbox.TransmitAsync("F.I01", Encoding.ASCII.GetBytes("ABC"), CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => sandbox.TransmitAsync("F.I01", Encoding.UTF8.GetBytes("é\r\n"), CancellationToken.None));
    }

    /// <summary>The ADM channel posts the file with the authentication and reads the protocol.</summary>
    /// <param name="auth">The authentication.</param>
    /// <param name="scheme">The expected scheme.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("bearer", "Bearer")]
    [InlineData("basic", "Basic")]
    [InlineData("none", null)]
    public async Task Adm_PostsTheFile(string auth, string? scheme)
    {
        using var handler = new StubHandler(HttpStatusCode.OK, /*lang=json,strict*/ "{\"protocol\":\"P-1\"}");
        using var client = new HttpClient(handler);

        var receipt = await Channel(client, auth).TransmitAsync("F.I01", Content, CancellationToken.None);

        Assert.Equal("P-1", receipt.ProtocolNumber);
        Assert.Equal(scheme, handler.Scheme);
        Assert.Equal("F.I01", handler.FileName);
    }

    /// <summary>A refusal, an answer without protocol or an endpoint that is not https fail.</summary>
    /// <param name="status">The status of the answer.</param>
    /// <param name="body">The body of the answer.</param>
    /// <param name="url">The endpoint.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData(HttpStatusCode.BadRequest, /*lang=json,strict*/ "{\"protocol\":\"P\"}", "https://adm.test/x")]
    [InlineData(HttpStatusCode.OK, "not json", "https://adm.test/x")]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ "{}", "https://adm.test/x")]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ "{\"protocol\":\"P\"}", "http://adm.test/x")]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ "{\"protocol\":\"P\"}", null)]
    public async Task Adm_FailsWithoutAProtocol(HttpStatusCode status, string body, string? url)
    {
        using var handler = new StubHandler(status, body);
        using var client = new HttpClient(handler);

        await Assert.ThrowsAsync<UpstreamFailureException>(() => Channel(client, "none", url).TransmitAsync("F.I01", Content, CancellationToken.None));
    }

    private static IntrastatAdmHttpsChannel Channel(HttpClient client, string auth, string? url = "https://adm.test/x") =>
        new(client, Options.Create(new IntrastatAdmOptions { Url = url, Auth = auth, Token = "t", Username = "u", Password = "p" }));

    private sealed class StubHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public string? Scheme { get; private set; }

        public string? FileName { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Scheme = request.Headers.Authorization?.Scheme;
            FileName = request.Headers.GetValues("X-File-Name").Single();
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
        }
    }
}
