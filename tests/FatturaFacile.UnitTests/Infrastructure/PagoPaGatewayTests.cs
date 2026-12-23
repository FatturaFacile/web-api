// <copyright file="PagoPaGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Infrastructure.PagoPa;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The PagoPA gateways: the HTTP client of the intermediary and of the App IO, the sandbox and the choice between them.</summary>
public sealed class PagoPaGatewayTests
{
    private const string Gpd = "https://gpd.example.test/api/";
    private const string Iban = "IT60 X054 2811 1010 0000 0123 456";

    private static readonly DateTimeOffset Moment = new(2026, 5, 4, 10, 0, 0, TimeSpan.Zero);

    /// <summary>A test of the connection reports what the services say, with the environment.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_TestConnection_ReportsTheAnswer()
    {
        var handler = Answer(HttpStatusCode.OK, /*lang=json,strict*/ """{"description":"GPD is up","environment":"prod"}""");

        var result = await Http(handler).TestConnectionAsync(Target(), default);

        Assert.True(result.IsConnected());
        Assert.Equal("GPD is up", result.Message);
        Assert.Equal("prod", result.Environment);
        var call = Assert.Single(handler.Calls);
        Assert.Equal(HttpMethod.Get, call.Method);
        Assert.Equal("https://gpd.example.test/api/info", call.Uri.ToString());
        Assert.Equal("gpd-key", call.Key);
    }

    /// <summary>An answer that is not JSON still counts as an answer.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_TestConnection_AcceptsAnEmptyAnswer()
    {
        var result = await Http(Answer(HttpStatusCode.OK, string.Empty)).TestConnectionAsync(Target(), default);

        Assert.True(result.IsConnected());
        Assert.Equal("OK", result.Message);
        Assert.Null(result.Environment);
    }

    /// <summary>Services that refuse the key are reachable but not authenticated.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_TestConnection_ReportsARefusedKey()
    {
        var result = await Http(Answer(HttpStatusCode.Unauthorized, /*lang=json,strict*/ """{"detail":"Access denied"}""")).TestConnectionAsync(Target(), default);

        Assert.True(result.Reachable);
        Assert.False(result.Authenticated);
        Assert.False(result.IsConnected());
        Assert.Contains("HTTP 401: Access denied", result.Message, StringComparison.Ordinal);
    }

    /// <summary>Services that are not configured or cannot be reached are reported, not thrown.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_TestConnection_ReportsServicesThatAreNotThere()
    {
        var unconfigured = await Http(Answer(HttpStatusCode.OK, "{}")).TestConnectionAsync(Target(gpd: null), default);
        var insecure = await Http(Answer(HttpStatusCode.OK, "{}")).TestConnectionAsync(Target("http://gpd.example.test"), default);
        var down = await Http(new StubHandler((_, _) => throw new HttpRequestException("connection refused"))).TestConnectionAsync(Target(), default);

        Assert.False(unconfigured.Reachable);
        Assert.Equal("The PagoPA services are not configured.", unconfigured.Message);
        Assert.False(insecure.Reachable);
        Assert.False(down.Reachable);
        Assert.Equal("The services cannot be reached.", down.Message);
        Assert.DoesNotContain("refused", down.Message, StringComparison.Ordinal);
    }

    /// <summary>A debt position is created and published in one call, with the transfers of every payment.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_Publish_SendsThePositionToGpd()
    {
        var handler = Answer(HttpStatusCode.Created, /*lang=json,strict*/ """{"iupd":"IUPD-ACK"}""");

        var receipt = await Http(handler).PublishAsync(Target(), Request(), default);

        Assert.Equal("IUPD-ACK", receipt.ExternalId);
        Assert.Equal(Moment.UtcDateTime, receipt.PublishedAt);
        var call = Assert.Single(handler.Calls);
        Assert.Equal(HttpMethod.Post, call.Method);
        Assert.Equal("https://gpd.example.test/api/organizations/12345678901/debtpositions?toPublish=true", call.Uri.ToString());
        Assert.Equal("gpd-key", call.Key);
        using var body = JsonDocument.Parse(call.Body);
        var root = body.RootElement;
        Assert.Equal("IUPD-1", root.GetProperty("iupd").GetString());
        Assert.Equal("Mario Rossi", root.GetProperty("fullName").GetString());
        var option = root.GetProperty("paymentOption")[0];
        Assert.Equal(5000, option.GetProperty("amount").GetInt64());
        Assert.False(option.GetProperty("isPartialPayment").GetBoolean());
        Assert.Equal("2026-06-30T23:59:59", option.GetProperty("dueDate").GetString());
        Assert.Equal("2026-06-30T23:59:59", option.GetProperty("retentionDate").GetString());
        var transfer = option.GetProperty("transfer")[0];
        Assert.Equal("IT60X0542811101000000123456", transfer.GetProperty("iban").GetString());
        Assert.Equal("Main", transfer.GetProperty("remittanceInformation").GetString());
        Assert.Equal("1", transfer.GetProperty("idTransfer").GetString());
    }

    /// <summary>The installments of a plan are partial payments, and a position without a label uses the reason.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_Publish_MarksTheInstallmentsAsPartialPayments()
    {
        var handler = Answer(HttpStatusCode.OK, "{}");
        var request = Request(2, new DateOnly(2026, 12, 31)) with { Causale = null };
        request = request with
        {
            Payments = [.. request.Payments.Select(p => p with { Transfers = [new PagoPaTransferLine(Iban, Label: null, "primary", p.AmountCents)] })],
        };

        var receipt = await Http(handler).PublishAsync(Target(), request, default);

        Assert.Equal("IUPD-1", receipt.ExternalId);
        using var body = JsonDocument.Parse(handler.Calls[0].Body);
        var options = body.RootElement.GetProperty("paymentOption");
        Assert.Equal(2, options.GetArrayLength());
        Assert.True(options[0].GetProperty("isPartialPayment").GetBoolean());
        Assert.Equal("2026-12-31T23:59:59", options[0].GetProperty("retentionDate").GetString());
        Assert.Equal("Mario Rossi", options[0].GetProperty("transfer")[0].GetProperty("remittanceInformation").GetString());
    }

    /// <summary>A refusal carries the status and the code the services gave, and a failed transport is a network failure.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_Publish_ReportsFailures()
    {
        var refused = await Assert.ThrowsAsync<PagoPaGatewayException>(() =>
            Http(Answer(HttpStatusCode.UnprocessableEntity, /*lang=json,strict*/ """{"detail":"bad position","code":"E1"}""")).PublishAsync(Target(), Request(), default));
        var broken = await Assert.ThrowsAsync<PagoPaGatewayException>(() =>
            Http(Answer(HttpStatusCode.InternalServerError, "<html>oops</html>")).PublishAsync(Target(), Request(), default));
        var down = await Assert.ThrowsAsync<PagoPaGatewayException>(() =>
            Http(new StubHandler((_, _) => throw new HttpRequestException("refused"))).PublishAsync(Target(), Request(), default));
        var slow = await Assert.ThrowsAsync<PagoPaGatewayException>(() =>
            Http(new StubHandler((_, _) => throw new TaskCanceledException())).PublishAsync(Target(), Request(), default));
        var unconfigured = await Assert.ThrowsAsync<PagoPaGatewayException>(() =>
            Http(Answer(HttpStatusCode.OK, "{}")).PublishAsync(Target(gpd: " "), Request(), default));
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        Assert.Equal(422, refused.GatewayStatus);
        Assert.Equal("E1", refused.GatewayCode);
        Assert.Equal("The services answered HTTP 422: bad position", refused.Message);
        Assert.False(refused.IsNetworkFailure);
        Assert.Equal("The services answered HTTP 500.", broken.Message);
        Assert.Null(broken.GatewayCode);
        Assert.True(down.IsNetworkFailure);
        Assert.True(slow.IsNetworkFailure);
        Assert.Equal("not_configured", unconfigured.GatewayCode);
        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Http(new StubHandler((_, _) => throw new TaskCanceledException())).PublishAsync(Target(), Request(), cancelled.Token));
    }

    /// <summary>A message on the App IO goes to the service of the App IO with the key of the creditor.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_NotifyAppIo_SendsTheMessage()
    {
        var handler = Answer(HttpStatusCode.Created, /*lang=json,strict*/ """{"id":"MSG-1"}""");

        var receipt = await Http(handler, "https://io.example.test/v1/").NotifyAppIoAsync(Target(), Message(), default);

        Assert.Equal("MSG-1", receipt.MessageId);
        Assert.Equal(Moment.UtcDateTime, receipt.SentAt);
        var call = Assert.Single(handler.Calls);
        Assert.Equal("https://io.example.test/v1/messages", call.Uri.ToString());
        Assert.Equal("io-key", call.Key);
        using var body = JsonDocument.Parse(call.Body);
        Assert.Equal("RSSMRA80A01H501U", body.RootElement.GetProperty("fiscal_code").GetString());
        var content = body.RootElement.GetProperty("content");
        Assert.Equal("Avviso", content.GetProperty("subject").GetString());
        Assert.Equal("301000000000000141", content.GetProperty("payment_data").GetProperty("notice_number").GetString());
        Assert.Equal(12200, content.GetProperty("payment_data").GetProperty("amount").GetInt64());
        Assert.Equal("2026-06-30T23:59:59Z", content.GetProperty("due_date").GetString());
    }

    /// <summary>The App IO answers without an id, or refuses: both are failures.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_NotifyAppIo_ReportsFailures()
    {
        var noId = await Assert.ThrowsAsync<PagoPaGatewayException>(() => Http(Answer(HttpStatusCode.OK, "{}")).NotifyAppIoAsync(Target(), Message(), default));
        var refused = await Assert.ThrowsAsync<PagoPaGatewayException>(() =>
            Http(Answer(HttpStatusCode.Forbidden, /*lang=json,strict*/ """{"title":"forbidden"}""")).NotifyAppIoAsync(Target(), Message(), default));

        Assert.Equal("invalid_response", noId.GatewayCode);
        Assert.Equal(502, noId.GatewayStatus);
        Assert.Equal(403, refused.GatewayStatus);
        Assert.Equal("forbidden", refused.GatewayCode);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Http(Answer(HttpStatusCode.OK, "{}")).NotifyAppIoAsync(null!, Message(), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Http(Answer(HttpStatusCode.OK, "{}")).NotifyAppIoAsync(Target(), null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Http(Answer(HttpStatusCode.OK, "{}")).PublishAsync(null!, Request(), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Http(Answer(HttpStatusCode.OK, "{}")).PublishAsync(Target(), null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Http(Answer(HttpStatusCode.OK, "{}")).TestConnectionAsync(null!, default));
    }

    /// <summary>A position is withdrawn from GPD with a delete, and a position GPD does not hold counts as withdrawn.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_Cancel_WithdrawsThePosition()
    {
        var handler = Answer(HttpStatusCode.OK, "{}");
        var missing = Answer(HttpStatusCode.NotFound, "{}");

        await Http(handler).CancelAsync(Target(), "12345678901", "IUPD 1", default);
        await Http(missing).CancelAsync(Target(), "12345678901", "IUPD-1", default);

        var call = Assert.Single(handler.Calls);
        Assert.Equal(HttpMethod.Delete, call.Method);
        Assert.Equal("https://gpd.example.test/api/organizations/12345678901/debtpositions/IUPD%201", call.Uri.AbsoluteUri);
        Assert.Equal("gpd-key", call.Key);
        Assert.Single(missing.Calls);
    }

    /// <summary>A refusal, a transport failure and missing services are failures of the gateway, and the arguments are checked.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Http_Cancel_ReportsFailures()
    {
        var refused = await Assert.ThrowsAsync<PagoPaGatewayException>(() =>
            Http(Answer(HttpStatusCode.Conflict, /*lang=json,strict*/ """{"detail":"paid","code":"E9"}""")).CancelAsync(Target(), "12345678901", "IUPD-1", default));
        var down = await Assert.ThrowsAsync<PagoPaGatewayException>(() =>
            Http(new StubHandler((_, _) => throw new HttpRequestException("refused"))).CancelAsync(Target(), "12345678901", "IUPD-1", default));
        var unconfigured = await Assert.ThrowsAsync<PagoPaGatewayException>(() =>
            Http(Answer(HttpStatusCode.OK, "{}")).CancelAsync(Target(gpd: null), "12345678901", "IUPD-1", default));

        Assert.Equal(409, refused.GatewayStatus);
        Assert.Equal("E9", refused.GatewayCode);
        Assert.True(down.IsNetworkFailure);
        Assert.Equal("not_configured", unconfigured.GatewayCode);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Http(Answer(HttpStatusCode.OK, "{}")).CancelAsync(null!, "12345678901", "IUPD-1", default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Http(Answer(HttpStatusCode.OK, "{}")).CancelAsync(Target(), null!, "IUPD-1", default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Http(Answer(HttpStatusCode.OK, "{}")).CancelAsync(Target(), "12345678901", null!, default));
    }

    /// <summary>The sandbox withdraws anything it is given.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Sandbox_Cancel_Succeeds()
    {
        var sandbox = new SandboxPagoPaGateway(new FixedClock(Moment));

        await sandbox.CancelAsync(Target(), "12345678901", "IUPD-1", default);

        await Assert.ThrowsAsync<ArgumentNullException>(() => sandbox.CancelAsync(Target(), "12345678901", null!, default));
    }

    /// <summary>The sandbox accepts a position, derives its identifiers from the request, and refuses the markers it documents.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Sandbox_AcceptsAndRefusesDeterministically()
    {
        var sandbox = new SandboxPagoPaGateway(new FixedClock(Moment));

        var connection = await sandbox.TestConnectionAsync(Target(), default);
        var first = await sandbox.PublishAsync(Target(), Request(), default);
        var second = await sandbox.PublishAsync(Target(), Request(), default);
        var other = await sandbox.PublishAsync(Target(), Request() with { Iupd = "IUPD-2" }, default);
        var io = await sandbox.NotifyAppIoAsync(Target(), Message(), default);
        var rejected = await Assert.ThrowsAsync<PagoPaGatewayException>(() => sandbox.PublishAsync(Target(), Request() with { DebtorName = "Mr REJECT" }, default));
        var unknown = await Assert.ThrowsAsync<PagoPaGatewayException>(() => sandbox.NotifyAppIoAsync(Target(), Message() with { FiscalCode = "RSSMRA80A01H501X" }, default));

        Assert.True(connection.IsConnected());
        Assert.Equal("sandbox", connection.Environment);
        Assert.Equal(first, second);
        Assert.NotEqual(first.ExternalId, other.ExternalId);
        Assert.StartsWith("SBX-", first.ExternalId, StringComparison.Ordinal);
        Assert.Equal(Moment.UtcDateTime, first.PublishedAt);
        Assert.StartsWith("SBX-IO-", io.MessageId, StringComparison.Ordinal);
        Assert.Equal(SandboxPagoPaGateway.RejectedDebtor, "reject");
        Assert.Equal(422, rejected.GatewayStatus);
        Assert.Equal("recipient_not_found", unknown.GatewayCode);
        Assert.NotNull(new SandboxPagoPaGateway());
        await Assert.ThrowsAsync<ArgumentNullException>(() => sandbox.PublishAsync(Target(), null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => sandbox.NotifyAppIoAsync(Target(), null!, default));
    }

    /// <summary>The simulator is used only where the installation allows it, and the HTTP client of the intermediary always.</summary>
    [Fact]
    public void Resolver_PicksTheGatewayOfTheProvider()
    {
        var http = Http(Answer(HttpStatusCode.OK, "{}"));
        var sandbox = new SandboxPagoPaGateway();
        var allowed = new PagoPaGatewayResolver(http, sandbox, Options.Create(new PagoPaOptions { AllowSandbox = true }));
        var denied = new PagoPaGatewayResolver(http, sandbox, Options.Create(new PagoPaOptions { AllowSandbox = false }));
        var unset = new PagoPaGatewayResolver(http, sandbox, Options.Create(new PagoPaOptions()));

        Assert.Same(sandbox, allowed.For(PagoPaProviders.Sandbox));
        Assert.Same(http, allowed.For(PagoPaProviders.Http));
        Assert.Same(http, denied.For(PagoPaProviders.Http));
        Assert.Equal("pagopa_sandbox_not_allowed", Assert.Throws<BusinessRuleViolationException>(() => denied.For(PagoPaProviders.Sandbox)).Code);
        Assert.Throws<BusinessRuleViolationException>(() => unset.For(PagoPaProviders.Sandbox));
        Assert.Throws<ArgumentNullException>(() => allowed.For(null!));
    }

    /// <summary>The target of a configuration carries the revealed keys, and a key that cannot be revealed is empty.</summary>
    [Fact]
    public void Connection_RevealsTheSecretsOfTheConfiguration()
    {
        var protector = new Mock<ISecretProtector>();
        _ = protector.Setup(p => p.Unprotect("stored-key")).Returns("gpd-key");
        _ = protector.Setup(p => p.Unprotect("stored-io")).Throws<System.Security.Cryptography.CryptographicException>();
        var config = new PagoPaIntermediaryConfig { GpdBaseUrl = Gpd, ApiKey = "stored-key", AppIoApiKey = "stored-io" };

        var target = PagoPaConfigConnection.Target(config, protector.Object);
        var bare = PagoPaConfigConnection.Target(new PagoPaIntermediaryConfig(), protector.Object);

        Assert.Equal(config.Id, target.ConfigId);
        Assert.Equal(Gpd, target.GpdBaseUrl);
        Assert.Equal("gpd-key", target.ApiKey);
        Assert.Equal(string.Empty, target.AppIoApiKey);
        Assert.Equal(string.Empty, bare.ApiKey);
        Assert.Throws<ArgumentNullException>(() => PagoPaConfigConnection.Target(null!, protector.Object));
    }

    /// <summary>The exception of the gateway keeps what it was given.</summary>
    [Fact]
    public void GatewayException_KeepsItsDetails()
    {
        var inner = new InvalidOperationException("cause");

        Assert.Equal("The PagoPA gateway failed.", new PagoPaGatewayException().Message);
        Assert.Equal("text", new PagoPaGatewayException("text").Message);
        Assert.Same(inner, new PagoPaGatewayException("text", inner).InnerException);
        Assert.Null(new PagoPaGatewayException("text").GatewayStatus);
    }

    private static PagoPaGatewayTarget Target(string? gpd = Gpd) => new(Guid.NewGuid(), gpd, "gpd-key", "io-key");

    private static PagoPaPublishRequest Request(int payments = 1, DateOnly? validity = null) => new(
        "IUPD-1",
        "12345678901",
        "Creditor SRL",
        "STATION01",
        "Mario Rossi",
        "RSSMRA80A01H501U",
        "Invoice 12",
        new DateOnly(2026, 6, 30),
        validity,
        [.. Enumerable.Range(1, payments).Select(Payment)]);

    private static PagoPaPublishPayment Payment(int n) => new(
        "0000000000000" + n.ToString("D2", CultureInfo.InvariantCulture),
        "30100000000000014" + n.ToString(CultureInfo.InvariantCulture),
        5000,
        new DateOnly(2026, 6, 30),
        [new PagoPaTransferLine(Iban, "Main", "primary", 5000)]);

    private static PagoPaAppIoMessage Message() =>
        new("RSSMRA80A01H501U", "SERVICE", "Avviso", "Text of the message", "301000000000000141", 12200, new DateOnly(2026, 6, 30));

    private static StubHandler Answer(HttpStatusCode status, string body) => new((_, _) => new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") });

    private static HttpPagoPaGateway Http(StubHandler handler, string? appIo = null)
    {
        var options = new PagoPaOptions();
        if (appIo is not null)
        {
            options.AppIoBaseUrl = appIo;
        }

        return new HttpPagoPaGateway(new HttpClient(handler), Options.Create(options), new FixedClock(Moment));
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class StubHandler(Func<HttpRequestMessage, string, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<(HttpMethod Method, Uri Uri, string? Key, string Body)> Calls { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            var key = request.Headers.TryGetValues("Ocp-Apim-Subscription-Key", out var values) ? values.Single() : null;
            Calls.Add((request.Method, request.RequestUri!, key, body));
            return respond(request, body);
        }
    }
}
