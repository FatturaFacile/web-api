// <copyright file="DmsApprovalDecisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A decision taken on a step as returned to clients.</summary>
public sealed record DmsApprovalDecisionDto
{
    /// <summary>Gets the position of the step.</summary>
    public int StepPosition { get; init; }

    /// <summary>Gets the name of the step.</summary>
    public string StepName { get; init; } = string.Empty;

    /// <summary>Gets who decided.</summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>Gets the decision: "approved" or "rejected".</summary>
    public string Decision { get; init; } = string.Empty;

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets when the decision was taken.</summary>
    public DateTime DecidedAt { get; init; }
}
