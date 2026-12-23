// <copyright file="PagoPaWebhookSignatureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPa;

namespace FatturaFacile.UnitTests.Application.PagoPa;

/// <summary>The signature of the calls of PagoPA to the public webhook.</summary>
public sealed class PagoPaWebhookSignatureTests
{
    private const string Secret = "webhook-secret";
    private const string Body = /*lang=json,strict*/ """{"iuv":"I1"}""";

    /// <summary>The signature is the HMAC-SHA256 of the body in lower case hexadecimal, and a signature that is the right one is accepted with or without its prefix and in any case.</summary>
    [Fact]
    public void IsGenuine_AcceptsTheSignatureOfTheBody()
    {
        var signature = PagoPaWebhookSignature.Sign(Secret, Body);

        Assert.Equal(64, signature.Length);
        Assert.Equal(signature, signature.ToLowerInvariant());
        Assert.True(PagoPaWebhookSignature.IsGenuine(Secret, Body, signature));
        Assert.True(PagoPaWebhookSignature.IsGenuine(Secret, Body, " sha256=" + signature.ToUpperInvariant() + " "));
    }

    /// <summary>A missing secret or signature, a signature of another body or made with another secret, and one that is not hexadecimal are refused.</summary>
    [Fact]
    public void IsGenuine_RefusesEverythingElse()
    {
        var signature = PagoPaWebhookSignature.Sign(Secret, Body);

        Assert.False(PagoPaWebhookSignature.IsGenuine(string.Empty, Body, signature));
        Assert.False(PagoPaWebhookSignature.IsGenuine(Secret, Body, null));
        Assert.False(PagoPaWebhookSignature.IsGenuine(Secret, Body, "  "));
        Assert.False(PagoPaWebhookSignature.IsGenuine(Secret, Body + " ", signature));
        Assert.False(PagoPaWebhookSignature.IsGenuine("other", Body, signature));
        Assert.False(PagoPaWebhookSignature.IsGenuine(Secret, Body, "not-a-signature"));
        Assert.Throws<ArgumentNullException>(() => PagoPaWebhookSignature.IsGenuine(null!, Body, signature));
        Assert.Throws<ArgumentNullException>(() => PagoPaWebhookSignature.IsGenuine(Secret, null!, signature));
        Assert.Throws<ArgumentNullException>(() => PagoPaWebhookSignature.Sign(null!, Body));
        Assert.Throws<ArgumentNullException>(() => PagoPaWebhookSignature.Sign(Secret, null!));
    }
}
