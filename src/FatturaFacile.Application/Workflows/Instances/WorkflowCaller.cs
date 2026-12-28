// <copyright file="WorkflowCaller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The signed-in member, as the approval engine sees it.</summary>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="people">The members of the tenant.</param>
/// <param name="gate">The module access rules.</param>
public sealed class WorkflowCaller(ICurrentUserService currentUser, ITenantProvider tenant, IWorkflowPeopleDirectory people, IModuleAccessGate gate)
{
    /// <summary>Gets the user id.</summary>
    public Guid UserId => Member(currentUser.UserId);

    /// <summary>Gets the tenant id.</summary>
    public Guid TenantId => Member(tenant.TenantId);

    /// <summary>The role of the caller, empty when the caller is not an active member.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<string> RoleAsync(CancellationToken cancellationToken) =>
        await people.RoleOfAsync(UserId, cancellationToken).ConfigureAwait(false) ?? string.Empty;

    /// <summary>Tells whether the caller administers workflows.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<bool> IsDesignerAsync(CancellationToken cancellationToken) =>
        gate.AllowsAsync(UserId, TenantId, "workflow_design", ModuleAccessLevel.Write, cancellationToken);

    /// <summary>Tells whether the caller may read the documents of a subject type.</summary>
    /// <param name="subjectType">The subject type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<bool> MayReadSubjectAsync(string subjectType, CancellationToken cancellationToken)
    {
        if (!WorkflowSubjects.Modules.TryGetValue(subjectType, out var modules))
        {
            return false;
        }

        foreach (var module in modules)
        {
            if (await gate.AllowsAsync(UserId, TenantId, module, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false))
            {
                return true;
            }
        }

        return false;
    }

    private static Guid Member(Guid? id) =>
        id ?? throw new ForbiddenAccessException("workflow_member_required", "Only a member of the tenant can do this.");
}
