// <copyright file="CrmAutomationTriggers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>What enrols subjects in a sequence.</summary>
public static class CrmAutomationTriggers
{
    /// <summary>The "manual" value.</summary>
    public const string Manual = "manual";

    /// <summary>The "lead_created" value.</summary>
    public const string LeadCreated = "lead_created";

    /// <summary>The "lead_qualified" value.</summary>
    public const string LeadQualified = "lead_qualified";

    /// <summary>The "contact_created" value.</summary>
    public const string ContactCreated = "contact_created";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Manual, LeadCreated, LeadQualified, ContactCreated];
}
