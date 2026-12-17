// <copyright file="NcrListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>The columns and filters of the NCR grid.</summary>
public static class NcrListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualityNonconformity> Columns { get; } = new GridColumnMap<QualityNonconformity>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("title", x => x.Title)
        .Add("severity", x => x.Severity)
        .Add("disposition", x => x.Disposition)
        .Add("lot_code", x => x.LotNumber)
        .Add("opened_at", x => x.DetectedAt)
        .Add("closed_at", x => x.ClosedAt);

    /// <summary>Applies the filters of the request.</summary>
    /// <param name="query">The non-conformities.</param>
    /// <param name="request">The request.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<QualityNonconformity> Filter(IQueryable<QualityNonconformity> query, ListNcrsQuery request)
    {
        ArgumentNullException.ThrowIfNull(request);
        query = WithStatus(query, request.Status);
        query = WithSourceType(query, request.SourceType);
        if (request.Severity is { } severity)
        {
            query = query.Where(x => x.Severity == severity);
        }

        if (request.Disposition is { } disposition)
        {
            query = query.Where(x => x.Disposition == disposition);
        }

        if (request.ProductId is { } productId)
        {
            query = query.Where(x => x.ProductId == productId);
        }

        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(x => x.SupplierId == supplierId || (x.SupplierId == null && x.Source == NcrVocabulary.SupplierSource && x.ContactId == supplierId));
        }

        if (request.LotId is { } lotId)
        {
            query = query.Where(x => x.StockLotId == lotId);
        }

        if (request.Search is { } search)
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL lower(): the comparison has no culture there.
            var needle = search.ToLower();
            query = query.Where(x => x.Number.ToLower().Contains(needle) || x.Title.ToLower().Contains(needle));
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        return query;
    }

    private static IQueryable<QualityNonconformity> WithStatus(IQueryable<QualityNonconformity> query, string? status) => status switch
    {
        null => query,
        NcrVocabulary.Open => query.Where(x => x.Status != QualityVocabulary.Closed && x.Status != QualityVocabulary.Cancelled && x.Disposition == NcrVocabulary.PendingDisposition),
        NcrVocabulary.Dispositioned => query.Where(x => x.Status != QualityVocabulary.Closed && x.Status != QualityVocabulary.Cancelled && x.Disposition != NcrVocabulary.PendingDisposition),
        _ => query.Where(x => x.Status == status),
    };

    private static IQueryable<QualityNonconformity> WithSourceType(IQueryable<QualityNonconformity> query, string? sourceType) => sourceType switch
    {
        null => query,
        NcrVocabulary.SupplierDefect => query.Where(x => x.Source == NcrVocabulary.SupplierSource),
        NcrVocabulary.CustomerComplaint => query.Where(x => x.Source == NcrVocabulary.CustomerComplaint),
        NcrVocabulary.InternalProduction => query.Where(x => x.Source != NcrVocabulary.SupplierSource && x.Source != NcrVocabulary.CustomerComplaint),
        _ => query.Where(_ => false),
    };
}
