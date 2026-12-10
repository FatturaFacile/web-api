// <copyright file="SupportBootstrapOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupportBootstrap;

/// <summary>
/// The settings of the support account bootstrap (Laravel "services.bootstrap"), section "Bootstrap".
/// </summary>
public sealed class SupportBootstrapOptions
{
    /// <summary>The name of the configuration section.</summary>
    public const string SectionName = "Bootstrap";

    /// <summary>
    /// Gets or sets the secret expected in the "X-Bootstrap-Secret" header (Laravel "BOOTSTRAP_SUPPORT_SECRET"). When empty the
    /// endpoint stays closed.
    /// </summary>
    public string? Secret { get; set; }
}
