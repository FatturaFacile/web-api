// <copyright file="BookMealCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>Handles <see cref="BookMealCommand"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="booker">The meal booker.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BookMealCommandHandler(TimeActors actors, MealBooker booker, IMapper mapper, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<BookMealCommand, MealBookingDto>
{
    /// <inheritdoc/>
    public Task<MealBookingDto> Handle(BookMealCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MealBookingDto> HandleCoreAsync(BookMealCommand request, CancellationToken cancellationToken)
    {
        var actor = actors.RequireUserId();
        var employeeId = request.EmployeeId.Or(fallback: null) ?? actor;
        var sent = request.OccurredAt.Or(fallback: null);
        if (employeeId != actor || sent is not null)
        {
            await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }

        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var occurredAt = sent is not null && TimeClock.TryParse(sent, out var parsed) ? parsed : TimeClock.StartOfMinute(clock.GetUtcNow().UtcDateTime);
        var booking = await booker.BookAsync(employeeId, occurredAt, request.MealType.Value!, request.Source.Or(fallback: null) ?? ClockSources.Web, request.Note.Or(fallback: null), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MealBookingDto>(booking);
    }
}
