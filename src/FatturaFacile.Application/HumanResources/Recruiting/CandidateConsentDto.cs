// <copyright file="CandidateConsentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The privacy consent of a candidate.</summary>
public sealed record CandidateConsentDto
{
    /// <summary>Gets when the consent was given.</summary>
    public DateTime? GivenAt { get; init; }

    /// <summary>Gets the version of the consent text.</summary>
    public string? TextVersion { get; init; }

    /// <summary>Gets when the consent runs out.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets when the consent was extended last.</summary>
    public DateTime? ExtendedAt { get; init; }
}
