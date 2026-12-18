// <copyright file="LmViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Builds the views of the leave management records.</summary>
public static class LmViews
{
    /// <summary>Builds the view of a chain.</summary>
    /// <param name="source">The chain.</param>
    /// <param name="steps">The steps of the chain, in any order.</param>
    /// <returns>The view.</returns>
    public static LmChainDto Chain(LmApprovalChain source, IEnumerable<LmApprovalChainStep> steps)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(steps);
        return new LmChainDto
        {
            Id = source.Id,
            Name = source.Name,
            LeaveType = source.LeaveType,
            Country = source.Country,
            IsActive = source.IsActive,
            Steps =
            [
                .. steps.OrderBy(x => x.StepOrder).Select(x => new LmChainStepDto
                {
                    StepOrder = x.StepOrder,
                    Label = x.Label,
                    ApproverKind = x.ApproverKind,
                    ApproverRole = x.ApproverRole,
                    ApproverUserId = x.ApproverUserId,
                }),
            ],
        };
    }

    /// <summary>Tells whether a delegation applies on a day.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="day">The day.</param>
    /// <returns>True when the delegation is not revoked and the day lies in its period.</returns>
    public static bool IsActiveAt(LmApprovalDelegation delegation, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        return delegation.RevokedAt is null && delegation.ValidFrom <= day && delegation.ValidTo >= day;
    }
}
