// <copyright file="ConsignmentValuationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The value of a product of an agreement.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="PartnerName">The partner name.</param>
/// <param name="Direction">The direction.</param>
/// <param name="ProductId">The product.</param>
/// <param name="ProductName">The product name.</param>
/// <param name="Qty">The quantity.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="Value">The value.</param>
/// <param name="Treatment">"balance_sheet" or "insurance_only".</param>
public sealed record ConsignmentValuationLineDto(
    Guid AgreementId,
    string? PartnerName,
    string Direction,
    Guid ProductId,
    string? ProductName,
    decimal Qty,
    decimal UnitCost,
    decimal Value,
    string Treatment);
