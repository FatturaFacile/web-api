CLASSES = [
    dict(name="SupplierPriceService", ns="Catalogs", doc="The price rules of the supplier catalogues (Laravel \"SupplierPriceService\"): price breaks without overlaps, the price at a quantity and date and the offers for a SKU.",
         usings=["FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("IRepository<SupplierPriceList>", "prices"), ("IUnitOfWork", "unitOfWork")],
         body="""
    /// <summary>
    /// Adds a price break to a catalogue entry; another price of the same quantity break that is valid in the same period is refused.
    /// </summary>
    /// <param name="catalog">The catalogue entry.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="minQuantity">The quantity from which the price applies.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <param name="validFrom">The first day of validity.</param>
    /// <param name="validTo">The last day of validity, or <see langword="null"/> when open ended.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new price break.</returns>
    public Task<SupplierPriceList> AddPriceAsync(SupplierCatalog catalog, string currency, decimal minQuantity, decimal unitPrice, DateOnly validFrom, DateOnly? validTo, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(currency);
        return AddPriceCoreAsync(catalog, currency, minQuantity, unitPrice, validFrom, validTo, cancellationToken);
    }

    /// <summary>
    /// Finds the price break that applies to a quantity on a date: the highest quantity break reached, the latest one first.
    /// </summary>
    /// <param name="catalogId">The catalogue entry identifier.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="on">The date.</param>
    /// <param name="currency">Restricts the prices to a currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The price break, or <see langword="null"/> when none applies.</returns>
    public async Task<SupplierPriceList?> PriceForAsync(Guid catalogId, decimal quantity, DateOnly on, string? currency, CancellationToken cancellationToken)
    {
        var code = currency?.ToUpperInvariant();
        var rows = await prices.ListAsync(p => p.SupplierCatalogId == catalogId, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(p => Applies(p, quantity, on, code))
            .OrderByDescending(p => p.MinQuantity)
            .ThenByDescending(p => p.ValidFrom)
            .FirstOrDefault();
    }

    /// <summary>
    /// Lists the offers of the active catalogue entries with a SKU, cheapest first.
    /// </summary>
    /// <param name="internalSku">The internal SKU.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="on">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The offers.</returns>
    public async Task<IReadOnlyList<SupplierOfferDto>> OffersForSkuAsync(string internalSku, decimal quantity, DateOnly on, CancellationToken cancellationToken)
    {
        var entries = await catalogs.ListAsync(c => c.InternalSku == internalSku && c.IsActive, cancellationToken).ConfigureAwait(false);
        var offers = new List<SupplierOfferDto>();
        foreach (var entry in entries)
        {
            var price = await PriceForAsync(entry.Id, quantity, on, currency: null, cancellationToken).ConfigureAwait(false);
            if (price is not null)
            {
                offers.Add(new SupplierOfferDto(entry.SupplierId, entry.Id, price.UnitPrice, price.Currency, entry.LeadTimeDays, entry.MinimumOrderQuantity));
            }
        }

        return [.. offers.OrderBy(o => o.UnitPrice)];
    }

    private static bool Applies(SupplierPriceList price, decimal quantity, DateOnly on, string? currency) =>
        InRange(price, quantity, on) && (currency is null || string.Equals(price.Currency, currency, StringComparison.Ordinal));

    private static bool InRange(SupplierPriceList price, decimal quantity, DateOnly on) =>
        price.ValidFrom <= on && price.MinQuantity <= quantity && (price.ValidTo is null || price.ValidTo >= on);

    private static bool Overlaps(SupplierPriceList existing, DateOnly validFrom, DateOnly? validTo) =>
        (existing.ValidTo is null || existing.ValidTo >= validFrom) && (validTo is null || existing.ValidFrom <= validTo);

    private async Task<SupplierPriceList> AddPriceCoreAsync(SupplierCatalog catalog, string currency, decimal minQuantity, decimal unitPrice, DateOnly validFrom, DateOnly? validTo, CancellationToken cancellationToken)
    {
        var code = currency.ToUpperInvariant();
        var quantity = Math.Round(minQuantity, 4, MidpointRounding.AwayFromZero);
        var sameBreak = await prices.ListAsync(p => p.SupplierCatalogId == catalog.Id && p.Currency == code && p.MinQuantity == quantity, cancellationToken).ConfigureAwait(false);
        if (sameBreak.Any(p => Overlaps(p, validFrom, validTo)))
        {
            throw BuyingFieldErrors.Invalid("valid_from", "Another price of this catalogue entry for the same quantity break is valid in the same period.");
        }

        var price = new SupplierPriceList
        {
            SupplierCatalogId = catalog.Id,
            Currency = code,
            MinQuantity = quantity,
            UnitPrice = Math.Round(unitPrice, 4, MidpointRounding.AwayFromZero),
            ValidFrom = validFrom,
            ValidTo = validTo,
        };
        price.AssignTenant(catalog.TenantId);
        await prices.AddAsync(price, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return price;
    }
"""),
    dict(name="SupplierCatalogAssembler", ns="Catalogs", doc="Builds the response of a catalogue entry with its price breaks.",
         usings=["AutoMapper", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierPriceList>", "prices"), ("IMapper", "mapper")],
         body="""
    /// <summary>
    /// Builds the response of a catalogue entry.
    /// </summary>
    /// <param name="catalog">The catalogue entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the price breaks, the earliest validity first.</returns>
    public Task<SupplierCatalogDto> AssembleAsync(SupplierCatalog catalog, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return AssembleCoreAsync(catalog, cancellationToken);
    }

    private async Task<SupplierCatalogDto> AssembleCoreAsync(SupplierCatalog catalog, CancellationToken cancellationToken)
    {
        var rows = await prices.ListAsync(p => p.SupplierCatalogId == catalog.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<SupplierCatalogDto>(catalog) with
        {
            Prices = [.. rows.OrderBy(p => p.ValidFrom).ThenBy(p => p.MinQuantity).Select(mapper.Map<SupplierPriceDto>)],
        };
    }
"""),
    dict(name="SupplierCatalogListing", ns="Catalogs", doc="The columns of the supplier catalogue list that the grid protocol can filter and sort.", static=True,
         usings=["FatturaFacile.Application.Grid", "FatturaFacile.Domain.Buying"],
         body="""
    /// <summary>
    /// Gets the columns of the supplier catalogue list.
    /// </summary>
    public static GridColumnMap<SupplierCatalog> Columns { get; } = new GridColumnMap<SupplierCatalog>()
        .Add("id", e => e.Id)
        .Add("supplier_id", e => e.SupplierId)
        .Add("supplier_part_number", e => e.SupplierPartNumber)
        .Add("internal_sku", e => e.InternalSku)
        .Add("name", e => e.Name)
        .Add("uom", e => e.Uom)
        .Add("lead_time_days", e => e.LeadTimeDays)
        .Add("minimum_order_quantity", e => e.MinimumOrderQuantity)
        .Add("is_active", e => e.IsActive);
"""),
]

SPECS = [
    dict(name="CreateSupplierCatalog", ns="Catalogs", kind="cmd-existing", result="SupplierCatalogDto", hdoc="creates a catalogue entry of a supplier of the tenant, with a part number unique for the supplier",
         usings=["FatturaFacile.Application.Abstractions", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("IRepository<SupplierCatalog>", "catalogs"), ("SupplierCatalogAssembler", "assembler"), ("ITenantProvider", "tenants"), ("IUnitOfWork", "unitOfWork")],
         body="""
var supplierId = request.SupplierId.Value!.Value;
if (!await suppliers.AnyAsync(s => s.Id == supplierId, cancellationToken).ConfigureAwait(false))
{
    throw BuyingFieldErrors.Selected("supplier_id");
}

var partNumber = request.SupplierPartNumber.Value!.Trim();
if (await catalogs.AnyAsync(c => c.SupplierId == supplierId && c.SupplierPartNumber == partNumber, cancellationToken).ConfigureAwait(false))
{
    throw BuyingFieldErrors.Invalid("supplier_part_number", "The supplier part number has already been taken.");
}

var catalog = new SupplierCatalog
{
    SupplierId = supplierId,
    SupplierPartNumber = partNumber,
    InternalSku = request.InternalSku.Value,
    Name = request.Name.Value!.Trim(),
    Description = request.Description.Value,
    Uom = request.Uom.Value ?? "PCE",
    LeadTimeDays = request.LeadTimeDays.Value ?? 7,
    MinimumOrderQuantity = Math.Round(request.MinimumOrderQuantity.Value ?? 1m, 4, MidpointRounding.AwayFromZero),
    IsActive = request.IsActive.Value ?? true,
};
catalog.AssignTenant(tenants.TenantId);
await catalogs.AddAsync(catalog, cancellationToken).ConfigureAwait(false);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return await assembler.AssembleAsync(catalog, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="UpdateSupplierCatalog", ns="Catalogs", kind="cmd-existing", result="SupplierCatalogDto", hdoc="changes the fields that the request sends; the supplier of an entry cannot change",
         usings=["FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("SupplierCatalogAssembler", "assembler"), ("IUnitOfWork", "unitOfWork")],
         body="""
var catalog = await catalogs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierCatalog), request.Id);
if (request.SupplierPartNumber.Value is { } given)
{
    var partNumber = given.Trim();
    if (await catalogs.AnyAsync(c => c.SupplierId == catalog.SupplierId && c.SupplierPartNumber == partNumber && c.Id != catalog.Id, cancellationToken).ConfigureAwait(false))
    {
        throw BuyingFieldErrors.Invalid("supplier_part_number", "The supplier part number has already been taken.");
    }

    catalog.SupplierPartNumber = partNumber;
}

catalog.InternalSku = request.InternalSku.HasValue ? request.InternalSku.Value : catalog.InternalSku;
catalog.Name = request.Name.Value?.Trim() ?? catalog.Name;
catalog.Description = request.Description.HasValue ? request.Description.Value : catalog.Description;
catalog.Uom = request.Uom.Value ?? catalog.Uom;
catalog.LeadTimeDays = request.LeadTimeDays.Value ?? catalog.LeadTimeDays;
catalog.MinimumOrderQuantity = request.MinimumOrderQuantity.Value is { } minimum ? Math.Round(minimum, 4, MidpointRounding.AwayFromZero) : catalog.MinimumOrderQuantity;
catalog.IsActive = request.IsActive.Value ?? catalog.IsActive;
catalogs.Update(catalog);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return await assembler.AssembleAsync(catalog, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="AddSupplierPrice", ns="Catalogs", kind="cmd-existing", result="SupplierPriceDto", hdoc="adds a price break to a catalogue entry",
         usings=["AutoMapper", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("SupplierPriceService", "service"), ("IMapper", "mapper")],
         body="""
var catalog = await catalogs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierCatalog), request.Id);
var price = await service.AddPriceAsync(
    catalog,
    request.Currency.Value ?? "EUR",
    request.MinQuantity.Value ?? 1m,
    request.UnitPrice.Value!.Value,
    request.ValidFrom.Value!.Value,
    request.ValidTo.Value,
    cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierPriceDto>(price);
"""),
    dict(name="ListSupplierCatalogs", ns="Catalogs", kind="query", result="GridResult<SupplierCatalogDto>", doc="Lists the supplier catalogue entries by name (\"GET /api/v1/procurement/catalogs\").",
         params=["GridRequest Grid", "Guid? SupplierId", "string? InternalSku"], req_usings=["FatturaFacile.Application.Grid"],
         hdoc="the entries with the supplier and internal SKU filters",
         usings=["AutoMapper", "AutoMapper.QueryableExtensions", "FatturaFacile.Application.Grid", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("IGridQuery", "gridQuery"), ("IMapper", "mapper")],
         body="""
var query = catalogs.Query();
if (request.SupplierId is { } supplierId)
{
    query = query.Where(c => c.SupplierId == supplierId);
}

if (!string.IsNullOrWhiteSpace(request.InternalSku))
{
    var sku = request.InternalSku.Trim();
    query = query.Where(c => c.InternalSku == sku);
}

return await gridQuery.ExecuteAsync(
    query.OrderBy(c => c.Name).ThenBy(c => c.Id),
    SupplierCatalogListing.Columns,
    request.Grid,
    rows => rows.ProjectTo<SupplierCatalogDto>(mapper.ConfigurationProvider),
    cancellationToken).ConfigureAwait(false);
"""),
    dict(name="GetSupplierCatalog", ns="Catalogs", kind="query", result="SupplierCatalogDto", doc="Shows a supplier catalogue entry with its prices (\"GET /api/v1/procurement/catalogs/{id}\").",
         params=["Guid Id"],
         usings=["FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("SupplierCatalogAssembler", "assembler")],
         body="""
var catalog = await catalogs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierCatalog), request.Id);
return await assembler.AssembleAsync(catalog, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="GetSupplierCatalogPrice", ns="Catalogs", kind="query", result="SupplierPriceDto?", doc="Finds the price of a catalogue entry at a quantity and date (\"GET /api/v1/procurement/catalogs/{id}/price\").",
         params=["Guid Id", "string? Quantity", "string? Date"],
         rules="""
this.OptionalNumberText(q => q.Quantity, "quantity", 0m);
this.OptionalDateText(q => q.Date, "date");
""",
         hdoc="the price break that applies, or nothing",
         usings=["AutoMapper", "FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("SupplierPriceService", "service"), ("ITenantCalendar", "calendar"), ("IMapper", "mapper")],
         body="""
var catalog = await catalogs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierCatalog), request.Id);
var quantity = BuyingQueryRules.ReadNumber(request.Quantity) ?? 1m;
var on = BuyingQueryRules.ReadDate(request.Date) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
var price = await service.PriceForAsync(catalog.Id, quantity, on, currency: null, cancellationToken).ConfigureAwait(false);
return price is null ? null : mapper.Map<SupplierPriceDto>(price);
"""),
    dict(name="ListSupplierOffers", ns="Catalogs", kind="query", result="IReadOnlyList<SupplierOfferDto>", doc="Lists the offers of the suppliers for a SKU (\"GET /api/v1/procurement/offers\").",
         params=["string? Sku", "string? Quantity"],
         rules="""
this.RequiredText(q => q.Sku, "sku", 100);
this.OptionalNumberText(q => q.Quantity, "quantity", 0m);
""", vusings=["FatturaFacile.Application.Sales.BoundedContext"],
         hdoc="the active entries of the SKU with a price at the quantity, cheapest first",
         usings=["FatturaFacile.Application.Sales.Documents"],
         deps=[("SupplierPriceService", "service"), ("ITenantCalendar", "calendar")],
         body="""
var quantity = BuyingQueryRules.ReadNumber(request.Quantity) ?? 1m;
var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
return await service.OffersForSkuAsync(request.Sku!.Trim(), quantity, today, cancellationToken).ConfigureAwait(false);
"""),
]
