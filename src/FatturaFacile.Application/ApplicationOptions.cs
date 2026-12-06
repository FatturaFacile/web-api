// <copyright file="ApplicationOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application;

/// <summary>
/// Settings of the Application layer registration.
/// </summary>
public sealed class ApplicationOptions
{
    /// <summary>
    /// Gets or sets the MediatR commercial license key, when licensed.
    /// </summary>
    public string? MediatRLicenseKey { get; set; }

    /// <summary>
    /// Gets or sets the AutoMapper commercial license key, when licensed.
    /// </summary>
    public string? AutoMapperLicenseKey { get; set; }
}
