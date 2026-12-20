// <copyright file="ArubaMulticedente.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>A company managed through the same Aruba account (a "multicedente").</summary>
public sealed class ArubaMulticedente : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the identifier at Aruba.</summary>
    public string ArubaId { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of the company.</summary>
    public string? CountryCode { get; set; }

    /// <summary>Gets or sets the VAT number of the company.</summary>
    public string? VatCode { get; set; }

    /// <summary>Gets or sets the name of the company.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the state at Aruba.</summary>
    public string? Status { get; set; }

    /// <summary>Gets or sets the space used, in kilobytes.</summary>
    public int? UsedSpaceKb { get; set; }

    /// <summary>Gets or sets when Aruba created the company.</summary>
    public DateTime? ArubaCreatedAt { get; set; }

    /// <summary>Gets or sets the last usage report of the company.</summary>
    public IReadOnlyDictionary<string, string?> Report { get; set; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets or sets when the row was last aligned with Aruba.</summary>
    public DateTime? SyncedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
