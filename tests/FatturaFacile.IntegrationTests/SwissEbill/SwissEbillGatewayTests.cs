// <copyright file="SwissEbillGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.Infrastructure.SwissEbill;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.SwissEbill;

public sealed class SwissEbillGatewayTests : IDisposable
{
    private const string Token = /*lang=json,strict*/ """{"access_token":"tok","expires_in":600}""";

    private static readonly EbillGatewayTarget Rest = new(Guid.CreateVersion7(), EbillProtocols.RestJsonXml, "https://gw.example/api/", "cid", "sec&ret");

    private readonly MemoryCache _cache = new(new MemoryCacheOptions());
    private readonly List<(string Method, string Url, string? Authorization, string Body)> _calls = [];

    public void Dispose() => _cache.Dispose();

    [Fact]
    public async Task Rest_AsksForATokenOnceAndSendsItAsBearer()
    {
        var answers = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["token"] = Token,
            ["ping"] = /*lang=json,strict*/ """{"message":"pong","environment":"test"}""",
        };
        using var client = Client(url => (200, answers.GetValueOrDefault(
            url.Split('/')[^1],
            /*lang=json,strict*/
            """{"participant":{"participantId":123,"enrollmentStatus":"WEIRD","channelType":"B2B","name":" N "}}""")));
        var gateway = new HttpEbillGateway(client, _cache);

        var test = await gateway.TestConnectionAsync(Rest, default);
        var record = await gateway.LookupParticipantAsync(Rest, Criteria(), default);

        Assert.Equal((true, true, "pong", "test"), (test.Reachable, test.Authenticated, test.Message, test.Environment));
        Assert.Equal(new ParticipantRecord("123", EbillParticipantStatuses.Unknown, EbillChannelTypes.B2bEnterprise, "N"), record);
        Assert.Equal(
            ["https://gw.example/api/oauth/token", "https://gw.example/api/v1/ping", "https://gw.example/api/v1/participants?email=a%2Bb%40x.ch"],
            _calls.Select(c => c.Url));
        Assert.Equal("grant_type=client_credentials&client_id=cid&client_secret=sec%26ret", _calls[0].Body);
        Assert.Equal("Bearer tok", _calls[2].Authorization);
    }

    [Fact]
    public async Task Rest_ReadsAnUnknownParticipantAsNone()
    {
        using var client = Client(url => url.EndsWith("/oauth/token", StringComparison.Ordinal) ? (200, Token) : (404, "not json"));

        var record = await new HttpEbillGateway(client, _cache).LookupParticipantAsync(Rest, Criteria(), default);

        Assert.Null(record);
    }

    [Fact]
    public async Task Rest_ReportsAServerFailureAsTransient()
    {
        using var client = Client(url => url.EndsWith("/oauth/token", StringComparison.Ordinal) ? (200, Token) : (500, /*lang=json,strict*/ """{"error":"boom","message":"down"}"""));
        var gateway = new HttpEbillGateway(client, _cache);

        var test = await gateway.TestConnectionAsync(Rest, default);
        var error = await Assert.ThrowsAsync<EbillGatewayException>(() => gateway.LookupParticipantAsync(Rest, Criteria(), default));

        Assert.Equal((true, false, "The gateway answered HTTP 500: down"), (test.Reachable, test.Authenticated, test.Message));
        Assert.Equal((500, "boom", true), (error.GatewayStatus, error.GatewayCode, error.IsTransient));
    }

    [Theory]
    [InlineData(401, "{}")]
    [InlineData(200, "[]")]
    public async Task Rest_ReportsRefusedCredentials(int status, string body)
    {
        using var client = Client(_ => (status, body));

        var error = await Assert.ThrowsAsync<EbillGatewayException>(() => new HttpEbillGateway(client, _cache).LookupParticipantAsync(Rest, Criteria(), default));

        Assert.Equal((status, "invalid_credentials", false), (error.GatewayStatus, error.GatewayCode, error.IsTransient));
    }

    [Fact]
    public async Task Transport_FailuresAreUnreachable()
    {
        using var client = Client(_ => (0, string.Empty));
        var gateway = new HttpEbillGateway(client, _cache);

        var test = await gateway.TestConnectionAsync(Rest, default);
        var error = await Assert.ThrowsAsync<EbillGatewayException>(() => gateway.LookupParticipantAsync(Rest, Criteria(), default));

        Assert.False(test.Reachable);
        Assert.Equal(("network_error", true), (error.GatewayCode, error.IsTransient));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("http://gw.example")]
    public async Task Address_MustBeAnHttpsAddress(string? address)
    {
        using var client = Client(_ => (200, Token));

        var test = await new HttpEbillGateway(client, _cache).TestConnectionAsync(Rest with { ApiBaseUrl = address }, default);

        Assert.False(test.Reachable);
        Assert.Empty(_calls);
    }

    [Fact]
    public async Task Soap_SendsAnEnvelopeAndReadsTheBody()
    {
        const string answer =
            """<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/" xmlns:eb="urn:swiss-ebill:gateway:1"><s:Body><eb:Response>""" +
            "<message>hi</message><participant><id>9</id><status>suspended</status><type>private</type></participant>" +
            "</eb:Response></s:Body></s:Envelope>";
        using var client = Client(_ => (200, answer));
        var gateway = new HttpEbillGateway(client, _cache);
        var soap = Rest with { Protocol = EbillProtocols.SoapEbinterface };

        var test = await gateway.TestConnectionAsync(soap, default);
        var record = await gateway.LookupParticipantAsync(soap, Criteria(), default);

        Assert.Equal((true, "hi"), (test.Authenticated, test.Message));
        Assert.Equal(new ParticipantRecord("9", EbillParticipantStatuses.Suspended, EbillChannelTypes.B2cPrivate), record);
        Assert.All(_calls, c => Assert.Equal(("POST", "https://gw.example/api/soap", null), (c.Method, c.Url, c.Authorization)));
        Assert.Contains("<eb:ClientSecret>sec&amp;ret</eb:ClientSecret>", _calls[1].Body, StringComparison.Ordinal);
        Assert.Contains("<eb:FindParticipant><email>a+b@x.ch</email></eb:FindParticipant>", _calls[1].Body, StringComparison.Ordinal);
    }

    [Fact]
    public void Soap_ReadsAnEmptyBodyAndRefusesDocumentTypes()
    {
        Assert.Empty(EbillSoapMessages.Parse("""<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body/></s:Envelope>"""));
        var error = Assert.Throws<EbillGatewayException>(() => EbillSoapMessages.Parse("<!DOCTYPE a [<!ENTITY e 'x'>]><a>&e;</a>"));
        Assert.Equal("invalid_response", error.GatewayCode);
    }

    [Theory]
    [InlineData("uid", "CHE-200.000.001", EbillChannelTypes.B2bEnterprise)]
    [InlineData("uid", "CHE-116.281.710", null)]
    [InlineData("iban", "CH9300762011623852957", EbillChannelTypes.B2cPrivate)]
    [InlineData("iban", "CH9300762011623852958", null)]
    [InlineData("participant_id", "41000000000000004", EbillChannelTypes.B2bEnterprise)]
    [InlineData("participant_id", "123", null)]
    [InlineData("email", "x.ebill@x.ch", EbillChannelTypes.B2cPrivate)]
    [InlineData("email", "nobody@x.ch", null)]
    public async Task Sandbox_DecidesFromTheIdentifier(string type, string value, string? channel)
    {
        var criteria = ParticipantLookupCriteria.Create(type, value)!;

        var record = await new SandboxEbillGateway().LookupParticipantAsync(Rest, criteria, default);

        Assert.Equal(channel, record?.ChannelType);
        Assert.True(record is null || BillerIdValidator.IsValid(record.ParticipantId));
    }

    [Theory]
    [InlineData("suspended@x.ch", EbillParticipantStatuses.Suspended)]
    [InlineData("optin@x.ch", EbillParticipantStatuses.PendingOptIn)]
    public async Task Sandbox_ReadsTheStatusFromTheEmail(string email, string status)
    {
        var record = await new SandboxEbillGateway().LookupParticipantAsync(Rest, ParticipantLookupCriteria.Create("email", email)!, default);

        Assert.Equal(status, record!.Status);
    }

    [Fact]
    public async Task Sandbox_IsAlwaysConnectedAndDerivesStableIds()
    {
        var test = await new SandboxEbillGateway().TestConnectionAsync(Rest, default);

        Assert.True(test.IsConnected());
        Assert.Equal(SandboxEbillGateway.ParticipantIdFor("a"), SandboxEbillGateway.ParticipantIdFor("a"));
    }

    [Fact]
    public void Resolver_NeverFallsBackToTheSimulator()
    {
        using var client = Client(_ => (200, Token));
        var http = new HttpEbillGateway(client, _cache);
        var sandbox = new SandboxEbillGateway();
        var allowed = new EbillGatewayResolver(http, sandbox, Options.Create(new SwissEbillOptions { AllowSandboxSimulator = true }));
        var refused = new EbillGatewayResolver(http, sandbox, Options.Create(new SwissEbillOptions()));

        Assert.Same(sandbox, allowed.For(EbillProviders.SandboxSimulator));
        Assert.Same(http, refused.For(EbillProviders.SixPaynetDirect));
        var error = Assert.Throws<BusinessRuleViolationException>(() => refused.For(EbillProviders.SandboxSimulator));
        Assert.Equal(EbillErrors.SandboxNotAllowed, error.Code);
    }

    private static ParticipantLookupCriteria Criteria() => ParticipantLookupCriteria.Create("email", "A+b@x.ch")!;

    private HttpClient Client(Func<string, (int Status, string Body)> answer) => new(new Stub(_calls, answer), disposeHandler: true);

    private sealed class Stub(List<(string Method, string Url, string? Authorization, string Body)> calls, Func<string, (int Status, string Body)> answer) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            var url = request.RequestUri!.AbsoluteUri;
            calls.Add((request.Method.Method, url, request.Headers.Authorization?.ToString(), body));
            var (status, text) = answer(url);
            return status == 0
                ? throw new HttpRequestException("unreachable")
                : new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent(text, Encoding.UTF8) };
        }
    }
}
