// <copyright file="LmChainStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>One step of an approval chain.</summary>
public sealed record LmChainStepDto
{
    /// <summary>Gets the position, from 1.</summary>
    public int StepOrder { get; init; }

    /// <summary>Gets the label.</summary>
    public string? Label { get; init; }

    /// <summary>Gets the kind of approver.</summary>
    public string ApproverKind { get; init; } = string.Empty;

    /// <summary>Gets the role of the approver.</summary>
    public string? ApproverRole { get; init; }

    /// <summary>Gets the approver user.</summary>
    public Guid? ApproverUserId { get; init; }
}
