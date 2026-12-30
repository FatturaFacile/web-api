// <copyright file="PaymentGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Infrastructure.Integrations;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Integrations;

/// <summary>The payment drivers without any network.</summary>
public sealed class PaymentGatewayTests
{
    private const string Secret = "whsec_unit";

    private static readonly DateTimeOffset Now = new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

    /// <summary>The local stand-in exists only where the host allows it.</summary>
    [Fact]
    public void Resolver_HidesTheLocalProviderOutsideDevelopment()
    {
        var gateway = new LocalPaymentLinkGateway();
        var closed = new PaymentGatewayResolver([gateway], Options.Create(new PaymentGatewayOptions()));
        var open = new PaymentGatewayResolver([gateway], Options.Create(new PaymentGatewayOptions { AllowLocalProvider = true }));

        Assert.Null(closed.Find(PaymentProviders.Local));
        Assert.Empty(closed.Providers());
        Assert.Same(gateway, open.Find(PaymentProviders.Local));
        Assert.Null(open.Find("unknown"));
    }

    /// <summary>The local driver checks the signature before it reads anything.</summary>
    [Fact]
    public void Local_ReadsOnlySignedBodies()
    {
        var gateway = new LocalPaymentLinkGateway();
        var credentials = new PaymentGatewayCredentials(SecretKey: null, Secret);
        const string body = /*lang=json,strict*/ "{\"reference\":\"r1\",\"amount\":\"12.50\",\"currency\":\"chf\",\"status\":\"failed\"}";

        var read = gateway.ReadWebhook(body, LocalPaymentLinkGateway.Sign(body, Secret), credentials)!;

        Assert.Equal(12.50m, read.Amount);
        Assert.Equal("CHF", read.Currency);
        Assert.False(read.Paid);
        Assert.StartsWith("local_", read.EventId, StringComparison.Ordinal);
        Assert.Null(gateway.ReadWebhook("[]", LocalPaymentLinkGateway.Sign("[]", Secret), credentials));
        Assert.Null(gateway.ReadWebhook("x", LocalPaymentLinkGateway.Sign("x", Secret), credentials));
        Assert.Throws<PaymentGatewayException>(() => gateway.ReadWebhook(body, "00", credentials));
        Assert.Throws<PaymentGatewayException>(() => gateway.ReadWebhook(body, signature: null, credentials));
        Assert.Throws<PaymentGatewayException>(() => gateway.ReadWebhook(body, LocalPaymentLinkGateway.Sign(body, Secret), new PaymentGatewayCredentials(null, null)));
    }

    /// <summary>Stripe events are accepted only signed, recent, paid and of a checkout session.</summary>
    [Fact]
    public void Stripe_ReadsSignedRecentCheckoutEvents()
    {
        var gateway = Stripe();
        var credentials = new PaymentGatewayCredentials("sk_test_unit", Secret);
        const string body = /*lang=json,strict*/ "{\"id\":\"evt_1\",\"type\":\"checkout.session.completed\",\"data\":{\"object\":{\"id\":\"cs_1\",\"amount_total\":10810,\"currency\":\"chf\",\"payment_status\":\"paid\"}}}";
        var unpaid = body.Replace("\"paid\"", "\"unpaid\"", StringComparison.Ordinal);

        var read = gateway.ReadWebhook(body, Header(body, Now), credentials);

        Assert.Equal(new PaymentConfirmation("evt_1", "cs_1", 108.10m, "CHF", Paid: true), read);
        Assert.Null(gateway.ReadWebhook(unpaid, Header(unpaid, Now), credentials));
        Assert.Throws<PaymentGatewayException>(() => gateway.ReadWebhook(body, Header(body, Now.AddMinutes(-6)), credentials));
        Assert.Throws<PaymentGatewayException>(() => gateway.ReadWebhook(body, Header(unpaid, Now), credentials));
        Assert.Throws<PaymentGatewayException>(() => gateway.ReadWebhook(body, "t=abc", credentials));
        Assert.Equal(nameof(PaymentGatewayCredentials), credentials.ToString());
    }

    /// <summary>A method the currency does not allow, or a missing key, is refused before any call.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Stripe_RefusesBeforeCalling()
    {
        var gateway = Stripe();
        var request = new PaymentGatewayRequest(Guid.NewGuid(), 10m, "EUR", "d", PaymentLinkMethods.Twint, "https://app.test");

        await Assert.ThrowsAsync<PaymentGatewayException>(() => gateway.CreatePageAsync(request, new PaymentGatewayCredentials("sk", Secret), CancellationToken.None));
        await Assert.ThrowsAsync<PaymentGatewayException>(() => gateway.CreatePageAsync(request, new PaymentGatewayCredentials(null, Secret), CancellationToken.None));
    }

    /// <summary>A link moves from pending to its outcome.</summary>
    [Fact]
    public void Link_KeepsItsOutcome()
    {
        var link = new PortalPaymentLink(Guid.NewGuid(), PaymentProviders.Stripe, paymentMethod: null, 10m, "CHF");
        link.Pend();
        Assert.Equal(PortalPaymentLink.PendingStatus, link.Status);
        link.MarkForReview(new string('x', 600));
        Assert.Equal(PortalPaymentLink.ReviewReasonMaxLength, link.ReviewReason!.Length);
        var payment = Guid.NewGuid();
        link.MarkPaid(payment, Now.UtcDateTime);
        Assert.Equal((PortalPaymentLink.PaidStatus, payment), (link.Status, link.PaymentId!.Value));
        link.Fail();
        Assert.Equal(PortalPaymentLink.FailedStatus, link.Status);
    }

    private static StripePaymentLinkGateway Stripe()
    {
        var time = new Mock<TimeProvider>();
        time.Setup(t => t.GetUtcNow()).Returns(Now);
        return new StripePaymentLinkGateway(Mock.Of<IHttpClientFactory>(), time.Object);
    }

    private static string Header(string body, DateTimeOffset at)
    {
        var time = at.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        return $"t={time},v1={Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(time + "." + body)))},v0=x";
    }
}
