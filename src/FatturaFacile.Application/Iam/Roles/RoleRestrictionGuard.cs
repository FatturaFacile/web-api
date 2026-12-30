// <copyright file="RoleRestrictionGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>
/// Applies the restrictions that custom roles add on top of the module access: attribute-based rules and field policies.
/// It only ever narrows: it grants nothing, and members without assigned custom roles are not affected. Deny rules and
/// field policies of every assignment of the member count, whatever company the request names, so that naming another
/// company does not lift them; allow rules of the assignments that apply to the active company are the ones that can
/// satisfy a restriction.
/// </summary>
/// <param name="currentUser">The acting user.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="scope">The active company.</param>
/// <param name="client">The request origin.</param>
/// <param name="clock">The clock.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="assignments">The role assignments.</param>
/// <param name="store">The parts of the roles.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The injected collaborators of the caller and their roles.")]
public sealed class RoleRestrictionGuard(
    ICurrentUserService currentUser,
    ITenantProvider tenant,
    ICompanyBranchProvider scope,
    IClientInfo client,
    IDateTimeProvider clock,
    IRepository<TenantMembership> memberships,
    IRepository<RoleAssignment> assignments,
    RoleStore store)
{
    private const string Hidden = "hidden";

    private const string Visible = "visible";

    /// <summary>Refuses the request when an attribute-based rule of the member refuses the permission.</summary>
    /// <param name="permission">The permission key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">A rule refuses it.</exception>
    public Task EnsureAllowedAsync(string permission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(permission);
        return EnsureAllowedCoreAsync(permission, cancellationToken);
    }

    /// <summary>Reads the fields of a resource the member may not see in full; the most restrictive policy wins.</summary>
    /// <param name="resource">The resource, for example "hr.employee".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The masked and hidden fields.</returns>
    public async Task<IReadOnlyList<RoleFieldPolicyDto>> RestrictedFieldsAsync(string resource, CancellationToken cancellationToken)
    {
        var held = await AssignmentsAsync(cancellationToken).ConfigureAwait(false);
        if (held.Count == 0)
        {
            return [];
        }

        var policies = await store.PoliciesAsync([.. held.Select(a => a.RoleId).Distinct()], cancellationToken).ConfigureAwait(false);
        return
        [
            .. policies
                .Where(p => string.Equals(p.Resource, resource, StringComparison.Ordinal) && !string.Equals(p.Visibility, Visible, StringComparison.Ordinal))
                .GroupBy(p => p.Field, StringComparer.Ordinal)
                .Select(g => g.FirstOrDefault(p => string.Equals(p.Visibility, Hidden, StringComparison.Ordinal)) ?? g.First()),
        ];
    }

    private async Task<IReadOnlyList<RoleAssignment>> AssignmentsAsync(CancellationToken cancellationToken)
    {
        return currentUser.UserId is { } userId && tenant.TenantId is { } tenantId
            ? await assignments.ListAsync(a => a.UserId == userId && a.TenantId == tenantId, cancellationToken).ConfigureAwait(false)
            : [];
    }

    private async Task EnsureAllowedCoreAsync(string permission, CancellationToken cancellationToken)
    {
        var held = await AssignmentsAsync(cancellationToken).ConfigureAwait(false);
        if (held.Count == 0)
        {
            return;
        }

        var userId = currentUser.UserId!.Value;
        var tenantId = tenant.TenantId!.Value;
        if (await memberships.AnyAsync(m => m.UserId == userId && m.TenantId == tenantId && m.Role == TenantRoles.Owner, cancellationToken).ConfigureAwait(false))
        {
            // As with module access, the owner is never locked out by a deny.
            return;
        }

        var company = scope.ActiveCompanyId;
        var applicable = await store.RulesAsync([.. held.Where(a => a.CompanyId == null || a.CompanyId == company).Select(a => a.RoleId).Distinct()], cancellationToken).ConfigureAwait(false);
        var elsewhere = await store.RulesAsync([.. held.Where(a => a.CompanyId != null && a.CompanyId != company).Select(a => a.RoleId).Distinct()], cancellationToken).ConfigureAwait(false);
        List<RoleAbacRuleDto> rules = [.. applicable, .. elsewhere.Where(r => string.Equals(r.Effect, AbacVocabulary.Deny, StringComparison.Ordinal))];
        var now = clock.UtcNow;
        var context = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["company_id"] = company?.ToString(),
            ["context.ip"] = client.IpAddress,
            ["context.hour"] = now.Hour.ToString(CultureInfo.InvariantCulture),
            ["context.weekday"] = ((int)now.DayOfWeek).ToString(CultureInfo.InvariantCulture),
        };
        if (!AbacEvaluator.Allows(permission, rules, context))
        {
            throw new ForbiddenAccessException();
        }
    }
}
