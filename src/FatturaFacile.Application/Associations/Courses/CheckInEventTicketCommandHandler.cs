// <copyright file="CheckInEventTicketCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="CheckInEventTicketCommand"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="registrations">The registration repository.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CheckInEventTicketCommandHandler(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationEventRegistration> registrations,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CheckInEventTicketCommand, EventRegistrationDto>
{
    /// <inheritdoc/>
    public Task<EventRegistrationDto> Handle(CheckInEventTicketCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EventRegistrationDto> HandleCoreAsync(CheckInEventTicketCommand request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.CourseId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var found = await registrations.ListAsync(r => r.CourseId == course.Id && r.TicketCode == request.TicketCode, cancellationToken).ConfigureAwait(false);
        var registration = (found.Count == 0 ? null : await registrations.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false))
            ?? throw AssociationErrors.NotFound("Ticket not found.");

        if (!string.Equals(registration.Status, AssociationEventRegistration.ConfirmedStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("associations.ticket_not_confirmed", "This ticket is not confirmed.");
        }

        if (registration.CheckedInAt is not null)
        {
            throw AssociationErrors.Conflict("associations.ticket_already_used", "This ticket has already been used.");
        }

        registration.CheckedInAt = timeProvider.GetUtcNow().UtcDateTime;
        registrations.Update(registration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new EventRegistrationDto(
            registration.Id,
            registration.CourseId,
            registration.TicketTypeId,
            registration.MemberId,
            registration.Status,
            registration.WaitlistPosition,
            registration.TicketCode,
            registration.FeeAssignmentId,
            registration.CheckedInAt);
    }
}
