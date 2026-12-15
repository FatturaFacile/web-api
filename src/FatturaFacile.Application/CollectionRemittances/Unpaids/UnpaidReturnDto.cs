// <copyright file="UnpaidReturnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>An unpaid return.</summary>
public sealed class UnpaidReturnDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the remittance.</summary>
    public Guid BatchId { get; set; }

    /// <summary>Gets or sets the number of the remittance.</summary>
    public int? BatchNumber { get; set; }

    /// <summary>Gets or sets the remitted receivable.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the installment.</summary>
    public Guid OriginalInstallmentId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the name of the customer.</summary>
    public string? CustomerName { get; set; }

    /// <summary>Gets or sets the kind of return.</summary>
    public string ReturnType { get; set; } = string.Empty;

    /// <summary>Gets or sets the SEPA R-transaction.</summary>
    public string? RTransaction { get; set; }

    /// <summary>Gets or sets the ISO reason.</summary>
    public string ReasonCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the code list of the bank.</summary>
    public string ReasonSource { get; set; } = string.Empty;

    /// <summary>Gets or sets the day of the return.</summary>
    public DateOnly ReturnDate { get; set; }

    /// <summary>Gets or sets the amount returned.</summary>
    public decimal OriginalAmount { get; set; }

    /// <summary>Gets or sets the bank charges.</summary>
    public decimal BankCharges { get; set; }

    /// <summary>Gets or sets the expenses charged again.</summary>
    public decimal PenaltyRebill { get; set; }

    /// <summary>Gets or sets the reopened receivable.</summary>
    public Guid? ReopenedInstallmentId { get; set; }

    /// <summary>Gets or sets the due date of the reopened receivable.</summary>
    public DateOnly? ReopenedDueDate { get; set; }

    /// <summary>Gets or sets the status of the reopened receivable.</summary>
    public string? ReopenedStatus { get; set; }

    /// <summary>Gets or sets the debit note.</summary>
    public Guid? PenaltyDebitNoteId { get; set; }

    /// <summary>Gets or sets the number of the debit note.</summary>
    public string? PenaltyDebitNoteNumber { get; set; }

    /// <summary>Gets or sets the status of the debit note.</summary>
    public string? PenaltyDebitNoteStatus { get; set; }

    /// <summary>Gets or sets the journal entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets how the return arrived.</summary>
    public string InputChannel { get; set; } = string.Empty;

    /// <summary>Gets or sets the rating of the customer.</summary>
    public CustomerRatingDto? Rating { get; set; }
}
