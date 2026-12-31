// <copyright file="EventRegistrationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>A ticket of an event.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="CourseId">The event.</param>
/// <param name="TicketTypeId">The ticket type.</param>
/// <param name="MemberId">The member.</param>
/// <param name="Status">confirmed, waitlisted or cancelled.</param>
/// <param name="WaitlistPosition">The place in the waiting list.</param>
/// <param name="TicketCode">The code checked at the entrance.</param>
/// <param name="FeeAssignmentId">The charge of the ticket.</param>
/// <param name="CheckedInAt">When the ticket was used (UTC).</param>
public sealed record EventRegistrationDto(
    Guid Id,
    Guid CourseId,
    Guid TicketTypeId,
    Guid MemberId,
    string Status,
    int? WaitlistPosition,
    string TicketCode,
    Guid? FeeAssignmentId,
    DateTime? CheckedInAt)
{
    /// <summary>Gets the ticket type; only in the list of registrations.</summary>
    public TicketTypeDto? TicketType { get; init; }
}
