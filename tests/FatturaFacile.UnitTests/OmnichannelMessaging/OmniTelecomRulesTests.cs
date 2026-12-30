// <copyright file="OmniTelecomRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.UnitTests.OmnichannelMessaging;

/// <summary>Phone numbers, telecom rules and SMS segments.</summary>
public sealed class OmniTelecomRulesTests
{
    /// <summary>Typed numbers become E.164.</summary>
    /// <param name="raw">The typed number.</param>
    /// <param name="country">The default country.</param>
    /// <param name="expected">The result.</param>
    [Theory]
    [InlineData("079 123 45 67", "CH", "+41791234567")]
    [InlineData("0041 79 123 45 67", "CH", "+41791234567")]
    [InlineData("+41 (0) 79 123 45 67", "CH", "+41791234567")]
    [InlineData("(+39) 333-1234567", "CH", "+393331234567")]
    [InlineData("333 1234567", "IT", "+393331234567")]
    [InlineData("06 1234 5678", "it", "+390612345678")]
    [InlineData("+1 202 555 0100", "CH", "+12025550100")]
    [InlineData("791234567", "CH", null)]
    [InlineData("079", "CH", null)]
    [InlineData("0791234567", "US", null)]
    [InlineData("abc", "CH", null)]
    [InlineData(null, "CH", null)]
    [InlineData("+41 79 123", "CH", null)]
    [InlineData("+0 123456789", "CH", null)]
    public void Normalize_ReadsTypedNumbers(string? raw, string country, string? expected) =>
        Assert.Equal(expected, OmniPhoneNumbers.Normalize(raw, country));

    /// <summary>The jurisdiction follows the prefix, or the company without a number.</summary>
    /// <param name="phone">The number.</param>
    /// <param name="country">The company country.</param>
    /// <param name="expected">The jurisdiction.</param>
    [Theory]
    [InlineData("+41791234567", "IT", "CH")]
    [InlineData("+393331234567", "CH", "IT")]
    [InlineData("+491701234567", "CH", "INTL")]
    [InlineData(null, "ch", "CH")]
    [InlineData(null, "IT", "IT")]
    [InlineData(null, "DE", "INTL")]
    public void Resolve_PicksTheJurisdiction(string? phone, string country, string expected) =>
        Assert.Equal(expected, OmniTelecomStrategies.Resolve(phone, country).Jurisdiction);

    /// <summary>Opt-out, marketing consent and relationship are checked everywhere.</summary>
    /// <param name="phone">The number.</param>
    /// <param name="prefix">The reason prefix.</param>
    [Theory]
    [InlineData("+41791234567", "ch")]
    [InlineData("+393331234567", "it")]
    [InlineData("+491701234567", "intl")]
    public void Evaluate_AppliesConsentRules(string phone, string prefix)
    {
        var strategy = OmniTelecomStrategies.Resolve(phone, "CH");
        var context = new OmniComplianceContext(phone, OmniChannelTypes.WhatsApp, IsTransactional: true, UtilityOptIn: false, MarketingOptIn: false, OptedOut: false, HasRelationship: true);

        Assert.True(strategy.Evaluate(context).Allowed);
        Assert.Equal("opted_out", strategy.Evaluate(context with { OptedOut = true }).Reason);
        Assert.Equal(prefix + "_no_relationship", strategy.Evaluate(context with { HasRelationship = false }).Reason);
        Assert.True(strategy.Evaluate(context with { HasRelationship = false, UtilityOptIn = true }).Allowed);
        Assert.Equal(prefix + "_marketing_opt_in_required", strategy.Evaluate(context with { IsTransactional = false }).Reason);
        Assert.True(strategy.Evaluate(context with { IsTransactional = false, MarketingOptIn = true }).Allowed);
    }

    /// <summary>Swiss and Italian numbers must be mobiles, except on Telegram.</summary>
    /// <param name="phone">The landline.</param>
    /// <param name="reason">The refusal.</param>
    [Theory]
    [InlineData("+41441234567", "ch_not_mobile")]
    [InlineData("+390612345678", "it_not_mobile")]
    public void Evaluate_RefusesLandlines(string phone, string reason)
    {
        var strategy = OmniTelecomStrategies.Resolve(phone, "CH");
        var context = new OmniComplianceContext(phone, OmniChannelTypes.SmsTwilio, IsTransactional: true, UtilityOptIn: true, MarketingOptIn: false, OptedOut: false, HasRelationship: true);

        Assert.Equal(reason, strategy.Evaluate(context).Reason);
        Assert.True(strategy.Evaluate(context with { ChannelType = OmniChannelTypes.Telegram }).Allowed);
    }

    /// <summary>An unregistered Italian alias falls back to a numeric sender or is blocked.</summary>
    [Fact]
    public void Italy_GuardsTheAlias()
    {
        var strategy = OmniTelecomStrategies.Resolve("+393331234567", "IT");
        var context = new OmniComplianceContext("+393331234567", OmniChannelTypes.SmsSkebby, IsTransactional: true, UtilityOptIn: true, MarketingOptIn: false, OptedOut: false, HasRelationship: true)
        {
            AlphanumericSenderId = "Acme",
        };

        Assert.Equal("it_alias_spoofing_blocked", strategy.Evaluate(context).Reason);
        Assert.Equal("+39000", strategy.Evaluate(context with { CertifiedNumericSender = "+39000" }).SenderOverride);
        Assert.Equal("Acme", strategy.Evaluate(context with { AgcomRegistrationCode = "AGCOM-123456" }).SenderOverride);
        Assert.Null(strategy.Evaluate(context with { AlphanumericSenderId = null }).SenderOverride);
    }

    /// <summary>Switzerland warns about an odd sender name and records marketing.</summary>
    [Fact]
    public void Switzerland_Warns()
    {
        var context = new OmniComplianceContext("+41791234567", OmniChannelTypes.SmsSwisscom, IsTransactional: false, UtilityOptIn: false, MarketingOptIn: true, OptedOut: false, HasRelationship: false)
        {
            AlphanumericSenderId = "Far too long sender",
        };

        var decision = OmniTelecomStrategies.Resolve("+41791234567", "CH").Evaluate(context);

        Assert.Equal(["ch_sender_id_invalid", "ch_marketing_opt_in_recorded"], decision.Warnings);
    }

    /// <summary>GSM and UCS-2 texts split differently.</summary>
    /// <param name="character">The repeated character.</param>
    /// <param name="length">How often.</param>
    /// <param name="segments">The parts.</param>
    [Theory]
    [InlineData('a', 0, 0)]
    [InlineData('a', 160, 1)]
    [InlineData('a', 161, 2)]
    [InlineData('€', 80, 1)]
    [InlineData('€', 81, 2)]
    [InlineData('ж', 70, 1)]
    [InlineData('ж', 71, 2)]
    public void Segments_AreCounted(char character, int length, int segments) =>
        Assert.Equal(segments, OmniSmsSegments.Count(new string(character, length)));
}
