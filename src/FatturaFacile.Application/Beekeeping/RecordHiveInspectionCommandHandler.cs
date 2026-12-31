// <copyright file="RecordHiveInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="RecordHiveInspectionCommand"/>.
/// </summary>
/// <param name="hives">The hives.</param>
/// <param name="recorder">The inspection recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordHiveInspectionCommandHandler(
    IRepository<Hive> hives,
    InspectionRecorder recorder,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordHiveInspectionCommand, HiveInspectionDto>
{
    /// <inheritdoc/>
    public Task<HiveInspectionDto> Handle(RecordHiveInspectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HiveInspectionDto> HandleCoreAsync(RecordHiveInspectionCommand request, CancellationToken cancellationToken)
    {
        var hive = await hives.GetByIdAsync(request.HiveId, cancellationToken).ConfigureAwait(false)
            ?? throw BeekeepingErrors.HiveNotFound();
        var result = await recorder.RecordAsync(hive, request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
