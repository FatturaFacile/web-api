// <copyright file="SubmitTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Sends a draft trip to approval. The trip must not overlap another submitted, approved, completed or reconciled trip of the
/// employee, and the advance cannot exceed the estimated budget.
/// </summary>
/// <param name="Id">The trip.</param>
public sealed record SubmitTripCommand(Guid Id) : ICommand<TravelTripDto>, ITransactionalRequest;
