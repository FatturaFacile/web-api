// <copyright file="ProcurementApprovers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Application.Workflows.Matrices;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Procurement.Approvals;

/// <summary>
/// Turns the levels of a procurement matrix into workflow tiers. As in Laravel, the owner stands for the administrator
/// role when no other administrator can decide.
/// </summary>
/// <param name="people">The members.</param>
/// <param name="resolver">The approver resolver.</param>
public sealed class ProcurementApprovers(IWorkflowPeopleDirectory people, WorkflowApproverResolver resolver)
{
    /// <summary>The tiers of the levels.</summary>
    /// <param name="levels">The levels.</param>
    /// <param name="excluded">Who never approves: the initiator and the makers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tiers.</returns>
    public Task<IReadOnlyList<WorkflowMatrixTier>> TiersAsync(
        IReadOnlyList<ApprovalLevel> levels,
        IReadOnlyCollection<Guid> excluded,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(levels);
        ArgumentNullException.ThrowIfNull(excluded);
        return TiersCoreAsync(levels, excluded, cancellationToken);
    }

    private async Task<IReadOnlyList<WorkflowMatrixTier>> TiersCoreAsync(
        IReadOnlyList<ApprovalLevel> levels,
        IReadOnlyCollection<Guid> excluded,
        CancellationToken cancellationToken)
    {
        List<WorkflowMatrixTier> tiers = [];
        foreach (var level in levels.OrderBy(l => l.TierLevel))
        {
            var value = level.ApproverValue;
            if (string.Equals(level.ApproverType, WorkflowMatrixApproverTypes.Role, StringComparison.Ordinal)
                && string.Equals(value, TenantRoles.Admin, StringComparison.Ordinal)
                && !await AnyOfAsync(value, excluded, cancellationToken).ConfigureAwait(false))
            {
                value = TenantRoles.Owner;
            }

            tiers.Add(new WorkflowMatrixTier
            {
                TierLevel = level.TierLevel,
                ApproverType = level.ApproverType,
                ApproverValue = value,
                ApprovalType = WorkflowApprovalTypes.AndParallel,
            });
        }

        return tiers;
    }

    /// <summary>Refuses an approval that nobody could complete.</summary>
    /// <param name="levels">The levels.</param>
    /// <param name="initiatorId">Who asks for the approval.</param>
    /// <param name="makers">Who made the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A level has nobody who may approve.</exception>
    public Task EnsureApprovableAsync(
        IReadOnlyList<ApprovalLevel> levels,
        Guid initiatorId,
        IReadOnlyCollection<Guid> makers,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(levels);
        ArgumentNullException.ThrowIfNull(makers);
        return EnsureApprovableCoreAsync(levels, initiatorId, makers, cancellationToken);
    }

    private async Task EnsureApprovableCoreAsync(
        IReadOnlyList<ApprovalLevel> levels,
        Guid initiatorId,
        IReadOnlyCollection<Guid> makers,
        CancellationToken cancellationToken)
    {
        List<Guid> excluded = [initiatorId, .. makers];
        foreach (var tier in await TiersAsync(levels, excluded, cancellationToken).ConfigureAwait(false))
        {
            var approvers = await resolver.ResolveTierAsync(tier, initiatorId, cancellationToken).ConfigureAwait(false);
            var usable = false;
            foreach (var approver in approvers)
            {
                usable |= approver.UserId is { } user
                    ? !excluded.Contains(user)
                    : await AnyOfAsync(approver.Role!, excluded, cancellationToken).ConfigureAwait(false);
            }

            if (!usable)
            {
                throw ProcurementErrors.RuleViolation(
                    "approval",
                    string.Create(CultureInfo.InvariantCulture, $"Nobody can approve level {tier.TierLevel} of the approval matrix: add an approver other than the requester."));
            }
        }
    }

    private async Task<bool> AnyOfAsync(string role, IReadOnlyCollection<Guid> excluded, CancellationToken cancellationToken)
    {
        var holders = await people.MembersWithRoleAsync(role, cancellationToken).ConfigureAwait(false);
        return holders.Any(u => !excluded.Contains(u));
    }
}
