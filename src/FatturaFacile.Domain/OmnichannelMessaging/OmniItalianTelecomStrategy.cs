// <copyright file="OmniItalianTelecomStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>Italy (+39): GDPR consent and the AGCOM registration of SMS aliases (Delibera 42/13/CIR).</summary>
public sealed class OmniItalianTelecomStrategy : IOmniTelecomStrategy
{
    /// <inheritdoc/>
    public string Jurisdiction => "IT";

    /// <inheritdoc/>
    public string Code => "it_agcom";

    /// <summary>Whether an AGCOM registration code is well formed.</summary>
    /// <param name="code">The code.</param>
    /// <returns>True when the alias counts as registered.</returns>
    public static bool IsAliasRegistered(string? code) =>
        code?.Trim() is { Length: >= 6 and <= 40 } value && char.IsAsciiLetterOrDigit(value[0]) && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '/');

    /// <inheritdoc/>
    public OmniComplianceDecision Evaluate(OmniComplianceContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var notMobile = context.PhoneE164 is { } phone && !OmniChannelTypes.IsTelegram(context.ChannelType) && !OmniPhoneNumbers.IsItalianMobile(phone);
        return notMobile
            ? OmniComplianceDecision.Block("it_not_mobile")
            : OmniConsentRules.Refusal(context, "it") ?? Sender(context);
    }

    private static OmniComplianceDecision Sender(OmniComplianceContext context) =>
        OmniChannelTypes.IsSms(context.ChannelType) && context.AlphanumericSenderId is { Length: > 0 } alias
            ? Registered(context, alias)
            : OmniComplianceDecision.Allow();

    private static OmniComplianceDecision Registered(OmniComplianceContext context, string alias) =>
        IsAliasRegistered(context.AgcomRegistrationCode)
            ? OmniComplianceDecision.Allow(sender: alias)
            : NumericFallback(context);

    private static OmniComplianceDecision NumericFallback(OmniComplianceContext context) =>
        context.CertifiedNumericSender is { Length: > 0 } numeric
            ? OmniComplianceDecision.Allow(["it_alias_unregistered_numeric_fallback"], numeric)
            : OmniComplianceDecision.Block("it_alias_spoofing_blocked", "it_alias_unregistered");
}
