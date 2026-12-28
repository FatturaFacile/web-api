// <copyright file="RetailGiftCardTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>One movement of the balance of a gift card (table "retail_gift_card_transactions").</summary>
public sealed class RetailGiftCardTransaction : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the card.</summary>
    public Guid GiftCardId { get; set; }

    /// <summary>Gets or sets the movement: "issue", "redeem" or "adjust".</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount moved.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the balance after the movement.</summary>
    public decimal BalanceAfter { get; set; }

    /// <summary>Gets or sets the till sale that spent it.</summary>
    public Guid? PosSaleId { get; set; }

    /// <summary>Gets or sets the user.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
