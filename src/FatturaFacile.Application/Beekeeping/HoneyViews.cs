// <copyright file="HoneyViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Builds the views of the honey room.
/// </summary>
public static class HoneyViews
{
    /// <summary>Builds the view of an intake.</summary>
    /// <param name="intake">The intake.</param>
    /// <returns>The view.</returns>
    public static SuperIntakeDto ToIntakeView(SuperIntake intake)
    {
        ArgumentNullException.ThrowIfNull(intake);
        return new SuperIntakeDto(
            intake.Id,
            intake.ApiaryId,
            intake.ExtractionBatchId,
            intake.HarvestedOn,
            intake.BotanicalOrigin,
            intake.SupersCount,
            intake.GrossWeightKg,
            intake.NetWeightKg,
            intake.Notes);
    }

    /// <summary>Builds the view of a jarring run.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The view.</returns>
    public static JarringRunDto ToRunView(JarringRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new JarringRunDto(
            run.Id,
            run.ExtractionBatchId,
            run.JarLotCode,
            run.JarredOn,
            run.JarFormatG,
            run.JarsCount,
            run.NetKg,
            run.BestBefore,
            run.OriginCountry,
            run.WarehouseId,
            BeekeepingJson.ReadStrings(run.StockMovementsJson));
    }

    /// <summary>Builds the view of a batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="runs">The jarring runs of the batch.</param>
    /// <param name="intakes">The intakes of the batch, or <see langword="null"/> to omit them.</param>
    /// <returns>The view.</returns>
    public static ExtractionBatchDto ToBatchView(ExtractionBatch batch, IReadOnlyList<JarringRun> runs, IReadOnlyList<SuperIntake>? intakes)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(runs);
        var quality = new HoneyQuality(batch.MoisturePct, batch.HmfMgKg);
        decimal? yield = batch.HivesHarvested > 0
            ? Math.Round(batch.ExtractedKg / batch.HivesHarvested, 2, MidpointRounding.AwayFromZero)
            : null;

        return new ExtractionBatchDto(
            batch.Id,
            batch.LotCode,
            batch.ExtractedOn,
            batch.BotanicalOrigin,
            batch.ExtractedKg,
            batch.HivesHarvested,
            yield,
            batch.TankCode,
            batch.DecantedOn,
            batch.MoisturePct,
            batch.HmfMgKg,
            quality.MoistureStatus,
            quality.HmfStatus,
            quality.GetWarnings(),
            quality.IsMarketable,
            batch.OrganolepticNotes,
            batch.ProcessNotes,
            runs.Sum(r => r.NetKg))
        {
            Intakes = intakes is null ? null : [.. intakes.OrderBy(i => i.HarvestedOn).ThenBy(i => i.Id).Select(ToIntakeView)],
            JarringRuns = [.. runs.OrderBy(r => r.JarredOn).ThenBy(r => r.Id).Select(ToRunView)],
        };
    }
}
