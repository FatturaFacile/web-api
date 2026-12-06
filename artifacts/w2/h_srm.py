PERIOD_RULES = """
this.OptionalDateText(q => q.From, "from");
this.OptionalDateText(q => q.To, "to");
_ = RuleFor(q => q.To)
    .Must((q, to) => BuyingQueryRules.ReadDate(to) is not { } end || BuyingQueryRules.ReadDate(q.From) is not { } start || end >= start)
    .WithMessage("The to field must be a date after or equal to from.")
    .OverridePropertyName("to");
"""

CLASSES = [
    dict(name="BuyingPeriod", ns="", doc="Resolves the period of a report: the first day defaults to the start of the year and the last day to today.", static=True,
         usings=["FatturaFacile.Application.Sales.Documents"],
         body="""
    /// <summary>
    /// Resolves the period of a report.
    /// </summary>
    /// <param name="from">The first day as sent.</param>
    /// <param name="to">The last day as sent.</param>
    /// <param name="calendar">The calendar of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The first and the last day.</returns>
    public static Task<(DateOnly From, DateOnly To)> ResolveAsync(string? from, string? to, ITenantCalendar calendar, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        return ResolveCoreAsync(from, to, calendar, cancellationToken);
    }

    private static async Task<(DateOnly From, DateOnly To)> ResolveCoreAsync(string? from, string? to, ITenantCalendar calendar, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return (BuyingQueryRules.ReadDate(from) ?? new DateOnly(today.Year, 1, 1), BuyingQueryRules.ReadDate(to) ?? today);
    }
"""),
    dict(name="SupplierRatingService", ns="Srm", doc="The SRM rating of the suppliers (Laravel \"SupplierRatingService\"): five weighted components, a composite score and a tier.",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Application.Buying.Qualification", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("SupplierPerformanceService", "performance"), ("IBuyingFigures", "figures"), ("IRepository<Supplier>", "suppliers")],
         body="""
    /// <summary>
    /// Gets the weights of the components of a rating.
    /// </summary>
    public static SrmRatingWeightsDto Weights { get; } = new(35, 30, 15, 10, 10);

    /// <summary>
    /// Computes the composite score of the components that have data, weighted: null when none has.
    /// </summary>
    /// <param name="components">The components.</param>
    /// <returns>The score from 0 to 100.</returns>
    public static decimal? Composite(SrmRatingComponentsDto components)
    {
        ArgumentNullException.ThrowIfNull(components);
        var parts = new (decimal? Value, int Weight)[]
        {
            (components.OnTimeDeliveryRate, Weights.OnTimeDeliveryRate),
            (components.QualityAcceptanceRate, Weights.QualityAcceptanceRate),
            (components.PriceCompetitivenessScore, Weights.PriceCompetitivenessScore),
            (components.InvoiceAccuracyRate, Weights.InvoiceAccuracyRate),
            (components.RfqResponsivenessRate, Weights.RfqResponsivenessRate),
        };
        var weights = parts.Where(p => p.Value is not null).Sum(p => p.Weight);
        return weights == 0 ? null : Math.Round(parts.Where(p => p.Value is not null).Sum(p => p.Value!.Value * p.Weight) / weights, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Rates a supplier over a period.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rating.</returns>
    public Task<SupplierRatingDto> RateAsync(Supplier supplier, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return RateCoreAsync(supplier, from, to, cancellationToken);
    }

    /// <summary>
    /// Rates the suppliers that had an order or a quotation invitation in the period, best first.
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ratings.</returns>
    public async Task<IReadOnlyList<SupplierRatingDto>> RankingAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var ids = await figures.ActiveSupplierIdsAsync(from, to, cancellationToken).ConfigureAwait(false);
        if (ids.Count == 0)
        {
            return [];
        }

        var rows = await suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        var ratings = new List<SupplierRatingDto>();
        foreach (var supplier in rows)
        {
            ratings.Add(await RateCoreAsync(supplier, from, to, cancellationToken).ConfigureAwait(false));
        }

        return [.. ratings.OrderBy(r => r.Score is null).ThenByDescending(r => r.Score).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase)];
    }

    private static decimal? Percent(int part, int whole) => whole > 0 ? Math.Round(part * 100m / whole, 2, MidpointRounding.AwayFromZero) : null;

    private async Task<SupplierRatingDto> RateCoreAsync(Supplier supplier, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var metrics = await performance.MetricsAsync(supplier, from, to, cancellationToken).ConfigureAwait(false);
        var invoices = await figures.InvoiceAccuracyAsync(supplier.Id, from, to, cancellationToken).ConfigureAwait(false);
        var rfq = await figures.RfqResponsivenessAsync(supplier.Id, from, to, cancellationToken).ConfigureAwait(false);
        var components = new SrmRatingComponentsDto(
            metrics.OnTimeDeliveryRate,
            metrics.QualityAcceptanceRate,
            metrics.PriceCompetitivenessScore,
            Percent(invoices.Total - invoices.Blocked, invoices.Total),
            Percent(rfq.Responded, rfq.Invited));
        var score = Composite(components);
        return new SupplierRatingDto(
            supplier.Id,
            supplier.CompanyName,
            supplier.QualificationStatus,
            new SrmPeriodDto(from, to),
            components,
            Weights,
            score,
            score is { } value ? BuyingRatings.FromScore(value) : null,
            new SrmRatingSampleDto(metrics.ReceiptLines, 0, 0, metrics.OrderLines, invoices.Total, invoices.Blocked, rfq.Invited, rfq.Responded));
    }
"""),
    dict(name="ProcurementAnalyticsService", ns="Analytics", doc="The procurement analytics (Laravel \"ProcurementAnalyticsService\"): spend by dimension, open orders and price variance.",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Purchases", "FatturaFacile.Domain.Repositories"],
         deps=[("IBuyingFigures", "figures"), ("IRepository<Supplier>", "suppliers"), ("IRepository<SupplierCategory>", "categories"), ("IRepository<SupplierCatalog>", "catalogs")],
         body="""
    private static readonly string[] CommittedStatuses =
    [
        PurchaseOrderStatus.Approved,
        PurchaseOrderStatus.Sent,
        PurchaseOrderStatus.Confirmed,
        PurchaseOrderStatus.PartiallyReceived,
        PurchaseOrderStatus.Received,
        PurchaseOrderStatus.Closed,
    ];

    private static readonly string[] OpenStatuses =
    [
        PurchaseOrderStatus.Approved,
        PurchaseOrderStatus.Sent,
        PurchaseOrderStatus.Confirmed,
        PurchaseOrderStatus.PartiallyReceived,
    ];

    /// <summary>
    /// Sums the committed orders of a period by supplier, supplier category or cost center, the largest spend first.
    /// </summary>
    /// <param name="from">The first order date.</param>
    /// <param name="to">The last order date.</param>
    /// <param name="dimension">The dimension: supplier, category or cost_center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The spend rows.</returns>
    public async Task<IReadOnlyList<SpendRowDto>> SpendAsync(DateOnly from, DateOnly to, string dimension, CancellationToken cancellationToken)
    {
        var orders = (await figures.OrdersAsync(from, to, supplierId: null, contractId: null, cancellationToken).ConfigureAwait(false))
            .Where(o => CommittedStatuses.Contains(o.Status, StringComparer.Ordinal))
            .ToList();
        var supplierRows = await suppliers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var categoryRows = await categories.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var bySupplier = supplierRows.ToDictionary(s => s.Id);
        var byCategory = categoryRows.ToDictionary(c => c.Id);
        (Guid? Key, string? Label) KeyOf(BuyingOrderFigure order)
        {
            var supplier = bySupplier.GetValueOrDefault(order.SupplierId);
            return dimension switch
            {
                "category" => supplier?.SupplierCategoryId is { } categoryId ? (categoryId, byCategory.GetValueOrDefault(categoryId)?.Name) : (null, null),
                "cost_center" => (order.CostCenterId, order.CostCenterId?.ToString()),
                _ => (order.SupplierId, supplier?.CompanyName),
            };
        }

        return
        [
            .. orders
                .GroupBy(KeyOf)
                .Select(g => new SpendRowDto(g.Key.Key, g.Key.Label, g.Count(), Math.Round(g.Sum(o => o.NetAmount * o.ExchangeRate), 2, MidpointRounding.AwayFromZero)))
                .OrderByDescending(r => r.Spend),
        ];
    }

    /// <summary>
    /// Lists the approved, sent and part-received orders with an open quantity, the earliest delivery first.
    /// </summary>
    /// <param name="today">The current date of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open orders.</returns>
    public async Task<IReadOnlyList<OpenOrderDto>> OpenOrdersAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var orders = await figures.OrdersAsync(from: null, to: null, supplierId: null, contractId: null, cancellationToken).ConfigureAwait(false);
        return
        [
            .. orders
                .Where(o => OpenStatuses.Contains(o.Status, StringComparer.Ordinal) && o.Lines.Any(l => !l.IsClosed))
                .OrderBy(o => o.ExpectedDeliveryDate is null)
                .ThenBy(o => o.ExpectedDeliveryDate)
                .Select(o => new OpenOrderDto(
                    o.Id,
                    o.Number,
                    o.SupplierId,
                    o.Status,
                    o.ExpectedDeliveryDate,
                    o.Currency,
                    Math.Round(o.Lines.Where(l => !l.IsClosed).Sum(l => Math.Max(0m, l.QuantityOrdered - l.QuantityCancelled - l.QuantityReceived) * l.UnitPrice), 2, MidpointRounding.AwayFromZero),
                    o.ExpectedDeliveryDate is { } due && due < today)),
        ];
    }

    /// <summary>
    /// Compares the ordered value of every catalogue entry with its list price.
    /// </summary>
    /// <param name="from">The first order date.</param>
    /// <param name="to">The last order date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The variance rows.</returns>
    public async Task<IReadOnlyList<PriceVarianceDto>> PriceVarianceAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var orders = (await figures.OrdersAsync(from, to, supplierId: null, contractId: null, cancellationToken).ConfigureAwait(false))
            .Where(o => CommittedStatuses.Contains(o.Status, StringComparer.Ordinal));
        var lines = orders.SelectMany(o => o.Lines).Where(l => l.SupplierCatalogId is not null && l.ListUnitPrice is not null).ToList();
        var catalogIds = lines.Select(l => l.SupplierCatalogId!.Value).Distinct().ToList();
        var entries = (await catalogs.ListAsync(c => catalogIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var rows = new List<PriceVarianceDto>();
        foreach (var group in lines.Where(l => entries.ContainsKey(l.SupplierCatalogId!.Value)).GroupBy(l => l.SupplierCatalogId!.Value))
        {
            var entry = entries[group.Key];
            var ordered = Math.Round(group.Sum(l => l.QuantityOrdered * l.UnitPrice), 2, MidpointRounding.AwayFromZero);
            var list = Math.Round(group.Sum(l => l.QuantityOrdered * l.ListUnitPrice!.Value), 2, MidpointRounding.AwayFromZero);
            var variance = ordered - list;
            rows.Add(new PriceVarianceDto(entry.Id, entry.SupplierId, entry.Name, Math.Round(group.Sum(l => l.QuantityOrdered), 4, MidpointRounding.AwayFromZero), ordered, list, variance, list > 0m ? Math.Round(variance * 100m / list, 2, MidpointRounding.AwayFromZero) : 0m));
        }

        return rows;
    }
"""),
    dict(name="DocumentFlowBuilder", ns="DocumentFlow", doc="Builds the document flow around a purchase document (Laravel \"DocumentFlowService\"): the purchase orders, their goods receipts and supplier invoices, with the links and the quantities.",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Domain.Exceptions"],
         deps=[("IBuyingFigures", "figures")],
         body="""
    /// <summary>
    /// The document types that a flow can start from.
    /// </summary>
    public static readonly IReadOnlyList<string> EntryTypes = ["requisition", "rfq", "purchase_order", "goods_receipt", "supplier_invoice", "purchase_return"];

    /// <summary>
    /// Builds the flow of a document.
    /// </summary>
    /// <param name="type">The type of the anchor.</param>
    /// <param name="id">The identifier of the anchor.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The flow.</returns>
    public Task<DocumentFlowDto> BuildAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        return BuildCoreAsync(type, id, cancellationToken);
    }

    private static decimal Quantity(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static DocumentFlowDto Assemble(string type, Guid id, DocumentFlowRows rows)
    {
        var nodes = new Dictionary<string, DocumentFlowNodeDto>(StringComparer.Ordinal);
        var edges = new Dictionary<string, DocumentFlowEdgeDto>(StringComparer.Ordinal);
        foreach (var order in rows.Orders)
        {
            var key = "purchase_order:" + order.Id;
            nodes[key] = new DocumentFlowNodeDto(key, "purchase_order", order.Id, order.Number, order.Status, order.Date, Money(order.NetAmount), order.Currency, order.SupplierId, RunId: null, IsAnchor(type, id, "purchase_order", order.Id));
        }

        foreach (var receipt in rows.Receipts)
        {
            var key = "goods_receipt:" + receipt.Id;
            nodes[key] = new DocumentFlowNodeDto(key, "goods_receipt", receipt.Id, receipt.Number, Status: null, receipt.Date, Amount: null, Currency: null, SupplierId: null, RunId: null, IsAnchor(type, id, "goods_receipt", receipt.Id));
            if (receipt.PurchaseOrderId is { } orderId)
            {
                edges["purchase_order:" + orderId + ">" + key] = new DocumentFlowEdgeDto("purchase_order:" + orderId, key, "received_by");
            }
        }

        foreach (var invoice in rows.Invoices)
        {
            var key = "supplier_invoice:" + invoice.Id;
            nodes[key] = new DocumentFlowNodeDto(key, "supplier_invoice", invoice.Id, invoice.Number, invoice.Status, invoice.Date, invoice.Amount is { } amount ? Money(amount) : null, invoice.Currency, invoice.SupplierId, RunId: null, IsAnchor(type, id, "supplier_invoice", invoice.Id));
            if (invoice.PurchaseOrderId is { } orderId && nodes.ContainsKey("purchase_order:" + orderId))
            {
                edges["purchase_order:" + orderId + ">" + key] = new DocumentFlowEdgeDto("purchase_order:" + orderId, key, "invoiced_by");
            }
        }

        var perOrder = rows.Orders.Select(OrderQuantities).ToList();
        var total = new DocumentFlowQuantitiesDto(
            Quantity(perOrder.Sum(o => o.Ordered)),
            Quantity(perOrder.Sum(o => o.Received)),
            Quantity(perOrder.Sum(o => o.Invoiced)),
            Quantity(perOrder.Sum(o => o.Returned)),
            Quantity(perOrder.Sum(o => o.Remaining)));
        return new DocumentFlowDto(new DocumentFlowAnchorDto(type, id), [.. nodes.Values], [.. edges.Values], total, perOrder);
    }

    private static bool IsAnchor(string type, Guid id, string kind, Guid rowId) => string.Equals(type, kind, StringComparison.Ordinal) && rowId == id;

    private static DocumentFlowOrderDto OrderQuantities(BuyingOrderFigure order)
    {
        var ordered = order.Lines.Sum(l => l.QuantityOrdered - l.QuantityCancelled);
        var received = order.Lines.Sum(l => l.QuantityReceived);
        var remaining = order.Lines.Sum(l => Math.Max(0m, l.QuantityOrdered - l.QuantityCancelled - l.QuantityReceived));
        return new DocumentFlowOrderDto(order.Id, order.Number, Quantity(ordered), Quantity(received), Quantity(order.Lines.Sum(l => l.QuantityInvoiced)), Quantity(order.Lines.Sum(l => l.QuantityReturned)), Quantity(remaining));
    }

    private async Task<DocumentFlowDto> BuildCoreAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        if (!EntryTypes.Contains(type, StringComparer.Ordinal))
        {
            throw new BusinessRuleViolationException("document_flow_unsupported_type", "Unsupported document type for the document flow.");
        }

        var rows = await figures.FlowAsync(type, id, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException("Document not found for the document flow.");
        return Assemble(type, id, rows);
    }
"""),
    dict(name="PurchasePriceChecker", ns="Analytics", doc="Compares the unit prices of invoice lines with a purchase order (Laravel \"PurchasePriceCheckService\"): the order price, the list price and the tolerance.",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("IRepository<SupplierPriceList>", "prices")],
         body="""
    /// <summary>
    /// Checks the lines against an order.
    /// </summary>
    /// <param name="order">The purchase order.</param>
    /// <param name="lines">The invoice lines.</param>
    /// <param name="tolerancePercent">The tolerance in percent.</param>
    /// <param name="on">The date the list prices are read at.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The check.</returns>
    public Task<PriceCheckDto> CheckAsync(BuyingOrderFigure order, IReadOnlyList<PriceCheckLineInput> lines, decimal tolerancePercent, DateOnly on, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(lines);
        return CheckCoreAsync(order, lines, tolerancePercent, on, cancellationToken);
    }

    private static string StatusOf(decimal invoiced, decimal ordered, decimal? listPrice, decimal percent, decimal tolerance)
    {
        return (Math.Abs(percent) > tolerance, invoiced > ordered) switch
        {
            (true, true) => "above_order",
            (true, false) => "below_order",
            _ => AboveList(invoiced, listPrice, tolerance) ? "above_list" : "ok",
        };
    }

    private static bool AboveList(decimal invoiced, decimal? listPrice, decimal tolerance) =>
        listPrice is { } list && list > 0m && invoiced > list && ((invoiced - list) * 100m / list) > tolerance;

    private static BuyingOrderLineFigure? Match(PriceCheckLineInput line, IReadOnlyList<BuyingOrderLineFigure> orderLines, IReadOnlyDictionary<Guid, SupplierCatalog> catalogOf)
    {
        var code = line.Code?.Trim() ?? string.Empty;
        var description = line.Description?.Trim() ?? string.Empty;
        var byCode = code.Length == 0
            ? null
            : orderLines.FirstOrDefault(l => l.SupplierCatalogId is { } id
                && catalogOf.TryGetValue(id, out var entry)
                && (string.Equals(entry.SupplierPartNumber, code, StringComparison.Ordinal) || string.Equals(entry.InternalSku, code, StringComparison.Ordinal)));
        return byCode ?? (description.Length == 0 ? null : orderLines.FirstOrDefault(l => string.Equals(l.Description.Trim(), description, StringComparison.OrdinalIgnoreCase)));
    }

    private async Task<decimal?> ListPriceAsync(BuyingOrderLineFigure line, decimal quantity, DateOnly on, CancellationToken cancellationToken)
    {
        if (line.SupplierCatalogId is not { } catalogId)
        {
            return null;
        }

        var rows = await prices.ListAsync(p => p.SupplierCatalogId == catalogId && p.MinQuantity <= quantity, cancellationToken).ConfigureAwait(false);
        return rows.Where(p => p.ValidFrom <= on && (p.ValidTo is null || p.ValidTo >= on)).OrderByDescending(p => p.MinQuantity).FirstOrDefault()?.UnitPrice;
    }

    private async Task<PriceCheckDto> CheckCoreAsync(BuyingOrderFigure order, IReadOnlyList<PriceCheckLineInput> lines, decimal tolerancePercent, DateOnly on, CancellationToken cancellationToken)
    {
        var catalogIds = order.Lines.Where(l => l.SupplierCatalogId is not null).Select(l => l.SupplierCatalogId!.Value).Distinct().ToList();
        var catalogOf = (await catalogs.ListAsync(c => catalogIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var results = new List<PriceCheckLineDto>();
        foreach (var line in lines)
        {
            var invoiced = Math.Round(line.UnitPrice ?? 0m, 4, MidpointRounding.AwayFromZero);
            var quantity = line.Quantity is { } given ? Math.Round(given, 4, MidpointRounding.AwayFromZero) : (decimal?)null;
            var match = Match(line, order.Lines, catalogOf);
            if (match is null)
            {
                results.Add(new PriceCheckLineDto(line.Code, line.Description, quantity, invoiced, PurchaseOrderLineId: null, OrderedUnitPrice: null, ListUnitPrice: null, VarianceAmount: null, VariancePercent: null, "unmatched"));
                continue;
            }

            var ordered = Math.Round(match.UnitPrice, 4, MidpointRounding.AwayFromZero);
            var listPrice = await ListPriceAsync(match, quantity ?? match.QuantityOrdered, on, cancellationToken).ConfigureAwait(false);
            var variance = invoiced - ordered;
            var percent = ordered > 0m ? Math.Round(variance * 100m / ordered, 2, MidpointRounding.AwayFromZero) : 0m;
            results.Add(new PriceCheckLineDto(line.Code, line.Description, quantity, invoiced, match.Id, ordered, listPrice is { } list ? Math.Round(list, 4, MidpointRounding.AwayFromZero) : null, Math.Round(variance, 4, MidpointRounding.AwayFromZero), percent, StatusOf(invoiced, ordered, listPrice, percent, tolerancePercent)));
        }

        return new PriceCheckDto(order.Id, tolerancePercent, results.Exists(r => !string.Equals(r.Status, "ok", StringComparison.Ordinal)), results);
    }
"""),
    dict(name="PriceCheckLineInput", ns="Analytics", doc="A supplier invoice line to check against a purchase order.",
         record="/// <param name=\"Code\">The supplier part number or the internal SKU.</param>\n/// <param name=\"Description\">The description.</param>\n/// <param name=\"Quantity\">The quantity.</param>\n/// <param name=\"UnitPrice\">The invoiced unit price.</param>\npublic sealed record PriceCheckLineInput(string? Code, string? Description, decimal? Quantity, decimal? UnitPrice);\n"),
    dict(name="SrmScorecardPageDto", ns="Srm", doc="A page of supplier ratings with its paging figures.",
         record="/// <param name=\"Items\">The ratings of the page.</param>\n/// <param name=\"Meta\">The paging figures (current_page, per_page, total, last_page, from and to).</param>\npublic sealed record SrmScorecardPageDto(IReadOnlyList<SupplierRatingDto> Items, IReadOnlyDictionary<string, object?> Meta);\n"),
]

SPECS = [
    dict(name="GetSrmDashboard", ns="Srm", kind="query", result="SrmDashboardDto", doc="Shows the SRM dashboard of the purchasing department (\"GET /api/v1/procurement/srm/dashboard\").", params=["string? From", "string? To"],
         rules=PERIOD_RULES, hdoc="the pipeline figures, the top spend and the best and worst rated suppliers",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Application.Buying.Analytics", "FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IBuyingFigures", "figures"), ("ProcurementAnalyticsService", "analytics"), ("SupplierRatingService", "ratings"), ("IRepository<SupplierDocument>", "documents"), ("IRepository<Supplier>", "suppliers"), ("ITenantCalendar", "calendar")],
         members=["""    private static Dictionary<string, string> SumByCurrency(IEnumerable<OpenOrderDto> orders) =>
        orders
            .GroupBy(o => o.Currency, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Sum(o => o.OpenValue).ToString("F2", System.Globalization.CultureInfo.InvariantCulture), StringComparer.Ordinal);"""],
         body="""
var (from, to) = await BuyingPeriod.ResolveAsync(request.From, request.To, calendar, cancellationToken).ConfigureAwait(false);
var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
var ranked = (await ratings.RankingAsync(from, to, cancellationToken).ConfigureAwait(false)).Where(r => r.Score is not null).ToList();
var pipeline = await figures.PipelineAsync(today, cancellationToken).ConfigureAwait(false);
var open = await analytics.OpenOrdersAsync(today, cancellationToken).ConfigureAwait(false);
var overdue = open.Where(o => o.IsOverdue).ToList();
var names = (await suppliers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
var blocked = await figures.BlockedInvoicesAsync(cancellationToken).ConfigureAwait(false);
var documentRows = await documents.ListAsync(d => d.ExpiresAt != null, cancellationToken).ConfigureAwait(false);
var supplierRows = await suppliers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
var spendBySupplier = await analytics.SpendAsync(from, to, "supplier", cancellationToken).ConfigureAwait(false);
var spendByCategory = await analytics.SpendAsync(from, to, "category", cancellationToken).ConfigureAwait(false);
return new SrmDashboardDto(
    new SrmPeriodDto(from, to),
    new SrmRequisitionsDto(pipeline.RequisitionsPendingApproval, pipeline.RequisitionsPendingValue, pipeline.RequisitionsApproved),
    new SrmRfqsDto(pipeline.RfqsOpen, pipeline.RfqsAwaitingAward, pipeline.RfqsExpiringSoon),
    new SrmOrdersDto(
        open.Count,
        SumByCurrency(open),
        overdue.Count,
        SumByCurrency(overdue),
        [.. overdue.Take(5).Select(o => new SrmOverdueOrderDto(o.PurchaseOrderId, o.PoNumber, o.SupplierId, o.Status, o.ExpectedDeliveryDate, o.Currency, o.OpenValue, o.IsOverdue, names.GetValueOrDefault(o.SupplierId)))]),
    new SrmReceiptsDto(pipeline.ReceiptsPendingInspection, pipeline.OrdersAwaitingInvoice),
    new SrmBlockedInvoicesDto(
        blocked.Count,
        Math.Round(blocked.Sum(b => Math.Abs(b.VarianceAmount)), 2, MidpointRounding.AwayFromZero),
        [.. blocked.Take(5).Select(b => new SrmBlockedInvoiceDto(b.RunId, b.PassiveInvoiceId, b.PurchaseOrderId, b.InvoiceNumber, b.SupplierName, b.Status, b.Currency, Math.Round(b.VarianceAmount, 2, MidpointRounding.AwayFromZero), b.BlockedAt))]),
    new SrmSpendDto([.. spendBySupplier.Take(5)], [.. spendByCategory.Take(5)]),
    new SrmSuppliersDto(
        supplierRows.GroupBy(s => s.QualificationStatus, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
        documentRows.Count(d => d.ExpiresAt >= today && d.ExpiresAt <= today.AddDays(30)),
        documentRows.Count(d => d.ExpiresAt < today)),
    new SrmScorecardsDto([.. ranked.Take(5)], [.. Enumerable.Reverse(ranked).Take(5)]));
"""),
    dict(name="ListSrmScorecards", ns="Srm", kind="query", result="SrmScorecardPageDto", doc="Lists the SRM ratings of the suppliers (\"GET /api/v1/procurement/srm/scorecards\").",
         params=["string? From", "string? To", "string? Search", "string? Tier", "string? Sort", "string? Direction", "string? Page", "string? PerPage"],
         rules="""
this.OptionalDateText(q => q.From, "from");
this.OptionalDateText(q => q.To, "to");
this.OptionalText(q => q.Search, "search", 100);
this.OptionalChoice(q => q.Tier, "tier", BuyingRatings.All);
this.OptionalChoice(q => q.Sort, "sort", SrmSortFields.All);
this.OptionalChoice(q => q.Direction, "direction", new[] { "asc", "desc" });
this.OptionalIntegerText(q => q.Page, "page", 1, int.MaxValue);
this.OptionalIntegerText(q => q.PerPage, "per_page", 1, 100);
_ = RuleFor(q => q.To)
    .Must((q, to) => BuyingQueryRules.ReadDate(to) is not { } end || BuyingQueryRules.ReadDate(q.From) is not { } start || end >= start)
    .WithMessage("The to field must be a date after or equal to from.")
    .OverridePropertyName("to");
""", vusings=["FatturaFacile.Application.Sales.BoundedContext", "FatturaFacile.Domain.Buying"],
         hdoc="the ratings filtered by name and tier, sorted and paged in memory like Laravel",
         usings=["FatturaFacile.Application.Sales.Documents"],
         deps=[("SupplierRatingService", "ratings"), ("ITenantCalendar", "calendar")],
         body="""
var (from, to) = await BuyingPeriod.ResolveAsync(request.From, request.To, calendar, cancellationToken).ConfigureAwait(false);
IEnumerable<SupplierRatingDto> rows = await ratings.RankingAsync(from, to, cancellationToken).ConfigureAwait(false);
if (!string.IsNullOrWhiteSpace(request.Search))
{
    var term = request.Search.Trim();
    rows = rows.Where(r => r.SupplierName.Contains(term, StringComparison.OrdinalIgnoreCase));
}

if (!string.IsNullOrEmpty(request.Tier))
{
    rows = rows.Where(r => string.Equals(r.Tier, request.Tier, StringComparison.Ordinal));
}

var sort = request.Sort ?? "score";
var descending = !string.Equals(request.Direction, "asc", StringComparison.Ordinal);
decimal? Value(SupplierRatingDto r) => sort switch
{
    "on_time_delivery_rate" => r.Components.OnTimeDeliveryRate,
    "quality_acceptance_rate" => r.Components.QualityAcceptanceRate,
    "price_competitiveness_score" => r.Components.PriceCompetitivenessScore,
    "invoice_accuracy_rate" => r.Components.InvoiceAccuracyRate,
    "rfq_responsiveness_rate" => r.Components.RfqResponsivenessRate,
    _ => r.Score,
};
IEnumerable<SupplierRatingDto> ordered = (string.Equals(sort, "name", StringComparison.Ordinal), descending) switch
{
    (true, true) => rows.OrderByDescending(r => r.SupplierName, StringComparer.OrdinalIgnoreCase),
    (true, false) => rows.OrderBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase),
    (false, true) => rows.OrderBy(r => Value(r) is null).ThenByDescending(Value).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase),
    _ => rows.OrderBy(r => Value(r) is null).ThenBy(Value).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase),
};
List<SupplierRatingDto> list = [.. ordered];

var perPage = Math.Max(1, BuyingQueryRules.ReadInteger(request.PerPage) ?? 20);
var lastPage = Math.Max(1, (int)Math.Ceiling(list.Count / (double)perPage));
var current = Math.Min(Math.Max(1, BuyingQueryRules.ReadInteger(request.Page) ?? 1), lastPage);
var offset = (current - 1) * perPage;
var page = list.Skip(offset).Take(perPage).ToList();
var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
{
    ["current_page"] = current,
    ["per_page"] = perPage,
    ["total"] = list.Count,
    ["last_page"] = lastPage,
    ["from"] = page.Count == 0 ? null : offset + 1,
    ["to"] = page.Count == 0 ? null : offset + page.Count,
};
return new SrmScorecardPageDto(page, meta);
"""),
    dict(name="GetSupplierSrmScorecard", ns="Srm", kind="query", result="SupplierRatingDto", doc="Shows the SRM rating of a supplier (\"GET /api/v1/procurement/suppliers/{id}/srm-scorecard\").", params=["Guid Id", "string? From", "string? To"],
         rules=PERIOD_RULES,
         usings=["FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("SupplierRatingService", "ratings"), ("ITenantCalendar", "calendar")],
         body="""
var supplier = await suppliers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(Supplier), request.Id);
var (from, to) = await BuyingPeriod.ResolveAsync(request.From, request.To, calendar, cancellationToken).ConfigureAwait(false);
return await ratings.RateAsync(supplier, from, to, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="GetSpendAnalytics", ns="Analytics", kind="query", result="IReadOnlyList<SpendRowDto>", doc="Sums the committed purchase spend (\"GET /api/v1/procurement/analytics/spend\").", params=["string? From", "string? To", "string? Dimension"],
         rules=PERIOD_RULES + """
this.OptionalChoice(q => q.Dimension, "dimension", new[] { "supplier", "category", "cost_center" });
""", vusings=["FatturaFacile.Application.Sales.BoundedContext"],
         usings=["FatturaFacile.Application.Sales.Documents"],
         deps=[("ProcurementAnalyticsService", "analytics"), ("ITenantCalendar", "calendar")],
         body="""
var (from, to) = await BuyingPeriod.ResolveAsync(request.From, request.To, calendar, cancellationToken).ConfigureAwait(false);
return await analytics.SpendAsync(from, to, request.Dimension ?? "supplier", cancellationToken).ConfigureAwait(false);
"""),
    dict(name="GetOpenOrdersAnalytics", ns="Analytics", kind="query", result="IReadOnlyList<OpenOrderDto>", doc="Lists the purchase orders with an open quantity (\"GET /api/v1/procurement/analytics/open-orders\").",
         usings=["FatturaFacile.Application.Sales.Documents"],
         deps=[("ProcurementAnalyticsService", "analytics"), ("ITenantCalendar", "calendar")],
         body="""
var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
return await analytics.OpenOrdersAsync(today, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="GetPriceVarianceAnalytics", ns="Analytics", kind="query", result="IReadOnlyList<PriceVarianceDto>", doc="Compares the ordered value with the list price (\"GET /api/v1/procurement/analytics/price-variance\").", params=["string? From", "string? To"],
         rules=PERIOD_RULES,
         usings=["FatturaFacile.Application.Sales.Documents"],
         deps=[("ProcurementAnalyticsService", "analytics"), ("ITenantCalendar", "calendar")],
         body="""
var (from, to) = await BuyingPeriod.ResolveAsync(request.From, request.To, calendar, cancellationToken).ConfigureAwait(false);
return await analytics.PriceVarianceAsync(from, to, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="GetDocumentFlow", ns="DocumentFlow", kind="query", result="DocumentFlowDto", doc="Shows the document flow around a purchase document (\"GET /api/v1/procurement/document-flow/{type}/{id}\").", params=["string Type", "Guid Id"],
         deps=[("DocumentFlowBuilder", "builder")],
         body="""
return await builder.BuildAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="CheckPurchasePrices", ns="Analytics", kind="command", result="PriceCheckDto", doc="Checks the prices of supplier invoice lines against a purchase order (\"POST /api/v1/procurement/price-checks\").",
         params=["Guid? PurchaseOrderId", "Guid? PassiveInvoiceId", "DateOnly? Date", "decimal? TolerancePercent", "IReadOnlyList<PriceCheckLineInput>? Lines"],
         rules="""
_ = RuleFor(c => c.PurchaseOrderId).NotNull().WithMessage(SbcRules.Required("purchase_order_id")).OverridePropertyName("purchase_order_id");
_ = RuleFor(c => c.PassiveInvoiceId).NotNull().WithMessage("The passive invoice id field is required when lines is not present.").When(c => c.Lines is null).OverridePropertyName("passive_invoice_id");
_ = RuleFor(c => c.TolerancePercent).GreaterThanOrEqualTo(0m).WithMessage("The tolerance percent field must be at least 0.").OverridePropertyName("tolerance_percent");
_ = RuleFor(c => c.Lines).Must(lines => lines!.Count > 0).WithMessage("The lines field must have at least 1 items.").When(c => c.Lines is not null).OverridePropertyName("lines");
_ = RuleFor(c => c.Lines).Custom((lines, context) =>
{
    for (var index = 0; index < (lines?.Count ?? 0); index++)
    {
        var key = "lines." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".unit_price";
        if (lines![index].UnitPrice is null)
        {
            context.AddFailure(key, SbcRules.Required(key));
        }
    }
});
""", vusings=["FatturaFacile.Application.Sales.BoundedContext"],
         hdoc="the invoice lines come from the request; without lines a supplier invoice XML is not read (see the known gaps)",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Application.Sales.Documents"],
         deps=[("IBuyingFigures", "figures"), ("PurchasePriceChecker", "checker"), ("ITenantCalendar", "calendar")],
         body="""
var order = await figures.OrderAsync(request.PurchaseOrderId!.Value, cancellationToken).ConfigureAwait(false)
    ?? throw BuyingFieldErrors.Selected("purchase_order_id");
if (request.Lines is not { } lines)
{
    throw BuyingFieldErrors.Invalid("lines", "Give the invoice lines: this supplier invoice has no XML to read them from.");
}

var on = request.Date ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
var tolerance = Math.Round(request.TolerancePercent ?? 0m, 2, MidpointRounding.AwayFromZero);
return await checker.CheckAsync(order, lines, tolerance, on, cancellationToken).ConfigureAwait(false);
"""),
]
