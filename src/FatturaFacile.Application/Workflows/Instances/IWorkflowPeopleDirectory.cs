// <copyright file="IWorkflowPeopleDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The members of the current tenant, as the approval engine needs them. Suspended members do not count.</summary>
public interface IWorkflowPeopleDirectory
{
    /// <summary>The role of an active member, or null.</summary>
    /// <param name="userId">The user id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<string?> RoleOfAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>The active members holding a role.</summary>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<Guid>> MembersWithRoleAsync(string role, CancellationToken cancellationToken);

    /// <summary>The reporting manager of a user who is an employee, or null.</summary>
    /// <param name="userId">The user id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<Guid?> ManagerOfAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>The display names of members of the tenant.</summary>
    /// <param name="userIds">The user ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}
