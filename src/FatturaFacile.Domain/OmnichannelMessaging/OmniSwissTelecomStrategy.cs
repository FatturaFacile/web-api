// <copyright file="OmniSwissTelecomStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>Switzerland (+41): UCA/LCSl consent for marketing and Swiss mobile numbers for SMS and WhatsApp.</summary>
public sealed class OmniSwissTelecomStrategy : IOmniTelecomStrategy
{
    /// <inheritdoc/>
    public string Jurisdiction => "CH";

    /// <inheritdoc/>
    public string Code => "ch_ufcom_lcsl";

    /// <inheritdoc/>
    public OmniComplianceDecision Evaluate(OmniComplianceContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.PhoneE164 is { } phone && !OmniChannelTypes.IsTelegram(context.ChannelType) && !OmniPhoneNumbers.IsSwissMobile(phone))
        {
            return OmniComplianceDecision.Block("ch_not_mobile");
        }

        if (OmniConsentRules.Refusal(context, "ch") is { } refusal)
        {
            return refusal;
        }

        List<string> warnings = [];
        if (OmniChannelTypes.IsSms(context.ChannelType) && context.AlphanumericSenderId is { } sender
            && (sender.Length is 0 or > 11 || !sender.All(c => char.IsAsciiLetterOrDigit(c) || c == ' ')))
        {
            warnings.Add("ch_sender_id_invalid");
        }

        if (!context.IsTransactional)
        {
            warnings.Add("ch_marketing_opt_in_recorded");
        }

        return OmniComplianceDecision.Allow(warnings: [.. warnings]);
    }
}
