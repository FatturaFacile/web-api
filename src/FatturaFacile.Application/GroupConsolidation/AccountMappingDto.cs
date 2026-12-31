// <copyright file="AccountMappingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A mapping of a source account to a group account.</summary>
public sealed record AccountMappingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the entity.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the source account.</summary>
    public string SourceAccountCode { get; init; } = string.Empty;

    /// <summary>Gets the group account.</summary>
    public string GroupAccountCode { get; init; } = string.Empty;

    /// <summary>Gets the intercompany tag.</summary>
    public string? IcTag { get; init; }

    /// <summary>Gets the counterparty.</summary>
    public Guid? CounterpartyNodeId { get; init; }
}
