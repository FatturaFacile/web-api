// <copyright file="PayablesAgingSupplierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// What is owed to one supplier in the aging of the web client.
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="Buckets">The open invoices by bucket (two-decimal text).</param>
/// <param name="TotalOpen">The open invoices.</param>
/// <param name="TotalOverdue">The overdue invoices.</param>
/// <param name="Items">The number of open items.</param>
public sealed record PayablesAgingSupplierDto(
    Guid SupplierId,
    string SupplierName,
    IReadOnlyDictionary<string, string> Buckets,
    [property: FixedScaleDecimal(2)] decimal TotalOpen,
    [property: FixedScaleDecimal(2)] decimal TotalOverdue,
    int Items);
