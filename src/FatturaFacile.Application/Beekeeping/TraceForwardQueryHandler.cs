// <copyright file="TraceForwardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="TraceForwardQuery"/>.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="intakes">The intakes.</param>
/// <param name="batches">The batches.</param>
/// <param name="reader">The trace nodes.</param>
public sealed class TraceForwardQueryHandler(
    IRepository<Apiary> apiaries,
    IRepository<SuperIntake> intakes,
    IRepository<ExtractionBatch> batches,
    TraceabilityReader reader)
    : IRequestHandler<TraceForwardQuery, TraceabilityDto>
{
    private const string Direction = "forward";

    /// <inheritdoc/>
    public Task<TraceabilityDto> Handle(TraceForwardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TraceabilityDto> HandleCoreAsync(TraceForwardQuery request, CancellationToken cancellationToken)
    {
        var type = string.IsNullOrEmpty(request.Type) ? "apiary" : request.Type;
        if (type is not ("apiary" or "batch" or "intake") || string.IsNullOrWhiteSpace(request.Id))
        {
            throw BeekeepingErrors.TraceReferenceRequired();
        }

        // A malformed identifier matches nothing and is reported as not found.
        _ = Guid.TryParse(request.Id, out var id);

        return type switch
        {
            "apiary" => await ApiaryAsync(id, cancellationToken).ConfigureAwait(false),
            "intake" => await IntakeAsync(id, cancellationToken).ConfigureAwait(false),
            _ => new TraceabilityDto(Direction)
            {
                Batches = [await reader.BatchAsync(await BatchAsync(id, cancellationToken).ConfigureAwait(false), withTreatments: false, cancellationToken).ConfigureAwait(false)],
            },
        };
    }

    private async Task<ExtractionBatch> BatchAsync(Guid id, CancellationToken cancellationToken) =>
        await batches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.BatchNotFound();

    private async Task<TraceabilityDto> ApiaryAsync(Guid id, CancellationToken cancellationToken)
    {
        var apiary = await apiaries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.ApiaryNotFound();
        var held = await intakes.ListAsync(i => i.ApiaryId == id && i.ExtractionBatchId != null, cancellationToken).ConfigureAwait(false);
        var batchIds = held.Select(i => i.ExtractionBatchId!.Value).Distinct().ToList();
        var reached = await batches.ListAsync(b => batchIds.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var nodes = new List<TraceBatchDto>(reached.Count);
        foreach (var batch in reached.OrderBy(b => b.ExtractedOn).ThenBy(b => b.LotCode, StringComparer.Ordinal))
        {
            nodes.Add(await reader.BatchAsync(batch, withTreatments: false, cancellationToken).ConfigureAwait(false));
        }

        return new TraceabilityDto(Direction)
        {
            Apiary = new TraceApiaryDto(apiary.Id, apiary.Code, apiary.Name, RegistryCode: null),
            Batches = nodes,
        };
    }

    private async Task<TraceabilityDto> IntakeAsync(Guid id, CancellationToken cancellationToken)
    {
        var intake = await intakes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.IntakeNotFound();
        IReadOnlyList<TraceBatchDto> reached = intake.ExtractionBatchId is { } batchId
            ? [await reader.BatchAsync(await BatchAsync(batchId, cancellationToken).ConfigureAwait(false), withTreatments: false, cancellationToken).ConfigureAwait(false)]
            : [];

        return new TraceabilityDto(Direction)
        {
            Intake = await reader.IntakeAsync(intake, withTreatments: false, cancellationToken).ConfigureAwait(false),
            Batches = reached,
        };
    }
}
