// <copyright file="CustomerReturnStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The statuses of a customer return (Laravel "CustomerReturn::Statuses").
/// </summary>
public static class CustomerReturnStatuses
{
    /// <summary>The customer asked to return the goods.</summary>
    public const string Requested = "requested";

    /// <summary>The company authorised the return.</summary>
    public const string Approved = "approved";

    /// <summary>The goods arrived in the warehouse.</summary>
    public const string Received = "received";

    /// <summary>The goods were inspected and graded.</summary>
    public const string Inspected = "inspected";

    /// <summary>The return was settled, with a credit note for instance.</summary>
    public const string Resolved = "resolved";

    /// <summary>The company refused the return.</summary>
    public const string Rejected = "rejected";

    /// <summary>The return is closed.</summary>
    public const string Closed = "closed";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Requested, Approved, Received, Inspected, Resolved, Rejected, Closed];

    /// <summary>Gets the statuses of a return that is still being worked on.</summary>
    public static IReadOnlyList<string> Open { get; } = [Requested, Approved, Received, Inspected];

    /// <summary>
    /// Determines whether a value is a status.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a known status.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
