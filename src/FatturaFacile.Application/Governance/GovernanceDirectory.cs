// <copyright file="GovernanceDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>The members of the active company, to show owners and testers by name and to check who may own a record.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="members">The member accounts.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class GovernanceDirectory(IRepository<TenantMembership> memberships, IMemberDirectory members, ITenantProvider tenant)
{
    /// <summary>Lists the active members by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    public async Task<IReadOnlyList<GovMemberDto>> ListAsync(CancellationToken cancellationToken)
    {
        var rows = await RowsAsync(cancellationToken).ConfigureAwait(false);
        var active = rows.Where(m => !m.IsSuspended).ToDictionary(m => m.UserId, m => m.Role);
        var accounts = await members.ListAsync([.. active.Keys], cancellationToken).ConfigureAwait(false);
        return [.. accounts.OrderBy(a => a.Name, StringComparer.Ordinal).Select(a => new GovMemberDto(a.Id, a.Name, active[a.Id]))];
    }

    /// <summary>Refuses an owner who is not an active member.</summary>
    /// <param name="userId">The owner, or null for none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The owner is not an active member.</exception>
    public async Task EnsureOwnerAsync(Guid? userId, CancellationToken cancellationToken)
    {
        if (userId is not { } owner)
        {
            return;
        }

        var rows = await RowsAsync(cancellationToken).ConfigureAwait(false);
        if (!rows.Any(m => m.UserId == owner && !m.IsSuspended))
        {
            throw GovernanceErrors.UnknownOwner();
        }
    }

    /// <summary>Refuses a person who is not an active member of the company.</summary>
    /// <param name="userId">The person, or null when unchanged.</param>
    /// <param name="field">The field that names the person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The person is not a member.</exception>
    public async Task EnsureMemberAsync(Guid? userId, string field, CancellationToken cancellationToken)
    {
        if (userId is not { } member)
        {
            return;
        }

        var rows = await RowsAsync(cancellationToken).ConfigureAwait(false);
        if (!rows.Any(m => m.UserId == member && !m.IsSuspended))
        {
            throw GovernanceErrors.UnknownMember(field);
        }
    }

    /// <summary>Gets the references of the given users; unknown users keep their id with an empty name.</summary>
    /// <param name="userIds">The users; null entries are ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The references by user id.</returns>
    public Task<IReadOnlyDictionary<Guid, GovPersonDto>> ReferencesAsync(IEnumerable<Guid?> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return ReferencesCoreAsync(userIds, cancellationToken);
    }

    private Task<IReadOnlyList<TenantMembership>> RowsAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? throw GovernanceErrors.Forbidden();
        return memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, GovPersonDto>> ReferencesCoreAsync(IEnumerable<Guid?> userIds, CancellationToken cancellationToken)
    {
        List<Guid> ids = [.. userIds.OfType<Guid>().Distinct()];
        if (ids.Count == 0)
        {
            return new Dictionary<Guid, GovPersonDto>();
        }

        var rows = await RowsAsync(cancellationToken).ConfigureAwait(false);
        var known = rows.Select(m => m.UserId).ToHashSet();
        var accounts = await members.ListAsync([.. ids.Where(known.Contains)], cancellationToken).ConfigureAwait(false);
        var names = accounts.ToDictionary(a => a.Id, a => a.Name);
        return ids.ToDictionary(id => id, id => new GovPersonDto(id, names.GetValueOrDefault(id, string.Empty)));
    }
}
