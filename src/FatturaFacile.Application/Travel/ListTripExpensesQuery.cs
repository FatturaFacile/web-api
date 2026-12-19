// <copyright file="ListTripExpensesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Lists the expenses linked to a trip with their status and whether they count in the reconciliation.</summary>
/// <param name="TripId">The trip.</param>
public sealed record ListTripExpensesQuery(Guid TripId) : IRequest<IReadOnlyList<TravelLinkedExpenseDto>>;
