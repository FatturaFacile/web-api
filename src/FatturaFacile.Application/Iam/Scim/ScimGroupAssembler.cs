// <copyright file="ScimGroupAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Builds <see cref="ScimGroupResource"/> values and applies membership changes of a group (the members of a group
/// are the tenant members holding the mapped role).
/// </summary>
/// <param name="directory">The user directory.</param>
public sealed class ScimGroupAssembler(IScimUserDirectory directory)
{
    /// <summary>
    /// Builds the resource of a mapping.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="mapping">The mapping.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group.</returns>
    public Task<ScimGroupResource> AssembleAsync(Guid tenantId, ScimGroupMapping mapping, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        return AssembleCoreAsync(tenantId, mapping, cancellationToken);
    }

    /// <summary>
    /// Gives the role of the group to some users and returns the default role to others that left it.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="mapping">The group mapping.</param>
    /// <param name="add">The users joining the group.</param>
    /// <param name="remove">The users leaving the group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged (404 for an unknown member).</returns>
    /// <exception cref="EntityNotFoundException">A user to add is unknown.</exception>
    public Task ApplyMembersAsync(Guid tenantId, ScimGroupMapping mapping, IEnumerable<Guid> add, IEnumerable<Guid> remove, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        ArgumentNullException.ThrowIfNull(add);
        ArgumentNullException.ThrowIfNull(remove);
        return ApplyMembersCoreAsync(tenantId, mapping, add, remove, cancellationToken);
    }

    private async Task<ScimGroupResource> AssembleCoreAsync(Guid tenantId, ScimGroupMapping mapping, CancellationToken cancellationToken)
    {
        var members = await directory.ListByRoleAsync(tenantId, mapping.Role, cancellationToken).ConfigureAwait(false);
        return new ScimGroupResource(mapping.Id, mapping.GroupName, mapping.Role, members);
    }

    private async Task ApplyMembersCoreAsync(Guid tenantId, ScimGroupMapping mapping, IEnumerable<Guid> add, IEnumerable<Guid> remove, CancellationToken cancellationToken)
    {
        var holders = (await directory.ListByRoleAsync(tenantId, mapping.Role, cancellationToken).ConfigureAwait(false)).Select(u => u.Id).ToHashSet();
        foreach (var id in remove.Where(holders.Contains))
        {
            _ = await directory.SetRoleAsync(tenantId, id, ProvisionableRoles.Default, cancellationToken).ConfigureAwait(false);
        }

        foreach (var id in add)
        {
            if (!await directory.SetRoleAsync(tenantId, id, mapping.Role, cancellationToken).ConfigureAwait(false))
            {
                throw EntityNotFoundException.For("User", id);
            }
        }
    }
}
