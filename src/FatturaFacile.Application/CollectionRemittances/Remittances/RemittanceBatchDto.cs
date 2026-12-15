// <copyright file="RemittanceBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>A remittance; the receivables and the returns are given by the detail only.</summary>
public sealed class RemittanceBatchDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the bank account.</summary>
    public Guid CompanyBankAccountId { get; set; }

    /// <summary>Gets or sets the name of the bank.</summary>
    public string? BankName { get; set; }

    /// <summary>Gets or sets the credit line.</summary>
    public Guid? BankCreditLineId { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public int BatchNumber { get; set; }

    /// <summary>Gets or sets the remittance day.</summary>
    public DateOnly RemittanceDate { get; set; }

    /// <summary>Gets or sets the collection day.</summary>
    public DateOnly ExecutionDate { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string BatchType { get; set; } = string.Empty;

    /// <summary>Gets or sets the accounting mode.</summary>
    public string AccountingMode { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the total.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the advance percentage.</summary>
    public decimal AdvancePercentage { get; set; }

    /// <summary>Gets or sets the advance.</summary>
    public decimal AdvanceAmount { get; set; }

    /// <summary>Gets or sets the credit line amount used.</summary>
    public decimal CreditLineLimitUsed { get; set; }

    /// <summary>Gets or sets the estimated interest.</summary>
    public decimal AccruedInterestEstimate { get; set; }

    /// <summary>Gets or sets the commission.</summary>
    public decimal CommissionAmount { get; set; }

    /// <summary>Gets or sets the grace days.</summary>
    public int GraceDays { get; set; }

    /// <summary>Gets or sets the number of receivables.</summary>
    public int ItemsCount { get; set; }

    /// <summary>Gets or sets a value indicating whether the bank file exists.</summary>
    public bool HasFile { get; set; }

    /// <summary>Gets or sets the name of the bank file.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the kinds of files that can be downloaded.</summary>
    public IReadOnlyList<string> Files { get; set; } = [];

    /// <summary>Gets or sets the presentation entry.</summary>
    public Guid? PresentationJournalEntryId { get; set; }

    /// <summary>Gets or sets when it was created.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Gets or sets the receivables.</summary>
    public IReadOnlyList<RemittanceItemDto> Items { get; set; } = [];

    /// <summary>Gets or sets the unpaid returns.</summary>
    public IReadOnlyList<Unpaids.UnpaidReturnDto> UnpaidReturns { get; set; } = [];
}
