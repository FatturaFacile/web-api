// <copyright file="SwissEbillSubmissionGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.Infrastructure.SwissEbill;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.IntegrationTests.SwissEbill;

/// <summary>
/// Submission, recall and status calls of the HTTP gateway and of the sandbox simulator.
/// </summary>
public sealed class SwissEbillSubmissionGatewayTests : IDisposable
{
    private const string Token = /*lang=json,strict*/ """{"access_token":"tok","expires_in":600}""";
    private const string Xml = "<a/>";

    private static readonly EbillGatewayTarget Rest = new(Guid.CreateVersion7(), EbillProtocols.RestJsonXml, "https://gw.example/api", "cid", "secret");

    private static readonly EbillSubmission Submission = new("key-1", "41000000000000004", "41370434311038803", EbillChannelTypes.B2bEnterprise, "INV-1", Xml, "hash");

    private readonly MemoryCache _cache = new(new MemoryCacheOptions());
    private readonly List<(string Url, string Headers, string Body)> _calls = [];

    public void Dispose() => _cache.Dispose();

    [Fact]
    public async Task Rest_SubmitsTheXmlWithItsHeadersAndSignature()
    {
        using var key = RSA.Create(2048);
        using var client = Client(/*lang=json,strict*/ """{"transactionId":"T-1","submitted_at":"2026-03-05T10:00:00Z"}""");

        var receipt = await new HttpEbillGateway(client, _cache).SubmitAsync(Rest with { PrivateKeyPem = key.ExportPkcs8PrivateKeyPem() }, Submission, default);

        Assert.Equal(new EbillReceipt("T-1", new DateTime(2026, 3, 5, 10, 0, 0, DateTimeKind.Utc)), receipt);
        var (url, headers, body) = _calls[^1];
        Assert.Equal(("https://gw.example/api/v1/invoices", Xml), (url, body));
        Assert.Contains("Idempotency-Key: key-1", headers, StringComparison.Ordinal);
        Assert.Contains("X-Payload-Sha256: hash", headers, StringComparison.Ordinal);
        var signature = EbillPayloadSigner.Sign(key.ExportPkcs8PrivateKeyPem(), Xml);
        Assert.True(key.VerifyData(Encoding.UTF8.GetBytes(Xml), Convert.FromBase64String(signature), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
    }

    [Fact]
    public async Task Rest_RefusesAReceiptWithoutATransaction()
    {
        using var client = Client("{}");

        var error = await Assert.ThrowsAsync<EbillGatewayException>(() => new HttpEbillGateway(client, _cache).SubmitAsync(Rest, Submission, default));

        Assert.Equal("invalid_response", error.GatewayCode);
    }

    [Fact]
    public async Task Rest_RecallsAndReadsTheEventsInOrder()
    {
        using var client = Client(
                                 /*lang=json,strict*/
                                 """{"events":[{"id":"2","type":"approved","timestamp":"2026-03-06T00:00:00Z"},{"id":"1","type":"delivered","timestamp":"2026-03-05T00:00:00Z"},{"type":"noise"}]}""");
        var gateway = new HttpEbillGateway(client, _cache);

        await gateway.RecallAsync(Rest, "T 1", default);
        var events = await gateway.FetchStatusAsync(Rest, "T 1", default);

        Assert.Contains(_calls, c => string.Equals(c.Url, "https://gw.example/api/v1/invoices/T%201/recall", StringComparison.Ordinal));
        Assert.Equal(["1", "2"], events.Select(e => e.EventId));
        Assert.All(events, e => Assert.Equal("T 1", e.TransactionId));
    }

    [Fact]
    public async Task Soap_SubmitsTheInvoiceAsBase64AndReadsOneOrManyEvents()
    {
        var soap = Rest with { Protocol = EbillProtocols.SoapEbinterface };
        using var submit = Client(Envelope("<transaction_id>S-1</transaction_id>"));
        using var one = Client(Envelope("<events><event><id>1</id><type>delivered</type></event></events>"));
        using var many = Client(Envelope("<events><event><id>1</id><type>delivered</type></event><event><id>2</id><type>approved</type></event></events>"));

        var receipt = await new HttpEbillGateway(submit, _cache).SubmitAsync(soap, Submission, default);
        var body = _calls[^1].Body;
        var single = await new HttpEbillGateway(one, _cache).FetchStatusAsync(soap, "S-1", default);
        var request = _calls[^1].Body;
        var several = await new HttpEbillGateway(many, _cache).FetchStatusAsync(soap, "S-1", default);

        Assert.Equal("S-1", receipt.TransactionId);
        Assert.Contains(Convert.ToBase64String(Encoding.UTF8.GetBytes(Xml)), body, StringComparison.Ordinal);
        Assert.Contains("<transaction_id>S-1</transaction_id>", request, StringComparison.Ordinal);
        Assert.Single(single);
        Assert.Equal(2, several.Count);
    }

    [Fact]
    public void Signer_SupportsEllipticCurvesAndRefusesRubbish()
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);

        var signature = EbillPayloadSigner.Sign(key.ExportPkcs8PrivateKeyPem(), Xml);
        var error = Assert.Throws<EbillGatewayException>(() => EbillPayloadSigner.Sign("not a key", Xml));

        Assert.True(key.VerifyData(Encoding.UTF8.GetBytes(Xml), Convert.FromBase64String(signature), HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence));
        Assert.Equal(string.Empty, EbillPayloadSigner.Sign(string.Empty, Xml));
        Assert.Equal("signing_failed", error.GatewayCode);
    }

    [Theory]
    [InlineData("41370434311038803", 2, EbillNotificationTypes.Approved)]
    [InlineData("41370434311038809", 2, EbillNotificationTypes.Rejected)]
    [InlineData("41370434311038808", 1, EbillNotificationTypes.Delivered)]
    public async Task Sandbox_SimulatesTheLifecycle(string recipient, int count, string last)
    {
        var clock = new AdjustableClock();
        var sandbox = new SandboxEbillGateway(clock);
        var submission = Submission with { RecipientId = recipient };

        var receipt = await sandbox.SubmitAsync(Rest, submission, default);
        var replay = await sandbox.SubmitAsync(Rest, submission, default);
        var before = await sandbox.FetchStatusAsync(Rest, receipt.TransactionId, default);
        clock.Now = clock.Now.AddMinutes(5);
        var after = await sandbox.FetchStatusAsync(Rest, receipt.TransactionId, default);

        Assert.Equal(receipt, replay);
        Assert.Empty(before);
        Assert.Equal(count, after.Count);
        Assert.Equal(last, after[^1].Type);
    }

    [Fact]
    public async Task Sandbox_RecallsOnlyUndecidedInvoicesAndRefusesBadSubmissions()
    {
        var clock = new AdjustableClock();
        var sandbox = new SandboxEbillGateway(clock);
        var open = await sandbox.SubmitAsync(Rest, Submission, default);
        var decided = await sandbox.SubmitAsync(Rest, Submission with { IdempotencyKey = "key-2" }, default);

        await sandbox.RecallAsync(Rest, open.TransactionId, default);
        var recalled = await sandbox.FetchStatusAsync(Rest, open.TransactionId, default);
        clock.Now = clock.Now.AddMinutes(5);
        var late = await Assert.ThrowsAsync<EbillGatewayException>(() => sandbox.RecallAsync(Rest, decided.TransactionId, default));
        var unknown = await Assert.ThrowsAsync<EbillGatewayException>(() => sandbox.FetchStatusAsync(Rest, "none", default));
        var malformed = await Assert.ThrowsAsync<EbillGatewayException>(
            () => sandbox.SubmitAsync(Rest, Submission with { IdempotencyKey = "key-3", Xml = "<a" }, default));
        var biller = await Assert.ThrowsAsync<EbillGatewayException>(
            () => sandbox.SubmitAsync(Rest, Submission with { IdempotencyKey = "key-4", BillerId = "1" }, default));

        Assert.Equal(EbillNotificationTypes.Cancelled, Assert.Single(recalled).Type);
        Assert.Equal((409, 404, "schema_rejected", "unknown_biller"), (late.GatewayStatus, unknown.GatewayStatus, malformed.GatewayCode, biller.GatewayCode));
    }

    private static string Envelope(string content) =>
        """<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/" xmlns:eb="urn:swiss-ebill:gateway:1"><s:Body><eb:Response>""" +
        content + "</eb:Response></s:Body></s:Envelope>";

    private HttpClient Client(string answer) => new(new Stub(_calls, answer), disposeHandler: true);

    private sealed class Stub(List<(string Url, string Headers, string Body)> calls, string answer) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            var url = request.RequestUri!.AbsoluteUri;
            calls.Add((url, request.Headers.ToString(), body));
            var text = url.EndsWith("/oauth/token", StringComparison.Ordinal) ? Token : answer;
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(text, Encoding.UTF8) };
        }
    }

    private sealed class AdjustableClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 3, 5, 12, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
