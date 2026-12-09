// <copyright file="RecordPpeInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Handles <see cref="RecordPpeInspectionCommand"/>.
/// </summary>
/// <param name="lookup">Finds the item.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordPpeInspectionCommandHandler(PpeLookup lookup, IRepository<PpeInspectionLog> inspections, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordPpeInspectionCommand, PpeInspectionDto>
{
    /// <inheritdoc/>
    public Task<PpeInspectionDto> Handle(RecordPpeInspectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PpeInspectionDto> HandleCoreAsync(RecordPpeInspectionCommand command, CancellationToken cancellationToken)
    {
        var asset = await lookup.RequireAsync(command.PpeId, cancellationToken).ConfigureAwait(false);
        var type = command.InspectionType!;
        var outcome = command.Outcome!;
        var on = command.InspectedOn!.Value;
        asset.ApplyInspection(type, outcome, on, command.NextDueDate);

        var annualPass = string.Equals(type, InspectionTypes.AnnualEn365, StringComparison.Ordinal)
            && string.Equals(outcome, InspectionOutcomes.Pass, StringComparison.Ordinal);
        var log = new PpeInspectionLog(asset.Id, type, outcome, on)
        {
            InspectorName = command.InspectorName,
            InspectorLicenseNumber = command.InspectorLicenseNumber,
            Signature = command.Signature,
            Notes = command.Notes,
            Checklist = [.. (command.Checklist ?? []).Select(item => new InspectionChecklistItem(item.Key!, item.Ok!.Value))],
            NextDueDate = annualPass ? asset.NextInspectionDueDate : command.NextDueDate,
        };

        await inspections.AddAsync(log, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PpeInspectionDto.From(log);
    }
}
