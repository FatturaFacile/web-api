// <copyright file="TravelTripStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Travel;

/// <summary>The statuses of a business trip.</summary>
public static class TravelTripStatuses
{
    /// <summary>The employee prepares the request.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting for the approver.</summary>
    public const string Submitted = "submitted";

    /// <summary>Approved.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected, to be corrected.</summary>
    public const string Rejected = "rejected";

    /// <summary>The employee is back.</summary>
    public const string Completed = "completed";

    /// <summary>The advance is settled.</summary>
    public const string Reconciled = "reconciled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Submitted, Approved, Rejected, Completed, Reconciled];

    /// <summary>Gets the statuses in which the itinerary, the mileage claims and the linked expenses are worked on.</summary>
    public static IReadOnlyList<string> Working { get; } = [Draft, Approved, Completed];

    /// <summary>Tells whether a trip in a status is being worked on.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for a draft, approved or completed trip.</returns>
    public static bool IsWorking(string status) => Working.Contains(status, StringComparer.Ordinal);
}
