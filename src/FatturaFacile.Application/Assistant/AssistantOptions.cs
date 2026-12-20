// <copyright file="AssistantOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// Configuration options for the assistant intent resolver.
/// </summary>
public sealed class AssistantOptions
{
    /// <summary>
    /// The default local keyword driver name.
    /// </summary>
    public const string LocalDriver = "local";

    /// <summary>
    /// Gets or sets the configured intent resolver driver ("local" for keyword matching, or an external driver name).
    /// </summary>
    public string Driver { get; set; } = LocalDriver;
}
