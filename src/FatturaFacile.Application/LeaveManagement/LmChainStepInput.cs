// <copyright file="LmChainStepInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The sent values of one step of an approval chain.</summary>
public sealed record LmChainStepInput
{
    /// <summary>Gets the kind of approver.</summary>
    public string? ApproverKind { get; init; }

    /// <summary>Gets the role of the approver.</summary>
    public string? ApproverRole { get; init; }

    /// <summary>Gets the approver user.</summary>
    public Guid? ApproverUserId { get; init; }

    /// <summary>Gets the label.</summary>
    public string? Label { get; init; }
}
