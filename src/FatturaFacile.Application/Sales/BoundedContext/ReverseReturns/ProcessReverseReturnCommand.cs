// <copyright file="ProcessReverseReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.ReverseReturns;

/// <summary>
/// Processes a reverse logistics return and issues its credit note ("POST /api/v1/sales-bounded-context/reverse-returns").
/// </summary>
public sealed record ProcessReverseReturnCommand : ICommand<SbcReverseLogisticsReturnDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the original invoice identifier.
    /// </summary>
    public Optional<Guid?> OriginalInvoiceId { get; init; }

    /// <summary>
    /// Gets the RMA number.
    /// </summary>
    public Optional<string?> RmaNumber { get; init; }

    /// <summary>
    /// Gets the return reason (required).
    /// </summary>
    public Optional<string?> ReturnReason { get; init; }

    /// <summary>
    /// Gets the is advance cross shipping.
    /// </summary>
    public Optional<bool?> IsAdvanceCrossShipping { get; init; }

    /// <summary>
    /// Gets the replacement shipment ref.
    /// </summary>
    public Optional<string?> ReplacementShipmentRef { get; init; }

    /// <summary>
    /// Gets the b stock grade (required).
    /// </summary>
    public Optional<string?> BStockGrade { get; init; }

    /// <summary>
    /// Gets the inventory disposition.
    /// </summary>
    public Optional<string?> InventoryDisposition { get; init; }

    /// <summary>
    /// Gets the original invoice date.
    /// </summary>
    public Optional<DateOnly?> OriginalInvoiceDate { get; init; }

    /// <summary>
    /// Gets the return net amount (required).
    /// </summary>
    public Optional<decimal?> ReturnNetAmount { get; init; }

    /// <summary>
    /// Gets the VAT rate percentage.
    /// </summary>
    public Optional<decimal?> VatRatePct { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }
}
