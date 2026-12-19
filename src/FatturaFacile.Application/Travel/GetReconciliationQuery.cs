// <copyright file="GetReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Gets the live reconciliation of a trip: what is due against the advance paid.</summary>
/// <param name="TripId">The trip.</param>
public sealed record GetReconciliationQuery(Guid TripId) : IRequest<TravelReconciliationDto>;
