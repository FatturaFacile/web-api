// <copyright file="SmartLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>A statement line of the workbench with its proposals.</summary>
/// <param name="Id">The line.</param>
/// <param name="BankStatementId">The statement.</param>
/// <param name="LineNumber">The position.</param>
/// <param name="BookingDate">The booking day.</param>
/// <param name="ValueDate">The value day.</param>
/// <param name="Direction">"credit" or "debit".</param>
/// <param name="Amount">The amount.</param>
/// <param name="FeeAmount">The declared charges.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Reference">The reference.</param>
/// <param name="QrReference">The structured reference.</param>
/// <param name="Description">The remittance text.</param>
/// <param name="CounterpartName">The counterpart.</param>
/// <param name="CounterpartIban">The counterpart IBAN.</param>
/// <param name="Reconciled">Whether it is reconciled.</param>
/// <param name="ReconciliationType">How.</param>
/// <param name="MatchedDocumentId">The matched document.</param>
/// <param name="Proposals">The pending or applied proposals, best first.</param>
public sealed record SmartLineDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("bank_statement_id")] Guid BankStatementId,
    [property: JsonPropertyName("line_number")] int LineNumber,
    [property: JsonPropertyName("booking_date")] DateOnly BookingDate,
    [property: JsonPropertyName("value_date")] DateOnly ValueDate,
    [property: JsonPropertyName("direction")] string Direction,
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("fee_amount")] decimal FeeAmount,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("reference")] string? Reference,
    [property: JsonPropertyName("qr_reference")] string? QrReference,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("counterpart_name")] string? CounterpartName,
    [property: JsonPropertyName("counterpart_iban")] string? CounterpartIban,
    [property: JsonPropertyName("reconciled")] bool Reconciled,
    [property: JsonPropertyName("reconciliation_type")] string? ReconciliationType,
    [property: JsonPropertyName("matched_document_id")] Guid? MatchedDocumentId,
    [property: JsonPropertyName("proposals")] IReadOnlyList<SmartProposalDto> Proposals);
