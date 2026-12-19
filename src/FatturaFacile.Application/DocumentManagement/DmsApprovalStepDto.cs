// <copyright file="DmsApprovalStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A step of an approval route as returned to clients.</summary>
public sealed record DmsApprovalStepDto
{
    /// <summary>Gets the position of the step, from 1.</summary>
    public int Position { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets who decides: "user" or "role".</summary>
    public string ApproverType { get; init; } = string.Empty;

    /// <summary>Gets the member who decides.</summary>
    public Guid? ApproverUserId { get; init; }

    /// <summary>Gets the role who decides.</summary>
    public string? ApproverRole { get; init; }
}
