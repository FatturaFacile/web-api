// <copyright file="CrmMdfClaimStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of a fund claim.</summary>
public static class CrmMdfClaimStatuses
{
    /// <summary>The "submitted" value.</summary>
    public const string Submitted = "submitted";

    /// <summary>The "approved" value.</summary>
    public const string Approved = "approved";

    /// <summary>The "rejected" value.</summary>
    public const string Rejected = "rejected";

    /// <summary>The "paid" value.</summary>
    public const string Paid = "paid";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Submitted, Approved, Rejected, Paid];
}
