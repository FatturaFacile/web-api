// <copyright file="CustomsWarehouseAuthorization.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// The authorization of a customs warehouse, IVA warehouse or free zone with its comprehensive guarantee (CGU) ceiling and
/// AEO status ("customs_warehouse_authorizations").
/// </summary>
public sealed class CustomsWarehouseAuthorization : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the warehouse.</summary>
    public Guid WarehouseId { get; set; }

    /// <summary>Gets or sets the authorization code.</summary>
    public string AuthorizationCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the supervising customs office.</summary>
    public string CustomsOfficeCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the regime.</summary>
    public string RegimeType { get; set; } = BondedWarehouseVocabulary.CduPrivate7100;

    /// <summary>Gets or sets the warehouse subtype.</summary>
    public string WarehouseSubtype { get; set; } = "Private";

    /// <summary>Gets or sets the guarantee reference.</summary>
    public string? CguGuaranteeReference { get; set; }

    /// <summary>Gets or sets the guarantee ceiling.</summary>
    public decimal CguMaxCeilingAmount { get; set; }

    /// <summary>Gets or sets the guarantee in use.</summary>
    public decimal CguUtilizedAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the AEO certificate number.</summary>
    public string? AeoCertificateNumber { get; set; }

    /// <summary>Gets or sets the AEO status.</summary>
    public string AeoStatus { get; set; } = BondedWarehouseVocabulary.AeoNone;

    /// <summary>Gets or sets the next AEO audit date.</summary>
    public DateOnly? AeoNextAuditDate { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the authorization is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the optimistic concurrency counter of the guarantee balance.</summary>
    public int Revision { get; set; }

    /// <summary>Gets the guarantee still available.</summary>
    public decimal AvailablePlafond => Math.Max(0m, CguMaxCeilingAmount - CguUtilizedAmount);

    /// <summary>Gets the share of the ceiling in use, in percent.</summary>
    public decimal UtilizationPercent =>
        CguMaxCeilingAmount > 0m ? Math.Round(CguUtilizedAmount / CguMaxCeilingAmount * 100m, 2, MidpointRounding.AwayFromZero) : 0m;

    /// <summary>Whether operations of that date are allowed.</summary>
    /// <param name="date">The date of the operation.</param>
    /// <returns>Whether the authorization is active and valid on the date.</returns>
    public bool IsUsableOn(DateOnly date) => IsActive && ValidFrom <= date && (ValidTo is null || ValidTo >= date);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
