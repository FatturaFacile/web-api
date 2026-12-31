// <copyright file="TenantTablePlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore.Metadata;

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// Works out from the database model which tables a tenant backup contains and in which order they are restored (Laravel
/// "TenantBackupService::tableScopes"): the tables with a tenant column, and the child tables that are reachable from them through a
/// foreign key. Identity, memberships, the audit ledger and the backups themselves stay out, and so do the secrets.
/// </summary>
public static class TenantTablePlanner
{
    /// <summary>Tables that are never part of a tenant backup.</summary>
    public static readonly IReadOnlySet<string> ExcludedTables = new HashSet<string>(StringComparer.Ordinal)
    {
        "tenants",
        "tenant_backups",
        "tenant_user",
        "user_sessions",
        "mobile_device_sessions",
        "roles",
        "privacy_consent_ledger",
        "privacy_sensitive_access_logs",
        "tenant_access_requests",
        "idempotency_keys",
        "role_assignments",
        "outbox_messages",
        "inbox_messages",
    };

    private static readonly string[] SecretColumns = ["credentials", "password", "password_hash", "password_protected", "remember_token", "token", "token_hash", "secret", "api_key", "api_key_protected", "organization_certificate_protected", "webhook_secret"];

    private static readonly string[] SecretSuffixes = ["_secret", "_token", "_password", "_credentials", "_api_key"];

    private static readonly string[] ExcludedPrefixes = ["audit_", "enterprise_audit", "security_audit", "ai_audit", "__"];

    /// <summary>Plans the tables of a tenant backup.</summary>
    /// <param name="model">The relational model.</param>
    /// <returns>The tables, parents before their children.</returns>
    public static IReadOnlyList<TenantTablePlan> Build(IRelationalModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var candidates = model.Tables.Where(IsCandidate).ToList();
        var predicates = new Dictionary<string, string>(StringComparer.Ordinal);
        var tenantColumns = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var table in candidates)
        {
            if (TenantColumnOf(table) is { } column)
            {
                tenantColumns[table.Name] = column;
                predicates[table.Name] = $"{Quote(column)} = @tenant";
            }
        }

        var changed = true;
        while (changed)
        {
            changed = false;
            foreach (var table in candidates.Where(t => !predicates.ContainsKey(t.Name)))
            {
                var link = table.ForeignKeyConstraints.FirstOrDefault(fk => fk.Columns.Count == 1
                    && !ReferenceEquals(fk.PrincipalTable, table)
                    && predicates.ContainsKey(fk.PrincipalTable.Name));
                if (link is null)
                {
                    continue;
                }

                predicates[table.Name] = $"{Quote(link.Columns[0].Name)} IN (SELECT {Quote(link.PrincipalColumns[0].Name)} FROM {Qualified(link.PrincipalTable)} WHERE {predicates[link.PrincipalTable.Name]})";
                changed = true;
            }
        }

        var planned = candidates.Where(t => predicates.ContainsKey(t.Name) && !HasRequiredSecret(t)).ToList();
        var names = planned.Select(t => t.Name).ToHashSet(StringComparer.Ordinal);
        var plans = planned.ToDictionary(
            t => t.Name,
            t => new TenantTablePlan(
                t.Name,
                Qualified(t),
                [.. t.Columns.Where(IsPortable).Select(c => new TenantColumnPlan(c.Name, c.StoreType))],
                tenantColumns.GetValueOrDefault(t.Name),
                predicates[t.Name],
                SelfReferenceOf(t)),
            StringComparer.Ordinal);
        var dependencies = planned.ToDictionary(
            t => t.Name,
            t => t.ForeignKeyConstraints
                .Where(fk => !ReferenceEquals(fk.PrincipalTable, t) && names.Contains(fk.PrincipalTable.Name))
                .Select(fk => fk.PrincipalTable.Name)
                .ToHashSet(StringComparer.Ordinal),
            StringComparer.Ordinal);
        return Order(plans, dependencies);
    }

    /// <summary>Quotes an identifier.</summary>
    /// <param name="name">The identifier.</param>
    /// <returns>The identifier between double quotes.</returns>
    public static string Quote(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return $"\"{name.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
    }

    private static bool IsCandidate(ITable table) =>
        !ExcludedTables.Contains(table.Name)
        && !ExcludedPrefixes.Any(prefix => table.Name.StartsWith(prefix, StringComparison.Ordinal));

    private static bool IsSecret(IColumn column) =>
        SecretColumns.Contains(column.Name, StringComparer.Ordinal) || SecretSuffixes.Any(suffix => column.Name.EndsWith(suffix, StringComparison.Ordinal));

    private static bool IsPortable(IColumn column) => !IsSecret(column) && column.ComputedColumnSql is null;

    private static bool HasRequiredSecret(ITable table) => table.Columns.Any(c => IsSecret(c) && !c.IsNullable);

    private static string? TenantColumnOf(ITable table) =>
        table.Columns.FirstOrDefault(c => c.PropertyMappings.Any(m =>
            string.Equals(m.Property.Name, "TenantId", StringComparison.Ordinal)
            && (m.Property.ClrType == typeof(Guid) || m.Property.ClrType == typeof(Guid?))))?.Name;

    private static string Qualified(ITable table) =>
        table.Schema is { Length: > 0 } schema ? $"{Quote(schema)}.{Quote(table.Name)}" : Quote(table.Name);

    private static TenantSelfReference? SelfReferenceOf(ITable table)
    {
        var fk = table.ForeignKeyConstraints.FirstOrDefault(c => ReferenceEquals(c.PrincipalTable, table) && c.Columns.Count == 1);
        return fk is null ? null : new TenantSelfReference(fk.Columns[0].Name, fk.PrincipalColumns[0].Name);
    }

    private static List<TenantTablePlan> Order(Dictionary<string, TenantTablePlan> plans, Dictionary<string, HashSet<string>> dependencies)
    {
        var ordered = new List<TenantTablePlan>(plans.Count);
        var placed = new HashSet<string>(StringComparer.Ordinal);
        var remaining = plans.Keys.Order(StringComparer.Ordinal).ToList();
        while (remaining.Count > 0)
        {
            var ready = remaining.Where(n => dependencies[n].All(placed.Contains)).ToList();
            if (ready.Count == 0)
            {
                // A cycle between tables: the rest goes in name order and the deferred constraints of the database settle it.
                ready = remaining;
            }

            foreach (var name in ready)
            {
                ordered.Add(plans[name]);
                _ = placed.Add(name);
            }

            remaining = [.. remaining.Where(n => !placed.Contains(n))];
        }

        return ordered;
    }
}
