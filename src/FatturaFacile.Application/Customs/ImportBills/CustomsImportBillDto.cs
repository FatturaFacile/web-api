// <copyright file="CustomsImportBillDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>An import customs bill.</summary>
public sealed record CustomsImportBillDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customs declaration.</summary>
    public Guid? DeclarationId { get; init; }

    /// <summary>Gets the supplier invoice of the customs broker.</summary>
    public Guid? PassiveInvoiceId { get; init; }

    /// <summary>Gets the number.</summary>
    public string BillNumber { get; init; } = string.Empty;

    /// <summary>Gets the date.</summary>
    public DateOnly BillDate { get; init; }

    /// <summary>Gets the reference of the broker invoice.</summary>
    public string? BrokerInvoiceReference { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the customs value.</summary>
    public decimal CustomsValue { get; init; }

    /// <summary>Gets the duty.</summary>
    public decimal DutyAmount { get; init; }

    /// <summary>Gets the ancillary costs.</summary>
    public decimal AncillaryCosts { get; init; }

    /// <summary>Gets the import VAT rate.</summary>
    public decimal VatRate { get; init; }

    /// <summary>Gets the import VAT.</summary>
    public decimal ImportVatAmount { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the journal entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets when the bill was recorded.</summary>
    public DateTime CreatedAt { get; init; }
}
