// <copyright file="SelfInvoiceSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The settings of the self-invoices of the company (Laravel "SelfInvoiceSettingResource"); the defaults when never saved.</summary>
public sealed record SelfInvoiceSettingDto
{
    /// <summary>Gets the identifier; <see langword="null"/> while the company never saved its settings.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the company; <see langword="null"/> while the company never saved its settings.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets how self-invoices are generated: auto_draft, auto_validate or manual.</summary>
    public string AutoGenerateMode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the VAT registers are posted when a self-invoice is validated.</summary>
    public bool AutoPostVatRegisters { get; init; }

    /// <summary>Gets a value indicating whether the neutral ledger entry is booked with the VAT registers.</summary>
    public bool AutoPostJournal { get; init; }

    /// <summary>Gets the sectional of the sales register.</summary>
    public string SalesVatSectionCode { get; init; } = string.Empty;

    /// <summary>Gets the sectional of the purchase register.</summary>
    public string PurchaseVatSectionCode { get; init; } = string.Empty;

    /// <summary>Gets the prefix of the document numbers.</summary>
    public string NumberingPrefix { get; init; } = string.Empty;

    /// <summary>Gets the width of the sequence in the document numbers.</summary>
    public int NumberingPadding { get; init; }

    /// <summary>Gets the recipient code used when the company code is not used.</summary>
    public string DefaultRecipientCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the recipient code of the company is used.</summary>
    public bool UseTenantSdiCode { get; init; }

    /// <summary>Gets the signature format: none, cades or xades.</summary>
    public string SignatureFormat { get; init; } = string.Empty;

    /// <summary>Gets the clearing account.</summary>
    public Guid? ClearingAccountId { get; init; }

    /// <summary>Gets the account of the VAT that cannot be deducted.</summary>
    public Guid? NonDeductibleAccountId { get; init; }
}
