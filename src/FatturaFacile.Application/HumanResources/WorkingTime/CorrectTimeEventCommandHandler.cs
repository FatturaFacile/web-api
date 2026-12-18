// <copyright file="CorrectTimeEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Handles <see cref="CorrectTimeEventCommand"/>.</summary>
/// <param name="events">The clock events.</param>
/// <param name="actors">The actors.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CorrectTimeEventCommandHandler(IRepository<ClockEvent> events, TimeActors actors, TimeRecorder recorder, TimeViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<CorrectTimeEventCommand, ClockEventDto>
{
    /// <inheritdoc/>
    public Task<ClockEventDto> Handle(CorrectTimeEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClockEventDto> HandleCoreAsync(CorrectTimeEventCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var original = await events.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.TimeEventNotFound();
        _ = TimeClock.TryParse(request.OccurredAt.Or(fallback: null), out var moved);
        var correction = new EventCorrection(
            request.OccurredAt.Or(fallback: null) is null ? null : moved,
            request.EventType.Or(fallback: null),
            request.Source.Or(fallback: null) ?? ClockSources.Manual,
            request.Note,
            request.WorkLocation,
            request.WorkLocationNote);
        var replacement = await recorder.CorrectAsync(original, correction, request.Reason.Value!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.View(replacement);
    }
}
