// <copyright file="RecurringContractStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// The lifecycle states of a recurring contract.
/// </summary>
public static class RecurringContractStatuses
{
    /// <summary>The value "draft".</summary>
    public const string Draft = "draft";

    /// <summary>The value "active".</summary>
    public const string Active = "active";

    /// <summary>The value "suspended".</summary>
    public const string Suspended = "suspended";

    /// <summary>The value "expired".</summary>
    public const string Expired = "expired";

    /// <summary>The value "cancelled".</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, Suspended, Expired, Cancelled];
}
