// <copyright file="CreateBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>Books a resource; overlapping bookings are refused.</summary>
/// <param name="ResourceId">The resource.</param>
/// <param name="StartsAt">The start.</param>
/// <param name="EndsAt">The end.</param>
/// <param name="MemberId">The member.</param>
/// <param name="CourseId">The course.</param>
/// <param name="Title">The title.</param>
public sealed record CreateBookingCommand(Guid? ResourceId, DateTime? StartsAt, DateTime? EndsAt, Guid? MemberId, Guid? CourseId, string? Title) : IRequest<BookingDto>;
