// <copyright file="FxCashPoolLiquidationLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The credit or debit note of a participant in a quarterly liquidation, the Laravel table "fxh_cash_pool_liquidation_lines".</summary>
public sealed class FxCashPoolLiquidationLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the liquidation.</summary>
    public Guid LiquidationId { get; set; }

    /// <summary>Gets or sets the participant.</summary>
    public Guid ParticipantId { get; set; }

    /// <summary>Gets or sets the credit numbers (numeri creditori) of the quarter.</summary>
    public decimal CreditorNumbers { get; set; }

    /// <summary>Gets or sets the debit numbers (numeri debitori) of the quarter.</summary>
    public decimal DebtorNumbers { get; set; }

    /// <summary>Gets or sets the lending rate, in percent.</summary>
    public decimal CreditRate { get; set; }

    /// <summary>Gets or sets the borrowing rate, in percent.</summary>
    public decimal DebitRate { get; set; }

    /// <summary>Gets or sets the interest on the credit numbers.</summary>
    public decimal CreditInterest { get; set; }

    /// <summary>Gets or sets the interest on the debit numbers.</summary>
    public decimal DebitInterest { get; set; }

    /// <summary>Gets or sets the net interest, positive when the pool owes the participant.</summary>
    public decimal NetInterest { get; set; }

    /// <summary>Gets or sets the withholding tax on the net interest.</summary>
    public decimal WithholdingTaxAmount { get; set; }

    /// <summary>Gets or sets the type of the note, see <see cref="FxLiquidationStatuses"/>.</summary>
    public string NoteType { get; set; } = FxLiquidationStatuses.CreditNote;

    /// <summary>Gets or sets the number of the note.</summary>
    public string NoteNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the worst safe harbour status of the participant.</summary>
    public string SafeHarbourStatus { get; set; } = FxSafeHarbourStatuses.NotApplicable;

    /// <summary>Gets or sets the verdicts of the legs, as JSON.</summary>
    public string? SafeHarbourDetail { get; set; }

    /// <summary>Assigns the owning tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
