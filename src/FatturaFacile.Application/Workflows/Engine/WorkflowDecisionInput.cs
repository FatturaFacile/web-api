// <copyright file="WorkflowDecisionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>A decision of a member on a step.</summary>
/// <param name="StepId">The step.</param>
/// <param name="UserId">Who decides.</param>
/// <param name="Decision">The canonical decision.</param>
/// <param name="Comment">The comment.</param>
public sealed record WorkflowDecisionInput(Guid StepId, Guid UserId, string Decision, string? Comment)
{
    /// <summary>Gets the member a step is handed to.</summary>
    public Guid? ReassignToUserId { get; init; }

    /// <summary>Gets the signature payload, as JSON.</summary>
    public string? SignaturePayloadJson { get; init; }

    /// <summary>Gets the client address.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the client agent.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Gets how the decision was taken; null means in the application.</summary>
    public string? Channel { get; init; }
}
