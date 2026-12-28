// <copyright file="CreateBookingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>Handles <see cref="CreateBookingCommand"/>.</summary>
/// <param name="resources">The resources.</param>
/// <param name="bookings">The bookings.</param>
/// <param name="members">The members.</param>
/// <param name="courses">The courses.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateBookingCommandHandler(
    IRepository<AssociationResource> resources,
    IRepository<AssociationResourceBooking> bookings,
    IRepository<AssociationMember> members,
    IRepository<AssociationCourse> courses,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateBookingCommand, BookingDto>
{
    /// <inheritdoc/>
    public Task<BookingDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ValidationException Unknown(string field) =>
        new([new ValidationFailure(field, "The selected value does not exist.")]);

    private async Task<BookingDto> HandleCoreAsync(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var resource = await resources.GetByIdAsync(request.ResourceId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw Unknown("resource_id");
        if (request.MemberId is { } memberId && !await members.AnyAsync(m => m.Id == memberId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("member_id");
        }

        if (request.CourseId is { } courseId && !await courses.AnyAsync(c => c.Id == courseId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("course_id");
        }

        if (!resource.IsActive)
        {
            throw AssociationErrors.Conflict("associations.resource_inactive", "This resource cannot be booked.");
        }

        var startsAt = BookingClock.ToUtc(request.StartsAt!.Value);
        var endsAt = BookingClock.ToUtc(request.EndsAt!.Value);
        if (await bookings.AnyAsync(
            b => b.ResourceId == resource.Id && b.Status == AssociationResourceBooking.ConfirmedStatus && b.StartsAt < endsAt && b.EndsAt > startsAt,
            cancellationToken).ConfigureAwait(false))
        {
            throw AssociationErrors.Conflict("associations.resource_already_booked", "The resource is already booked in this period.");
        }

        var booking = new AssociationResourceBooking
        {
            ResourceId = resource.Id,
            MemberId = request.MemberId,
            CourseId = request.CourseId,
            Title = request.Title,
            StartsAt = startsAt,
            EndsAt = endsAt,
        };
        await bookings.AddAsync(booking, cancellationToken).ConfigureAwait(false);

        // Bumps the version of the resource, so that of two concurrent bookings of it only one is saved.
        resources.Update(resource);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BookingListing.ToDto(booking);
    }
}
