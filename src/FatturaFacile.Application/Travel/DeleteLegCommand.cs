// <copyright file="DeleteLegCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Removes a leg from the itinerary of a trip (soft delete).</summary>
/// <param name="TripId">The trip.</param>
/// <param name="LegId">The leg.</param>
public sealed record DeleteLegCommand(Guid TripId, Guid LegId) : ICommand<Unit>, ITransactionalRequest;
