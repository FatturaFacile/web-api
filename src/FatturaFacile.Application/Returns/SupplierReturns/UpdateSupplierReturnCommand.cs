// <copyright file="UpdateSupplierReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Changes a return to a supplier ("PUT /api/v1/returns/supplier-returns/{id}", Laravel "SupplierReturnService::update"): only a draft
/// changes its supplier, warehouse, currency, credit and lines; the transport details and the notes change until the return is closed.
/// </summary>
public sealed record UpdateSupplierReturnCommand : ICommand<SupplierReturnDto>, ITransactionalRequest, ISupplierReturnBody
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the warehouse the goods leave.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the return authorisation (accepted but not changed, as in Laravel).</summary>
    public Optional<Guid?> RmaId { get; init; }

    /// <summary>Gets the reason code.</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the carrier.</summary>
    public Optional<string?> Carrier { get; init; }

    /// <summary>Gets the tracking number.</summary>
    public Optional<string?> TrackingNumber { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the credit the supplier is expected to grant (null recomputes it from the lines).</summary>
    public Optional<decimal?> CreditExpected { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lines, which replace the current ones.</summary>
    public Optional<IReadOnlyList<SupplierReturnLineInput>?> Lines { get; init; }
}
