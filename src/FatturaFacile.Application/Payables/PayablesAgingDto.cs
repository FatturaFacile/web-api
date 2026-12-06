// <copyright file="PayablesAgingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The payables aging in the contract of the web client (Laravel "AccountingPayablesPresenter::aging").
/// </summary>
/// <param name="AsOf">The report date.</param>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="AvailableCurrencies">The currencies of the open items.</param>
/// <param name="Buckets">The days covered by each bucket.</param>
/// <param name="Totals">The open invoices by bucket (two-decimal text).</param>
/// <param name="TotalOpen">The open invoices.</param>
/// <param name="TotalOverdue">The overdue invoices.</param>
/// <param name="Suppliers">The suppliers, the most overdue first.</param>
public sealed record PayablesAgingDto(
    DateOnly AsOf,
    string Currency,
    IReadOnlyList<string> AvailableCurrencies,
    IReadOnlyList<PayablesAgingBucketDto> Buckets,
    IReadOnlyDictionary<string, string> Totals,
    [property: FixedScaleDecimal(2)] decimal TotalOpen,
    [property: FixedScaleDecimal(2)] decimal TotalOverdue,
    IReadOnlyList<PayablesAgingSupplierDto> Suppliers);
