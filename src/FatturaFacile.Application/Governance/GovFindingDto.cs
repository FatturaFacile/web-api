// <copyright file="GovFindingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A finding with its people and, on the single record, its remediation actions.</summary>
public sealed record GovFindingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the audit.</summary>
    public Guid? AuditId { get; init; }

    /// <summary>Gets the control.</summary>
    public Guid? ControlId { get; init; }

    /// <summary>Gets the risk.</summary>
    public Guid? RiskId { get; init; }

    /// <summary>Gets the source.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the recommendation.</summary>
    public string? Recommendation { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid? OwnerId { get; init; }

    /// <summary>Gets the owner by name.</summary>
    public GovPersonDto? Owner { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets why the risk was accepted.</summary>
    public string? AcceptedReason { get; init; }

    /// <summary>Gets when the risk was accepted.</summary>
    public DateTime? AcceptedAt { get; init; }

    /// <summary>Gets who accepted the risk.</summary>
    public GovPersonDto? AcceptedBy { get; init; }

    /// <summary>Gets when it was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets who closed it.</summary>
    public GovPersonDto? ClosedBy { get; init; }

    /// <summary>Gets the closure notes.</summary>
    public string? ClosureNotes { get; init; }

    /// <summary>Gets the number of actions.</summary>
    public int ActionsCount { get; init; }

    /// <summary>Gets the actions, on the single record.</summary>
    public IReadOnlyList<GovActionDto>? Actions { get; init; }

    /// <summary>Gets when it was raised.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
