// <copyright file="DocumentSigningSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>How a company signs documents: with the local seal or with its own certificate.</summary>
public sealed class DocumentSigningSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the driver, one of <see cref="SigningDrivers"/>.</summary>
    public string Driver { get; set; } = SigningDrivers.Local;

    /// <summary>Gets or sets the protected certificate, as PEM.</summary>
    public string? Certificate { get; set; }

    /// <summary>Gets or sets the protected private key, as PEM.</summary>
    public string? PrivateKey { get; set; }

    /// <summary>Gets or sets the protected passphrase of the private key.</summary>
    public string? Passphrase { get; set; }

    /// <summary>Gets or sets when the certificate expires.</summary>
    public DateTime? CertificateExpiresAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
