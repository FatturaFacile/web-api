// <copyright file="ShareDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A share of a dashboard or of a saved query.</summary>
public sealed record ShareDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the resource type.</summary>
    public string ResourceType { get; init; } = string.Empty;

    /// <summary>Gets the resource.</summary>
    public Guid ResourceId { get; init; }

    /// <summary>Gets the member.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the name of the member.</summary>
    public string? UserName { get; init; }

    /// <summary>Gets the permission.</summary>
    public string Permission { get; init; } = string.Empty;

    /// <summary>Gets when it was shared.</summary>
    public DateTime? CreatedAt { get; init; }
}
