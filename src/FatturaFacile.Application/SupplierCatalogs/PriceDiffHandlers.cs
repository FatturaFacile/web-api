// <copyright file="PriceDiffHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The price change reports.</summary>
/// <param name="data">The import tables.</param>
/// <param name="products">The products.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="paging">Paging.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PriceDiffHandlers(
    CatalogImportRepositories data,
    IRepository<CatalogProduct> products,
    CatalogSuppliers suppliers,
    CatalogPaging paging,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListPriceDiffsQuery, GridPagedResult<PriceDiffReportDto>>,
    IRequestHandler<GetPriceDiffQuery, PriceDiffDetailDto>,
    IRequestHandler<RecalculateMarginsCommand, MarginSummaryDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<PriceDiffReportDto>> Handle(ListPriceDiffsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = data.Reports.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(r => r.SupplierId == supplierId);
        }

        if (request.OnlyAlerts)
        {
            query = query.Where(r => r.ItemsAboveThreshold > 0);
        }

        return paging.PageAsync<CatalogPriceDiffReport, PriceDiffReportDto>(
            query.OrderByDescending(r => r.GeneratedAt).ThenByDescending(r => r.Id),
            request.Page,
            request.PerPage,
            rows => MapAsync(rows, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PriceDiffDetailDto> Handle(GetPriceDiffQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DetailAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MarginSummaryDto> Handle(RecalculateMarginsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RecalculateAsync(request, cancellationToken);
    }

    private static PriceDiffItemDto Map(CatalogPriceDiffItem i) => new(
        i.Id,
        i.ReportId,
        i.ExternalItemId,
        i.SupplierId,
        i.SupplierSku,
        i.ManufacturerCode,
        i.EanGtin,
        i.Description,
        i.Currency,
        i.OldListPrice,
        i.NewListPrice,
        i.OldNetPrice,
        i.NewNetPrice,
        i.DeltaPercent,
        i.ExceedsThreshold,
        i.IsPromotedProduct,
        i.PromotedProductId,
        i.ProductCostPrice,
        i.ProductSalePrice,
        i.IsPromotedProduct ? CatalogMath.MarginPercent(i.ProductCostPrice, i.ProductSalePrice) : null,
        i.IsPromotedProduct ? CatalogMath.MarginPercent(i.NewNetPrice, i.ProductSalePrice) : null,
        i.ImpactedQuotesCount,
        i.ImpactedBomsCount,
        i.RecalculatedAt);

    private async Task<IReadOnlyList<PriceDiffReportDto>> MapAsync(IReadOnlyList<CatalogPriceDiffReport> rows, CancellationToken cancellationToken)
    {
        var names = await suppliers.NamesAsync(rows.Select(r => r.SupplierId), cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(r => r.ImportId).ToList();
        var files = (await data.Imports.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.FileName);
        return
        [
            .. rows.Select(r => new PriceDiffReportDto(
                r.Id,
                r.ImportId,
                files.GetValueOrDefault(r.ImportId),
                r.SupplierId,
                names.GetValueOrDefault(r.SupplierId),
                r.ThresholdPercent,
                r.ItemsCompared,
                r.ItemsChanged,
                r.ItemsAboveThreshold,
                r.ItemsNew,
                r.PromotedImpacted,
                r.Status,
                r.GeneratedAt,
                r.CreatedAt)),
        ];
    }

    private async Task<CatalogPriceDiffReport> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await data.Reports.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("report");

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Performance", "CA1862:Use the StringComparison method overloads", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private async Task<PriceDiffDetailDto> DetailAsync(GetPriceDiffQuery request, CancellationToken cancellationToken)
    {
        var report = await RequireAsync(request.ReportId, cancellationToken).ConfigureAwait(false);
        var query = data.Diffs.Query().Where(d => d.ReportId == report.Id);
        if (request.OnlyAlerts)
        {
            query = query.Where(d => d.ExceedsThreshold);
        }

        if (request.Promoted is { } promoted)
        {
            query = query.Where(d => d.IsPromotedProduct == promoted);
        }

        if (request.MinDelta is { } delta)
        {
            query = query.Where(d => d.DeltaPercent >= delta || d.DeltaPercent <= -delta);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(d => d.SupplierSku.ToLower().Contains(term) || (d.Description != null && d.Description.ToLower().Contains(term)));
        }

        var items = await paging.PageAsync<CatalogPriceDiffItem, PriceDiffItemDto>(
            query.OrderByDescending(d => (double)d.DeltaPercent).ThenBy(d => d.Id),
            request.Page,
            request.PerPage,
            rows => Task.FromResult<IReadOnlyList<PriceDiffItemDto>>([.. rows.Select(Map)]),
            cancellationToken).ConfigureAwait(false);
        var views = await MapAsync([report], cancellationToken).ConfigureAwait(false);
        return new PriceDiffDetailDto(views[0], items);
    }

    private async Task<MarginSummaryDto> RecalculateAsync(RecalculateMarginsCommand command, CancellationToken cancellationToken)
    {
        var report = await RequireAsync(command.ReportId, cancellationToken).ConfigureAwait(false);
        var wanted = command.Input.ItemIds?.ToList();
        var changes = await data.Diffs.ListAsync(
            d => d.ReportId == report.Id && d.IsPromotedProduct && d.PromotedProductId != null && d.RecalculatedAt == null,
            cancellationToken).ConfigureAwait(false);
        var skipped = new List<SkippedMarginDto>();
        var done = new List<RecalculatedProductDto>();
        foreach (var change in changes.Where(c => wanted is null ? c.ExceedsThreshold : wanted.Contains(c.Id)))
        {
            var product = await products.GetByIdAsync(change.PromotedProductId!.Value, cancellationToken).ConfigureAwait(false);
            if (product is null)
            {
                skipped.Add(new SkippedMarginDto(change.Id, "product_missing"));
                continue;
            }

            var oldCost = change.ProductCostPrice ?? product.CostPrice;
            var oldSale = change.ProductSalePrice ?? product.SalePrice;
            var newSale = string.Equals(command.Input.Mode, CatalogVocabulary.MarginModeAmount, StringComparison.Ordinal)
                ? CatalogMath.SalePreservingAmount(oldCost, oldSale, change.NewNetPrice)
                : CatalogMath.SalePreservingMargin(oldCost, oldSale, change.NewNetPrice);
            if (newSale is not { } sale)
            {
                skipped.Add(new SkippedMarginDto(change.Id, "margin_not_computable"));
                continue;
            }

            product.SetPricing(change.NewNetPrice, sale, product.TaxRate);
            products.Update(product);
            change.RecalculatedAt = clock.UtcNow;
            data.Diffs.Update(change);
            done.Add(new RecalculatedProductDto(product.Id, oldCost, change.NewNetPrice, oldSale, sale));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MarginSummaryDto(done.Count, skipped, QuotesUpdated: 0, done);
    }
}
