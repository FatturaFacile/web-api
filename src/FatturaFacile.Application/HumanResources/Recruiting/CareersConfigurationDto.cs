// <copyright file="CareersConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The careers page settings of a company.</summary>
public sealed record CareersConfigurationDto
{
    /// <summary>Gets a value indicating whether the public careers page is on.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets the slug of the careers page.</summary>
    public string? Slug { get; init; }

    /// <summary>Gets the company name shown on the page.</summary>
    public string CompanyName { get; init; } = string.Empty;

    /// <summary>Gets the introduction by locale.</summary>
    public IReadOnlyDictionary<string, string> Intro { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the privacy notice by locale.</summary>
    public IReadOnlyDictionary<string, string> PrivacyNotice { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the link of the privacy policy.</summary>
    public string? PrivacyPolicyUrl { get; init; }

    /// <summary>Gets the version of the consent text.</summary>
    public string ConsentTextVersion { get; init; } = string.Empty;
}
