// <copyright file="EbillEdgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.Infrastructure.SwissEbill;
using FatturaFacile.IntegrationTests.Ecommerce;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.IntegrationTests.SwissEbill;

/// <summary>
/// Incomplete gateway answers, and the corners of the sandbox gateway and of the payload mapper.
/// </summary>
public sealed class EbillEdgeTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 5, 6, 12, 0, 0, TimeSpan.Zero);

    private static readonly EbillGatewayTarget Rest = new(Guid.CreateVersion7(), EbillProtocols.RestJsonXml, "https://gw.example/api", ClientId: null, "secret");

    private readonly MemoryCache _cache = new(new MemoryCacheOptions());

    public void Dispose() => _cache.Dispose();

    [Theory]
    [InlineData("""{"events":{"event":[{"id":"1","type":"delivered"}]}}""", 1)]
    [InlineData("""{"events":{"event":{"id":"1","type":"delivered"}}}""", 1)]
    [InlineData("""{"events":{"other":1}}""", 0)]
    [InlineData("""{"events":"none"}""", 0)]
    [InlineData("{}", 0)]
    public async Task Events_AreReadFromEveryShape(string body, int count)
    {
        var gateway = Gateway(body);

        var events = await gateway.FetchStatusAsync(Rest, "T-1", default);

        Assert.Equal(count, events.Count);
        Assert.All(events, e => Assert.Equal(Now.UtcDateTime, e.OccurredAt));
    }

    [Fact]
    public async Task MissingValues_FallBackToDefaults()
    {
        var gateway = Gateway("""{"id":"P-1","transaction_id":"T-9"}""");

        var test = await gateway.TestConnectionAsync(Rest, default);
        var participant = await gateway.LookupParticipantAsync(Rest, Criteria(), default);

        Assert.Equal((true, "OK", null), (test.Authenticated, test.Message, test.Environment));
        Assert.Equal(new ParticipantRecord("P-1", EbillParticipantStatuses.Enrolled, null), participant);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.TestConnectionAsync(null!, default));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => gateway.RecallAsync(Rest, " ", default));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => gateway.FetchStatusAsync(Rest, " ", default));
    }

    [Fact]
    public async Task ARelativeAddress_IsNotConfigured()
    {
        var gateway = Gateway("{}");

        var test = await gateway.TestConnectionAsync(Rest with { ApiBaseUrl = "gw.example" }, default);

        Assert.False(test.Reachable);
    }

    [Fact]
    public void Payloads_WithoutAnIdentifierOrWithOtherChannels_AreRead()
    {
        Assert.Null(GatewayPayloadMapper.Participant([]));
        Assert.Equal(EbillChannelTypes.B2bEnterprise, GatewayPayloadMapper.Participant(Parse("""{"id":"1","type":"Business"}"""))?.ChannelType);
        Assert.Equal(EbillChannelTypes.B2cPrivate, GatewayPayloadMapper.Participant(Parse("""{"id":"1","channelType":"B2C"}"""))?.ChannelType);
        Assert.Null(GatewayPayloadMapper.Pick(Parse("""{"a":" ","b":{},"c":null}"""), "a", "b", "c", "d"));
    }

    [Fact]
    public async Task TheSandbox_HandlesValuesWithoutDigitsAndAddressesWithoutDomain()
    {
        var sandbox = new SandboxEbillGateway();

        var noDigits = await sandbox.LookupParticipantAsync(Rest, ParticipantLookupCriteria.Create(EbillLookupTypes.Iban, "none")!, default);
        var bare = await sandbox.LookupParticipantAsync(Rest, ParticipantLookupCriteria.Create(EbillLookupTypes.Email, "ebill-user")!, default);

        Assert.Null(noDigits);
        Assert.Equal(EbillParticipantStatuses.Enrolled, bare?.Status);
    }

    [Theory]
    [InlineData("41000000000000008", 1)]
    [InlineData("", 2)]
    public async Task TheSandbox_DecidesAfterThreeMinutesByTheRecipient(string recipient, int count)
    {
        var sandbox = new SandboxEbillGateway(new SteppingTimeProvider(Now, TimeSpan.FromMinutes(5)));
        var biller = SandboxEbillGateway.ParticipantIdFor("biller");
        var receipt = await sandbox.SubmitAsync(Rest, new EbillSubmission("k-" + recipient, biller, recipient, EbillChannelTypes.B2bEnterprise, "INV", "<a/>", "hash"), default);

        var events = await sandbox.FetchStatusAsync(Rest, receipt.TransactionId, default);

        Assert.Equal(count, events.Count);
    }

    private static JsonObject Parse(string json) => JsonNode.Parse(json)!.AsObject();

    private static ParticipantLookupCriteria Criteria() => ParticipantLookupCriteria.Create(EbillLookupTypes.Email, "a@b.ch")!;

    private HttpEbillGateway Gateway(string body)
    {
        var handler = new RoutedHttpHandler(request => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                request.RequestUri!.AbsolutePath.EndsWith("/oauth/token", StringComparison.Ordinal) ? """{"access_token":"t"}""" : body,
                Encoding.UTF8,
                "application/json"),
        });
        return new HttpEbillGateway(new HttpClient(handler), _cache, new FixedTimeProvider(Now));
    }
}
