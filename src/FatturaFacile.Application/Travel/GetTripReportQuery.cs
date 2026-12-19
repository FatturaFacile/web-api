// <copyright file="GetTripReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Gets the report of a trip: plan against actual, with the reconciliation.</summary>
/// <param name="TripId">The trip.</param>
public sealed record GetTripReportQuery(Guid TripId) : IRequest<TravelReportDto>;
