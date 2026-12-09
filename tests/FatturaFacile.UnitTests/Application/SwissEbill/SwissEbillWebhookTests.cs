// <copyright file="SwissEbillWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Text;
using System.Globalization;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Webhooks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.SwissEbill;

/// <summary>
/// The signature schemes, the notification mapping and the processing of gateway calls.
/// </summary>
public sealed class SwissEbillWebhookTests
{
    private const string Secret = "0123456789abcdef0123456789abcdef";
    private const string Delivered = /*lang=json,strict*/ """{"event_id":"e1","type":"delivered","six_transaction_id":"TX-1"}""";

    [Fact]
    public async Task Call_IsAppliedOnceAndLedgered()
    {
        var flow = Arrange(out var sent);
        var handler = Handler(flow);

        var first = await handler.Handle(new ProcessEbillWebhookCommand("slug", Signed(flow, Delivered)), default);
        var replay = await handler.Handle(new ProcessEbillWebhookCommand("slug", Signed(flow, Delivered)), default);

        Assert.Equal("applied", Assert.Single(first.Events).Outcome);
        Assert.Equal(ProcessEbillWebhookCommandHandler.Duplicate, Assert.Single(replay.Events).Outcome);
        Assert.Equal(EbillTransmissionStatuses.DeliveredToEbanking, sent.Status);
        var entry = Assert.Single(flow.Ledger.Items);
        Assert.Equal(("e1", (Guid?)sent.Id), (entry.WebhookEventId, entry.TransmissionId));
    }

    [Theory]
    [InlineData("nope")]
    [InlineData("[]")]
    [InlineData(/*lang=json,strict*/ """{"events":[]}""")]
    [InlineData(/*lang=json,strict*/ """{"events":[1]}""")]
    [InlineData(/*lang=json,strict*/ """{"event_id":"e1","type":"unheard_of","six_transaction_id":"TX-1"}""")]
    public async Task Call_WithAnUnreadableBodyIsRefused(string body)
    {
        var flow = Arrange(out _);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(
            () => Handler(flow).Handle(new ProcessEbillWebhookCommand("slug", Signed(flow, body)), default));

        Assert.Equal(EbillErrors.PayloadUnreadable, error.Code);
    }

    [Fact]
    public async Task Call_IsRefusedForAnUnknownAddressSignatureOrTransaction()
    {
        var flow = Arrange(out _);

        var address = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => Handler(flow, found: false).Handle(new ProcessEbillWebhookCommand("slug", Signed(flow, Delivered)), default));
        var signature = await Assert.ThrowsAsync<UnauthenticatedException>(
            () => Handler(flow).Handle(new ProcessEbillWebhookCommand("slug", new EbillWebhookCall(Encoding.UTF8.GetBytes(Delivered))), default));
        var transaction = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => Handler(flow).Handle(new ProcessEbillWebhookCommand("slug", Signed(flow, Delivered.Replace("TX-1", "TX-0", StringComparison.Ordinal))), default));
        flow.Setting.SetDelivery(enabled: false, autoSend: false, attachCourtesyPdf: false, flow.Setting.DefaultEbinterfaceVersion);
        var disabled = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => Handler(flow).Handle(new ProcessEbillWebhookCommand("slug", Signed(flow, Delivered)), default));

        Assert.Equal(
            (EbillErrors.UnknownWebhook, EbillErrors.InvalidSignature, EbillErrors.UnknownTransaction, EbillErrors.UnknownWebhook),
            (address.Code, signature.Code, transaction.Code, disabled.Code));
    }

    [Fact]
    public void Hmac_AcceptsAnOptionalFreshTimestamp()
    {
        var flow = Arrange(out _);
        var body = Encoding.UTF8.GetBytes(Delivered);
        var bare = new EbillWebhookCall(body) { Signature = Hex(body) };
        var stale = Signed(flow, Delivered, flow.Eb.Now.AddHours(-1));

        Assert.True(IsGenuine(flow, bare));
        Assert.True(IsGenuine(flow, Signed(flow, Delivered)));
        Assert.False(IsGenuine(flow, stale));
        Assert.False(IsGenuine(flow, bare with { Timestamp = "x" }));
        Assert.False(IsGenuine(flow, bare with { Signature = "sha256=00" }));
        Assert.False(EbillWebhookVerifier.IsGenuine(flow.Setting, string.Empty, bare, flow.Eb.Now, flow.Eb.Options));
    }

    [Fact]
    public void Jws_AcceptsOnlyHs256OverTheBody()
    {
        var flow = Arrange(out _);
        flow.Setting.SetWebhook(EbillWebhookAuthModes.JwsHs256, mtlsFingerprint: null);
        var body = Encoding.UTF8.GetBytes(Delivered);
        var header = Base64Url.EncodeToString(/*lang=json,strict*/ """{"alg":"HS256"}"""u8);
        var payload = Base64Url.EncodeToString(body);
        var signature = Base64Url.EncodeToString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(header + "." + payload)));

        bool Genuine(string jws) => IsGenuine(flow, new EbillWebhookCall(body) { Jws = jws });

        Assert.True(Genuine($"{header}.{payload}.{signature}"));
        Assert.True(Genuine($"{header}..{signature}"));
        Assert.False(Genuine($"{header}.b3RoZXI.{signature}"));
        Assert.False(Genuine($"{Base64Url.EncodeToString(/*lang=json,strict*/ """{"alg":"none"}"""u8)}.{payload}."));
        Assert.False(Genuine($"!!.{payload}.{signature}"));
        Assert.False(Genuine("one.two"));
    }

    [Fact]
    public void MutualTls_NeedsTheTrustSwitchAndThePinnedCertificate()
    {
        var flow = Arrange(out _);
        flow.Setting.SetWebhook(EbillWebhookAuthModes.MutualTls, "AB:CD:EF");
        var call = new EbillWebhookCall(Encoding.UTF8.GetBytes(Delivered)) { ClientVerify = "SUCCESS", ClientFingerprint = "abcdef" };

        var untrusted = IsGenuine(flow, call);
        flow.Eb.Options.TrustMtlsProxyHeaders = true;

        Assert.False(untrusted);
        Assert.True(IsGenuine(flow, call));
        Assert.False(IsGenuine(flow, call with { ClientVerify = "FAILED" }));
        Assert.False(IsGenuine(flow, call with { ClientFingerprint = "00" }));
    }

    [Fact]
    public void Mapper_ReadsTheAliasesAndRejectsIncompleteNotifications()
    {
        var now = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc);
        var mapped = EbillNotificationMapper.Map(
            Parse(/*lang=json,strict*/ """{"eventId":7,"eventType":"DECLINED","reasonCode":"X","reasonText":"no","timestamp":"1767225600","paymentDate":"2026-04-01"}"""),
            "TX-1",
            now)!;

        Assert.Equal(("7", EbillNotificationTypes.Rejected, "TX-1", "X", "no"), (mapped.EventId, mapped.Type, mapped.TransactionId, mapped.RejectionCode, mapped.RejectionReason));
        Assert.Equal(new DateOnly(2026, 4, 1), mapped.ScheduledPaymentDate);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1_767_225_600).UtcDateTime, mapped.OccurredAt);
        Assert.Equal(now, EbillNotificationMapper.Map(Parse(/*lang=json,strict*/ """{"id":"a","status":"paid","occurred_at":"soon"}"""), "TX-1", now)!.OccurredAt);
        Assert.Null(EbillNotificationMapper.Map(Parse(/*lang=json,strict*/ """{"id":"a","status":"paid"}"""), fallbackTransactionId: null, now));
        Assert.Null(EbillNotificationMapper.Map(Parse(/*lang=json,strict*/ """{"status":"paid"}"""), "TX-1", now));
        Assert.Null(EbillNotificationMapper.Map(Parse(/*lang=json,strict*/ """{"id":"a"}"""), "TX-1", now));
    }

    private static JsonObject Parse(string json) => JsonNode.Parse(json)!.AsObject();

    private static SwissEbillFlow Arrange(out EbillTransmission sent)
    {
        var flow = new SwissEbillFlow();
        flow.Setting.AssignTenant(flow.Tenant.Id);
        flow.Setting.StoreWebhookSecret(SwissEbillHarness.Prefix + Secret);
        sent = flow.AddTransmission(EbillTransmissionStatuses.Transmitted);
        return flow;
    }

    private static string Hex(byte[] data) => Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), data));

    private static EbillWebhookCall Signed(SwissEbillFlow flow, string body, DateTime? at = null)
    {
        var timestamp = new DateTimeOffset(at ?? flow.Eb.Now).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        return new EbillWebhookCall(Encoding.UTF8.GetBytes(body))
        {
            Signature = "sha256=" + Hex(Encoding.UTF8.GetBytes(timestamp + "." + body)),
            Timestamp = timestamp,
        };
    }

    private static bool IsGenuine(SwissEbillFlow flow, EbillWebhookCall call) =>
        EbillWebhookVerifier.IsGenuine(flow.Setting, Secret, call, flow.Eb.Now, flow.Eb.Options);

    private static ProcessEbillWebhookCommandHandler Handler(SwissEbillFlow flow, bool found = true)
    {
        IReadOnlyList<EbillSetting> rows = found ? [flow.Setting] : [];
        var issuers = new Mock<ICrossTenantReader<EbillSetting>>();
        _ = issuers.Setup(i => i.ListAsync(It.IsAny<Expression<Func<EbillSetting, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(rows);
        return new ProcessEbillWebhookCommandHandler(
            issuers.Object,
            flow.Transmissions,
            flow.Ledger,
            flow.Lifecycle,
            flow.Eb.Secrets.Object,
            Mock.Of<ITenantProvider>(),
            flow.Eb.Clock.Object,
            Options.Create(flow.Eb.Options),
            flow.Eb.UnitOfWork.Object);
    }
}
