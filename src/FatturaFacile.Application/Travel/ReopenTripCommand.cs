// <copyright file="ReopenTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Takes a rejected trip back to draft so that it can be corrected and submitted again.</summary>
/// <param name="Id">The trip.</param>
public sealed record ReopenTripCommand(Guid Id) : ICommand<TravelTripDto>, ITransactionalRequest;
