// <copyright file="CallOffOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// The call-off purchase order a successful call-off returns.
/// </summary>
/// <param name="Id">The purchase order.</param>
/// <param name="OrderNumber">The order number.</param>
/// <param name="OrderType">The order type ("blanket_release").</param>
/// <param name="Status">The status of the order.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierContractId">The agreement.</param>
/// <param name="OrderDate">The order date.</param>
/// <param name="ExpectedDeliveryDate">The expected delivery date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="NetAmount">The net amount.</param>
public sealed record CallOffOrderDto(
    Guid Id,
    string OrderNumber,
    string OrderType,
    string Status,
    Guid SupplierId,
    Guid SupplierContractId,
    DateOnly OrderDate,
    DateOnly ExpectedDeliveryDate,
    string Currency,
    decimal NetAmount);
