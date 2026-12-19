// <copyright file="GetTripQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Gets a business trip with its itinerary, per-diem days and mileage claims.</summary>
/// <param name="Id">The trip.</param>
public sealed record GetTripQuery(Guid Id) : IRequest<TravelTripDto>;
