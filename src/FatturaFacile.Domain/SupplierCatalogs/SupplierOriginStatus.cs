// <copyright file="SupplierOriginStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>The customs origin declared by a supplier, for all its articles or for one.</summary>
public sealed class SupplierOriginStatus : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier id.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the item id.</summary>
    public Guid? ItemId { get; set; }

    /// <summary>Gets or sets the origin country.</summary>
    public string OriginCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the preferential status.</summary>
    public string PreferentialStatus { get; set; } = CatalogVocabulary.PreferentialNone;

    /// <summary>Gets or sets the agreement code.</summary>
    public string? AgreementCode { get; set; }

    /// <summary>Gets or sets the hs code.</summary>
    public string? HsCode { get; set; }

    /// <summary>Gets or sets the duty rate percent.</summary>
    public decimal? DutyRatePercent { get; set; }

    /// <summary>Gets or sets the preferential duty rate percent.</summary>
    public decimal? PreferentialDutyRatePercent { get; set; }

    /// <summary>Gets or sets the valid from.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the valid until.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
