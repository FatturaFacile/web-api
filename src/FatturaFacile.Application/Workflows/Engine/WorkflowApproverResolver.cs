// <copyright file="WorkflowApproverResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Application.Workflows.Matrices;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Turns the assignee of an approval node into approvers. The initiator never approves the own request.</summary>
/// <param name="people">The members of the tenant.</param>
public sealed class WorkflowApproverResolver(IWorkflowPeopleDirectory people)
{
    /// <summary>The approvers in order; none when the node cannot be assigned.</summary>
    /// <param name="node">The node.</param>
    /// <param name="initiatorId">The initiator id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<WorkflowApprover>> ResolveAsync(WorkflowNode node, Guid initiatorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(node);
        return ResolveCoreAsync(node, initiatorId, cancellationToken);
    }

    /// <summary>The approvers a matrix tier names; none when it names nobody who may approve.</summary>
    /// <param name="tier">The tier.</param>
    /// <param name="initiatorId">The initiator id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<WorkflowApprover>> ResolveTierAsync(WorkflowMatrixTier tier, Guid initiatorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tier);
        return ResolveTierCoreAsync(tier, initiatorId, cancellationToken);
    }

    /// <summary>The administrators, else the owners: who decides when nobody else can.</summary>
    /// <param name="initiatorId">The initiator id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<WorkflowApprover>> AdministratorsAsync(Guid initiatorId, CancellationToken cancellationToken)
    {
        var admins = await RoleAsync(TenantRoles.Admin, initiatorId, cancellationToken).ConfigureAwait(false);
        return admins.Count > 0 ? admins : await RoleAsync(TenantRoles.Owner, initiatorId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<WorkflowApprover>> ResolveTierCoreAsync(WorkflowMatrixTier tier, Guid initiatorId, CancellationToken cancellationToken)
    {
        switch (tier.ApproverType)
        {
            case WorkflowMatrixApproverTypes.User:
                return await MembersAsync(Guid.TryParse(tier.ApproverValue, out var user) ? [user] : [], initiatorId, cancellationToken)
                    .ConfigureAwait(false);
            case WorkflowMatrixApproverTypes.Role when !string.IsNullOrWhiteSpace(tier.ApproverValue):
                return await RoleAsync(tier.ApproverValue, initiatorId, cancellationToken).ConfigureAwait(false);
            case WorkflowMatrixApproverTypes.ReportingManager:
                var manager = await people.ManagerOfAsync(initiatorId, cancellationToken).ConfigureAwait(false);
                var found = await MembersAsync(manager is { } id ? [id] : [], initiatorId, cancellationToken).ConfigureAwait(false);
                return found.Count > 0 ? found : await AdministratorsAsync(initiatorId, cancellationToken).ConfigureAwait(false);
            default:
                return [];
        }
    }

    private async Task<IReadOnlyList<WorkflowApprover>> RoleAsync(string role, Guid initiatorId, CancellationToken cancellationToken)
    {
        var holders = await people.MembersWithRoleAsync(role, cancellationToken).ConfigureAwait(false);
        return holders.Any(u => u != initiatorId) ? [new WorkflowApprover(UserId: null, role)] : [];
    }

    private async Task<IReadOnlyList<WorkflowApprover>> ResolveCoreAsync(WorkflowNode node, Guid initiatorId, CancellationToken cancellationToken)
    {
        switch (node.AssigneeType)
        {
            case WorkflowAssigneeTypes.DirectUser:
            case WorkflowAssigneeTypes.UserList:
            case WorkflowAssigneeTypes.UserListSequential:
                return await MembersAsync(WorkflowUserList.Parse(node.AssigneeId), initiatorId, cancellationToken).ConfigureAwait(false);
            case WorkflowAssigneeTypes.ReportingManager:
                var manager = await people.ManagerOfAsync(initiatorId, cancellationToken).ConfigureAwait(false);
                return await MembersAsync(manager is { } id ? [id] : [], initiatorId, cancellationToken).ConfigureAwait(false);
            case WorkflowAssigneeTypes.Role when !string.IsNullOrWhiteSpace(node.AssigneeId):
                var holders = await people.MembersWithRoleAsync(node.AssigneeId, cancellationToken).ConfigureAwait(false);
                List<Guid> others = [.. holders.Where(u => u != initiatorId)];
                if (others.Count == 0)
                {
                    return [];
                }

                return WorkflowQuorum.AnyoneApproves(node.ApprovalType)
                    ? [new WorkflowApprover(UserId: null, node.AssigneeId)]
                    : [.. others.Order().Select(u => new WorkflowApprover(u, Role: null))];
            default:
                return [];
        }
    }

    private async Task<IReadOnlyList<WorkflowApprover>> MembersAsync(IReadOnlyList<Guid> userIds, Guid initiatorId, CancellationToken cancellationToken)
    {
        List<WorkflowApprover> approvers = [];
        foreach (var userId in userIds.Distinct().Where(u => u != initiatorId))
        {
            if (await people.RoleOfAsync(userId, cancellationToken).ConfigureAwait(false) is not null)
            {
                approvers.Add(new WorkflowApprover(userId, Role: null));
            }
        }

        return approvers;
    }
}
