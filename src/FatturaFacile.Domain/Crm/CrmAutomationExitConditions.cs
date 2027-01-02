// <copyright file="CrmAutomationExitConditions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>What makes an enrolment leave a sequence early.</summary>
public static class CrmAutomationExitConditions
{
    /// <summary>The "lead_converted" value.</summary>
    public const string LeadConverted = "lead_converted";

    /// <summary>The "lead_disqualified" value.</summary>
    public const string LeadDisqualified = "lead_disqualified";

    /// <summary>The "consent_withdrawn" value.</summary>
    public const string ConsentWithdrawn = "consent_withdrawn";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [LeadConverted, LeadDisqualified, ConsentWithdrawn];
}
