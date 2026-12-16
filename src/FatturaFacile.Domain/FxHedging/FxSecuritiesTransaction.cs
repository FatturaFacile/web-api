// <copyright file="FxSecuritiesTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>A movement of the securities ledger, the Laravel table "fxh_securities_transactions".</summary>
public sealed class FxSecuritiesTransaction : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the position.</summary>
    public Guid HoldingId { get; set; }

    /// <summary>Gets or sets the type of movement, one of <see cref="FxSecurityTransactionTypes"/>.</summary>
    public string TransactionType { get; set; } = FxSecurityTransactionTypes.Buy;

    /// <summary>Gets or sets the trade date.</summary>
    public DateOnly TradeDate { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the price.</summary>
    public decimal Price { get; set; }

    /// <summary>Gets or sets the gross amount.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the fees.</summary>
    public decimal Fees { get; set; }

    /// <summary>Gets or sets the accrued interest paid or received.</summary>
    public decimal AccruedInterest { get; set; }

    /// <summary>Gets or sets the withholding tax.</summary>
    public decimal WithholdingTax { get; set; }

    /// <summary>Gets or sets the net amount.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the realised result.</summary>
    public decimal RealizedPnl { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
