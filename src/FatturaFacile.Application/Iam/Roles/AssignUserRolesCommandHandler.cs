// <copyright file="AssignUserRolesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="AssignUserRolesCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="roles">The roles.</param>
/// <param name="assignments">The role assignments.</param>
/// <param name="companies">The companies.</param>
/// <param name="store">The parts of the roles.</param>
/// <param name="segregation">The segregation of duties.</param>
/// <param name="writer">The role writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignUserRolesCommandHandler(RoleAccess access, IRepository<TenantMembership> memberships, IRepository<Role> roles, IRepository<RoleAssignment> assignments, IRepository<Company> companies, RoleStore store, GovernanceSod segregation, RoleWriter writer, IUnitOfWork unitOfWork) : IRequestHandler<AssignUserRolesCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(AssignUserRolesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(AssignUserRolesCommand request, CancellationToken cancellationToken)
    {
        var held = await access.RequireAsync(PermissionCatalog.UsersUpdate, cancellationToken).ConfigureAwait(false);
        var tenantId = access.GetTenantId();
        var actorId = access.GetUserId();
        var userId = request.UserId;
        var companyId = request.Input.CompanyId;
        var members = await memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var target = members.FirstOrDefault(m => m.UserId == userId) ?? throw EntityNotFoundException.For("User", userId);
        if (userId == actorId)
        {
            throw RoleErrors.Escalation("You cannot modify your own roles.");
        }

        if (companyId is { } company && !await companies.AnyAsync(c => c.Id == company && c.TenantId == tenantId, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("unknown_company", "company_id", "The company does not exist.");
        }

        var ids = request.Input.RoleIds!.Distinct().ToList();
        var chosen = await roles.ListAsync(r => ids.Contains(r.Id) && (r.TenantId == null || r.TenantId == tenantId), cancellationToken).ConfigureAwait(false);
        if (chosen.Count != ids.Count)
        {
            throw RoleErrors.UnknownRole();
        }

        var existing = await assignments.ListAsync(a => a.UserId == userId || a.UserId == actorId, cancellationToken).ConfigureAwait(false);
        var existingIds = existing.Select(a => a.RoleId).Distinct().ToList();
        var known = (await roles.ListAsync(r => existingIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);

        var actorRank = existing.Where(a => a.UserId == actorId && known.ContainsKey(a.RoleId)).Select(a => SystemRoleRanks.Of(known[a.RoleId].Key))
            .Append(SystemRoleRanks.Of(members.First(m => m.UserId == actorId).Role))
            .Max();
        var forbidden = chosen.FirstOrDefault(r => r.IsSystem && SystemRoleRanks.Of(r.Key) > actorRank);
        if (forbidden is not null)
        {
            throw RoleErrors.Escalation($"You cannot assign the role [{forbidden.Key}].");
        }

        var custom = await store.PermissionsAsync(ids, cancellationToken).ConfigureAwait(false);
        var permissions = custom.Select(p => p.Permission)
            .Concat(chosen.Where(r => r.IsSystem).SelectMany(r => PermissionCatalog.DefaultsFor(r.Key)))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        RoleWriter.EnsureGrantable(custom.Select(p => p.Permission).Distinct(StringComparer.Ordinal), held);

        var wasOwner = target.IsOwner || existing.Any(a => a.UserId == userId && known.TryGetValue(a.RoleId, out var r) && string.Equals(r.Key, TenantRoles.Owner, StringComparison.Ordinal));
        var remainsOwner = chosen.Any(r => r.IsSystem && string.Equals(r.Key, TenantRoles.Owner, StringComparison.Ordinal));
        if (wasOwner && !remainsOwner && !members.Any(m => m.UserId != userId && m.IsOwner))
        {
            throw RoleErrors.LastOwner();
        }

        var primary = chosen.OrderByDescending(r => SystemRoleRanks.Of(r.Key)).First().Key;
        await segregation.ReviewAssignmentAsync(tenantId, userId, primary, permissions, cancellationToken).ConfigureAwait(false);

        foreach (var old in existing.Where(a => a.UserId == userId && a.CompanyId == companyId))
        {
            assignments.Remove(old);
        }

        foreach (var id in ids)
        {
            var assignment = new RoleAssignment(userId, id, companyId);
            assignment.AssignTenant(tenantId);
            await assignments.AddAsync(assignment, cancellationToken).ConfigureAwait(false);
        }

        await writer.AuditAsync(SecurityAuditEvents.RolesAssigned, string.Join(',', chosen.Select(r => r.Key).Order(StringComparer.Ordinal)), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
