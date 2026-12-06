// <copyright file="PayableBatchLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// An invoice paid by a transfer of a batch.
/// </summary>
/// <param name="ItemId">The open item.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="OpenAmount">The open amount.</param>
/// <param name="PayAmount">The open amount less the cash discount.</param>
/// <param name="SkontoTaken">Whether the cash discount is taken.</param>
/// <param name="SkontoSavings">The cash discount.</param>
public sealed record PayableBatchLineDto(
    Guid ItemId,
    Guid SupplierId,
    string? SupplierName,
    string DocumentNumber,
    string DueDate,
    [property: FixedScaleDecimal(2)] decimal OpenAmount,
    [property: FixedScaleDecimal(2)] decimal PayAmount,
    bool SkontoTaken,
    [property: FixedScaleDecimal(2)] decimal SkontoSavings);
