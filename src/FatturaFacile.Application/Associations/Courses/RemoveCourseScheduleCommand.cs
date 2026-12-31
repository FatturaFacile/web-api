// <copyright file="RemoveCourseScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Removes a schedule from a course.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RemoveCourseScheduleCommand(
    Guid Id) : IRequest;
