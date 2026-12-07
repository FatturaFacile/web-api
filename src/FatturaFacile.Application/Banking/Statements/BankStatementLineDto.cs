// <copyright file="BankStatementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// One movement of a bank statement (Laravel "BankStatementLineResource"), with its reconciliation and, for the lines that the
/// automatic run could not match, the exception code.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="BankStatementId">The statement.</param>
/// <param name="BookingDate">The booking date.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="Direction">"credit" or "debit".</param>
/// <param name="Amount">The amount.</param>
/// <param name="FeeAmount">The bank charges.</param>
/// <param name="Currency">The currency.</param>
/// <param name="GrossAmount">The amount plus the bank charges.</param>
/// <param name="Reference">The end-to-end reference.</param>
/// <param name="QrReference">The structured creditor reference.</param>
/// <param name="Description">The remittance information.</param>
/// <param name="CounterpartName">The name of the counterpart.</param>
/// <param name="CounterpartIban">The IBAN of the counterpart.</param>
/// <param name="Reconciled">Whether the line is reconciled.</param>
/// <param name="MatchedDocumentId">The invoice the line is matched to.</param>
/// <param name="ReconciliationType">How the line was reconciled.</param>
/// <param name="ReconciliationCategory">The category of a line that pays no invoice.</param>
/// <param name="LedgerAccountCode">The ledger account code of a categorised line.</param>
/// <param name="ReconciliationNotes">The notes of the reconciliation.</param>
/// <param name="JournalEntryId">The ledger entry that booked the line.</param>
/// <param name="ReconciliationRuleId">The rule that categorised the line.</param>
/// <param name="ReconciledAmount">The part of the amount the reconciliation consumed.</param>
/// <param name="ExceptionCode">The exception code of an open line.</param>
/// <param name="ExceptionCandidateId">The invoice the exception suggests.</param>
public sealed record BankStatementLineDto(
    Guid Id,
    Guid BankStatementId,
    DateOnly BookingDate,
    DateOnly ValueDate,
    string Direction,
    [property: FixedScaleDecimal(2)] decimal Amount,
    [property: FixedScaleDecimal(2)] decimal FeeAmount,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal GrossAmount,
    string? Reference,
    string? QrReference,
    string? Description,
    string? CounterpartName,
    string? CounterpartIban,
    bool Reconciled,
    Guid? MatchedDocumentId,
    string? ReconciliationType,
    string? ReconciliationCategory,
    string? LedgerAccountCode,
    string? ReconciliationNotes,
    Guid? JournalEntryId,
    Guid? ReconciliationRuleId,
    [property: FixedScaleDecimal(2)] decimal ReconciledAmount,
    string? ExceptionCode,
    Guid? ExceptionCandidateId);
