// <copyright file="SaveTimeDailyRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Handles <see cref="SaveTimeDailyRecordCommand"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveTimeDailyRecordCommandHandler(TimeActors actors, TimeRecorder recorder, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveTimeDailyRecordCommand, DailyTimeRecordDto>
{
    /// <inheritdoc/>
    public Task<DailyTimeRecordDto> Handle(SaveTimeDailyRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DailyTimeRecordDto> HandleCoreAsync(SaveTimeDailyRecordCommand request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId.Or(fallback: null) ?? actors.RequireUserId();
        await actors.EnsureCanReachAsync(employeeId, cancellationToken).ConfigureAwait(false);
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        _ = TimeClock.TryParse(request.StartTime.Or(fallback: null), out var start);
        _ = TimeClock.TryParse(request.EndTime.Or(fallback: null), out var end);
        var values = new DailyValues(
            request.WorkedMinutes.Value!.Value,
            request.StartTime.Or(fallback: null) is null ? null : start,
            request.EndTime.Or(fallback: null) is null ? null : end,
            request.Note.Or(fallback: null),
            request.WorkLocation,
            request.WorkLocationNote);
        var record = await recorder.SaveDayAsync(employeeId, request.Date.Value!.Value, values, request.Reason.Or(fallback: null), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DailyTimeRecordDto>(record);
    }
}
