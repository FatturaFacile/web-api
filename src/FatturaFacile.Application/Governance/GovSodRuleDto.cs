// <copyright file="GovSodRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A segregation of duties rule.</summary>
public sealed record GovSodRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the duties of group A.</summary>
    public IReadOnlyList<string> DutiesA { get; init; } = [];

    /// <summary>Gets the duties of group B.</summary>
    public IReadOnlyList<string> DutiesB { get; init; } = [];

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the rule is checked.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
