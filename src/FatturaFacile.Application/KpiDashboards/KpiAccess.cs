// <copyright file="KpiAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>
/// What a member may see: cockpits by role or cockpit grant, legal entities and cost centers narrowed by entity and cost
/// center grants, compensation figures behind the compensation grant.
/// </summary>
/// <param name="Role">The membership role; empty without an active membership.</param>
/// <param name="Permissions">The membership permissions.</param>
public sealed record KpiAccess(string Role, IReadOnlyList<string> Permissions)
{
    private const string Everything = "kpi.*";
    private const string EntityPrefix = "kpi.entity:";
    private const string CostCenterPrefix = "kpi.cost_center:";

    private static readonly string[] CompensationRoles = [TenantRoles.Owner, TenantRoles.Admin, "hr_manager"];

    private static readonly Dictionary<string, string[]> Allowed = new(StringComparer.Ordinal)
    {
        [KpiVocabulary.Ceo] = [TenantRoles.Owner, TenantRoles.Admin],
        [KpiVocabulary.Cfo] = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant, TenantRoles.AccountantReadonly],
        [KpiVocabulary.Sales] = [TenantRoles.Owner, TenantRoles.Admin, "sales", "sales_manager"],
        [KpiVocabulary.Operations] = [TenantRoles.Owner, TenantRoles.Admin, "production", "procurement_manager", "service_manager"],
        [KpiVocabulary.Hr] = [TenantRoles.Owner, TenantRoles.Admin, "hr_manager"],
    };

    /// <summary>Gets a value indicating whether compensation figures may be shown.</summary>
    public bool SeesCompensation => CompensationRoles.Contains(Role, StringComparer.Ordinal) || Has("kpi.hr.compensation") || Has(Everything);

    /// <summary>Tells whether a role cockpit opens.</summary>
    /// <param name="cockpit">The cockpit role.</param>
    /// <returns><see langword="true"/> when it opens.</returns>
    public bool CanOpen(string cockpit) => Role.Length > 0 && !Has("deny:kpi_dashboards") && IsAllowed(cockpit);

    /// <summary>Narrows a filter to what the member may aggregate.</summary>
    /// <param name="filter">The requested filter.</param>
    /// <param name="companyScope">The companies the caller is limited to, or <see langword="null"/>.</param>
    /// <returns>The narrowed filter.</returns>
    public KpiFilter Restrict(KpiFilter filter, IReadOnlyList<Guid>? companyScope)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var companies = Narrow(filter.CompanyIds, Granted(EntityPrefix));
        if (companyScope is { Count: > 0 })
        {
            companies = Narrow(companies, companyScope);
        }

        return filter with { CompanyIds = companies, CostCenterIds = Narrow(filter.CostCenterIds, Granted(CostCenterPrefix)) };
    }

    private static IReadOnlyList<Guid> Narrow(IReadOnlyList<Guid> requested, IReadOnlyList<Guid> granted)
    {
        if (granted.Count == 0)
        {
            return requested;
        }

        // Asking for nothing means everything granted; asking outside the grant yields nothing.
        if (requested.Count == 0)
        {
            return granted;
        }

        var allowed = requested.Where(granted.Contains).ToList();
        return allowed.Count > 0 ? allowed : [Guid.Empty];
    }

    private bool IsAllowed(string cockpit) =>
        string.Equals(cockpit, KpiVocabulary.Custom, StringComparison.Ordinal) || Has(Everything) || IsGranted(cockpit);

    private bool IsGranted(string cockpit) =>
        Has("kpi.cockpit." + cockpit) || (Allowed.TryGetValue(cockpit, out var roles) && roles.Contains(Role, StringComparer.Ordinal));

    private IReadOnlyList<Guid> Granted(string prefix)
    {
        if (string.Equals(Role, TenantRoles.Owner, StringComparison.Ordinal))
        {
            return [];
        }

        var tokens = Permissions.Where(p => p.StartsWith(prefix, StringComparison.Ordinal)).ToList();

        // A malformed grant still restricts: it matches no record.
        return [.. tokens.Select(p => Guid.TryParse(p.AsSpan(prefix.Length), out var id) ? id : Guid.Empty)];
    }

    private bool Has(string permission) => Permissions.Contains(permission, StringComparer.Ordinal);
}
