// <copyright file="RebateSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The settlement of the open accruals of an agreement, table "rebate_settlements" (Laravel "RebateSettlement"): a credit note to the
/// customer or a claim on the supplier.
/// </summary>
public sealed class RebateSettlement : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RebateSettlement"/> class, settled.
    /// </summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="amount">The settled amount.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="settlementType">The type, see <see cref="RebateSettlementTypes"/>.</param>
    /// <param name="creditNoteId">The credit note issued to the customer, or <see langword="null"/>.</param>
    /// <param name="settledOn">The settlement date.</param>
    /// <param name="notes">The notes, if any.</param>
    public RebateSettlement(Guid agreementId, decimal amount, string currency, string settlementType, Guid? creditNoteId, DateOnly settledOn, string? notes)
    {
        AgreementId = agreementId;
        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        Currency = CatalogText.Required(currency, RebateAgreement.CurrencyLength, nameof(currency));
        SettlementType = RebateSettlementTypes.All.Contains(settlementType, StringComparer.Ordinal) ? settlementType : throw new ArgumentOutOfRangeException(nameof(settlementType), settlementType, "Unknown settlement type.");
        CreditNoteId = creditNoteId;
        SettledOn = settledOn;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        Status = RebateSettlementStatuses.Settled;
    }

    /// <summary>Initializes a new instance of the <see cref="RebateSettlement"/> class for the persistence layer.</summary>
    private RebateSettlement()
    {
        Currency = string.Empty;
        SettlementType = RebateSettlementTypes.CreditNoteDraft;
        Status = RebateSettlementStatuses.Settled;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; }

    /// <summary>Gets the settled amount.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the settlement type.</summary>
    public string SettlementType { get; }

    /// <summary>Gets the credit note issued to the customer.</summary>
    public Guid? CreditNoteId { get; }

    /// <summary>Gets the settlement date.</summary>
    public DateOnly SettledOn { get; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
