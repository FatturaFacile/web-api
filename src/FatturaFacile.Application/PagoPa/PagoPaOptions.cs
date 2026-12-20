// <copyright file="PagoPaOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>The settings of the PagoPA services.</summary>
public sealed class PagoPaOptions
{
    /// <summary>The name of the configuration section.</summary>
    public const string SectionName = "PagoPa";

    /// <summary>Gets or sets a value indicating whether the sandbox may be used.</summary>
    public bool? AllowSandbox { get; set; }

    /// <summary>Gets or sets a value indicating whether the services may live on a private network.</summary>
    public bool AllowPrivateGatewayHosts { get; set; }

    /// <summary>Gets or sets the address of the App IO services.</summary>
    public string AppIoBaseUrl { get; set; } = "https://api.io.pagopa.it/api/v1";
}
