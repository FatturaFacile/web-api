// <copyright file="WebsiteSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// The "Website" configuration section.
/// </summary>
public sealed class WebsiteSettings
{
    /// <summary>
    /// The name of the configuration section.
    /// </summary>
    public const string SectionName = "Website";

    /// <summary>
    /// Gets or sets the public website the root of the API redirects to.
    /// </summary>
    public Uri PublicUrl { get; set; } = new("https://www.fatturafacile.eu");
}
