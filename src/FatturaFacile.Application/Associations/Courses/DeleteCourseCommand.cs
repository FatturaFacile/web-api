// <copyright file="DeleteCourseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Deletes a course or an event.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteCourseCommand(
    Guid Id) : IRequest;
