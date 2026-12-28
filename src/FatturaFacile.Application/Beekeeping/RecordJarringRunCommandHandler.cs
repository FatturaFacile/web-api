// <copyright file="RecordJarringRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="RecordJarringRunCommand"/>.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="runs">The jarring runs.</param>
/// <param name="intakes">The intakes.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="products">The products.</param>
/// <param name="stock">The packaging stock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one jarring run, injected.")]
public sealed class RecordJarringRunCommandHandler(
    IRepository<ExtractionBatch> batches,
    IRepository<JarringRun> runs,
    IRepository<SuperIntake> intakes,
    IRepository<Apiary> apiaries,
    IRepository<Warehouse> warehouses,
    IRepository<CatalogProduct> products,
    PackagingStockIssuer stock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordJarringRunCommand, JarringRunDto>
{
    /// <inheritdoc/>
    public Task<JarringRunDto> Handle(RecordJarringRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JarringRunDto> HandleCoreAsync(RecordJarringRunCommand request, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(request.BatchId, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.BatchNotFound();
        await EnsureReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        if (!new HoneyQuality(batch.MoisturePct, batch.HmfMgKg).IsMarketable)
        {
            throw BeekeepingErrors.BatchNotMarketable();
        }

        var format = request.JarFormatG!.Value;
        var jars = request.JarsCount!.Value;
        var netKg = Math.Round(format * (decimal)jars / 1000m, 2, MidpointRounding.AwayFromZero);
        var batchId = batch.Id;
        var previous = await runs.ListAsync(r => r.ExtractionBatchId == batchId, cancellationToken).ConfigureAwait(false);
        var remaining = batch.ExtractedKg - previous.Sum(r => r.NetKg);
        if (netKg > remaining)
        {
            throw BeekeepingErrors.BatchExhausted(Math.Max(0m, remaining));
        }

        var jarredOn = request.JarredOn!.Value;
        var run = new JarringRun
        {
            ExtractionBatchId = batchId,
            JarLotCode = string.Create(CultureInfo.InvariantCulture, $"{batch.LotCode}-{format}-{previous.Count + 1:D2}"),
            JarredOn = jarredOn,
            JarFormatG = format,
            JarsCount = jars,
            NetKg = netKg,
            BestBefore = jarredOn.AddMonths(BeekeepingParameters.BestBeforeMonths),
            OriginCountry = request.OriginCountry ?? await ApiaryCountryAsync(batchId, cancellationToken).ConfigureAwait(false),
            WarehouseId = request.WarehouseId,
            JarProductId = request.JarProductId,
            CapProductId = request.CapProductId,
            LabelProductId = request.LabelProductId,
        };

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var movements = await stock.ConsumeAsync(run, cancellationToken).ConfigureAwait(false);
            run.StockMovementsJson = BeekeepingJson.WriteStrings(movements);
            runs.Update(run);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return HoneyViews.ToRunView(run);
    }

    private async Task EnsureReferencesAsync(RecordJarringRunCommand request, CancellationToken cancellationToken)
    {
        if (request.WarehouseId is { } warehouseId && !await warehouses.AnyAsync(w => w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("warehouse_id", "The selected warehouse id is invalid.");
        }

        (string Field, Guid? Id)[] packaging =
        [
            ("jar_product_id", request.JarProductId),
            ("cap_product_id", request.CapProductId),
            ("label_product_id", request.LabelProductId),
        ];
        foreach (var (field, id) in packaging)
        {
            if (id is { } productId && !await products.AnyAsync(p => p.Id == productId, cancellationToken).ConfigureAwait(false))
            {
                throw RequestValidationException.ForField(field, "The selected product is invalid.");
            }
        }
    }

    private async Task<string> ApiaryCountryAsync(Guid batchId, CancellationToken cancellationToken)
    {
        var held = await intakes.ListAsync(i => i.ExtractionBatchId == batchId, cancellationToken).ConfigureAwait(false);
        var ids = held.Select(i => i.ApiaryId).Distinct().ToList();
        var origin = await apiaries.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        return origin.OrderBy(a => a.Code, StringComparer.Ordinal).Select(a => a.Country).FirstOrDefault() ?? "IT";
    }
}
