// <copyright file="JobOpeningStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a job opening.</summary>
public static class JobOpeningStatuses
{
    /// <summary>The opening is being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>The opening is on the careers page.</summary>
    public const string Published = "published";

    /// <summary>The opening is open to internal candidates only.</summary>
    public const string InternalOnly = "internal_only";

    /// <summary>The opening was closed because it was filled.</summary>
    public const string ClosedFilled = "closed_filled";

    /// <summary>The opening was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Published, InternalOnly, ClosedFilled, Cancelled];

    /// <summary>Gets the statuses of an opening that takes candidates and hires.</summary>
    public static IReadOnlyList<string> Open { get; } = [Published, InternalOnly];

    /// <summary>Gets the statuses of an opening that reached its end.</summary>
    public static IReadOnlyList<string> Closed { get; } = [ClosedFilled, Cancelled];
}
