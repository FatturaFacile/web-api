// <copyright file="WithdrawCourseParticipantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Withdraws a participant; the first of the waiting list takes the place.</summary>
/// <param name="Id">The enrolment.</param>
public sealed record WithdrawCourseParticipantCommand(
    Guid Id) : IRequest<CourseEnrolmentDto>;
