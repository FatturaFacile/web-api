// <copyright file="ApproveTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Approves a submitted trip, optionally changing the advance that is going to be paid.</summary>
/// <param name="Id">The trip.</param>
/// <param name="AdvanceAmount">The approved advance; the requested one when not sent.</param>
public sealed record ApproveTripCommand(Guid Id, decimal? AdvanceAmount) : ICommand<TravelTripDto>, ITransactionalRequest;
