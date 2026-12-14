// <copyright file="CpqQuotePortalEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.UnitTests.Domain.Quoting;

public sealed class CpqQuotePortalEntitiesTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void Negotiate_KeepsTheChoicesAndTheirTotals_WithoutTouchingCostOrMargin()
    {
        var quote = Sent();
        quote.SetTotals(200m, 20m, 220m, 120m, 40m);

        quote.Negotiate(/*lang=json,strict*/ "{\"line\":true}", 250m, 25m, 275m);

        Assert.Equal(CpqQuoteStatuses.Negotiating, quote.Status);
        Assert.Equal(/*lang=json,strict*/ "{\"line\":true}", quote.CustomerSelections);
        Assert.Equal((250m, 25m, 275m), (quote.TotalNet, quote.TotalTax, quote.TotalGross));
        Assert.Equal((120m, 40m), (quote.TotalCost, quote.MarginPercent));
    }

    [Fact]
    public void ApplyCustomerTotals_ChangesOnlyTheTotalsTheCustomerSees()
    {
        var quote = Sent();
        quote.SetTotals(200m, 20m, 220m, 120m, 40m);

        quote.ApplyCustomerTotals(10m, 1m, 11m);

        Assert.Equal(CpqQuoteStatuses.Sent, quote.Status);
        Assert.Equal((10m, 1m, 11m, 120m), (quote.TotalNet, quote.TotalTax, quote.TotalGross, quote.TotalCost));
    }

    [Fact]
    public void Reject_ClosesThePublicLink()
    {
        var quote = Sent();

        quote.Reject(Now, "too expensive");

        Assert.Null(quote.PublicTokenHash);
        Assert.Equal(CpqQuoteStatuses.Rejected, quote.Status);
    }

    [Fact]
    public void Envelope_RecordsTheConsent_TheChannelAndBurnsTheCode()
    {
        var envelope = new CpqSignatureEnvelope(Guid.NewGuid(), CpqSignatureLevels.SesOtp, "native_otp", "Jane Buyer");
        envelope.ChooseOtpChannel("sms");
        envelope.SetOtp("sms", "hash", Now);

        envelope.RecordConsent("10.0.0.1", new string('x', 600));
        envelope.ConsumeOtp();

        Assert.True(envelope.ConsentGiven);
        Assert.Equal("10.0.0.1", envelope.SignerIp);
        Assert.Equal(CpqSignatureEnvelope.UserAgentMaxLength, envelope.SignerUserAgent!.Length);
        Assert.Equal("sms", envelope.OtpChannel);
        Assert.Null(envelope.OtpHash);
    }

    [Fact]
    public void Envelope_KeepsAShortBrowserAndTruncatesALongOneWhenSigned()
    {
        var envelope = new CpqSignatureEnvelope(Guid.NewGuid(), CpqSignatureLevels.Aes, "tsp", "Jane Buyer");
        envelope.RecordConsent(ipAddress: null, "Browser/1.0");

        Assert.Equal("Browser/1.0", envelope.SignerUserAgent);

        envelope.Sign("hash", consentGiven: true, "10.0.0.2", new string('y', 700), Now, verificationMetadata: null);

        Assert.Equal(CpqSignatureEnvelope.Completed, envelope.Status);
        Assert.Equal(CpqSignatureEnvelope.UserAgentMaxLength, envelope.SignerUserAgent!.Length);
    }

    private static CpqQuote Sent()
    {
        var quote = new CpqQuote("OFF-2026-00001.01", "OFF", 2026, 1);
        quote.StartChain();
        quote.Issue("{}", "hash", new DateOnly(2026, 7, 1), "token-hash", pinHash: null, Now.AddDays(10), Now);
        return quote;
    }
}
