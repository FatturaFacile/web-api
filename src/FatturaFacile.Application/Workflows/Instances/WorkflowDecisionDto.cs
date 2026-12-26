// <copyright file="WorkflowDecisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>A recorded decision.</summary>
public sealed record WorkflowDecisionDto
{
    /// <summary>Gets the decision id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the step.</summary>
    public Guid WorkflowInstanceStepId { get; init; }

    /// <summary>Gets the step (the name the application uses).</summary>
    public Guid StepId { get; init; }

    /// <summary>Gets who decided.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the name of who decided.</summary>
    public string? UserName { get; init; }

    /// <summary>Gets in whose name.</summary>
    public Guid EffectiveUserId { get; init; }

    /// <summary>Gets the decision.</summary>
    public string Decision { get; init; } = string.Empty;

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets the decision time.</summary>
    public DateTime DecidedAt { get; init; }

    /// <summary>Gets how the decision was taken; null means in the application.</summary>
    public string? Channel { get; init; }
}
