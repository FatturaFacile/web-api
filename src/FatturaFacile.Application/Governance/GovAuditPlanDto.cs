// <copyright file="GovAuditPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>An annual audit plan.</summary>
public sealed record GovAuditPlanDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when it was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets who approved it.</summary>
    public GovPersonDto? ApprovedBy { get; init; }

    /// <summary>Gets when it was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the number of audits.</summary>
    public int AuditsCount { get; init; }

    /// <summary>Gets the audits, on the single record only.</summary>
    public IReadOnlyList<GovAuditDto>? Audits { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
