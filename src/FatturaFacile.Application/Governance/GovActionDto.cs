// <copyright file="GovActionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A remediation action with its owner, lateness and the completion and verification trail.</summary>
public sealed record GovActionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the finding.</summary>
    public Guid FindingId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid OwnerId { get; init; }

    /// <summary>Gets the owner by name.</summary>
    public GovPersonDto? Owner { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the due date passed with the action still to be carried out.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets when it was completed.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets who completed it.</summary>
    public GovPersonDto? CompletedBy { get; init; }

    /// <summary>Gets the completion notes.</summary>
    public string? CompletionNotes { get; init; }

    /// <summary>Gets when it was verified.</summary>
    public DateTime? VerifiedAt { get; init; }

    /// <summary>Gets who verified it.</summary>
    public GovPersonDto? VerifiedBy { get; init; }

    /// <summary>Gets the verification notes.</summary>
    public string? VerificationNotes { get; init; }

    /// <summary>Gets the finding in short.</summary>
    public GovActionFindingDto? Finding { get; init; }

    /// <summary>Gets when it was raised.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
