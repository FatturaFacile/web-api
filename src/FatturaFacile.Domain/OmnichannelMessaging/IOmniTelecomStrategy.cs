// <copyright file="IOmniTelecomStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The telecom and privacy rules of one jurisdiction.</summary>
public interface IOmniTelecomStrategy
{
    /// <summary>Gets the jurisdiction: CH, IT or INTL.</summary>
    public string Jurisdiction { get; }

    /// <summary>Gets the stable code shown to clients.</summary>
    public string Code { get; }

    /// <summary>Decides whether a message may leave.</summary>
    /// <param name="context">The facts.</param>
    /// <returns>The verdict.</returns>
    public OmniComplianceDecision Evaluate(OmniComplianceContext context);
}
