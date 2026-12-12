// <copyright file="GetRmaReturnRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Queue;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// Computes the return rate analytics (Laravel "GetReturnRateAnalyticsByProductAndVendorQuery"): aggregated KPIs and rates grouped by product,
/// category, vendor and return reason, with the disposition split and the restocking fee recovered.
/// </summary>
/// <param name="rmas">The returns.</param>
/// <param name="rmaLines">The lines of the returns.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The lines of the invoices.</param>
/// <param name="products">The products.</param>
/// <param name="categories">The product categories.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetRmaReturnRatesQueryHandler(
    IRepository<RmaAuthorization> rmas,
    IRepository<RmaAuthorizationLine> rmaLines,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<CatalogProduct> products,
    IRepository<ProductCategory> categories,
    IRepository<Supplier> suppliers,
    ITenantCalendar calendar) : IRequestHandler<GetRmaReturnRatesQuery, RmaReturnRatesDto>
{
    /// <summary>The months the analytics look back when no start day is given.</summary>
    public const int DefaultMonths = 12;

    /// <inheritdoc/>
    public Task<RmaReturnRatesDto> Handle(GetRmaReturnRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Rate(decimal part, decimal whole) => whole > 0m ? Math.Round(part / whole * 100m, 2, MidpointRounding.AwayFromZero) : 0m;

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static Guid? Id(string? value) => Guid.TryParse(value, out var id) ? id : null;

    private static RmaRateMetrics Metrics(Bucket bucket, decimal sold) =>
        new(Round(sold), Round(bucket.Units), Rate(bucket.Units, sold), Rate(bucket.Defective, sold), Rate(bucket.Transit, sold), Rate(bucket.Remorse, sold), Round(bucket.Refund), Round(bucket.Fee));

    private static void AddTo(Dictionary<Guid, Bucket> groups, Guid key, RmaAuthorizationLine line, decimal units)
    {
        if (!groups.TryGetValue(key, out var bucket))
        {
            bucket = new Bucket();
            groups[key] = bucket;
        }

        bucket.Add(line, units);
    }

    private static List<TShare> Shares<TShare>(Dictionary<string, decimal> units, Func<string, decimal, decimal, TShare> build)
    {
        var total = units.Values.Sum();
        return [.. units.OrderByDescending(u => u.Value).ThenBy(u => u.Key, StringComparer.Ordinal).Select(u => build(u.Key, Round(u.Value), Rate(u.Value, total)))];
    }

    private async Task<RmaReturnRatesDto> HandleCoreAsync(GetRmaReturnRatesQuery query, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var from = RmaQueueFilter.TryDay(query.From, out var parsedFrom) ? parsedFrom : today.AddMonths(-DefaultMonths);
        var to = RmaQueueFilter.TryDay(query.To, out var parsedTo) ? parsedTo : today;
        var rows = await LinesAsync(query, from, to, cancellationToken).ConfigureAwait(false);
        var productFilter = Id(query.ProductId);
        var sold = await SoldAsync(from, to, productFilter, cancellationToken).ConfigureAwait(false);
        var reasons = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var dispositions = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var byProduct = new Dictionary<Guid, Bucket>();
        var byVendor = new Dictionary<Guid, Bucket>();
        var returned = 0m;
        var refund = 0m;
        var fee = 0m;
        var writeOff = 0m;
        foreach (var row in rows)
        {
            var units = row.Line.ReceivedQty > 0m ? row.Line.ReceivedQty : row.Line.RequestedQty;
            returned += units;
            refund += row.Line.NetRefundAmount;
            fee += row.Line.RestockingFeeAmount;
            writeOff += string.Equals(row.Line.InspectionDisposition, RmaEngineDispositions.ScrapWriteOff, StringComparison.Ordinal) ? units : 0m;
            reasons[row.Line.ReturnReasonCode] = reasons.GetValueOrDefault(row.Line.ReturnReasonCode) + units;
            if (row.Line.InspectionDisposition is { } disposition)
            {
                dispositions[disposition] = dispositions.GetValueOrDefault(disposition) + units;
            }

            AddTo(byProduct, row.Line.ProductId, row.Line, units);
            if (row.Line.SupplierId is { } supplier)
            {
                AddTo(byVendor, supplier, row.Line, units);
            }
        }

        var soldTotal = sold.Values.Sum();
        var totals = new RmaRateTotalsDto(rows.Select(r => r.Line.RmaId).Distinct().Count(), Round(returned), Round(refund), Round(fee), Round(writeOff), Round(soldTotal), Rate(returned, soldTotal));
        return new RmaReturnRatesDto(
            new RmaRatePeriodDto(from, to),
            totals,
            Shares(reasons, (key, value, share) => new RmaReasonShareDto(key, value, share)),
            Shares(dispositions, (key, value, share) => new RmaDispositionShareDto(key, value, share)),
            await ProductsAsync(byProduct, sold, cancellationToken).ConfigureAwait(false),
            await CategoriesAsync(byProduct, sold, cancellationToken).ConfigureAwait(false),
            await VendorsAsync(byVendor, sold, cancellationToken).ConfigureAwait(false));
    }

    private async Task<List<LineRow>> LinesAsync(GetRmaReturnRatesQuery query, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var legalEntity = Id(query.LegalEntityId);
        var channel = string.IsNullOrWhiteSpace(query.Channel) ? null : query.Channel.Trim();
        var returns = await rmas.ListAsync(r => r.Status != RmaEngineStatuses.Rejected && r.RequestedAt >= start && r.RequestedAt < end, cancellationToken).ConfigureAwait(false);
        var ids = returns
            .Where(r => (legalEntity is null || r.LegalEntityId == legalEntity) && (channel is null || string.Equals(r.ReturnChannel, channel, StringComparison.Ordinal)))
            .Select(r => r.Id)
            .ToList();
        var supplier = Id(query.SupplierId);
        var product = Id(query.ProductId);
        var lines = await rmaLines.ListAsync(l => ids.Contains(l.RmaId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. lines
                .Where(l => (supplier is null || l.SupplierId == supplier) && (product is null || l.ProductId == product))
                .OrderBy(l => l.CreatedAt)
                .ThenBy(l => l.Id)
                .Select(l => new LineRow(l)),
        ];
    }

    private async Task<Dictionary<Guid, decimal>> SoldAsync(DateOnly from, DateOnly to, Guid? product, CancellationToken cancellationToken)
    {
        var sales = await invoices.ListAsync(
            i => i.InvoiceType != InvoiceTypes.CreditNote && i.InvoiceType != InvoiceTypes.Proforma && i.Date >= from && i.Date <= to,
            cancellationToken).ConfigureAwait(false);
        var saleIds = sales.Select(i => i.Id).ToList();
        var items = await invoiceItems.ListAsync(i => saleIds.Contains(i.InvoiceId) && i.ProductId != null && (product == null || i.ProductId == product), cancellationToken).ConfigureAwait(false);
        return items.GroupBy(i => i.ProductId!.Value).ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
    }

    private async Task<IReadOnlyList<RmaProductRateDto>> ProductsAsync(Dictionary<Guid, Bucket> groups, Dictionary<Guid, decimal> sold, CancellationToken cancellationToken)
    {
        var ids = groups.Keys.ToList();
        var names = (await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return
        [
            .. groups
                .Select(g => RmaProductRateDto.From(g.Key, names.GetValueOrDefault(g.Key)?.Sku, names.GetValueOrDefault(g.Key)?.Name, Metrics(g.Value, sold.GetValueOrDefault(g.Key))))
                .OrderByDescending(r => r.ReturnedUnits)
                .ThenBy(r => r.ProductId),
        ];
    }

    private async Task<IReadOnlyList<RmaCategoryRateDto>> CategoriesAsync(Dictionary<Guid, Bucket> groups, Dictionary<Guid, decimal> sold, CancellationToken cancellationToken)
    {
        var ids = groups.Keys.ToList();
        var productRows = (await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var categoryIds = productRows.Values.Select(p => p.CategoryId).Where(c => c != null).Select(c => c!.Value).Distinct().ToList();
        var names = (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.Name);
        var grouped = new Dictionary<Guid, (Bucket Bucket, decimal Sold)>();
        var uncategorised = (Bucket: new Bucket(), Sold: 0m);
        foreach (var (productId, bucket) in groups)
        {
            var category = productRows.GetValueOrDefault(productId)?.CategoryId;
            var productSold = sold.GetValueOrDefault(productId);
            if (category is not { } key)
            {
                uncategorised.Bucket.Merge(bucket);
                uncategorised.Sold += productSold;
                continue;
            }

            var current = grouped.TryGetValue(key, out var existing) ? existing : (Bucket: new Bucket(), Sold: 0m);
            current.Bucket.Merge(bucket);
            grouped[key] = (current.Bucket, current.Sold + productSold);
        }

        var rows = grouped.Select(g => RmaCategoryRateDto.From(g.Key, names.GetValueOrDefault(g.Key), Metrics(g.Value.Bucket, g.Value.Sold))).ToList();
        if (uncategorised.Bucket.Units > 0m)
        {
            rows.Add(RmaCategoryRateDto.From(categoryId: null, name: null, Metrics(uncategorised.Bucket, uncategorised.Sold)));
        }

        return [.. rows.OrderByDescending(r => r.ReturnedUnits).ThenBy(r => r.CategoryId)];
    }

    private async Task<IReadOnlyList<RmaVendorRateDto>> VendorsAsync(Dictionary<Guid, Bucket> groups, Dictionary<Guid, decimal> sold, CancellationToken cancellationToken)
    {
        var ids = groups.Keys.ToList();
        var names = (await suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
        return
        [
            .. groups
                .Select(g => RmaVendorRateDto.From(g.Key, names.GetValueOrDefault(g.Key), Metrics(g.Value, g.Value.Products.Sum(p => sold.GetValueOrDefault(p)))))
                .OrderByDescending(r => r.ReturnedUnits)
                .ThenBy(r => r.SupplierId),
        ];
    }

    private sealed record LineRow(RmaAuthorizationLine Line);

    private sealed class Bucket
    {
        public decimal Units { get; private set; }

        public decimal Refund { get; private set; }

        public decimal Fee { get; private set; }

        public decimal Defective { get; private set; }

        public decimal Transit { get; private set; }

        public decimal Remorse { get; private set; }

        public decimal Other { get; private set; }

        public HashSet<Guid> Products { get; } = [];

        public void Add(RmaAuthorizationLine line, decimal units)
        {
            Units += units;
            Refund += line.NetRefundAmount;
            Fee += line.RestockingFeeAmount;
            _ = Products.Add(line.ProductId);
            switch (line.ReturnReasonCode)
            {
                case RmaEngineReasons.Defective or RmaEngineReasons.WarrantyClaim:
                    Defective += units;
                    break;
                case RmaEngineReasons.DamagedInTransit:
                    Transit += units;
                    break;
                case RmaEngineReasons.CustomerRemorse:
                    Remorse += units;
                    break;
                default:
                    Other += units;
                    break;
            }
        }

        public void Merge(Bucket other)
        {
            Units += other.Units;
            Refund += other.Refund;
            Fee += other.Fee;
            Defective += other.Defective;
            Transit += other.Transit;
            Remorse += other.Remorse;
            Other += other.Other;
            Products.UnionWith(other.Products);
        }
    }
}
