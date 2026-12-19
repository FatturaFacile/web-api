// <copyright file="ReconcileTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Settles a completed trip: per diem (calculated now when missing and a rate table exists), mileage and approved reimbursable
/// expenses against the advance paid. The balance is frozen on the trip. Finance only.
/// </summary>
/// <param name="Id">The trip.</param>
public sealed record ReconcileTripCommand(Guid Id) : ICommand<TravelTripDto>, ITransactionalRequest;
