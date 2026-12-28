// <copyright file="OmniConsentRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The consent rules every jurisdiction shares.</summary>
public static class OmniConsentRules
{
    /// <summary>Checks opt-out, marketing consent and the customer relationship.</summary>
    /// <param name="context">The facts.</param>
    /// <param name="prefix">The reason prefix of the jurisdiction.</param>
    /// <returns>A refusal, or null when the checks pass.</returns>
    public static OmniComplianceDecision? Refusal(OmniComplianceContext context, string prefix)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.OptedOut)
        {
            return OmniComplianceDecision.Block("opted_out");
        }

        var allowed = context.IsTransactional
            ? context.HasRelationship || context.UtilityOptIn || context.MarketingOptIn
            : context.MarketingOptIn;
        var reason = context.IsTransactional ? "_no_relationship" : "_marketing_opt_in_required";
        return allowed ? null : OmniComplianceDecision.Block(prefix + reason);
    }
}
