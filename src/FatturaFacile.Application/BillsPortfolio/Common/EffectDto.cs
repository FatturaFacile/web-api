// <copyright file="EffectDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.BillsPortfolio.Protests;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>An effect of the portfolio. The allocations, events and renewals are filled on the single effect only.</summary>
public sealed record EffectDto
{
    /// <summary>Gets the effect.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the protocol number.</summary>
    public string ProtocolNumber { get; init; } = string.Empty;

    /// <summary>Gets the kind of instrument.</summary>
    public string EffectType { get; init; } = string.Empty;

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the statuses the effect may move to.</summary>
    public IReadOnlyList<string> AllowedTransitions { get; init; } = [];

    /// <summary>Gets the instrument number.</summary>
    public string EffectNumber { get; init; } = string.Empty;

    /// <summary>Gets the issue date.</summary>
    public DateOnly IssueDate { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the place of payment.</summary>
    public string? PaymentPlace { get; init; }

    /// <summary>Gets the domicile bank.</summary>
    public string? DomicileBankName { get; init; }

    /// <summary>Gets the Italian bank code.</summary>
    public string? Abi { get; init; }

    /// <summary>Gets the Italian branch code.</summary>
    public string? Cab { get; init; }

    /// <summary>Gets the IBAN.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the Swiss clearing number.</summary>
    public string? SwissIid { get; init; }

    /// <summary>Gets the BIC.</summary>
    public string? Bic { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the customer reference.</summary>
    public ContactRefDto? Customer { get; init; }

    /// <summary>Gets the supplier reference.</summary>
    public ContactRefDto? Supplier { get; init; }

    /// <summary>Gets the endorsee reference.</summary>
    public ContactRefDto? EndorsedTo { get; init; }

    /// <summary>Gets the drawer.</summary>
    public string? DrawerName { get; init; }

    /// <summary>Gets the drawee.</summary>
    public string? DraweeName { get; init; }

    /// <summary>Gets the payee.</summary>
    public string? PayeeName { get; init; }

    /// <summary>Gets the stamp rate per mille.</summary>
    public decimal StampRatePerMille { get; init; }

    /// <summary>Gets the statutory stamp duty.</summary>
    public decimal StampDutyExpected { get; init; }

    /// <summary>Gets the declared stamp duty.</summary>
    public decimal? StampDutyDeclared { get; init; }

    /// <summary>Gets the stamp compliance.</summary>
    public string StampDutyStatus { get; init; } = string.Empty;

    /// <summary>Gets the value days.</summary>
    public int ValueDays { get; init; }

    /// <summary>Gets the renewed effect.</summary>
    public Guid? RenewedFromEffectId { get; init; }

    /// <summary>Gets the renewal interest.</summary>
    public decimal RenewalInterestAmount { get; init; }

    /// <summary>Gets the current bank list.</summary>
    public Guid? CurrentListId { get; init; }

    /// <summary>Gets the endorsee.</summary>
    public Guid? EndorsedToSupplierId { get; init; }

    /// <summary>Gets the endorsement day.</summary>
    public DateOnly? EndorsedAt { get; init; }

    /// <summary>Gets the company bank account.</summary>
    public Guid? BankAccountId { get; init; }

    /// <summary>Gets the closing day.</summary>
    public DateOnly? SettledAt { get; init; }

    /// <summary>Gets the registration entry.</summary>
    public Guid? RegistrationJournalEntryId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets when the effect was registered.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the number of stored scans.</summary>
    public int AttachmentsCount { get; init; }

    /// <summary>Gets the scans.</summary>
    public IReadOnlyList<AttachmentDto>? Attachments { get; init; }

    /// <summary>Gets the protest cases.</summary>
    public IReadOnlyList<DossierDto>? Dossiers { get; init; }

    /// <summary>Gets the allocations.</summary>
    public IReadOnlyList<AllocationDto>? Allocations { get; init; }

    /// <summary>Gets the audit trail.</summary>
    public IReadOnlyList<EffectEventDto>? Events { get; init; }

    /// <summary>Gets the renewals.</summary>
    public IReadOnlyList<EffectRenewalDto>? Renewals { get; init; }
}
