// <copyright file="GetHaccpSheetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetHaccpSheetQuery"/>.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="intakes">The intakes.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="kit">The document support.</param>
public sealed class GetHaccpSheetQueryHandler(
    IRepository<ExtractionBatch> batches,
    IRepository<SuperIntake> intakes,
    IRepository<Apiary> apiaries,
    BeekeepingDocumentKit kit)
    : IRequestHandler<GetHaccpSheetQuery, BeekeepingFile>
{
    /// <inheritdoc/>
    public Task<BeekeepingFile> Handle(GetHaccpSheetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BeekeepingFile> HandleCoreAsync(GetHaccpSheetQuery request, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.BatchNotFound();
        var held = await intakes.ListAsync(i => i.ExtractionBatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        var standIds = held.Select(i => i.ApiaryId).Distinct().ToList();
        var stands = await apiaries.ListAsync(a => standIds.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var codes = stands.ToDictionary(a => a.Id, a => a.Code);
        var rows = held
            .OrderBy(i => i.HarvestedOn)
            .Select(IReadOnlyList<string> (i) =>
            [
                codes.GetValueOrDefault(i.ApiaryId, string.Empty),
                BeekeepingDocumentKit.Date(i.HarvestedOn),
                i.NetWeightKg.ToString("0.00", CultureInfo.InvariantCulture),
            ])
            .ToList();
        var labels = await kit.TextsAsync(cancellationToken, "haccp_title", "lot", "apiary", "date").ConfigureAwait(false);
        return await kit
            .TableAsync(labels[0] + " - " + labels[1] + " " + batch.LotCode, [labels[2], labels[3], "kg"], rows, [], "haccp-" + batch.LotCode + ".pdf", cancellationToken)
            .ConfigureAwait(false);
    }
}
