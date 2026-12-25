// <copyright file="CustomsLedgerPostingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>The ledger state of a decision.</summary>
public sealed record CustomsLedgerPostingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the decision.</summary>
    public Guid AssessmentDecisionId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the journal entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the posting date.</summary>
    public DateOnly PostingDate { get; init; }

    /// <summary>Gets the duty.</summary>
    public decimal DutyAmount { get; init; }

    /// <summary>Gets the VAT.</summary>
    public decimal VatAmount { get; init; }

    /// <summary>Gets why the decision could not be posted.</summary>
    public string? FailureReason { get; init; }
}
