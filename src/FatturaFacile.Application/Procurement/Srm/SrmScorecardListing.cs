// <copyright file="SrmScorecardListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Performance;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Filters, sorts and pages the supplier ratings in memory (Laravel "SupplierRatingService::page"): the ratings are computed, not
/// stored, so the grid protocol does not apply.
/// </summary>
public static class SrmScorecardListing
{
    /// <summary>
    /// The sort field used when the caller names none.
    /// </summary>
    public const string DefaultSort = "score";

    /// <summary>
    /// The page size used when the caller names none.
    /// </summary>
    public const int DefaultPerPage = 20;

    /// <summary>
    /// The largest page size.
    /// </summary>
    public const int MaxPerPage = 100;

    /// <summary>
    /// The sort fields the listing accepts.
    /// </summary>
    public static readonly IReadOnlyList<string> SortFields =
    [
        "score",
        "name",
        "on_time_delivery_rate",
        "quality_acceptance_rate",
        "price_competitiveness_score",
        "invoice_accuracy_rate",
        "rfq_responsiveness_rate",
    ];

    /// <summary>
    /// The tiers a supplier can be rated in.
    /// </summary>
    public static readonly IReadOnlyList<string> Tiers = ["A", "B", "C", "D"];

    /// <summary>
    /// Filters, sorts and pages the ratings.
    /// </summary>
    /// <param name="ratings">The ratings.</param>
    /// <param name="query">The listing parameters.</param>
    /// <returns>The requested page (the page number is clamped to the last page).</returns>
    public static GridPagedResult<SrmSupplierRatingDto> Page(IReadOnlyList<SrmSupplierRatingDto> ratings, ListSrmScorecardsQuery query)
    {
        ArgumentNullException.ThrowIfNull(ratings);
        ArgumentNullException.ThrowIfNull(query);
        IEnumerable<SrmSupplierRatingDto> rows = ratings;
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            rows = rows.Where(r => r.SupplierName.ToLowerInvariant().Contains(term, StringComparison.Ordinal));
        }

        if (!string.IsNullOrWhiteSpace(query.Tier))
        {
            rows = rows.Where(r => string.Equals(r.Tier, query.Tier.Trim(), StringComparison.Ordinal));
        }

        var sorted = Order(rows, string.IsNullOrWhiteSpace(query.Sort) ? DefaultSort : query.Sort.Trim(), !string.Equals(query.Direction?.Trim(), "asc", StringComparison.Ordinal)).ToList();
        var perPage = Math.Max(1, ParsePerPage(query.PerPage));
        var lastPage = Math.Max(1, (int)Math.Ceiling(sorted.Count / (double)perPage));
        var current = Math.Min(Math.Max(1, ParsePage(query.Page)), lastPage);
        return new GridPagedResult<SrmSupplierRatingDto>([.. sorted.Skip((current - 1) * perPage).Take(perPage)], sorted.Count, current, perPage);
    }

    private static int ParsePage(string? text) =>
        int.TryParse(text?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var page) ? page : 1;

    private static int ParsePerPage(string? text) =>
        int.TryParse(text?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var size) ? size : DefaultPerPage;

    private static decimal? ValueOf(SrmSupplierRatingDto rating, string sort)
    {
        var text = sort switch
        {
            "score" => rating.Score,
            "on_time_delivery_rate" => rating.Components.OnTimeDeliveryRate,
            "quality_acceptance_rate" => rating.Components.QualityAcceptanceRate,
            "price_competitiveness_score" => rating.Components.PriceCompetitivenessScore,
            "invoice_accuracy_rate" => rating.Components.InvoiceAccuracyRate,
            "rfq_responsiveness_rate" => rating.Components.RfqResponsivenessRate,
            _ => null,
        };
        return text is null ? null : decimal.Parse(text, CultureInfo.InvariantCulture);
    }

    private static IEnumerable<SrmSupplierRatingDto> Order(IEnumerable<SrmSupplierRatingDto> rows, string sort, bool descending)
    {
        if (string.Equals(sort, "name", StringComparison.Ordinal))
        {
            return descending
                ? rows.OrderByDescending(r => r.SupplierName, StringComparer.OrdinalIgnoreCase)
                : rows.OrderBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase);
        }

        var present = rows.Where(r => ValueOf(r, sort) is not null);
        var missing = rows.Where(r => ValueOf(r, sort) is null).OrderBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase);
        var ordered = descending
            ? present.OrderByDescending(r => ValueOf(r, sort)).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase)
            : present.OrderBy(r => ValueOf(r, sort)).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase);
        return ordered.Concat(missing);
    }
}
