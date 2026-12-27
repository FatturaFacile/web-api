// <copyright file="GovRiskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A risk of the register with its scores and ratings.</summary>
public sealed record GovRiskDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the inherent likelihood.</summary>
    public int Likelihood { get; init; }

    /// <summary>Gets the inherent impact.</summary>
    public int Impact { get; init; }

    /// <summary>Gets the inherent score.</summary>
    public int InherentScore { get; init; }

    /// <summary>Gets the inherent rating.</summary>
    public string InherentRating { get; init; } = string.Empty;

    /// <summary>Gets the residual likelihood.</summary>
    public int? ResidualLikelihood { get; init; }

    /// <summary>Gets the residual impact.</summary>
    public int? ResidualImpact { get; init; }

    /// <summary>Gets the residual score.</summary>
    public int? ResidualScore { get; init; }

    /// <summary>Gets the residual rating.</summary>
    public string? ResidualRating { get; init; }

    /// <summary>Gets the treatment.</summary>
    public string? Treatment { get; init; }

    /// <summary>Gets the notes of the treatment.</summary>
    public string? TreatmentNotes { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid? OwnerId { get; init; }

    /// <summary>Gets the owner by name.</summary>
    public GovPersonDto? Owner { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the date of the next review.</summary>
    public DateOnly? NextReviewDate { get; init; }

    /// <summary>Gets a value indicating whether the review is late.</summary>
    public bool IsReviewOverdue { get; init; }

    /// <summary>Gets when it was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the mitigating controls, on the single record only.</summary>
    public IReadOnlyList<GovControlDto>? Controls { get; init; }

    /// <summary>Gets when it was registered.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
