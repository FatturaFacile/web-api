// <copyright file="GetLeaveCalendarQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Pending and approved absences that overlap a period of at most one year.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="DepartmentId">The department to narrow to.</param>
public sealed record GetLeaveCalendarQuery(DateOnly? From, DateOnly? To, Guid? DepartmentId) : IRequest<IReadOnlyList<LeaveCalendarEntryDto>>;
