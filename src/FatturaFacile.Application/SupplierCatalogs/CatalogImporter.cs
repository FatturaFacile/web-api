// <copyright file="CatalogImporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads a file, updates the articles and reports the price changes. The work runs within the request.</summary>
/// <param name="data">The tables.</param>
/// <param name="products">The products of the company.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CatalogImporter(
    CatalogImportRepositories data,
    IRepository<CatalogProduct> products,
    CatalogSuppliers suppliers,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>The default diff threshold value.</summary>
    public const decimal DefaultDiffThreshold = 5m;

    private const int MaxLoggedErrors = 100;

    /// <summary>Runs the import items async operation.</summary>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the import items async operation.</returns>
    public Task<CatalogImportDto> ImportItemsAsync(CatalogImportInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ImportItemsCoreAsync(input, cancellationToken);
    }

    /// <summary>Runs the import discounts async operation.</summary>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the import discounts async operation.</returns>
    public Task<CatalogImportDto> ImportDiscountsAsync(CatalogImportInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ImportDiscountsCoreAsync(input, cancellationToken);
    }

    /// <summary>Recomputes the net prices of a supplier after its discount rules changed.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the prices are stored.</returns>
    public async Task RepriceAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var resolver = new DiscountResolver(await data.Matrices.ListAsync(m => m.SupplierId == supplierId && m.IsActive, cancellationToken).ConfigureAwait(false));
        var today = DateOnly.FromDateTime(clock.UtcNow);
        foreach (var item in await data.Items.ListAsync(i => i.SupplierId == supplierId, cancellationToken).ConfigureAwait(false))
        {
            Price(item, resolver, today);
            data.Items.Update(item);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static void Price(ExternalCatalogItem item, DiscountResolver resolver, DateOnly today)
    {
        var terms = resolver.Resolve(item.DiscountFamilyCode, item.ManufacturerName, item.MerchandiseGroupCode, today);
        var applied = item.IsNetPrice ? null : terms;
        item.Discount1 = applied?.Discount1 ?? 0m;
        item.Discount2 = applied?.Discount2 ?? 0m;
        item.Discount3 = applied?.Discount3 ?? 0m;
        item.NetPrice = CatalogMath.Net(item.ListPrice, item.PriceUnitMultiplier, item.IsNetPrice, terms);
    }

    private static CatalogPriceDiffItem Change(ExternalCatalogItem item, decimal oldList, decimal oldNet, decimal threshold)
    {
        var delta = CatalogMath.DeltaPercent(oldNet, item.NetPrice);
        return new CatalogPriceDiffItem
        {
            ExternalItemId = item.Id,
            SupplierId = item.SupplierId,
            SupplierSku = item.SupplierSku,
            ManufacturerCode = item.ManufacturerCode,
            EanGtin = item.EanGtin,
            Description = item.ShortDescription,
            Currency = item.Currency,
            OldListPrice = oldList,
            NewListPrice = item.ListPrice,
            OldNetPrice = oldNet,
            NewNetPrice = item.NetPrice,
            DeltaPercent = delta,
            ExceedsThreshold = Math.Abs(delta) > threshold,
            IsPromotedProduct = item.PromotedProductId is not null,
            PromotedProductId = item.PromotedProductId,
        };
    }

    private void Apply(ExternalCatalogItem item, CatalogRecord record, ExternalCatalogImport run, DiscountResolver resolver, DateOnly today)
    {
        item.ImportId = run.Id;
        item.ManufacturerCode = record.ManufacturerCode ?? item.ManufacturerCode;
        item.ManufacturerKey = Gtin.ManufacturerKey(item.ManufacturerCode);
        item.ManufacturerName = record.ManufacturerName ?? item.ManufacturerName;
        item.EanGtin = Gtin.Normalize(record.Ean) ?? item.EanGtin;
        item.ShortDescription = record.Description ?? item.ShortDescription;
        item.LongDescription = record.LongDescription ?? item.LongDescription;
        item.UnitOfMeasure = record.Unit ?? item.UnitOfMeasure;
        item.Moq = record.Moq is > 0m ? record.Moq.Value : item.Moq;
        item.OrderMultiple = record.OrderMultiple is > 0m ? record.OrderMultiple.Value : item.OrderMultiple;
        item.PriceUnitMultiplier = record.Multiplier;
        item.ListPrice = CatalogMath.Round(record.ListPrice);
        item.IsNetPrice = record.IsNetPrice;
        item.Currency = run.Currency;
        item.DiscountFamilyCode = record.DiscountFamily ?? item.DiscountFamilyCode;
        item.MerchandiseGroupCode = record.MerchandiseGroup ?? item.MerchandiseGroupCode;
        item.EtimClassCode = record.EtimClass ?? item.EtimClassCode;
        item.EtimVersion = record.EtimVersion ?? item.EtimVersion;
        item.LeadTimeDays = record.LeadTimeDays ?? item.LeadTimeDays;
        item.AvailabilityStatus = record.Availability ?? item.AvailabilityStatus;
        item.VatRate = record.VatRate ?? item.VatRate;
        item.LastImportedAt = clock.UtcNow;
        Price(item, resolver, today);
    }

    private async Task<ExternalCatalogImport> StartAsync(CatalogImportInput input, Guid supplierId, string supplierCurrency, string text, CancellationToken cancellationToken)
    {
        var format = input.Format ?? CatalogVocabulary.FormatAuto;
        var run = new ExternalCatalogImport
        {
            SupplierId = supplierId,
            Format = format,
            DetectedFormat = string.Equals(format, CatalogVocabulary.FormatAuto, StringComparison.Ordinal) ? CatalogFormatDetector.Detect(text) : format,
            Status = CatalogVocabulary.ImportParsing,
            FileName = CatalogTextReader.Text(Path.GetFileName(input.FileName), 255) ?? "upload",
            FileSize = input.Content.Length,
            Charset = input.Options.Charset,
            Currency = (input.Currency ?? supplierCurrency).ToUpperInvariant(),
            DiffThreshold = input.DiffThreshold ?? DefaultDiffThreshold,
            StartedAt = clock.UtcNow,
        };
        await data.Imports.AddAsync(run, cancellationToken).ConfigureAwait(false);
        return run;
    }

    private async Task<CatalogImportDto> FinishAsync(ExternalCatalogImport run, List<CatalogRowError> errors, int processed, string supplierName, CancellationToken cancellationToken)
    {
        run.ErrorRows = errors.Count;
        run.ErrorLog = errors.Count == 0 ? null : JsonSerializer.Serialize(errors.Take(MaxLoggedErrors));
        run.ProcessedRows = processed;
        run.TotalRows = processed + errors.Count + run.SkippedRows;
        run.Status = processed == 0 ? CatalogVocabulary.ImportFailed : CatalogVocabulary.ImportCompleted;
        run.ErrorSummary = processed == 0 ? "supplier_catalog.errors.nothing_imported" : null;
        run.FinishedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CatalogImportViews.Map(run, supplierName);
    }

    private async Task<Guid> ReportAsync(ExternalCatalogImport run, List<CatalogPriceDiffItem> changes, int compared, CancellationToken cancellationToken)
    {
        var report = new CatalogPriceDiffReport
        {
            ImportId = run.Id,
            SupplierId = run.SupplierId,
            ThresholdPercent = run.DiffThreshold,
            ItemsCompared = compared,
            ItemsChanged = changes.Count,
            ItemsAboveThreshold = changes.Count(c => c.ExceedsThreshold),
            ItemsNew = run.InsertedRows,
            PromotedImpacted = changes.Count(c => c.IsPromotedProduct),
            GeneratedAt = clock.UtcNow,
        };
        await data.Reports.AddAsync(report, cancellationToken).ConfigureAwait(false);
        var ids = changes.Where(c => c.PromotedProductId is not null).Select(c => c.PromotedProductId!.Value).Distinct().ToList();
        var known = (await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var drafts = (await data.Quotes.ListAsync(q => q.Status == QuoteStatus.Draft, cancellationToken).ConfigureAwait(false)).Select(q => q.Id).ToHashSet();
        var lines = await data.QuoteItems.ListAsync(l => l.ProductId != null && ids.Contains(l.ProductId.Value), cancellationToken).ConfigureAwait(false);
        var made = (await data.ManufacturingItems.ListAsync(m => m.ProductId != null && ids.Contains(m.ProductId.Value), cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.Id, m => m.ProductId!.Value);
        var componentIds = made.Keys.ToList();
        var boms = await data.BomLines.ListAsync(l => componentIds.Contains(l.ComponentItemId), cancellationToken).ConfigureAwait(false);
        foreach (var change in changes)
        {
            change.ReportId = report.Id;
            if (change.PromotedProductId is { } productId)
            {
                var product = known.GetValueOrDefault(productId);
                change.ProductCostPrice = product?.CostPrice;
                change.ProductSalePrice = product?.SalePrice;
                change.ImpactedQuotesCount = lines.Where(l => l.ProductId == productId && drafts.Contains(l.QuoteId)).Select(l => l.QuoteId).Distinct().Count();
                change.ImpactedBomsCount = boms.Where(l => made[l.ComponentItemId] == productId).Select(l => l.BomId).Distinct().Count();
            }

            await data.Diffs.AddAsync(change, cancellationToken).ConfigureAwait(false);
        }

        return report.Id;
    }

    private async Task<CatalogImportDto> ImportItemsCoreAsync(CatalogImportInput input, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.RequireAsync(input.SupplierId, cancellationToken).ConfigureAwait(false);
        var text = CatalogTextReader.Decode(input.Content.ToArray(), input.Options.Charset);
        var run = await StartAsync(input, supplier.Id, supplier.Currency, text, cancellationToken).ConfigureAwait(false);
        var errors = new List<CatalogRowError>();
        var records = CatalogFileParser.Parse(run.DetectedFormat!, text, input.Options, errors);
        var unique = new Dictionary<string, CatalogRecord>(StringComparer.Ordinal);
        foreach (var record in records)
        {
            unique[record.Sku] = record;
        }

        run.SkippedRows = records.Count - unique.Count;
        var existing = (await data.Items.ListAsync(i => i.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false))
            .GroupBy(i => i.SupplierSku, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var resolver = new DiscountResolver(await data.Matrices.ListAsync(m => m.SupplierId == supplier.Id && m.IsActive, cancellationToken).ConfigureAwait(false));
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var changes = new List<CatalogPriceDiffItem>();
        var compared = 0;
        foreach (var record in unique.Values)
        {
            var known = existing.TryGetValue(record.Sku, out var item);
            item ??= new ExternalCatalogItem { SupplierId = supplier.Id, SupplierSku = record.Sku };
            var oldList = item.ListPrice;
            var oldNet = item.NetPrice;
            Apply(item, record, run, resolver, today);
            if (known)
            {
                compared++;
                run.UpdatedRows++;
                data.Items.Update(item);
                if (oldNet != item.NetPrice || oldList != item.ListPrice)
                {
                    changes.Add(Change(item, oldList, oldNet, run.DiffThreshold));
                }
            }
            else
            {
                run.InsertedRows++;
                await data.Items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            }
        }

        if (compared > 0)
        {
            run.DiffReportId = await ReportAsync(run, changes, compared, cancellationToken).ConfigureAwait(false);
        }

        return await FinishAsync(run, errors, unique.Count, supplier.CompanyName, cancellationToken).ConfigureAwait(false);
    }

    private async Task<CatalogImportDto> ImportDiscountsCoreAsync(CatalogImportInput input, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.RequireAsync(input.SupplierId, cancellationToken).ConfigureAwait(false);
        var text = CatalogTextReader.Decode(input.Content.ToArray(), input.Options.Charset);
        var run = await StartAsync(input with { Format = CatalogVocabulary.FormatMetelDiscount }, supplier.Id, supplier.Currency, text, cancellationToken).ConfigureAwait(false);
        var errors = new List<CatalogRowError>();
        var records = CatalogFileParser.ParseDiscounts(text, input.Options, errors);
        var rules = (await data.Matrices.ListAsync(m => m.SupplierId == supplier.Id && m.RuleType == CatalogVocabulary.RuleFamily, cancellationToken).ConfigureAwait(false)).ToList();
        foreach (var record in records)
        {
            var rule = rules.Find(r => string.Equals(r.Code, record.Code, StringComparison.OrdinalIgnoreCase) && r.ValidFrom == record.ValidFrom);
            var known = rule is not null;
            rule ??= new SupplierDiscountMatrix { SupplierId = supplier.Id, RuleType = CatalogVocabulary.RuleFamily, Code = record.Code, ValidFrom = record.ValidFrom };
            rule.Description = record.Description;
            rule.Discount1 = record.Discount1;
            rule.Discount2 = record.Discount2;
            rule.Discount3 = record.Discount3;
            rule.Source = CatalogVocabulary.FormatMetelDiscount;
            rule.IsActive = true;
            if (known)
            {
                run.UpdatedRows++;
                data.Matrices.Update(rule);
            }
            else
            {
                run.InsertedRows++;
                rules.Add(rule);
                await data.Matrices.AddAsync(rule, cancellationToken).ConfigureAwait(false);
            }
        }

        var dto = await FinishAsync(run, errors, records.Count, supplier.CompanyName, cancellationToken).ConfigureAwait(false);
        await RepriceAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        return dto;
    }
}
