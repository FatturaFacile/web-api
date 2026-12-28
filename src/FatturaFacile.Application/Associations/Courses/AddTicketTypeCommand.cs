// <copyright file="AddTicketTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Adds a ticket type to an event.</summary>
/// <param name="CourseId">The course.</param>
/// <param name="Name">The name.</param>
/// <param name="Price">The price, zero when null.</param>
/// <param name="Quantity">The tickets of this type, unlimited when null.</param>
public sealed record AddTicketTypeCommand(
    Guid CourseId,
    string? Name,
    decimal? Price,
    int? Quantity) : IRequest<TicketTypeDto>;
