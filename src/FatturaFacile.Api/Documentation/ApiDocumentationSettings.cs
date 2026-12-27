// <copyright file="ApiDocumentationSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Documentation;

/// <summary>
/// The "ApiDocumentation" configuration section (Laravel "config/docs.php").
/// </summary>
public sealed class ApiDocumentationSettings
{
    /// <summary>
    /// The name of the configuration section.
    /// </summary>
    public const string SectionName = "ApiDocumentation";

    /// <summary>
    /// Gets or sets a value indicating whether the documentation routes answer at all.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether only platform administrators and listed addresses read the documentation.
    /// When not set it is required in production only.
    /// </summary>
    public bool? RequireAuthentication { get; set; }

    /// <summary>
    /// Gets or sets the e-mail addresses of the users who read the documentation besides platform administrators.
    /// </summary>
    public IReadOnlyList<string> AllowedEmails { get; set; } = [];
}
