// <copyright file="PosPaymentLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>One tender of a split payment (table "pos_payment_lines").</summary>
public sealed class PosPaymentLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order.</summary>
    public Guid PosOrderId { get; set; }

    /// <summary>Gets or sets the tender type.</summary>
    public string TenderType { get; set; } = string.Empty;

    /// <summary>Gets or sets the value applied to the order.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the cash handed over.</summary>
    public decimal? CashTendered { get; set; }

    /// <summary>Gets or sets the change.</summary>
    public decimal? ChangeGiven { get; set; }

    /// <summary>Gets or sets the payment terminal reference.</summary>
    public string? TerminalTransactionRef { get; set; }

    /// <summary>Gets or sets the gift card.</summary>
    public string? GiftCardCode { get; set; }

    /// <summary>Gets or sets the loyalty points redeemed.</summary>
    public decimal? LoyaltyPointsRedeemed { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
