// <copyright file="GovSodViolationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A violation of the register.</summary>
public sealed record GovSodViolationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the rule.</summary>
    public Guid RuleId { get; init; }

    /// <summary>Gets the code of the rule; null once the rule is deleted.</summary>
    public string? RuleCode { get; init; }

    /// <summary>Gets the title of the rule.</summary>
    public string? RuleTitle { get; init; }

    /// <summary>Gets the severity of the rule.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets the member.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the member with the name.</summary>
    public GovPersonDto? User { get; init; }

    /// <summary>Gets the held duty of group A.</summary>
    public string DutyA { get; init; } = string.Empty;

    /// <summary>Gets the held duty of group B.</summary>
    public string DutyB { get; init; } = string.Empty;

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the covering exception.</summary>
    public Guid? ExceptionId { get; init; }

    /// <summary>Gets when it was found.</summary>
    public DateTime DetectedAt { get; init; }

    /// <summary>Gets when it disappeared.</summary>
    public DateTime? ResolvedAt { get; init; }
}
