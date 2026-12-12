// <copyright file="RmaPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// The return policy of a legal entity (Laravel "RmaPolicy", table "rma_engine_policies"): the return window, the warranty length,
/// the default restocking fee, the default carrier and whether the lot or serial of a returned item must match the original sale.
/// </summary>
/// <param name="fiscalCountry">The fiscal regime of the legal entity.</param>
public sealed class RmaPolicy(string fiscalCountry) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default return window, in days.</summary>
    public const int DefaultWindowDays = 30;

    /// <summary>The default warranty, in months.</summary>
    public const int DefaultWarrantyMonths = 24;

    /// <summary>The longest return window, in days.</summary>
    public const int WindowDaysMax = 730;

    /// <summary>The longest warranty, in months.</summary>
    public const int WarrantyMonthsMax = 120;

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the legal entity (company) of the policy; none for the policy of the whole company.</summary>
    public Guid? LegalEntityId { get; private set; }

    /// <summary>Gets the fiscal regime ("IT" or "CH").</summary>
    public string FiscalCountry { get; private set; } = CatalogText.Required(fiscalCountry, 2, nameof(fiscalCountry));

    /// <summary>Gets the return window, in days from the date of the sale.</summary>
    public int ReturnWindowDays { get; private set; } = DefaultWindowDays;

    /// <summary>Gets the warranty, in months from the date of the sale.</summary>
    public int WarrantyMonths { get; private set; } = DefaultWarrantyMonths;

    /// <summary>Gets the restocking fee of a commercial return, in percent.</summary>
    public decimal RestockingFeePercent { get; private set; }

    /// <summary>Gets the carrier booked when a return is approved without a carrier.</summary>
    public string? DefaultCarrierCode { get; private set; }

    /// <summary>Gets a value indicating whether a lot or serial number must exist in the stock records.</summary>
    public bool RequireLotMatch { get; private set; } = true;

    /// <summary>Gets a value indicating whether the policy applies.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Assigns the tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the legal entity of the policy.
    /// </summary>
    /// <param name="legalEntityId">The legal entity; none for the whole company.</param>
    public void SetLegalEntity(Guid? legalEntityId) => LegalEntityId = legalEntityId;

    /// <summary>
    /// Changes the terms of the policy.
    /// </summary>
    /// <param name="country">The fiscal regime.</param>
    /// <param name="windowDays">The return window, in days.</param>
    /// <param name="warrantyMonths">The warranty, in months.</param>
    /// <param name="feePercent">The restocking fee, in percent.</param>
    /// <param name="carrierCode">The default carrier.</param>
    /// <param name="requireLotMatch">Whether a lot or serial number must exist in the stock records.</param>
    /// <param name="isActive">Whether the policy applies.</param>
    /// <exception cref="ArgumentOutOfRangeException">The return window, the warranty or the fee is out of range.</exception>
    public void Revise(string country, int windowDays, int warrantyMonths, decimal feePercent, string? carrierCode, bool requireLotMatch, bool isActive)
    {
        FiscalCountry = CatalogText.Required(country, 2, nameof(country));
        ReturnWindowDays = windowDays is >= 0 and <= WindowDaysMax ? windowDays : throw new ArgumentOutOfRangeException(nameof(windowDays), windowDays, "The return window is out of range.");
        WarrantyMonths = warrantyMonths is >= 0 and <= WarrantyMonthsMax ? warrantyMonths : throw new ArgumentOutOfRangeException(nameof(warrantyMonths), warrantyMonths, "The warranty is out of range.");
        RestockingFeePercent = feePercent is >= 0 and <= 100 ? feePercent : throw new ArgumentOutOfRangeException(nameof(feePercent), feePercent, "The fee must be between 0 and 100.");
        DefaultCarrierCode = CatalogText.Optional(carrierCode, RmaEngineCarriers.CodeMaxLength, nameof(carrierCode));
        RequireLotMatch = requireLotMatch;
        IsActive = isActive;
    }
}
