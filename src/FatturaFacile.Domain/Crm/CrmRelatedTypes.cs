// <copyright file="CrmRelatedTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The record types an activity can be related to.</summary>
public static class CrmRelatedTypes
{
    /// <summary>The "lead" value.</summary>
    public const string Lead = "lead";

    /// <summary>The "account" value.</summary>
    public const string Account = "account";

    /// <summary>The "contact" value.</summary>
    public const string Contact = "contact";

    /// <summary>The "opportunity" value.</summary>
    public const string Opportunity = "opportunity";

    /// <summary>The "campaign" value.</summary>
    public const string Campaign = "campaign";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Lead, Account, Contact, Opportunity, Campaign];
}
