// <copyright file="JobFeedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The JSON job feed for job boards and aggregators.</summary>
public sealed record JobFeedDto
{
    /// <summary>Gets the version of the feed format.</summary>
    public string Version { get; init; } = "1.0";

    /// <summary>Gets the company name.</summary>
    public string Company { get; init; } = string.Empty;

    /// <summary>Gets the instant the feed was generated, as ISO 8601.</summary>
    public string GeneratedAt { get; init; } = string.Empty;

    /// <summary>Gets the published jobs.</summary>
    public IReadOnlyList<JobFeedEntryDto> Jobs { get; init; } = [];
}
