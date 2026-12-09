// <copyright file="SuggestionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// The statuses of a suggestion (Laravel "SuggestionStatus").
/// </summary>
public static class SuggestionStatuses
{
    /// <summary>The longest status code.</summary>
    public const int MaxLength = 24;

    /// <summary>Waiting for a person.</summary>
    public const string Pending = "pending";

    /// <summary>Executed at once under the zero-click policy of the tenant.</summary>
    public const string AutoApproved = "auto_approved";

    /// <summary>Approved as proposed.</summary>
    public const string Approved = "approved";

    /// <summary>Approved with a corrected payload.</summary>
    public const string EditedApproved = "edited_approved";

    /// <summary>Rejected by a person.</summary>
    public const string Rejected = "rejected";

    /// <summary>Not decided before it expired.</summary>
    public const string Expired = "expired";

    /// <summary>The execution failed; the item is back in the open queue.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every status, in the order of the Laravel enum.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, AutoApproved, Approved, EditedApproved, Rejected, Expired, Failed];

    /// <summary>Gets the statuses of the review queue.</summary>
    public static IReadOnlyList<string> Open { get; } = [Pending, Failed];

    /// <summary>Determines whether a value is a status.</summary>
    /// <param name="status">The value.</param>
    /// <returns>True for a status.</returns>
    public static bool IsKnown(string? status) => status is not null && All.Contains(status, StringComparer.Ordinal);

    /// <summary>Determines whether a status belongs to the open queue.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True when the suggestion still needs a decision.</returns>
    public static bool IsOpen(string? status) => status is not null && Open.Contains(status, StringComparer.Ordinal);
}
