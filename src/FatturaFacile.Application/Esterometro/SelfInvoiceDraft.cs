// <copyright file="SelfInvoiceDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The header of a self-invoice before it is stored: what the classification and the user decided.</summary>
/// <param name="DocumentType">The document type.</param>
/// <param name="IntegrationDate">The date of the integration.</param>
/// <param name="SupplierCountryCode">The country of the supplier.</param>
/// <param name="SupplierRegion">The region of the supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="OriginalCurrency">The currency of the supplier invoice.</param>
/// <param name="Rate">The exchange rate to the euro.</param>
/// <param name="SoggettoEmittente">The issuer of the document.</param>
public sealed record SelfInvoiceDraft(
    string DocumentType,
    DateOnly IntegrationDate,
    string SupplierCountryCode,
    string SupplierRegion,
    string SupplierName,
    string OriginalCurrency,
    SelfInvoiceRate Rate,
    string SoggettoEmittente)
{
    /// <summary>Gets the supplier invoice that is integrated.</summary>
    public Guid? PassiveInvoiceId { get; init; }

    /// <summary>Gets the supplier contact.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the type the classification suggested.</summary>
    public string? SuggestedDocumentType { get; init; }

    /// <summary>Gets a value indicating whether the type differs from the suggested one.</summary>
    public bool IsTypeOverridden { get; init; }

    /// <summary>Gets the reason of the override.</summary>
    public string? OverrideReason { get; init; }

    /// <summary>Gets the compliance warnings.</summary>
    public IReadOnlyList<ComplianceWarningDto> Warnings { get; init; } = [];

    /// <summary>Gets the date of the operation.</summary>
    public DateOnly? OperationDate { get; init; }

    /// <summary>Gets the date of the receipt of the supplier invoice.</summary>
    public DateOnly? ReceiptDate { get; init; }

    /// <summary>Gets what triggers a regularization.</summary>
    public string? RegularizationTrigger { get; init; }

    /// <summary>Gets the VAT number of the supplier.</summary>
    public string? SupplierVatNumber { get; init; }

    /// <summary>Gets the fiscal code of the supplier.</summary>
    public string? SupplierFiscalCode { get; init; }

    /// <summary>Gets the address of the supplier.</summary>
    public SupplierAddressDto? SupplierAddress { get; init; }

    /// <summary>Gets the number of the supplier invoice.</summary>
    public string? OriginalInvoiceNumber { get; init; }

    /// <summary>Gets the date of the supplier invoice.</summary>
    public DateOnly? OriginalInvoiceDate { get; init; }

    /// <summary>Gets the SDI identifier of the supplier invoice.</summary>
    public string? OriginalSdiIdentifier { get; init; }

    /// <summary>Gets the net amount of the supplier invoice.</summary>
    public decimal OriginalNetAmount { get; init; }

    /// <summary>Gets the VAT of the supplier invoice.</summary>
    public decimal OriginalVatAmount { get; init; }

    /// <summary>Gets the total of the supplier invoice.</summary>
    public decimal OriginalGrossAmount { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
