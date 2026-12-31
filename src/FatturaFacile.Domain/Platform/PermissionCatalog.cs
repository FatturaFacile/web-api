// <copyright file="PermissionCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The permission keys a role can hold ("module.resource.action"), with the built-in roles that hold them by default.
/// Owners and administrators hold every key.
/// </summary>
public static class PermissionCatalog
{
    /// <summary>The wildcard that grants every permission.</summary>
    public const string Wildcard = "*";

    /// <summary>Viewing the members of the company.</summary>
    public const string UsersView = "settings.users.view";

    /// <summary>Changing the members of the company.</summary>
    public const string UsersUpdate = "settings.users.update";

    /// <summary>Viewing the roles.</summary>
    public const string RolesView = "settings.roles.view";

    /// <summary>Creating roles.</summary>
    public const string RolesCreate = "settings.roles.create";

    /// <summary>Changing roles.</summary>
    public const string RolesUpdate = "settings.roles.update";

    /// <summary>Deleting roles.</summary>
    public const string RolesDelete = "settings.roles.delete";

    /// <summary>
    /// Soft close and lock accounting periods, and post to a soft closed one.
    /// </summary>
    public const string PeriodLock = "finance.period.lock";

    /// <summary>
    /// Reopen a closed accounting period.
    /// </summary>
    public const string PeriodReopen = "finance.period.reopen";

    /// <summary>
    /// Open and close fiscal years, and reverse a year-end close.
    /// </summary>
    public const string YearClose = "finance.year.close";

    private static readonly string[] SalesRoles = ["sales", "sales_manager", "accountant"];

    private static readonly Dictionary<string, string[]> Defaults = new(StringComparer.Ordinal)
    {
        [PeriodLock] = ["accountant"],
        [PeriodReopen] = [],
        [YearClose] = ["accountant"],
        [UsersView] = [],
        ["settings.users.create"] = [],
        [UsersUpdate] = [],
        ["settings.users.delete"] = [],
        [RolesView] = [],
        [RolesCreate] = [],
        [RolesUpdate] = [],
        [RolesDelete] = [],
        ["crm.contacts.view"] = ["accountant", "sales", "sales_manager", "project_manager", "technician", "warehouse", "hr", "member", "viewer", "external_auditor"],
        ["crm.contacts.create"] = SalesRoles,
        ["crm.contacts.update"] = SalesRoles,
        ["crm.contacts.delete"] = ["sales_manager"],
        ["crm.contacts.export"] = ["sales_manager", "accountant"],
        ["crm.contacts.view_sensitive"] = ["accountant"],
        ["invoicing.invoices.view"] = ["accountant", "sales", "sales_manager", "viewer", "external_auditor"],
        ["invoicing.invoices.create"] = SalesRoles,
        ["invoicing.invoices.update"] = SalesRoles,
        ["invoicing.invoices.approve"] = ["accountant", "sales_manager"],
        ["invoicing.invoices.send_sdi"] = ["accountant"],
        ["ledger.journals.view"] = ["accountant", "external_auditor"],
        ["ledger.journals.post"] = ["accountant"],
        ["hr.employees.view"] = ["hr"],
        ["hr.employees.update"] = ["hr"],
        ["hr.payroll.view"] = ["hr"],
        ["hr.payroll.view_sensitive"] = ["hr"],
    };

    /// <summary>Gets every key, sorted.</summary>
    public static IReadOnlyList<string> Keys { get; } = [.. Defaults.Keys.Order(StringComparer.Ordinal)];

    /// <summary>
    /// Determines whether a key is declared.
    /// </summary>
    /// <param name="key">The permission key.</param>
    /// <returns><see langword="true"/> when declared.</returns>
    public static bool IsKnown(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Defaults.ContainsKey(key);
    }

    /// <summary>
    /// Gets the permissions a built-in role holds by default.
    /// </summary>
    /// <param name="role">The role key.</param>
    /// <returns>The keys, sorted.</returns>
    public static IReadOnlyList<string> DefaultsFor(string role)
    {
        ArgumentNullException.ThrowIfNull(role);
        return string.Equals(role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(role, TenantRoles.Admin, StringComparison.Ordinal)
            ? Keys
            : [.. Keys.Where(k => Defaults[k].Contains(role, StringComparer.Ordinal))];
    }

    /// <summary>
    /// Determines whether granted permissions include a key, directly or through a wildcard.
    /// </summary>
    /// <param name="granted">The granted permissions.</param>
    /// <param name="key">The permission key.</param>
    /// <returns><see langword="true"/> when granted.</returns>
    public static bool Grants(IReadOnlyCollection<string> granted, string key)
    {
        ArgumentNullException.ThrowIfNull(granted);
        ArgumentNullException.ThrowIfNull(key);
        var dot = key.IndexOf('.', StringComparison.Ordinal);
        return granted.Contains(Wildcard, StringComparer.Ordinal)
            || granted.Contains(key, StringComparer.Ordinal)
            || (dot > 0 && granted.Contains(key[..dot] + ".*", StringComparer.Ordinal));
    }
}
