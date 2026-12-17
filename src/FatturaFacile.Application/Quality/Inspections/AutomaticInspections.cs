// <copyright file="AutomaticInspections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Opens the inspections a business event asks for: nothing happens for a product without an active plan.</summary>
/// <param name="opener">The inspection opener.</param>
public sealed class AutomaticInspections(InspectionOpener opener)
{
    /// <summary>Opens the inspections of what a source moved; lines of one product and lot are added up.</summary>
    /// <param name="stage">The trigger stage.</param>
    /// <param name="source">The source document.</param>
    /// <param name="goods">The goods of the source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspections.</returns>
    public Task<IReadOnlyList<QualityInspection>> OpenAsync(string stage, InspectionSource source, IEnumerable<InspectedGoods> goods, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(goods);
        return OpenCoreAsync(stage, source, goods, cancellationToken);
    }

    private async Task<IReadOnlyList<QualityInspection>> OpenCoreAsync(string stage, InspectionSource source, IEnumerable<InspectedGoods> goods, CancellationToken cancellationToken)
    {
        var work = new List<(QualityControlPlan, TriggerInspectionCommand)>();
        foreach (var group in goods.Where(x => x.Quantity > 0m).GroupBy(x => (x.ProductId, x.LotCode)))
        {
            foreach (var plan in await opener.ApplicableAsync(stage, group.Key.ProductId, cancellationToken).ConfigureAwait(false))
            {
                work.Add((plan, new TriggerInspectionCommand
                {
                    TriggerStage = new Optional<string?>(stage),
                    ProductId = new Optional<Guid?>(group.Key.ProductId),
                    Quantity = new Optional<decimal?>(group.Sum(x => x.Quantity)),
                    SourceType = new Optional<string?>(source.Type),
                    SourceId = new Optional<Guid?>(source.Id),
                    SourceReference = new Optional<string?>(source.Reference),
                    LotCode = new Optional<string?>(group.Key.LotCode),
                    SupplierId = new Optional<Guid?>(source.SupplierId),
                }));
            }
        }

        return await opener.OpenAsync(work, cancellationToken).ConfigureAwait(false);
    }
}
