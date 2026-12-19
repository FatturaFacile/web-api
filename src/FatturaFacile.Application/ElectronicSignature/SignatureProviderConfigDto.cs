// <copyright file="SignatureProviderConfigDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A provider configuration as the API shows it: the credentials are never returned, only the names of those that are set.</summary>
public sealed class SignatureProviderConfigDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the provider.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the territory: CH, EU or BOTH.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the configuration points to a test environment.</summary>
    public bool IsSandbox { get; init; }

    /// <summary>Gets a value indicating whether the configuration can be used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether the configuration is the default.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets a value indicating whether a certificate is stored.</summary>
    public bool HasCertificate { get; init; }

    /// <summary>Gets or sets the names of the credentials that have a value.</summary>
    public IReadOnlyList<string> ConfiguredCredentials { get; set; } = [];

    /// <summary>Gets the settings that are not secret.</summary>
    public SignatureProviderSettingsDto? Settings { get; init; }

    /// <summary>Gets when the connection was last tested.</summary>
    public DateTime? LastTestedAt { get; init; }

    /// <summary>Gets the outcome of the last test.</summary>
    public string? LastTestStatus { get; init; }

    /// <summary>Gets the message of the last test.</summary>
    public string? LastTestMessage { get; init; }

    /// <summary>Gets when the configuration was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
