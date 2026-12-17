// <copyright file="ProcedureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>A version of a controlled procedure.</summary>
public sealed record ProcedureDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the text.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid? OwnerId { get; init; }

    /// <summary>Gets the author.</summary>
    public Guid? AuthorId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the effective date.</summary>
    public DateOnly? EffectiveDate { get; init; }

    /// <summary>Gets the review date.</summary>
    public DateOnly? ReviewDueDate { get; init; }

    /// <summary>Gets when it was submitted.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets when it was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets who approved it.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when it was rejected.</summary>
    public DateTime? RejectedAt { get; init; }

    /// <summary>Gets who rejected it.</summary>
    public Guid? RejectedBy { get; init; }

    /// <summary>Gets why it was rejected.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
