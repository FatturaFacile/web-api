// <copyright file="CreateSupplierReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Drafts a return to a supplier ("POST /api/v1/returns/supplier-returns", Laravel "SupplierReturnService::create").
/// </summary>
public sealed record CreateSupplierReturnCommand : ICommand<SupplierReturnDto>, ITransactionalRequest, ISupplierReturnBody
{
    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the warehouse the goods leave.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the return authorisation the goods came back with.</summary>
    public Optional<Guid?> RmaId { get; init; }

    /// <summary>Gets the reason code.</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the carrier.</summary>
    public Optional<string?> Carrier { get; init; }

    /// <summary>Gets the tracking number.</summary>
    public Optional<string?> TrackingNumber { get; init; }

    /// <summary>Gets the currency (default EUR).</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the credit the supplier is expected to grant (default the value of the lines).</summary>
    public Optional<decimal?> CreditExpected { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lines.</summary>
    public Optional<IReadOnlyList<SupplierReturnLineInput>?> Lines { get; init; }
}
