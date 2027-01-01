// <copyright file="CrmActivityStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of a CRM activity.</summary>
public static class CrmActivityStatuses
{
    /// <summary>The "pending" value.</summary>
    public const string Pending = "pending";

    /// <summary>The "in_progress" value.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The "completed" value.</summary>
    public const string Completed = "completed";

    /// <summary>The "cancelled" value.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, InProgress, Completed, Cancelled];
}
