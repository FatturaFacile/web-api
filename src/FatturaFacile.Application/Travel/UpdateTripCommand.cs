// <copyright file="UpdateTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Replaces the request of a draft trip. The employee of the trip never changes; the currency, the jurisdiction, the budget
/// and the advance stay as they are when not sent, the times are cleared when not sent.
/// </summary>
/// <param name="Id">The trip.</param>
/// <param name="Fields">The new values of the request (its employee is ignored).</param>
public sealed record UpdateTripCommand(Guid Id, CreateTripCommand Fields) : ICommand<TravelTripDto>, ITransactionalRequest;
