// <copyright file="RecordVarroaCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="RecordVarroaCountCommand"/>.
/// </summary>
/// <param name="counts">The counts.</param>
/// <param name="hives">The hives.</param>
/// <param name="treatments">The treatments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordVarroaCountCommandHandler(
    IRepository<VarroaCount> counts,
    IRepository<Hive> hives,
    IRepository<VarroaTreatment> treatments,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordVarroaCountCommand, VarroaCountCreatedDto>
{
    /// <inheritdoc/>
    public Task<VarroaCountCreatedDto> Handle(RecordVarroaCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VarroaCountCreatedDto> HandleCoreAsync(RecordVarroaCountCommand request, CancellationToken cancellationToken)
    {
        var hiveId = request.HiveId!.Value;
        if (!await hives.AnyAsync(h => h.Id == hiveId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("hive_id", "The selected hive id is invalid.");
        }

        if (request.TreatmentId is { } treatmentId
            && !await treatments.AnyAsync(t => t.Id == treatmentId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("treatment_id", "The selected treatment id is invalid.");
        }

        var count = new VarroaCount
        {
            HiveId = hiveId,
            TreatmentId = request.TreatmentId,
            CountedOn = request.CountedOn!.Value,
            CountType = request.CountType!,
            MitesPerDay = Math.Round(request.MitesPerDay!.Value, 2, MidpointRounding.AwayFromZero),
        };
        await counts.AddAsync(count, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new VarroaCountCreatedDto(count.Id, count.MitesPerDay);
    }
}
