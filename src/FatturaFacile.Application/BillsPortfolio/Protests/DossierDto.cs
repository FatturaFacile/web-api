// <copyright file="DossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>A protest case.</summary>
public sealed record DossierDto
{
    /// <summary>Gets the case.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the case number.</summary>
    public string CaseNumber { get; init; } = string.Empty;

    /// <summary>Gets the effect identifier.</summary>
    public Guid PortfolioEffectId { get; init; }

    /// <summary>Gets the effect.</summary>
    public DossierEffectDto? Effect { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the customer name.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the reason code.</summary>
    public string? ReasonCode { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the day of the event.</summary>
    public DateOnly EventDate { get; init; }

    /// <summary>Gets the notary.</summary>
    public string? NotaryName { get; init; }

    /// <summary>Gets the nominal amount.</summary>
    public decimal NominalAmount { get; init; }

    /// <summary>Gets the bank fees.</summary>
    public decimal BankFeesAmount { get; init; }

    /// <summary>Gets the protest fees.</summary>
    public decimal ProtestFeesAmount { get; init; }

    /// <summary>Gets the default interest.</summary>
    public decimal DefaultInterestAmount { get; init; }

    /// <summary>Gets the charged costs.</summary>
    public decimal TotalRechargedAmount { get; init; }

    /// <summary>Gets a value indicating whether the fees are outside VAT.</summary>
    public bool FeesVatExempt { get; init; }

    /// <summary>Gets a value indicating whether the customer credit was blocked.</summary>
    public bool CreditBlockApplied { get; init; }

    /// <summary>Gets the recovery status.</summary>
    public string RecoveryStatus { get; init; } = string.Empty;

    /// <summary>Gets the ledger entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the reopened installments.</summary>
    public IReadOnlyList<Guid> ReopenedInstallmentIds { get; init; } = [];

    /// <summary>Gets the debit note.</summary>
    public Guid? PenaltyDebitNoteId { get; init; }

    /// <summary>Gets the status of the effect before the event.</summary>
    public string? PreviousStatus { get; init; }

    /// <summary>Gets the closing day.</summary>
    public DateOnly? ClosedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
