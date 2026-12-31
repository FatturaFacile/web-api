// <copyright file="IntercompanyEliminationEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// An entry of the elimination journal: one adjustment with its lines.
/// </summary>
public sealed record IntercompanyEliminationEntryDto
{
    /// <summary>Gets the adjustment.</summary>
    public Guid AdjustmentId { get; init; }

    /// <summary>Gets the rule that generated it.</summary>
    public string EliminationType { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the intercompany relation, if any.</summary>
    public Guid? RelationId { get; init; }

    /// <summary>Gets the member it is about, if any.</summary>
    public Guid? MemberTenantId { get; init; }

    /// <summary>Gets the document reference of a manual adjustment.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the amount.</summary>
    public string Amount { get; init; } = string.Empty;

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<IntercompanyEliminationLineDto> Lines { get; init; } = [];
}
