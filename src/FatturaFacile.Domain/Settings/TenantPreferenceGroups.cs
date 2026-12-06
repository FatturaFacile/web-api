// <copyright file="TenantPreferenceGroups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Settings;

/// <summary>
/// The groups of tenant preferences stored under "settings.preferences" (Laravel "TenantPreferences::GROUPS").
/// </summary>
public static class TenantPreferenceGroups
{
    /// <summary>
    /// The "banking" group.
    /// </summary>
    public const string Banking = "banking";

    /// <summary>
    /// The "accounting" group.
    /// </summary>
    public const string Accounting = "accounting";

    /// <summary>
    /// The "fiscal" group.
    /// </summary>
    public const string Fiscal = "fiscal";

    /// <summary>
    /// Gets the groups, in the order Laravel declares them.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "invoice", "email", "sdi", "work_orders", "company", "labels", "inventory", "banking", "accounting",
        "time_tracking", "visitors", "sales", Fiscal,
    ];

    /// <summary>
    /// Determines whether a group exists (case-sensitive).
    /// </summary>
    /// <param name="group">The group.</param>
    /// <returns><see langword="true"/> when the group is one of <see cref="All"/>.</returns>
    public static bool IsValid(string? group) => group is not null && All.Contains(group, StringComparer.Ordinal);

    /// <summary>
    /// Gets the keys of a group whose object values are merged with the stored ones instead of replacing them.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <returns>The nested option keys, empty for most groups.</returns>
    public static IReadOnlyList<string> NestedOptions(string group) => group switch
    {
        Banking => ["reconciliation", "ledger_defaults"],
        Accounting => ["accounts", "bank_accounts"],
        _ => [],
    };
}
