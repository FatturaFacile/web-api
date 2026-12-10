// <copyright file="RecurringContractLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// A contract line as the API returns it.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="RecurringContractId">The contract.</param>
/// <param name="ProductId">The product.</param>
/// <param name="SortOrder">The position.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="DiscountPercent">The discount in percent.</param>
/// <param name="VatRateId">The VAT code.</param>
/// <param name="TaxRate">The VAT rate in percent.</param>
/// <param name="ProrationMode">The proration mode.</param>
/// <param name="LineSubtotal">The net amount.</param>
/// <param name="LineTax">The VAT amount.</param>
/// <param name="LineTotal">The gross amount.</param>
public sealed record RecurringContractLineDto(
    Guid Id,
    Guid RecurringContractId,
    Guid? ProductId,
    int SortOrder,
    string Description,
    string Quantity,
    string UnitPrice,
    string DiscountPercent,
    Guid? VatRateId,
    string TaxRate,
    string ProrationMode,
    string LineSubtotal,
    string LineTax,
    string LineTotal);
