// <copyright file="PurchaseOrderInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The fields of a purchase order request (create and update); a field the request did not send has no value.
/// </summary>
public sealed record PurchaseOrderInput
{
    /// <summary>
    /// Gets the supplier (required on create, refused on update).
    /// </summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>
    /// Gets the purchase order number (always refused: the number comes from the gapless series).
    /// </summary>
    public Optional<string?> PoNumber { get; init; }

    /// <summary>
    /// Gets the order date.
    /// </summary>
    public Optional<DateOnly?> OrderDate { get; init; }

    /// <summary>
    /// Gets the expected delivery date.
    /// </summary>
    public Optional<DateOnly?> ExpectedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the order type (create only).
    /// </summary>
    public Optional<string?> OrderType { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the exchange rate to the accounting currency.
    /// </summary>
    public Optional<decimal?> ExchangeRate { get; init; }

    /// <summary>
    /// Gets the day of the exchange rate.
    /// </summary>
    public Optional<DateOnly?> ExchangeRateDate { get; init; }

    /// <summary>
    /// Gets the source of the exchange rate.
    /// </summary>
    public Optional<string?> ExchangeRateSource { get; init; }

    /// <summary>
    /// Gets the framework agreement the order releases (create only).
    /// </summary>
    public Optional<Guid?> SupplierContractId { get; init; }

    /// <summary>
    /// Gets the purchase requisition the order was raised from (create only).
    /// </summary>
    public Optional<Guid?> PurchaseRequisitionId { get; init; }

    /// <summary>
    /// Gets the project.
    /// </summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>
    /// Gets the cost center.
    /// </summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>
    /// Gets the department.
    /// </summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>
    /// Gets the branch.
    /// </summary>
    public Optional<Guid?> BranchId { get; init; }

    /// <summary>
    /// Gets the payment terms code.
    /// </summary>
    public Optional<string?> PaymentTermsCode { get; init; }

    /// <summary>
    /// Gets the incoterm.
    /// </summary>
    public Optional<string?> Incoterms { get; init; }

    /// <summary>
    /// Gets the shipping address as JSON text (an object or a list).
    /// </summary>
    public Optional<string?> ShippingAddress { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the lines (required on create; on update they replace the current lines).
    /// </summary>
    public Optional<IReadOnlyList<PurchaseOrderLineInput>?> Lines { get; init; }
}
