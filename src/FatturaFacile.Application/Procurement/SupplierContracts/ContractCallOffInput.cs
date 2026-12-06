// <copyright file="ContractCallOffInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// The fields of a call-off request (Laravel "StoreCallOffRequest").
/// </summary>
public sealed record ContractCallOffInput
{
    /// <summary>
    /// Gets the order date (default today).
    /// </summary>
    public Optional<DateOnly?> OrderDate { get; init; }

    /// <summary>
    /// Gets the expected delivery date of the order.
    /// </summary>
    public Optional<DateOnly?> ExpectedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the cost center the order is charged to.
    /// </summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>
    /// Gets the project the order belongs to.
    /// </summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>
    /// Gets the notes of the order (default "Call-off of agreement {number}").
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the lines to order.
    /// </summary>
    public Optional<IReadOnlyList<ContractCallOffLineInput>?> Lines { get; init; }
}
