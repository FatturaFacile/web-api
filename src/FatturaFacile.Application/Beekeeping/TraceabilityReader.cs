// <copyright file="TraceabilityReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Builds the nodes of the HACCP traceability.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="intakes">The intakes.</param>
/// <param name="runs">The jarring runs.</param>
/// <param name="treatments">The varroa treatments.</param>
public sealed class TraceabilityReader(
    IRepository<Apiary> apiaries,
    IRepository<SuperIntake> intakes,
    IRepository<JarringRun> runs,
    IRepository<VarroaTreatment> treatments)
{
    private const int LastTreatmentCount = 3;

    /// <summary>Builds the node of a jar lot.</summary>
    /// <param name="run">The jarring run.</param>
    /// <returns>The node.</returns>
    public static TraceJarLotDto JarLot(JarringRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new TraceJarLotDto(run.Id, run.JarLotCode, run.JarredOn, run.JarFormatG, run.JarsCount, run.BestBefore, run.OriginCountry);
    }

    /// <summary>Builds the node of a batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="withTreatments">Whether to add the last treatments to each intake.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The node.</returns>
    public Task<TraceBatchDto> BatchAsync(ExtractionBatch batch, bool withTreatments, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return BatchCoreAsync(batch, withTreatments, cancellationToken);
    }

    /// <summary>Builds the node of an intake.</summary>
    /// <param name="intake">The intake.</param>
    /// <param name="withTreatments">Whether to add the last treatments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The node.</returns>
    public Task<TraceIntakeDto> IntakeAsync(SuperIntake intake, bool withTreatments, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(intake);
        return IntakeCoreAsync(intake, withTreatments, cancellationToken);
    }

    private async Task<TraceBatchDto> BatchCoreAsync(ExtractionBatch batch, bool withTreatments, CancellationToken cancellationToken)
    {
        var batchId = batch.Id;
        var held = await intakes.ListAsync(i => i.ExtractionBatchId == batchId, cancellationToken).ConfigureAwait(false);
        var jarred = await runs.ListAsync(r => r.ExtractionBatchId == batchId, cancellationToken).ConfigureAwait(false);
        var nodes = new List<TraceIntakeDto>(held.Count);
        foreach (var intake in held.OrderBy(i => i.HarvestedOn).ThenBy(i => i.Id))
        {
            nodes.Add(await IntakeCoreAsync(intake, withTreatments, cancellationToken).ConfigureAwait(false));
        }

        return new TraceBatchDto(
            batch.Id,
            batch.LotCode,
            batch.ExtractedOn,
            batch.BotanicalOrigin,
            batch.ExtractedKg,
            batch.TankCode,
            batch.MoisturePct,
            batch.HmfMgKg,
            new HoneyQuality(batch.MoisturePct, batch.HmfMgKg).GetWarnings(),
            nodes,
            [.. jarred.OrderBy(r => r.JarredOn).ThenBy(r => r.Id).Select(JarLot)]);
    }

    private async Task<TraceIntakeDto> IntakeCoreAsync(SuperIntake intake, bool withTreatments, CancellationToken cancellationToken)
    {
        var apiary = await apiaries.GetByIdAsync(intake.ApiaryId, cancellationToken).ConfigureAwait(false);
        return new TraceIntakeDto(
            intake.Id,
            intake.HarvestedOn,
            intake.BotanicalOrigin,
            intake.SupersCount,
            intake.NetWeightKg,
            apiary is null ? null : new TraceApiaryDto(apiary.Id, apiary.Code, apiary.Name, apiary.RegistryCode),
            withTreatments ? await LastTreatmentsAsync(intake, cancellationToken).ConfigureAwait(false) : null);
    }

    private async Task<IReadOnlyList<TraceTreatmentDto>> LastTreatmentsAsync(SuperIntake intake, CancellationToken cancellationToken)
    {
        var apiaryId = intake.ApiaryId;
        var harvestedOn = intake.HarvestedOn;
        var earlier = await treatments.ListAsync(t => t.ApiaryId == apiaryId && t.TreatmentDate <= harvestedOn, cancellationToken).ConfigureAwait(false);
        return
        [
            .. earlier.OrderByDescending(t => t.TreatmentDate)
                .Take(LastTreatmentCount)
                .Select(t => new TraceTreatmentDto(t.Id, t.Product, t.TreatmentDate, t.WithdrawalEndDate, t.DrugBatch, harvestedOn >= t.WithdrawalEndDate)),
        ];
    }
}
