// <copyright file="WithdrawTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Takes a submitted trip back to draft, before it is decided.</summary>
/// <param name="Id">The trip.</param>
public sealed record WithdrawTripCommand(Guid Id) : ICommand<TravelTripDto>, ITransactionalRequest;
