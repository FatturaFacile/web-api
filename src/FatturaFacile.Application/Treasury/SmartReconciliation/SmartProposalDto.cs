// <copyright file="SmartProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>A proposal of the workbench (Laravel "ReconciliationProposalResource").</summary>
/// <param name="Id">The proposal.</param>
/// <param name="BankStatementLineId">The line.</param>
/// <param name="DocumentType">"invoice" or "passive_invoice".</param>
/// <param name="DocumentId">The document.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="Rule">The rule.</param>
/// <param name="Confidence">0 to 100.</param>
/// <param name="Kind">How the amount settles the document.</param>
/// <param name="Reasons">Why it matched.</param>
/// <param name="MatchedAmount">The settling amount.</param>
/// <param name="FeeAmount">The commission.</param>
/// <param name="FxDifference">The exchange difference.</param>
/// <param name="ResidualAmount">What stays open.</param>
/// <param name="Currency">The currency of the document.</param>
/// <param name="Status">The status.</param>
/// <param name="AppliedAt">When it was booked.</param>
public sealed record SmartProposalDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("bank_statement_line_id")] Guid BankStatementLineId,
    [property: JsonPropertyName("document_type")] string DocumentType,
    [property: JsonPropertyName("document_id")] Guid DocumentId,
    [property: JsonPropertyName("document_number")] string DocumentNumber,
    [property: JsonPropertyName("rule")] string Rule,
    [property: JsonPropertyName("confidence")] int Confidence,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("reasons")] IReadOnlyList<string> Reasons,
    [property: JsonPropertyName("matched_amount")] decimal MatchedAmount,
    [property: JsonPropertyName("fee_amount")] decimal FeeAmount,
    [property: JsonPropertyName("fx_difference")] decimal FxDifference,
    [property: JsonPropertyName("residual_amount")] decimal ResidualAmount,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("applied_at")] DateTime? AppliedAt);
