// <copyright file="SignatureProviderSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The settings of a provider configuration that are not secret: where the provider is.</summary>
public sealed class SignatureProviderSettingsDto
{
    /// <summary>Gets or sets the base address of the provider API (HTTPS).</summary>
    public string? BaseUrl { get; set; }

    /// <summary>Gets or sets the paths of the endpoints by name.</summary>
    public IReadOnlyDictionary<string, string>? Endpoints { get; set; }
}
