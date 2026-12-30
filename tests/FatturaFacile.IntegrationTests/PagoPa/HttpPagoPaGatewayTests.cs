// <copyright file="HttpPagoPaGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Infrastructure.PagoPa;
using FatturaFacile.IntegrationTests.Networking;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.PagoPa;

/// <summary>The client of the GPD and App IO services against a scripted handler.</summary>
public sealed class HttpPagoPaGatewayTests
{
    private const string Unreachable = "The services cannot be reached.";
    private const string NotConfigured = "The PagoPA services are not configured.";

    private static readonly PagoPaGatewayTarget Target = new(Guid.Empty, "https://gpd.example.test/api/", "gpd-key", "io-key");

    [Theory]
    [InlineData("""{"description":"GPD ready","environment":"uat"}""", "GPD ready", "uat")]
    [InlineData("""{"message":"pong","description":" "}""", "pong", null)]
    [InlineData("[1]", "OK", null)]
    [InlineData("not json", "OK", null)]
    public async Task TestConnection_ReportsWhatTheServiceAnswers(string body, string message, string? environment)
    {
        string? key = null;
        var handler = new RoutedHttpHandler(request =>
        {
            key = request.Headers.GetValues("Ocp-Apim-Subscription-Key").Single();
            return Answer(HttpStatusCode.OK, body);
        });

        var result = await Gateway(handler).TestConnectionAsync(Target, default);

        Assert.Equal((true, true, message, environment), (result.Reachable, result.Authenticated, result.Message, result.Environment));
        Assert.True(result.LatencyMs >= 0);
        Assert.Equal("gpd-key", key);
        Assert.Equal(["GET https://gpd.example.test/api/info"], handler.Requests);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, """{"detail":"bad key"}""", "The services answered HTTP 401: bad key")]
    [InlineData(HttpStatusCode.InternalServerError, "", "The services answered HTTP 500.")]
    [InlineData(HttpStatusCode.MovedPermanently, "{}", "The services answered HTTP 301.")]
    public async Task TestConnection_ARefusalIsReachableButNotAuthenticated(HttpStatusCode status, string body, string message)
    {
        var handler = new RoutedHttpHandler(_ => Answer(status, body));

        var result = await Gateway(handler).TestConnectionAsync(Target, default);

        Assert.Equal((true, false, message), (result.Reachable, result.Authenticated, result.Message));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData("http://gpd.example.test")]
    [InlineData("gpd")]
    public async Task TestConnection_WithoutAnHttpsAddressCallsNothing(string? url)
    {
        var handler = new RoutedHttpHandler(_ => Answer(HttpStatusCode.OK, "{}"));

        var result = await Gateway(handler).TestConnectionAsync(Target with { GpdBaseUrl = url }, default);

        Assert.Equal((false, false, NotConfigured), (result.Reachable, result.Authenticated, result.Message));
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TestConnection_ATransportFailureIsUnreachable(bool timeout)
    {
        var handler = new RoutedHttpHandler(_ => throw (timeout ? new TaskCanceledException() : new HttpRequestException("10.0.0.1 refused")));

        var result = await Gateway(handler).TestConnectionAsync(Target, default);

        Assert.Equal((false, Unreachable), (result.Reachable, result.Message));
    }

    [Fact]
    public async Task TestConnection_ACancelledCallStaysCancelled()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Gateway(AsyncHandler.Silent()).TestConnectionAsync(Target, cancelled.Token));
    }

    [Theory]
    [InlineData("""{"iupd":"GPD-9"}""", "GPD-9")]
    [InlineData("{}", "IUPD-1")]
    public async Task Publish_PostsTheDebtPosition(string body, string externalId)
    {
        var handler = new RoutedHttpHandler(_ => Answer(HttpStatusCode.Created, body));
        var due = new DateOnly(2026, 3, 31);
        var request = new PagoPaPublishRequest(
            "IUPD-1",
            "IT123",
            "Creditor",
            "station",
            "Debtor",
            "RSSMRA",
            "Invoice 7",
            due,
            new DateOnly(2026, 4, 30),
            [
                new PagoPaPublishPayment("IUV1", "NAV1", 1000, due, [new PagoPaTransferLine("IT60 X054 2811", "Main", "9/01", 900), new PagoPaTransferLine("IT02", null, "9/02", 100)]),
                new PagoPaPublishPayment("IUV2", "NAV2", 500, due, []),
            ]);

        var receipt = await Gateway(handler).PublishAsync(Target, request, default);

        Assert.Equal((externalId, Clock.Now.UtcDateTime), (receipt.ExternalId, receipt.PublishedAt));
        Assert.Equal(["POST https://gpd.example.test/api/organizations/IT123/debtpositions?toPublish=true"], handler.Requests);
        using var json = JsonDocument.Parse(handler.LastBody!);
        var option = json.RootElement.GetProperty("paymentOption")[0];
        Assert.Equal("Invoice 7", option.GetProperty("description").GetString());
        Assert.True(option.GetProperty("isPartialPayment").GetBoolean());
        Assert.Equal("2026-03-31T23:59:59", option.GetProperty("dueDate").GetString());
        Assert.Equal("2026-04-30T23:59:59", option.GetProperty("retentionDate").GetString());
        var transfers = option.GetProperty("transfer");
        Assert.Equal(("1", "Main", "IT60X0542811"), (transfers[0].GetProperty("idTransfer").GetString(), transfers[0].GetProperty("remittanceInformation").GetString(), transfers[0].GetProperty("iban").GetString()));
        Assert.Equal("Invoice 7", transfers[1].GetProperty("remittanceInformation").GetString());
    }

    [Fact]
    public async Task Publish_FallsBackToTheDebtorNameAndTheDueDate()
    {
        var handler = new RoutedHttpHandler(_ => Answer(HttpStatusCode.OK, "{}"));
        var due = new DateOnly(2026, 3, 31);
        var request = new PagoPaPublishRequest(
            "IUPD-2",
            "123",
            "Creditor",
            "station",
            "Debtor",
            null,
            null,
            due,
            null,
            [new PagoPaPublishPayment("IUV1", "NAV1", 1000, due, [new PagoPaTransferLine("IT02", null, "9/01", 1000)])]);

        _ = await Gateway(handler).PublishAsync(Target, request, default);

        using var json = JsonDocument.Parse(handler.LastBody!);
        var option = json.RootElement.GetProperty("paymentOption")[0];
        Assert.False(option.GetProperty("isPartialPayment").GetBoolean());
        Assert.Equal("Debtor", option.GetProperty("description").GetString());
        Assert.Equal("Debtor", option.GetProperty("transfer")[0].GetProperty("remittanceInformation").GetString());
        Assert.Equal("2026-03-31T23:59:59", option.GetProperty("retentionDate").GetString());
    }

    [Theory]
    [InlineData(HttpStatusCode.UnprocessableEntity, """{"title":"Invalid","message":"wrong iban"}""", "Invalid", "wrong iban")]
    [InlineData(HttpStatusCode.TooManyRequests, """{"code":"throttled"}""", "throttled", "429")]
    public async Task Publish_ARefusalCarriesTheStatusAndTheCode(HttpStatusCode status, string body, string code, string message)
    {
        var handler = new RoutedHttpHandler(_ => Answer(status, body));
        var due = new DateOnly(2026, 3, 31);
        var request = new PagoPaPublishRequest("I", "123", "C", "S", "D", null, null, due, null, []);

        var failure = await Assert.ThrowsAsync<PagoPaGatewayException>(() => Gateway(handler).PublishAsync(Target, request, default));

        Assert.Equal(((int?)status, code, false), (failure.GatewayStatus, failure.GatewayCode, failure.IsNetworkFailure));
        Assert.Contains(message, failure.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(HttpStatusCode.OK)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task Cancel_APositionThatIsGoneCountsAsWithdrawn(HttpStatusCode status)
    {
        var handler = new RoutedHttpHandler(_ => Answer(status, string.Empty));

        var failure = await Record.ExceptionAsync(() => Gateway(handler).CancelAsync(Target, "123", "I-1", default));

        Assert.Null(failure);
        Assert.Equal(["DELETE https://gpd.example.test/api/organizations/123/debtpositions/I-1"], handler.Requests);
    }

    [Theory]
    [InlineData(HttpStatusCode.Continue)]
    [InlineData(HttpStatusCode.Conflict)]
    public async Task Cancel_AnyOtherAnswerFails(HttpStatusCode status)
    {
        var handler = new RoutedHttpHandler(_ => Answer(status, "{}"));

        var failure = await Assert.ThrowsAsync<PagoPaGatewayException>(() => Gateway(handler).CancelAsync(Target, "123", "I", default));

        Assert.Equal((int)status, failure.GatewayStatus);
    }

    [Fact]
    public async Task Notify_PostsTheMessageToAppIo()
    {
        var handler = new RoutedHttpHandler(_ => Answer(HttpStatusCode.Created, """{"id":"msg-1"}"""));

        var receipt = await Gateway(handler).NotifyAppIoAsync(Target, Message(), default);

        Assert.Equal(("msg-1", Clock.Now.UtcDateTime), (receipt.MessageId, receipt.SentAt));
        Assert.Equal(["POST https://io.example.test/api/messages"], handler.Requests);
        using var json = JsonDocument.Parse(handler.LastBody!);
        var content = json.RootElement.GetProperty("content");
        Assert.Equal("RSSMRA", json.RootElement.GetProperty("fiscal_code").GetString());
        Assert.Equal("2026-03-31T23:59:59Z", content.GetProperty("due_date").GetString());
        Assert.Equal("NAV1", content.GetProperty("payment_data").GetProperty("notice_number").GetString());
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, "{}", 502)]
    [InlineData(HttpStatusCode.BadRequest, "{}", 400)]
    public async Task Notify_WithoutAMessageIdOrWithARefusalFails(HttpStatusCode status, string body, int expected)
    {
        var handler = new RoutedHttpHandler(_ => Answer(status, body));

        var failure = await Assert.ThrowsAsync<PagoPaGatewayException>(() => Gateway(handler).NotifyAppIoAsync(Target, Message(), default));

        Assert.Equal(expected, failure.GatewayStatus);
    }

    [Fact]
    public async Task Notify_ATransportFailureIsANetworkFailure()
    {
        var handler = new RoutedHttpHandler(_ => throw new HttpRequestException("refused"));

        var failure = await Assert.ThrowsAsync<PagoPaGatewayException>(() => Gateway(handler).NotifyAppIoAsync(Target, Message(), default));

        Assert.Equal((Unreachable, "network_error", true), (failure.Message, failure.GatewayCode, failure.IsNetworkFailure));
        Assert.Null(failure.GatewayStatus);
    }

    private static PagoPaAppIoMessage Message() => new("RSSMRA", "service", "Subject", "Body", "NAV1", 1000, new DateOnly(2026, 3, 31));

    private static HttpResponseMessage Answer(HttpStatusCode status, string body) => new(status) { Content = new StringContent(body) };

    private static HttpPagoPaGateway Gateway(HttpMessageHandler handler) =>
        new(new HttpClient(handler), Options.Create(new PagoPaOptions { AppIoBaseUrl = "https://io.example.test/api/" }), new Clock());
}
