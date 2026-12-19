// <copyright file="TenantLetterheadProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The brand stationery of a company: logos, header and footer, colours and the accounts printed on its documents.</summary>
public sealed class TenantLetterheadProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the brand name.</summary>
    public string BrandName { get; set; } = string.Empty;

    /// <summary>Gets or sets the path of the logo.</summary>
    public string? LogoAssetPath { get; set; }

    /// <summary>Gets or sets the path of the secondary logo.</summary>
    public string? SecondaryLogoPath { get; set; }

    /// <summary>Gets or sets the JSON header.</summary>
    public string? HeaderHtmlJson { get; set; }

    /// <summary>Gets or sets the JSON footer.</summary>
    public string? FooterHtmlJson { get; set; }

    /// <summary>Gets or sets the primary colour.</summary>
    public string? PrimaryColorHex { get; set; }

    /// <summary>Gets or sets the accent colour.</summary>
    public string? AccentColorHex { get; set; }

    /// <summary>Gets or sets the IBAN of the account in Swiss francs.</summary>
    public string? IbanChf { get; set; }

    /// <summary>Gets or sets the IBAN of the account in euro.</summary>
    public string? IbanEur { get; set; }

    /// <summary>Gets or sets the QR-IBAN.</summary>
    public string? QrIban { get; set; }

    /// <summary>Gets or sets a value indicating whether the profile is the default.</summary>
    public bool IsDefault { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
