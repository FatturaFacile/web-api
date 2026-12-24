// <copyright file="UpdateSelfInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Changes the master data of a self-invoice that was not handed to SDI and rebuilds its file (Laravel "updateAndRebuild"); a field
/// that is not sent keeps its value.
/// </summary>
public sealed record UpdateSelfInvoiceCommand : ICommand<SelfInvoiceDto>, ITransactionalRequest
{
    /// <summary>Gets the self-invoice.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document type.</summary>
    public Optional<string?> DocumentType { get; init; }

    /// <summary>Gets the reason of the choice of a type other than the suggested one.</summary>
    public Optional<string?> OverrideReason { get; init; }

    /// <summary>Gets the name of the supplier.</summary>
    public Optional<string?> SupplierName { get; init; }

    /// <summary>Gets the VAT number of the supplier.</summary>
    public Optional<string?> SupplierVatNumber { get; init; }

    /// <summary>Gets the fiscal code of the supplier.</summary>
    public Optional<string?> SupplierFiscalCode { get; init; }

    /// <summary>Gets the country of the supplier.</summary>
    public Optional<string?> SupplierCountryCode { get; init; }

    /// <summary>Gets the address of the supplier.</summary>
    public Optional<SupplierAddressDto?> SupplierAddress { get; init; }

    /// <summary>Gets the number of the supplier invoice.</summary>
    public Optional<string?> OriginalInvoiceNumber { get; init; }

    /// <summary>Gets the date of the supplier invoice.</summary>
    public Optional<DateOnly?> OriginalInvoiceDate { get; init; }

    /// <summary>Gets the SDI identifier of the supplier invoice.</summary>
    public Optional<string?> OriginalSdiIdentifier { get; init; }

    /// <summary>Gets the recipient code.</summary>
    public Optional<string?> RecipientCode { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets a value indicating whether the answer carries the file.</summary>
    public bool IncludeXml { get; init; }
}
