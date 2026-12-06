// <copyright file="LedgerAgingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The payables aging in the contract of the "accounts-payable" API (Laravel "PayablesAgingService::report"): the buckets, the
/// totals and the suppliers, with the detail lines when asked.
/// </summary>
/// <param name="AsOf">The report date.</param>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="AvailableCurrencies">The currencies that have open items.</param>
/// <param name="Buckets">The aging buckets.</param>
/// <param name="Summary">The totals.</param>
/// <param name="Suppliers">The suppliers.</param>
public sealed record LedgerAgingDto(
    DateOnly AsOf,
    string Currency,
    IReadOnlyList<string> AvailableCurrencies,
    IReadOnlyList<PayablesAgingBucketDto> Buckets,
    LedgerAgingSummaryDto Summary,
    IReadOnlyList<LedgerAgingSupplierDto> Suppliers);
