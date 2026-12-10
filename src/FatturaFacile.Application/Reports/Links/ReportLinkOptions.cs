// <copyright file="ReportLinkOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.Links;

/// <summary>
/// The settings of the links inside the scheduled report mails (configuration section "Reports").
/// </summary>
public sealed class ReportLinkOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Reports";

    /// <summary>
    /// Gets or sets the secret the links are signed with. When it is blank a random secret of the running process is used,
    /// so links issued before a restart stop working.
    /// </summary>
    public string? SigningKey { get; set; }

    /// <summary>
    /// Gets or sets the address of the web application the click tracking redirects to.
    /// </summary>
    public string FrontendUrl { get; set; } = "https://localhost:4200";
}
