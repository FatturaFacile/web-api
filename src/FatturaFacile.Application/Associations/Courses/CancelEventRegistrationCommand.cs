// <copyright file="CancelEventRegistrationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Cancels an event registration and gives the place to the waiting list.</summary>
/// <param name="Id">The registration.</param>
public sealed record CancelEventRegistrationCommand(
    Guid Id) : IRequest<EventRegistrationDto>;
