// <copyright file="SdiOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// Installation settings of the SDI module (section "Sdi").
/// </summary>
public sealed class SdiOptions
{
    /// <summary>
    /// The configuration section.
    /// </summary>
    public const string SectionName = "Sdi";

    /// <summary>
    /// Gets or sets the channel of a tenant that chose none (empty: such a tenant cannot send).
    /// </summary>
    public string? DefaultChannel { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the connection test may reach mail servers on a private network.
    /// </summary>
    public bool AllowPrivateMailHosts { get; set; }
}
