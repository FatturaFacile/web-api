// <copyright file="RemittanceItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>A receivable of a remittance.</summary>
public sealed class RemittanceItemDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the remittance.</summary>
    public Guid BatchId { get; set; }

    /// <summary>Gets or sets the installment.</summary>
    public Guid InstallmentId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the name of the customer.</summary>
    public string? CustomerName { get; set; }

    /// <summary>Gets or sets the mandate.</summary>
    public Guid? MandateId { get; set; }

    /// <summary>Gets or sets the reference of the mandate.</summary>
    public string? MandateReference { get; set; }

    /// <summary>Gets or sets the sequence type.</summary>
    public string? SequenceType { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the advance.</summary>
    public decimal AdvanceAmount { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the account of the debtor.</summary>
    public string? DebtorIban { get; set; }

    /// <summary>Gets or sets the ABI of the debtor.</summary>
    public string? DebtorAbi { get; set; }

    /// <summary>Gets or sets the CAB of the debtor.</summary>
    public string? DebtorCab { get; set; }

    /// <summary>Gets or sets the QR reference.</summary>
    public string? QrrReference { get; set; }

    /// <summary>Gets or sets the reference that comes back in the returns.</summary>
    public string? EndToEndId { get; set; }

    /// <summary>Gets or sets the end of the unconditional refund window.</summary>
    public DateOnly? RefundWindowEndsAt { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the settlement entry.</summary>
    public Guid? SettlementJournalEntryId { get; set; }

    /// <summary>Gets or sets when it was settled.</summary>
    public DateTime? SettledAt { get; set; }
}
