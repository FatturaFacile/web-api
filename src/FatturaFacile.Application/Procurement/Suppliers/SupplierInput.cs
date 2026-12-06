// <copyright file="SupplierInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The body of the registration and of the update of a supplier as the client sent it (Laravel "StoreSupplierRequest" and
/// "UpdateSupplierRequest"): an absent field stays absent, so an update only changes the fields that were sent.
/// </summary>
public sealed record SupplierInput
{
    /// <summary>
    /// Gets the supplier code.
    /// </summary>
    public Optional<string?> SupplierCode { get; init; }

    /// <summary>
    /// Gets the company name.
    /// </summary>
    public Optional<string?> CompanyName { get; init; }

    /// <summary>
    /// Gets the VAT number.
    /// </summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>
    /// Gets the fiscal code.
    /// </summary>
    public Optional<string?> FiscalCode { get; init; }

    /// <summary>
    /// Gets the supplier category.
    /// </summary>
    public Optional<Guid?> SupplierCategoryId { get; init; }

    /// <summary>
    /// Gets the contact of the supplier.
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the payment terms code.
    /// </summary>
    public Optional<string?> PaymentTermsCode { get; init; }

    /// <summary>
    /// Gets the incoterm.
    /// </summary>
    public Optional<string?> Incoterms { get; init; }

    /// <summary>
    /// Gets the credit limit.
    /// </summary>
    public Optional<decimal?> CreditLimit { get; init; }

    /// <summary>
    /// Gets the rating letter.
    /// </summary>
    public Optional<string?> Rating { get; init; }

    /// <summary>
    /// Gets a value indicating whether the supplier is on the approved vendor list.
    /// </summary>
    public Optional<bool?> IsApprovedVendor { get; init; }

    /// <summary>
    /// Gets the record status (update only).
    /// </summary>
    public Optional<string?> Status { get; init; }

    /// <summary>
    /// Gets the reason of a suspension (update only).
    /// </summary>
    public Optional<string?> SuspensionReason { get; init; }

    /// <summary>
    /// Gets the free-form metadata.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> Metadata { get; init; }
}
