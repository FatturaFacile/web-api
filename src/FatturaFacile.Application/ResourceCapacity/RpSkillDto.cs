// <copyright file="RpSkillDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A skill of the taxonomy.</summary>
public sealed record RpSkillDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string SkillName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a certificate is needed.</summary>
    public bool RequiresCertification { get; init; }

    /// <summary>Gets the certificate code.</summary>
    public string? CertificationCode { get; init; }
}
