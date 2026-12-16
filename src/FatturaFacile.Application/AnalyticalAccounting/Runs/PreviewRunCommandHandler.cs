// <copyright file="PreviewRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Handles <see cref="PreviewRunCommand"/> (Laravel "ApportionmentService::preview").</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="calculator">The step-down calculator.</param>
/// <param name="writer">The snapshot writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PreviewRunCommandHandler(IRepository<ApportionmentSchedule> schedules, RunCalculator calculator, RunSnapshotWriter writer, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<PreviewRunCommand, RunDto>
{
    /// <inheritdoc/>
    public Task<RunDto> Handle(PreviewRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDto> HandleCoreAsync(PreviewRunCommand request, CancellationToken cancellationToken)
    {
        var schedule = await schedules.GetByIdAsync(request.ScheduleId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.ScheduleNotFound();
        var periodKey = request.PeriodKey.Value!;
        var result = await calculator.ComputeAsync(schedule.Id, periodKey, cancellationToken).ConfigureAwait(false);
        await writer.DiscardPreviewsAsync(schedule.Id, periodKey, cancellationToken).ConfigureAwait(false);
        var snapshot = await writer.StoreAsync(schedule.Id, periodKey, ApportionmentRunStatuses.Preview, result, draft: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RunDtoFactory.Create(mapper, snapshot);
    }
}
