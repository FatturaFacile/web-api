// <copyright file="RecordTimeEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Handles <see cref="RecordTimeEventCommand"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordTimeEventCommandHandler(TimeActors actors, TimeRecorder recorder, TimeViews views, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordTimeEventCommand, ClockEventDto>
{
    /// <inheritdoc/>
    public Task<ClockEventDto> Handle(RecordTimeEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClockEventDto> HandleCoreAsync(RecordTimeEventCommand request, CancellationToken cancellationToken)
    {
        var actor = actors.RequireUserId();
        var employeeId = request.EmployeeId.Or(fallback: null) ?? actor;
        var eventType = request.EventType.Value!;
        var note = request.Note.Or(fallback: null);
        var location = request.WorkLocation.Or(fallback: null);
        var locationNote = request.WorkLocationNote.Or(fallback: null);
        var source = request.Source.Or(fallback: null);
        ClockEvent created;

        if (employeeId == actor && request.OccurredAt.Or(fallback: null) is null)
        {
            created = await recorder.ClockAsync(actor, new TimeEventInput(eventType, source ?? ClockSources.Web, note, location, locationNote), gps: null, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
            await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
            _ = TimeClock.TryParse(request.OccurredAt.Or(fallback: null), out var parsed);
            var occurredAt = request.OccurredAt.Or(fallback: null) is null ? TimeClock.StartOfMinute(clock.GetUtcNow().UtcDateTime) : parsed;
            created = await recorder.RecordAsync(employeeId, occurredAt, new TimeEventInput(eventType, source ?? ClockSources.Manual, note, location, locationNote), request.Reason.Or(fallback: null), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.View(created);
    }
}
