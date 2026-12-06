// <copyright file="SbcGdoRebateAgreement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

#pragma warning disable RCS1085 // The backing fields are assigned by the domain methods while the properties stay init-only.

/// <summary>
/// A GDO rebate agreement of the sales bounded context (table "sbc_gdo_rebate_agreements").
/// </summary>
public sealed class SbcGdoRebateAgreement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The settlement status of an agreement settled through a credit note.
    /// </summary>
    public const string StatusSettledCreditNote = "settled_credit_note";

    private Guid? _settlementCreditNoteId;
    private string _settlementStatus = string.Empty;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the settlement credit note identifier.
    /// </summary>
    public Guid? SettlementCreditNoteId
    {
        get => _settlementCreditNoteId;
        init => _settlementCreditNoteId = value;
    }

    /// <summary>
    /// Gets the agreement code.
    /// </summary>
    public string AgreementCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the GDO chain name.
    /// </summary>
    public string GdoChainName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the contract year.
    /// </summary>
    public int ContractYear { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the tier brackets.
    /// </summary>
    public string? TierBrackets { get; init; }

    /// <summary>
    /// Gets the sell in volume amount.
    /// </summary>
    public decimal SellInVolumeAmount { get; init; }

    /// <summary>
    /// Gets the sell out promo contribution.
    /// </summary>
    public decimal SellOutPromoContribution { get; init; }

    /// <summary>
    /// Gets the resolved tier rate percentage.
    /// </summary>
    public decimal ResolvedTierRatePct { get; init; }

    /// <summary>
    /// Gets the annual PFA rebate amount.
    /// </summary>
    public decimal AnnualPfaRebateAmount { get; init; }

    /// <summary>
    /// Gets the monthly accrual rateo.
    /// </summary>
    public decimal MonthlyAccrualRateo { get; init; }

    /// <summary>
    /// Gets the accrued months count.
    /// </summary>
    public int AccruedMonthsCount { get; init; }

    /// <summary>
    /// Gets the total provisioned accrual.
    /// </summary>
    public decimal TotalProvisionedAccrual { get; init; }

    /// <summary>
    /// Gets the settlement status.
    /// </summary>
    public string SettlementStatus
    {
        get => _settlementStatus;
        init => _settlementStatus = value;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Settles the agreement with the credit note that returns the provisioned accrual.
    /// </summary>
    /// <param name="creditNoteId">The credit note document.</param>
    public void SettleWithCreditNote(Guid creditNoteId)
    {
        _settlementCreditNoteId = creditNoteId;
        _settlementStatus = StatusSettledCreditNote;
    }
}
