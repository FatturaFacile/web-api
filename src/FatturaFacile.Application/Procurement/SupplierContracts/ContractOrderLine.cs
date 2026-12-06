// <copyright file="ContractOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// A line of a call-off purchase order of a framework agreement, as the balance reads it.
/// </summary>
/// <param name="SupplierContractLineId">The agreement line the order line releases, or <see langword="null"/>.</param>
/// <param name="UnitPrice">The unit price of the order line.</param>
/// <param name="QuantityOrdered">The ordered quantity.</param>
/// <param name="QuantityCancelled">The cancelled quantity.</param>
/// <param name="QuantityReceived">The received quantity.</param>
/// <param name="QuantityReturned">The returned quantity.</param>
/// <param name="QuantityInvoiced">The invoiced quantity.</param>
public sealed record ContractOrderLine(
    Guid? SupplierContractLineId,
    decimal UnitPrice,
    decimal QuantityOrdered,
    decimal QuantityCancelled,
    decimal QuantityReceived,
    decimal QuantityReturned,
    decimal QuantityInvoiced);
