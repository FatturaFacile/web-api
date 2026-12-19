// <copyright file="CompleteTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Completes an approved trip: the employee is back (the trip has started).</summary>
/// <param name="Id">The trip.</param>
public sealed record CompleteTripCommand(Guid Id) : ICommand<TravelTripDto>, ITransactionalRequest;
