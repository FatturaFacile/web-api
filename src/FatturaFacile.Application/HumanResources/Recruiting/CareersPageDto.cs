// <copyright file="CareersPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The public careers page of a company; it carries no candidate data.</summary>
public sealed record CareersPageDto
{
    /// <summary>Gets the company name.</summary>
    public string CompanyName { get; init; } = string.Empty;

    /// <summary>Gets the introduction in the language asked for, else in English, else in the first one written.</summary>
    public string Intro { get; init; } = string.Empty;

    /// <summary>Gets the privacy notice, chosen like the introduction.</summary>
    public string PrivacyNotice { get; init; } = string.Empty;

    /// <summary>Gets the link of the privacy policy.</summary>
    public string? PrivacyPolicyUrl { get; init; }

    /// <summary>Gets the version of the consent text.</summary>
    public string ConsentTextVersion { get; init; } = string.Empty;

    /// <summary>Gets the languages the page is available in.</summary>
    public IReadOnlyList<string> AvailableLocales { get; init; } = [];

    /// <summary>Gets the months an application is kept by default.</summary>
    public int RetentionMonths { get; init; }
}
