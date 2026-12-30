// <copyright file="StripePaymentLinkGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the handlers live as long as the test.

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Infrastructure.Integrations;
using FatturaFacile.IntegrationTests.Ecommerce;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Integrations;

/// <summary>
/// The Stripe Checkout gateway against a scripted handler: payment pages, refusals and signed webhooks.
/// </summary>
public sealed class StripePaymentLinkGatewayTests
{
    private const string Secret = "whsec_test";

    private const string Refused = "Stripe refused the payment link.";

    private static readonly DateTimeOffset Now = new(2026, 5, 6, 12, 0, 0, TimeSpan.Zero);

    private static readonly PaymentGatewayCredentials Credentials = new("sk_test", Secret);

    private static readonly PaymentGatewayRequest Request = new(
        Guid.NewGuid(), 12.345m, "EUR", "Invoice 7", PaymentLinkMethods.Card, "https://app.test/");

    [Fact]
    public async Task APage_IsCreatedWithTheAmountInCents()
    {
        var handler = new RoutedHttpHandler(_ => Reply(HttpStatusCode.OK, "{\"id\":\"cs_1\",\"url\":\"https://pay.test/cs_1\"}"));
        var gateway = Gateway(handler);

        var page = await gateway.CreatePageAsync(Request, Credentials, default);
        var withMethod = handler.LastBody!;
        _ = await gateway.CreatePageAsync(Request with { PaymentMethod = null }, Credentials, default);

        Assert.Equal(new PaymentGatewayPage("cs_1", "https://pay.test/cs_1"), page);
        Assert.Equal(PaymentProviders.Stripe, gateway.Name);
        Assert.Contains(PaymentLinkMethods.Twint, gateway.SupportedMethods);
        Assert.Equal("POST https://api.stripe.com/v1/checkout/sessions", handler.Requests[0]);
        Assert.Equal(Convert.ToBase64String(Encoding.UTF8.GetBytes("sk_test:")), handler.LastAuthorization?.Parameter);
        Assert.Contains("unit_amount%5D=1235", withMethod, StringComparison.Ordinal);
        Assert.Contains("payment_method_types%5B0%5D=card", withMethod, StringComparison.Ordinal);
        Assert.Contains("currency%5D=eur", withMethod, StringComparison.Ordinal);
        Assert.DoesNotContain("payment_method_types", handler.LastBody, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(PaymentLinkMethods.Twint)]
    [InlineData(PaymentLinkMethods.Qr)]
    public async Task AMethodStripeCannotTake_IsRefusedBeforeAnyCall(string method)
    {
        var handler = new RoutedHttpHandler(_ => Reply(HttpStatusCode.OK, "{}"));

        var error = await Assert.ThrowsAsync<PaymentGatewayException>(() => Gateway(handler).CreatePageAsync(Request with { PaymentMethod = method }, Credentials, default));

        Assert.Equal($"Stripe cannot take {method} in EUR.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public async Task WithoutASecretKey_NothingIsSent(string? key)
    {
        var handler = new RoutedHttpHandler(_ => Reply(HttpStatusCode.OK, "{}"));

        var error = await Assert.ThrowsAsync<PaymentGatewayException>(() => Gateway(handler).CreatePageAsync(Request, new PaymentGatewayCredentials(key, null), default));

        Assert.Equal("The Stripe secret key is not configured.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, "{\"error\":{\"code\":\"api_key_invalid\"}}", "Stripe refused the payment link (api_key_invalid).")]
    [InlineData(HttpStatusCode.BadRequest, "{\"error\":{}}", Refused)]
    [InlineData(HttpStatusCode.BadRequest, "{}", Refused)]
    [InlineData(HttpStatusCode.BadRequest, "[]", Refused)]
    [InlineData(HttpStatusCode.BadGateway, "<html>", Refused)]
    [InlineData(HttpStatusCode.OK, "{\"url\":\"https://pay.test\"}", Refused)]
    [InlineData(HttpStatusCode.OK, "{\"id\":\"cs_1\"}", Refused)]
    [InlineData(HttpStatusCode.OK, "<html>", "Stripe cannot be reached.")]
    public async Task UnusableAnswers_AreReported(HttpStatusCode status, string body, string message)
    {
        var gateway = Gateway(new RoutedHttpHandler(_ => Reply(status, body)));

        var error = await Assert.ThrowsAsync<PaymentGatewayException>(() => gateway.CreatePageAsync(Request, Credentials, default));

        Assert.Equal(message, error.Message);
    }

    [Fact]
    public async Task TransportFailures_AreReportedAsUnreachable_UnlessTheCallerCancelled()
    {
        foreach (var failure in new Exception[] { new HttpRequestException("down"), new IOException("broken"), new OperationCanceledException() })
        {
            var error = await Assert.ThrowsAsync<PaymentGatewayException>(() => Gateway(new RoutedHttpHandler(_ => throw failure)).CreatePageAsync(Request, Credentials, default));

            Assert.Equal("Stripe cannot be reached.", error.Message);
        }

        _ = await Assert.ThrowsAsync<NotSupportedException>(() => Gateway(new RoutedHttpHandler(_ => throw new NotSupportedException())).CreatePageAsync(Request, Credentials, default));
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Gateway(new RoutedHttpHandler(_ => throw new OperationCanceledException())).CreatePageAsync(Request, Credentials, cancelled.Token));
    }

    [Theory]
    [InlineData("checkout.session.completed")]
    [InlineData("checkout.session.async_payment_succeeded")]
    public void APaidSession_IsConfirmed(string type)
    {
        var body = "{\"id\":\"evt_1\",\"type\":\"" + type + "\",\"data\":{\"object\":{\"id\":\"cs_1\",\"payment_status\":\"paid\",\"amount_total\":1235,\"currency\":\"chf\"}}}";

        var confirmation = Gateway().ReadWebhook(body, Signature(body), Credentials);

        Assert.Equal(new PaymentConfirmation("evt_1", "cs_1", 12.35m, "CHF", Paid: true), confirmation);
    }

    [Fact]
    public void AStringAmountWithoutCurrency_IsStillRead_AndAnExtraSignatureIsTolerated()
    {
        const string body = /*lang=json,strict*/ """{"id":"evt_1","type":"checkout.session.completed","data":{"object":{"id":"cs_1","payment_status":"paid","amount_total":"200"}}}""";

        var confirmation = Gateway().ReadWebhook(body, "v1=old, v0=x, junk, " + Signature(body), Credentials);

        Assert.Equal(new PaymentConfirmation("evt_1", "cs_1", 2m, string.Empty, Paid: true), confirmation);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("{\"id\":\"e\",\"type\":\"payment_intent.created\"}")]
    [InlineData("{\"type\":\"checkout.session.completed\"}")]
    [InlineData("{\"id\":\"e\",\"type\":\"checkout.session.completed\"}")]
    [InlineData("{\"id\":\"e\",\"type\":\"checkout.session.completed\",\"data\":5}")]
    [InlineData("{\"id\":\"e\",\"type\":\"checkout.session.completed\",\"data\":{}}")]
    [InlineData("{\"id\":\"e\",\"type\":\"checkout.session.completed\",\"data\":{\"object\":{\"payment_status\":\"unpaid\"}}}")]
    [InlineData("{\"id\":\"e\",\"type\":\"checkout.session.completed\",\"data\":{\"object\":{\"payment_status\":\"paid\"}}}")]
    [InlineData("{\"id\":\"e\",\"type\":\"checkout.session.completed\",\"data\":{\"object\":{\"payment_status\":\"paid\",\"id\":\"cs\"}}}")]
    public void OtherEvents_ConfirmNothing(string body) => Assert.Null(Gateway().ReadWebhook(body, Signature(body), Credentials));

    [Fact]
    public void UnsignedStaleOrForgedDeliveries_AreRefused()
    {
        const string body = "{}";
        var gateway = Gateway();
        var now = Now.ToUnixTimeSeconds();
        var headers = new[]
        {
            null,
            string.Empty,
            "v1=abc",
            "t=later,v1=abc",
            string.Create(CultureInfo.InvariantCulture, $"t={now}"),
            string.Create(CultureInfo.InvariantCulture, $"t={now},v1=abc"),
            Signature(body, now - 301),
            Signature(body, now + 301),
        };

        foreach (var header in headers)
        {
            var error = Assert.Throws<PaymentGatewayException>(() => gateway.ReadWebhook(body, header, Credentials));
            Assert.Equal("Invalid webhook signature.", error.Message);
        }

        _ = Assert.Throws<PaymentGatewayException>(() => gateway.ReadWebhook(body, Signature(body), new PaymentGatewayCredentials("sk", null)));
    }

    [Fact]
    public async Task Arguments_AreRequired()
    {
        var gateway = Gateway();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.CreatePageAsync(null!, Credentials, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.CreatePageAsync(Request, null!, default));
        _ = Assert.Throws<ArgumentNullException>(() => gateway.ReadWebhook(null!, "x", Credentials));
        _ = Assert.Throws<ArgumentNullException>(() => gateway.ReadWebhook("{}", "x", null!));
    }

    private static StripePaymentLinkGateway Gateway(HttpMessageHandler? handler = null) =>
        new(new ScriptedClients(handler ?? new RoutedHttpHandler(_ => Reply(HttpStatusCode.NotFound, "{}"))), new FixedTimeProvider(Now));

    private static HttpResponseMessage Reply(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static string Signature(string body, long? timestamp = null)
    {
        var at = timestamp ?? Now.ToUnixTimeSeconds();
        var digest = HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{at}.{body}")));
        return string.Create(CultureInfo.InvariantCulture, $"t={at},v1={Convert.ToHexStringLower(digest)}");
    }
}
