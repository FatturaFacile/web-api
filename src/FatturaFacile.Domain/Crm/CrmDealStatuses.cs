// <copyright file="CrmDealStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of a deal registration.</summary>
public static class CrmDealStatuses
{
    /// <summary>The "pending" value.</summary>
    public const string Pending = "pending";

    /// <summary>The "approved" value.</summary>
    public const string Approved = "approved";

    /// <summary>The "rejected" value.</summary>
    public const string Rejected = "rejected";

    /// <summary>The "won" value.</summary>
    public const string Won = "won";

    /// <summary>The "expired" value.</summary>
    public const string Expired = "expired";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Approved, Rejected, Won, Expired];
}
