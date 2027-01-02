// <copyright file="CrmQuoteStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of a quote configuration.</summary>
public static class CrmQuoteStatuses
{
    /// <summary>The "draft" value.</summary>
    public const string Draft = "draft";

    /// <summary>The "pending_approval" value.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>The "approved" value.</summary>
    public const string Approved = "approved";

    /// <summary>The "rejected" value.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingApproval, Approved, Rejected];
}
