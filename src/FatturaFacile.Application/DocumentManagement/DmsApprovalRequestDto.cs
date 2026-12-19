// <copyright file="DmsApprovalRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>An approval request as returned to clients.</summary>
public sealed record DmsApprovalRequestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid DocumentId { get; init; }

    /// <summary>Gets the title of the document.</summary>
    public string? DocumentTitle { get; init; }

    /// <summary>Gets the version of the document under approval.</summary>
    public Guid? DocumentVersionId { get; init; }

    /// <summary>Gets the template.</summary>
    public Guid? TemplateId { get; init; }

    /// <summary>Gets the name of the template when the request was made.</summary>
    public string TemplateName { get; init; } = string.Empty;

    /// <summary>Gets the status: pending, approved, rejected or cancelled.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the position of the step that waits for a decision.</summary>
    public int CurrentStep { get; init; }

    /// <summary>Gets the number of steps.</summary>
    public int TotalSteps { get; init; }

    /// <summary>Gets the step that waits for a decision; null when the request is finished.</summary>
    public DmsApprovalStepDto? CurrentStepDetail { get; init; }

    /// <summary>Gets who asked for the approval.</summary>
    public Guid? RequestedBy { get; init; }

    /// <summary>Gets the note of the requester.</summary>
    public string? Note { get; init; }

    /// <summary>Gets when the request was decided or cancelled.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets when the request was made.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the decisions taken so far; null in the lists.</summary>
    public IReadOnlyList<DmsApprovalDecisionDto>? Decisions { get; init; }
}
