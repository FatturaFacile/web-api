// <copyright file="CareersSettingsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The careers page settings as a client sends them.</summary>
public sealed record CareersSettingsInput
{
    /// <summary>Gets a value indicating whether the page is on.</summary>
    public Optional<bool?> Enabled { get; init; }

    /// <summary>Gets the slug.</summary>
    public Optional<string?> Slug { get; init; }

    /// <summary>Gets the company name.</summary>
    public Optional<string?> CompanyName { get; init; }

    /// <summary>Gets the introduction by locale.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Intro { get; init; }

    /// <summary>Gets the privacy notice by locale.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> PrivacyNotice { get; init; }

    /// <summary>Gets the link of the privacy policy.</summary>
    public Optional<string?> PrivacyPolicyUrl { get; init; }

    /// <summary>Gets the version of the consent text.</summary>
    public Optional<string?> ConsentTextVersion { get; init; }
}
