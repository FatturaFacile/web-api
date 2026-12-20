// <copyright file="CreateSelfInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Creates a manual self-invoice or integration, for instance a TD20 regularization or a standalone TD17, TD19 or TD28 (Laravel
/// "StoreSelfInvoiceRequest").
/// </summary>
public sealed record CreateSelfInvoiceCommand : ICommand<SelfInvoiceDto>, ITransactionalRequest
{
    /// <summary>Gets the supplier invoice that is integrated.</summary>
    public Guid? PassiveInvoiceId { get; init; }

    /// <summary>Gets the supplier contact.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the document type.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the nature of the transaction; the usual one of the type when not sent.</summary>
    public string? TransactionNature { get; init; }

    /// <summary>Gets the reason of the choice of a type other than the suggested one.</summary>
    public string? OverrideReason { get; init; }

    /// <summary>Gets what triggers a regularization.</summary>
    public string? RegularizationTrigger { get; init; }

    /// <summary>Gets the date of the integration.</summary>
    public DateOnly? IntegrationDate { get; init; }

    /// <summary>Gets the date of the operation.</summary>
    public DateOnly? OperationDate { get; init; }

    /// <summary>Gets the date of the receipt of the supplier invoice.</summary>
    public DateOnly? ReceiptDate { get; init; }

    /// <summary>Gets the country of the supplier.</summary>
    public string? SupplierCountryCode { get; init; }

    /// <summary>Gets the name of the supplier.</summary>
    public string? SupplierName { get; init; }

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

    /// <summary>Gets the currency of the supplier invoice.</summary>
    public string? OriginalCurrency { get; init; }

    /// <summary>Gets the exchange rate to the euro chosen by the user.</summary>
    public decimal? ExchangeRate { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets a value indicating whether the file is validated and the VAT registers are posted at once.</summary>
    public bool ValidateAndReconcile { get; init; }

    /// <summary>Gets a value indicating whether the answer carries the FatturaPA file (the "include_xml" flag).</summary>
    public bool IncludeXml { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<SelfInvoiceLineInput>? Lines { get; init; }
}
