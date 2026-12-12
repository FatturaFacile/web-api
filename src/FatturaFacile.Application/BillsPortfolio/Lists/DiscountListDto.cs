// <copyright file="DiscountListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>A bank presentation list (Laravel "DiscountListResource").</summary>
public sealed record DiscountListDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the progressive number.</summary>
    public int BatchNumber { get; init; }

    /// <summary>Gets the list number.</summary>
    public string ListNumber { get; init; } = string.Empty;

    /// <summary>Gets the list type.</summary>
    public string ListType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the bank account.</summary>
    public Guid CompanyBankAccountId { get; init; }

    /// <summary>Gets the bank.</summary>
    public ListBankDto? Bank { get; init; }

    /// <summary>Gets the presentation date.</summary>
    public DateOnly PresentationDate { get; init; }

    /// <summary>Gets the value date of a cheque deposit.</summary>
    public DateOnly? ValueDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the number of effects.</summary>
    public int EffectsCount { get; init; }

    /// <summary>Gets the nominal.</summary>
    public decimal TotalNominalAmount { get; init; }

    /// <summary>Gets the advance percentage.</summary>
    public decimal AdvancePercentage { get; init; }

    /// <summary>Gets the discount rate.</summary>
    public decimal DiscountRatePercentage { get; init; }

    /// <summary>Gets the value days.</summary>
    public int ValueDays { get; init; }

    /// <summary>Gets the average bank days.</summary>
    public decimal AverageBankDays { get; init; }

    /// <summary>Gets the commission percentage.</summary>
    public decimal CommissionPercentage { get; init; }

    /// <summary>Gets the fixed commission per effect.</summary>
    public decimal CommissionFixedPerEffect { get; init; }

    /// <summary>Gets the discount interest.</summary>
    public decimal DiscountInterestAmount { get; init; }

    /// <summary>Gets the commissions.</summary>
    public decimal CollectionCommissionAmount { get; init; }

    /// <summary>Gets the amount drawn on the castelletto.</summary>
    public decimal BankExposureAmount { get; init; }

    /// <summary>Gets the net proceeds.</summary>
    public decimal NetProceedsAmount { get; init; }

    /// <summary>Gets the date of the bank credit.</summary>
    public DateOnly? CreditedAt { get; init; }

    /// <summary>Gets the closing date.</summary>
    public DateOnly? ClosedAt { get; init; }

    /// <summary>Gets the ledger entry of the presentation.</summary>
    public Guid? PresentationJournalEntryId { get; init; }

    /// <summary>Gets the ledger entry of the settlement.</summary>
    public Guid? SettlementJournalEntryId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the effects; absent in the paged list.</summary>
    public IReadOnlyList<DiscountListItemDto>? Items { get; init; }
}
