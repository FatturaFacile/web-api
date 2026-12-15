// <copyright file="RemittanceLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>One receivable as written in the bank file.</summary>
public sealed record RemittanceLine
{
    /// <summary>Gets the reference that comes back in the returns.</summary>
    public required string EndToEndId { get; init; }

    /// <summary>Gets the amount.</summary>
    public required decimal Amount { get; init; }

    /// <summary>Gets the due date.</summary>
    public required DateOnly DueDate { get; init; }

    /// <summary>Gets the name of the debtor.</summary>
    public required string DebtorName { get; init; }

    /// <summary>Gets the invoice number.</summary>
    public required string InvoiceNumber { get; init; }

    /// <summary>Gets the invoice date.</summary>
    public required DateOnly InvoiceDate { get; init; }

    /// <summary>Gets the VAT number or fiscal code of the debtor.</summary>
    public string DebtorFiscalId { get; init; } = string.Empty;

    /// <summary>Gets the account of the debtor.</summary>
    public string DebtorIban { get; init; } = string.Empty;

    /// <summary>Gets the BIC of the debtor bank.</summary>
    public string? DebtorBic { get; init; }

    /// <summary>Gets the street of the debtor.</summary>
    public string DebtorStreet { get; init; } = string.Empty;

    /// <summary>Gets the postal code of the debtor.</summary>
    public string DebtorPostalCode { get; init; } = string.Empty;

    /// <summary>Gets the city of the debtor.</summary>
    public string DebtorCity { get; init; } = string.Empty;

    /// <summary>Gets the province or canton of the debtor.</summary>
    public string DebtorProvince { get; init; } = string.Empty;

    /// <summary>Gets the country of the debtor.</summary>
    public string DebtorCountry { get; init; } = "IT";

    /// <summary>Gets the ABI of the debtor bank.</summary>
    public string? DebtorAbi { get; init; }

    /// <summary>Gets the CAB of the debtor branch.</summary>
    public string? DebtorCab { get; init; }

    /// <summary>Gets the reference of the mandate.</summary>
    public string? MandateReference { get; init; }

    /// <summary>Gets the signature day of the mandate.</summary>
    public DateOnly? MandateSignedAt { get; init; }

    /// <summary>Gets the sequence type of the collection.</summary>
    public string? SequenceType { get; init; }

    /// <summary>Gets the scheme of the mandate.</summary>
    public string? Scheme { get; init; }

    /// <summary>Gets the QR reference.</summary>
    public string? QrrReference { get; init; }
}
