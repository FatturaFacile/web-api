// <copyright file="RebateSettlementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A rebate settlement (Laravel "SettlementResource").
/// </summary>
/// <param name="Id">The settlement.</param>
/// <param name="AgreementId">The agreement.</param>
/// <param name="Agreement">The agreement, in brief.</param>
/// <param name="Amount">The settled amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="SettlementType">The settlement type.</param>
/// <param name="CreditNoteId">The credit note issued to the customer.</param>
/// <param name="SettledOn">The settlement date.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Status">The status.</param>
/// <param name="ExecutionMode">The way a proposal is executed; <see langword="null"/> for a direct settlement.</param>
/// <param name="GrossAmount">The amount with VAT of a proposal.</param>
/// <param name="TaxRate">The VAT rate of a proposal.</param>
/// <param name="TaxAmount">The VAT of a proposal.</param>
/// <param name="DocumentId">The document the settlement issued (the credit note, or the charge invoice).</param>
/// <param name="PassiveInvoiceId">The supplier invoice a proposal sets the rebate off against.</param>
/// <param name="SetOffAmount">The amount set off against the supplier invoice.</param>
/// <param name="JournalEntryId">The ledger entry of the set-off.</param>
/// <param name="SubmittedAt">When the proposal was submitted for approval.</param>
/// <param name="ApprovedBy">Who approved the proposal.</param>
/// <param name="ApprovedAt">When the proposal was approved.</param>
/// <param name="Version">The version of the settlement.</param>
/// <param name="Lines">The analytical breakdown of a proposal, when requested.</param>
/// <param name="Accruals">The accruals the settlement settled or proposed, when requested.</param>
/// <param name="CreatedAt">When the settlement was created.</param>
public sealed record RebateSettlementDto(
    Guid Id,
    Guid AgreementId,
    RebateSettlementAgreementDto? Agreement,
    decimal Amount,
    string Currency,
    string SettlementType,
    Guid? CreditNoteId,
    DateOnly SettledOn,
    string? Notes,
    string Status,
    string? ExecutionMode,
    decimal? GrossAmount,
    decimal? TaxRate,
    decimal? TaxAmount,
    Guid? DocumentId,
    Guid? PassiveInvoiceId,
    decimal? SetOffAmount,
    Guid? JournalEntryId,
    DateTime? SubmittedAt,
    Guid? ApprovedBy,
    DateTime? ApprovedAt,
    int Version,
    IReadOnlyList<RebateSettlementLineDto>? Lines,
    IReadOnlyList<RebateAccrualDto>? Accruals,
    DateTime? CreatedAt);
