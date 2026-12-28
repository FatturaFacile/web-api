// <copyright file="CreateExtractionBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="CreateExtractionBatchCommand"/>.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="intakes">The intakes.</param>
/// <param name="hives">The hives.</param>
/// <param name="guard">The withdrawal guard.</param>
/// <param name="reader">The batch views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateExtractionBatchCommandHandler(
    IRepository<ExtractionBatch> batches,
    IRepository<SuperIntake> intakes,
    IRepository<Hive> hives,
    WithdrawalGuard guard,
    ExtractionBatchReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateExtractionBatchCommand, ExtractionBatchDto>
{
    /// <inheritdoc/>
    public Task<ExtractionBatchDto> Handle(CreateExtractionBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExtractionBatchDto> HandleCoreAsync(CreateExtractionBatchCommand request, CancellationToken cancellationToken)
    {
        var ids = request.IntakeIds!.OfType<Guid>().Distinct().ToList();
        var selected = await intakes.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        if (selected.Count != ids.Count)
        {
            throw RequestValidationException.ForField("intake_ids", "The selected intake ids are invalid.");
        }

        if (selected.Any(i => i.ExtractionBatchId is not null))
        {
            throw BeekeepingErrors.IntakeAlreadyExtracted();
        }

        var origins = selected.Select(i => i.BotanicalOrigin).Distinct(StringComparer.Ordinal).ToList();
        if (origins.Count > 1 && request.BotanicalOrigin is null)
        {
            throw BeekeepingErrors.IntakeOriginMixed();
        }

        var extractedOn = request.ExtractedOn!.Value;
        var apiaryIds = selected.Select(i => i.ApiaryId).Distinct().ToList();
        foreach (var apiaryId in apiaryIds)
        {
            await guard.EnsureCanHarvestAsync(apiaryId, extractedOn, cancellationToken).ConfigureAwait(false);
        }

        var origin = request.BotanicalOrigin ?? origins[0];
        var harvested = request.HivesHarvested ?? await hives.CountAsync(
            h => apiaryIds.Contains(h.ApiaryId) && (h.Status == "active" || h.Status == "orphaned" || h.Status == "queenless_cell"),
            cancellationToken).ConfigureAwait(false);
        var batch = new ExtractionBatch
        {
            LotCode = await NextLotCodeAsync(extractedOn, origin, cancellationToken).ConfigureAwait(false),
            ExtractedOn = extractedOn,
            BotanicalOrigin = origin,
            ExtractedKg = request.ExtractedKg ?? selected.Sum(i => i.NetWeightKg),
            HivesHarvested = harvested,
            TankCode = request.TankCode,
            ProcessNotes = request.ProcessNotes,
        };
        await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
        foreach (var intake in selected)
        {
            intake.ExtractionBatchId = batch.Id;
            intakes.Update(intake);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(batch, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> NextLotCodeAsync(DateOnly date, string origin, CancellationToken cancellationToken)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"HNY-{date.Year}-{origin[..3].ToUpperInvariant()}-");
        var issued = await batches.CountAsync(b => b.LotCode.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
        return prefix + (issued + 1).ToString("D3", CultureInfo.InvariantCulture);
    }
}
