// <copyright file="RecordOwnClockEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Handles <see cref="RecordOwnClockEventCommand"/>.</summary>
/// <param name="own">The own employee.</param>
/// <param name="actors">The actors.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordOwnClockEventCommandHandler(OwnEmployee own, TimeActors actors, TimeRecorder recorder, TimeViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordOwnClockEventCommand, ClockEventDto>
{
    /// <inheritdoc/>
    public Task<ClockEventDto> Handle(RecordOwnClockEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClockEventDto> HandleCoreAsync(RecordOwnClockEventCommand request, CancellationToken cancellationToken)
    {
        _ = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var input = new TimeEventInput(
            request.EventType.Value!,
            request.Source.Or(fallback: null) ?? ClockSources.Web,
            request.Note.Or(fallback: null),
            request.WorkLocation.Or(fallback: null),
            request.WorkLocationNote.Or(fallback: null));
        var gps = request.GpsLat.Or(fallback: null) is { } lat && request.GpsLng.Or(fallback: null) is { } lng ? new GpsPoint(lat, lng) : null;
        var created = await recorder.ClockAsync(actors.RequireUserId(), input, gps, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.View(created);
    }
}
