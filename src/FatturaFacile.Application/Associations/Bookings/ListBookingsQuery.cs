// <copyright file="ListBookingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>Lists the confirmed bookings.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="ResourceId">Only this resource.</param>
/// <param name="From">Ending after.</param>
/// <param name="To">Starting before.</param>
public sealed record ListBookingsQuery(GridRequest Grid, Guid? ResourceId, DateTime? From, DateTime? To) : IRequest<GridResult<BookingDto>>;
