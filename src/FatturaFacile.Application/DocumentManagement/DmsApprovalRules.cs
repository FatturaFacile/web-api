// <copyright file="DmsApprovalRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The rules of who decides a step of an approval request.</summary>
public static class DmsApprovalRules
{
    /// <summary>Finds the step that waits for a decision.</summary>
    /// <param name="request">The request.</param>
    /// <param name="steps">The steps of the template of the request.</param>
    /// <returns>The step, or null when the request is finished or lost its template.</returns>
    public static DmsApprovalTemplateStep? CurrentStep(DmsApprovalRequest request, IEnumerable<DmsApprovalTemplateStep> steps)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(steps);
        return request.TemplateId is null ? null : steps.FirstOrDefault(s => s.Position == request.CurrentStep);
    }

    /// <summary>Tells whether the viewer decides the step: the named user, or any member holding the named role.</summary>
    /// <param name="step">The step.</param>
    /// <param name="viewer">Who asks.</param>
    /// <returns>True for the approver.</returns>
    public static bool IsApprover(DmsApprovalTemplateStep step, DmsViewer viewer)
    {
        ArgumentNullException.ThrowIfNull(step);
        ArgumentNullException.ThrowIfNull(viewer);
        return step.ApproverType switch
        {
            DmsApproverTypes.User => step.ApproverUserId == viewer.UserId,
            DmsApproverTypes.Role => step.ApproverRole is not null && string.Equals(step.ApproverRole, viewer.Role, StringComparison.Ordinal),
            _ => false,
        };
    }
}
