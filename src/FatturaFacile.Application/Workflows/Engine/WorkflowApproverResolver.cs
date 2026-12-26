// <copyright file="WorkflowApproverResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Instances;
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
