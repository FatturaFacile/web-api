// <copyright file="MemberAdministration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// What the membership commands share: the actor, the room of the plan and the module levels.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The companies.</param>
/// <param name="modules">The module catalogue.</param>
/// <param name="plans">The plan of a company.</param>
/// <param name="currentUser">The signed-in account.</param>
/// <param name="tenantProvider">The current company.</param>
public sealed class MemberAdministration(
    IRepository<TenantMembership> memberships,
    IRepository<Tenant> tenants,
    IRepository<ModulePermission> modules,
    TenantPlanDescriber plans,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider)
{
    /// <summary>
    /// Loads the actor and the memberships of the current company.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The actor.</returns>
    /// <exception cref="BadRequestException">No company is selected.</exception>
    /// <exception cref="UnauthenticatedException">Nobody is signed in.</exception>
    public async Task<MemberActor> ActorAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var members = (await memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).ToList();
        var isOwner = members.Exists(m => m.UserId == userId && m.IsOwner && !m.IsSuspended);
        return new MemberActor(tenantId, userId, isOwner, members);
    }

    /// <summary>
    /// Describes the plan of the current company.
    /// </summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="EntityNotFoundException">The company does not exist.</exception>
    public async Task<TenantPlanDto> PlanAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AdminErrors.TenantNotFound, "The company does not exist.", parameters: null);
        return await plans.DescribeAsync(tenant, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Refuses another person when the active members and the open invitations already fill the plan.
    /// </summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="field">The field the validation error is reported on.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when there is room.</returns>
    /// <exception cref="RequestValidationException">The plan is full.</exception>
    public async Task EnsureRoomAsync(Guid tenantId, string field, CancellationToken cancellationToken)
    {
        var plan = await PlanAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (plan.MaxUsers is { } max && plan.ActiveUsers + plan.PendingInvitations + 1 > max)
        {
            throw RequestValidationException.ForField(field, string.Create(CultureInfo.InvariantCulture, $"The plan of the company allows at most {max} users."));
        }
    }

    /// <summary>
    /// Lists the module keys whose access can be configured per member.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The module keys.</returns>
    public async Task<IReadOnlyList<string>> ModulesAsync(CancellationToken cancellationToken) =>
        [.. (await modules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).Select(m => m.Module).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    /// <summary>
    /// Applies requested module levels to permission tokens; an unknown module or level is a validation error.
    /// </summary>
    /// <param name="permissions">The tokens the member holds.</param>
    /// <param name="levels">The requested level of each module.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting tokens.</returns>
    /// <exception cref="RequestValidationException">A module or a level is unknown.</exception>
    public async Task<IReadOnlyList<string>> ApplyLevelsAsync(IEnumerable<string> permissions, IReadOnlyDictionary<string, string?>? levels, CancellationToken cancellationToken)
    {
        var requested = levels ?? new Dictionary<string, string?>(StringComparer.Ordinal);
        HashSet<string> known = requested.Count == 0 ? [with(StringComparer.Ordinal)] : (await ModulesAsync(cancellationToken).ConfigureAwait(false)).ToHashSet(StringComparer.Ordinal);
        Dictionary<string, IReadOnlyList<string>> errors = [with(StringComparer.Ordinal)];
        foreach (var (module, level) in requested)
        {
            if (!known.Contains(module))
            {
                errors["modules." + module] = [$"The module {module} does not exist."];
            }
            else if (level is null || !AdminAccessCatalog.Levels.Contains(level, StringComparer.Ordinal))
            {
                errors["modules." + module] = ["The selected modules level is invalid."];
            }
        }

        return errors.Count > 0 ? throw new RequestValidationException(errors) : MemberAccessLevels.Apply(permissions, requested);
    }
}
