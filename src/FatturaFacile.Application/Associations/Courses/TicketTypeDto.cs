// <copyright file="TicketTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>A ticket type of an event.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Price">The price.</param>
/// <param name="Quantity">The tickets of this type.</param>
/// <param name="IsActive">Whether it is on sale.</param>
public sealed record TicketTypeDto(
    Guid Id,
    string Name,
    decimal Price,
    int? Quantity,
    bool IsActive);
