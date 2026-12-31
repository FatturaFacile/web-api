// <copyright file="RetailGiftCard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>A gift card, voucher or store credit: a prepaid balance spent at the till (table "retail_gift_cards").</summary>
public sealed class RetailGiftCard : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the tenant, upper case.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of card.</summary>
    public string Type { get; set; } = RetailGiftCardTypes.GiftCard;

    /// <summary>Gets or sets the amount the card was issued for.</summary>
    public decimal InitialAmount { get; set; }

    /// <summary>Gets or sets what is left to spend.</summary>
    public decimal Balance { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = RetailGiftCardStatuses.Active;

    /// <summary>Gets or sets the holder.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the expiry (UTC).</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
