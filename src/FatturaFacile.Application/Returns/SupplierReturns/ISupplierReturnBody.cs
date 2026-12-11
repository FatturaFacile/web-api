// <copyright file="ISupplierReturnBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// The fields a request to create or change a return to the supplier shares (Laravel "SupplierReturnRequest").
/// </summary>
public interface ISupplierReturnBody
{
    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierId { get; }

    /// <summary>Gets the warehouse the goods leave.</summary>
    public Optional<Guid?> WarehouseId { get; }

    /// <summary>Gets the return authorisation the goods came back with.</summary>
    public Optional<Guid?> RmaId { get; }

    /// <summary>Gets the reason code.</summary>
    public Optional<string?> ReasonCode { get; }

    /// <summary>Gets the carrier.</summary>
    public Optional<string?> Carrier { get; }

    /// <summary>Gets the tracking number.</summary>
    public Optional<string?> TrackingNumber { get; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; }

    /// <summary>Gets the credit the supplier is expected to grant.</summary>
    public Optional<decimal?> CreditExpected { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }

    /// <summary>Gets the lines.</summary>
    public Optional<IReadOnlyList<SupplierReturnLineInput>?> Lines { get; }
}
