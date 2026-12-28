// <copyright file="ListCourseRegistrationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="ListCourseRegistrationsQuery"/>.</summary>
/// <param name="courses">The courses.</param>
/// <param name="registrations">The registrations.</param>
/// <param name="ticketTypes">The ticket types.</param>
public sealed class ListCourseRegistrationsQueryHandler(
    IRepository<AssociationCourse> courses,
    IRepository<AssociationEventRegistration> registrations,
    IRepository<AssociationTicketType> ticketTypes)
    : IRequestHandler<ListCourseRegistrationsQuery, IReadOnlyList<EventRegistrationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EventRegistrationDto>> Handle(ListCourseRegistrationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<EventRegistrationDto>> HandleCoreAsync(ListCourseRegistrationsQuery request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.CourseId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var rows = await registrations.ListAsync(r => r.CourseId == course.Id, cancellationToken).ConfigureAwait(false);
        var types = (await ticketTypes.ListAsync(t => t.CourseId == course.Id, cancellationToken).ConfigureAwait(false))
            .ToDictionary(t => t.Id, t => new TicketTypeDto(t.Id, t.Name, t.Price, t.Quantity, t.IsActive));
        return
        [
            .. rows
            .OrderBy(r => r.Status, StringComparer.Ordinal)
            .ThenBy(r => r.WaitlistPosition)
            .ThenBy(r => r.Id)
            .Select(r => new EventRegistrationDto(r.Id, r.CourseId, r.TicketTypeId, r.MemberId, r.Status, r.WaitlistPosition, r.TicketCode, r.FeeAssignmentId, r.CheckedInAt)
            {
                TicketType = types.GetValueOrDefault(r.TicketTypeId),
            }),
        ];
    }
}
