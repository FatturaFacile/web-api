// <copyright file="HitlStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The human in the loop state of a register record (Laravel "HitlStatus").
/// </summary>
public static class HitlStatuses
{
    /// <summary>No human review is needed.</summary>
    public const string NotRequired = "not_required";

    /// <summary>The result waits for a review.</summary>
    public const string Pending = "pending";

    /// <summary>A reviewer approved the result.</summary>
    public const string Approved = "approved";

    /// <summary>A reviewer rejected the result.</summary>
    public const string Rejected = "rejected";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 16;

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [NotRequired, Pending, Approved, Rejected];
}
