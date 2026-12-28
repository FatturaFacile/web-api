// <copyright file="RetailSalePromotion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>A promotion applied to a till sale.</summary>
public sealed class RetailSalePromotion : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the sale.</summary>
    public Guid PosSaleId { get; set; }

    /// <summary>Gets or sets the promotion.</summary>
    public Guid PromotionId { get; set; }

    /// <summary>Gets or sets the code of the promotion at the time of the sale.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the promotion at the time of the sale.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the net discount.</summary>
    public decimal DiscountNet { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
