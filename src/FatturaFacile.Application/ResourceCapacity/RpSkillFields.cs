// <copyright file="RpSkillFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The sent fields of a skill.</summary>
public abstract record RpSkillFields
{
    /// <summary>Gets the category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> SkillName { get; init; }

    /// <summary>Gets whether a certificate is needed.</summary>
    public Optional<bool?> RequiresCertification { get; init; }

    /// <summary>Gets the certificate code.</summary>
    public Optional<string?> CertificationCode { get; init; }
}
