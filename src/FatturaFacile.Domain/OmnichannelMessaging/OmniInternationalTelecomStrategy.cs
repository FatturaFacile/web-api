// <copyright file="OmniInternationalTelecomStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>Every other destination: the common consent rules.</summary>
public sealed class OmniInternationalTelecomStrategy : IOmniTelecomStrategy
{
    /// <inheritdoc/>
    public string Jurisdiction => "INTL";

    /// <inheritdoc/>
    public string Code => "generic";

    /// <inheritdoc/>
    public OmniComplianceDecision Evaluate(OmniComplianceContext context) =>
        OmniConsentRules.Refusal(context, "intl") ?? OmniComplianceDecision.Allow();
}
