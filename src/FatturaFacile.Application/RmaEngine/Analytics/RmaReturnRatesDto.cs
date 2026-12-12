// <copyright file="RmaReturnRatesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// Return rate analytics: KPIs and rates grouped by product, category, vendor and return reason, with the disposition split and the
/// restocking fee recovered. A rate is the returned units (received, or requested while the goods have not arrived) over the units sold in
/// the same period by the invoices.
/// </summary>
/// <param name="Period">The period.</param>
/// <param name="Totals">The totals.</param>
/// <param name="ByReason">The returned units by reason.</param>
/// <param name="ByDisposition">The returned units by disposition.</param>
/// <param name="ByProduct">The rates by product.</param>
/// <param name="ByCategory">The rates by product category.</param>
/// <param name="ByVendor">The rates by vendor.</param>
public sealed record RmaReturnRatesDto(
    RmaRatePeriodDto Period,
    RmaRateTotalsDto Totals,
    IReadOnlyList<RmaReasonShareDto> ByReason,
    IReadOnlyList<RmaDispositionShareDto> ByDisposition,
    IReadOnlyList<RmaProductRateDto> ByProduct,
    IReadOnlyList<RmaCategoryRateDto> ByCategory,
    IReadOnlyList<RmaVendorRateDto> ByVendor);
