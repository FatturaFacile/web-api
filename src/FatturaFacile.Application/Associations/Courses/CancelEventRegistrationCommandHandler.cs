// <copyright file="CancelEventRegistrationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="CancelEventRegistrationCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="courses">The courses.</param>
/// <param name="registrations">The registrations.</param>
/// <param name="ticketTypes">The ticket types.</param>
/// <param name="members">The members.</param>
/// <param name="fees">The fees.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CancelEventRegistrationCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationCourse> courses,
    IRepository<AssociationEventRegistration> registrations,
    IRepository<AssociationTicketType> ticketTypes,
    IRepository<AssociationMember> members,
    AssociationFeeAssigner fees,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelEventRegistrationCommand, EventRegistrationDto>
{
    /// <inheritdoc/>
    public Task<EventRegistrationDto> Handle(CancelEventRegistrationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsConfirmed(AssociationEventRegistration row) =>
        string.Equals(row.Status, AssociationEventRegistration.ConfirmedStatus, StringComparison.Ordinal);

    private async Task<EventRegistrationDto> HandleCoreAsync(CancelEventRegistrationCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var registration = await registrations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Registration not found.");
        var course = await courses.GetByIdAsync(registration.CourseId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Course not found.");
        var hadPlace = IsConfirmed(registration);

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            registration.Status = AssociationEventRegistration.CancelledStatus;
            registration.WaitlistPosition = null;
            registrations.Update(registration);

            // The version of the event serialises the changes of its places.
            courses.Update(course);
            if (hadPlace)
            {
                await PromoteAsync(course, registration.Id, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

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

    private async Task PromoteAsync(AssociationCourse course, Guid cancelledId, CancellationToken cancellationToken)
    {
        var rows = await registrations.ListAsync(r => r.CourseId == course.Id && r.Id != cancelledId, cancellationToken).ConfigureAwait(false);
        var types = (await ticketTypes.ListAsync(t => t.CourseId == course.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var confirmed = rows.Where(IsConfirmed).ToList();
        if (course.Capacity is { } capacity && confirmed.Count >= capacity)
        {
            return;
        }

        var next = rows
            .Where(r => string.Equals(r.Status, AssociationEventRegistration.WaitlistedStatus, StringComparison.Ordinal))
            .OrderBy(r => r.WaitlistPosition)
            .ThenBy(r => r.Id)
            .FirstOrDefault(r => types.TryGetValue(r.TicketTypeId, out var type)
                && (type.Quantity is not { } quantity || confirmed.Where(c => c.TicketTypeId == type.Id).Take(quantity).Count() < quantity));
        if (next is null)
        {
            return;
        }

        var promoted = await registrations.GetByIdAsync(next.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Registration not found.");
        promoted.Status = AssociationEventRegistration.ConfirmedStatus;
        promoted.WaitlistPosition = null;

        var ticket = types[promoted.TicketTypeId];
        if (ticket.Price > 0m)
        {
            var member = await members.GetByIdAsync(promoted.MemberId, cancellationToken).ConfigureAwait(false)
                ?? throw AssociationErrors.NotFound("Member not found.");
            var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
            var description = $"{course.Title} - {ticket.Name}";
            var assignment = await fees.ChargeAsync(member, description.Length > 255 ? description[..255] : description, ticket.Price, today, course.Id, cancellationToken).ConfigureAwait(false);
            promoted.FeeAssignmentId = assignment.Id;
        }

        registrations.Update(promoted);
    }
}
