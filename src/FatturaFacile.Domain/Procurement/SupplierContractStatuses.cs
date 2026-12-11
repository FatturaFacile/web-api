// <copyright file="SupplierContractStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The statuses a supplier contract can be set to (Laravel "in:draft,active,suspended,expired,closed,terminated").
/// </summary>
public static class SupplierContractStatuses
{
    /// <summary>
    /// A contract being prepared (the default).
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// A contract in force: the only status call-off orders can be placed on.
    /// </summary>
    public const string Active = "active";

    /// <summary>
    /// A contract suspended by the buyer.
    /// </summary>
    public const string Suspended = "suspended";

    /// <summary>
    /// A contract past its end date.
    /// </summary>
    public const string Expired = "expired";

    /// <summary>
    /// A contract closed by the buyer.
    /// </summary>
    public const string Closed = "closed";

    /// <summary>
    /// A contract terminated before its end date.
    /// </summary>
    public const string Terminated = "terminated";

    /// <summary>
    /// Gets every status.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, Suspended, Expired, Closed, Terminated];

    /// <summary>
    /// Determines whether a status is known (case-sensitive).
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for a known status.</returns>
    public static bool IsValid(string? status) => status is not null && All.Contains(status, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a status can be stored: the ones of <see cref="All"/> plus the two the contract lifecycle adds
    /// ("review" and "renewal"), which the contract CRUD does not offer.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for a status that can be stored.</returns>
    public static bool IsStorable(string? status) =>
        IsValid(status) || string.Equals(status, "review", StringComparison.Ordinal) || string.Equals(status, "renewal", StringComparison.Ordinal);
}
