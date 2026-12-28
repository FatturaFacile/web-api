// <copyright file="TaxF24Dto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>An F24 delegation; the lines are filled only for a single delegation.</summary>
public sealed record TaxF24Dto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reference.</summary>
    public string Reference { get; init; } = string.Empty;

    /// <summary>Gets the model layout.</summary>
    public string ModelType { get; init; } = string.Empty;

    /// <summary>Gets the due date.</summary>
    public DateOnly PaymentDueDate { get; init; }

    /// <summary>Gets the fiscal code.</summary>
    public string TaxpayerFiscalCode { get; init; } = string.Empty;

    /// <summary>Gets the VAT number.</summary>
    public string? VatNumber { get; init; }

    /// <summary>Gets the taxpayer name.</summary>
    public string? TaxpayerName { get; init; }

    /// <summary>Gets the used sections.</summary>
    public IReadOnlyList<string> Sections { get; init; } = [];

    /// <summary>Gets the subtotals by section.</summary>
    public IReadOnlyDictionary<string, TaxSectionSubtotal> SectionSubtotals { get; init; } = new Dictionary<string, TaxSectionSubtotal>(StringComparer.Ordinal);

    /// <summary>Gets the total debit.</summary>
    public decimal TotalDebit { get; init; }

    /// <summary>Gets the total offset.</summary>
    public decimal TotalCreditOffset { get; init; }

    /// <summary>Gets the amount to pay.</summary>
    public decimal FinalNetBalance { get; init; }

    /// <summary>Gets the channel.</summary>
    public string TransmissionChannel { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the compiled ERP sources.</summary>
    public IReadOnlyList<string>? CompileSources { get; init; }

    /// <summary>Gets a value indicating whether a PDF was exported.</summary>
    public bool HasPdf { get; init; }

    /// <summary>Gets the telematic file name.</summary>
    public string? TelematicFileName { get; init; }

    /// <summary>Gets the telematic file hash.</summary>
    public string? TelematicFileHash { get; init; }

    /// <summary>Gets when it was exported.</summary>
    public DateTime? ExportedAt { get; init; }

    /// <summary>Gets a value indicating whether a quietanza is stored.</summary>
    public bool HasQuietanza { get; init; }

    /// <summary>Gets the quietanza protocol.</summary>
    public string? QuietanzaProtocolNumber { get; init; }

    /// <summary>Gets the quietanza payment date.</summary>
    public DateOnly? QuietanzaPaidOn { get; init; }

    /// <summary>Gets the bank account.</summary>
    public Guid? BankAccountId { get; init; }

    /// <summary>Gets the journal entry.</summary>
    public Guid? AccountingJournalEntryId { get; init; }

    /// <summary>Gets the payment journal entry.</summary>
    public Guid? PaymentJournalEntryId { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<TaxF24LineDto> Lines { get; init; } = [];

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
