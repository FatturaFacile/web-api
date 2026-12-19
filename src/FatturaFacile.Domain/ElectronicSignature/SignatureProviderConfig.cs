// <copyright file="SignatureProviderConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The configuration of a signature provider of a company: where it is, how to reach it and whether it is the default.</summary>
public sealed class SignatureProviderConfig : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the provider, see <see cref="SignatureProviders"/>.</summary>
    public string Provider { get; set; } = SignatureProviders.Native;

    /// <summary>Gets or sets the territory, see <see cref="SignatureProviderJurisdictions"/>.</summary>
    public string Jurisdiction { get; set; } = SignatureProviderJurisdictions.Both;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the credentials, a JSON object that the secret protector encrypts.</summary>
    public string? CredentialsProtected { get; set; }

    /// <summary>Gets or sets the storage path of the PKCS#12 certificate.</summary>
    public string? CertificatePath { get; set; }

    /// <summary>Gets or sets a value indicating whether the configuration points to a test environment.</summary>
    public bool IsSandbox { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the configuration can be used.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the configuration is used when an envelope does not choose one.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets the JSON of the settings (base URL and endpoints).</summary>
    public string? SettingsJson { get; set; }

    /// <summary>Gets or sets when the connection was last tested.</summary>
    public DateTime? LastTestedAt { get; set; }

    /// <summary>Gets or sets the outcome of the last test: ok or failed.</summary>
    public string? LastTestStatus { get; set; }

    /// <summary>Gets or sets the message of the last test.</summary>
    public string? LastTestMessage { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
