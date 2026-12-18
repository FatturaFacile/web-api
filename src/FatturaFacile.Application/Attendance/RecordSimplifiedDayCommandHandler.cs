// <copyright file="RecordSimplifiedDayCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="RecordSimplifiedDayCommand"/>.</summary>
/// <param name="own">The employee of the caller.</param>
/// <param name="actors">The caller.</param>
/// <param name="profiles">The regime of the employees.</param>
/// <param name="recorder">The writer of the working time.</param>
/// <param name="evaluation">The evaluation of the day against the labour law.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class RecordSimplifiedDayCommandHandler(
    OwnEmployee own,
    TimeActors actors,
    AttendanceProfiles profiles,
    TimeRecorder recorder,
    AttendanceEvaluation evaluation,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    TimeProvider clock) : IRequestHandler<RecordSimplifiedDayCommand, DailyTimeRecordDto>
{
    private const string Reason = "simplified_daily_entry";

    /// <inheritdoc/>
    public Task<DailyTimeRecordDto> Handle(RecordSimplifiedDayCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DailyTimeRecordDto> HandleCoreAsync(RecordSimplifiedDayCommand request, CancellationToken cancellationToken)
    {
        _ = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var userId = actors.RequireUserId();
        var regime = await profiles.RegimeAsync(userId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(regime.RecordingMode, TimeRecordingMode.Detailed, StringComparison.Ordinal))
        {
            throw AttErrors.DailyEntryNotAllowed();
        }

        var day = request.WorkDate.Value!.Value;
        if (day > TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime))
        {
            throw AttErrors.DayInFuture();
        }

        var location = new Optional<string?>(AttWorkModes.ToLocation(request.WorkMode.Value!));
        var values = new DailyValues(request.DurationMinutes.Value!.Value, StartTime: null, EndTime: null, Note: null, location, default);
        var record = await recorder.SaveDayAsync(userId, day, values, Reason, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await evaluation.EvaluateAsync(userId, day, cascade: true, cancellationToken).ConfigureAwait(false);
        return mapper.Map<DailyTimeRecordDto>(record);
    }
}
