// <copyright file="DeleteTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Deletes a draft trip (soft delete) with its itinerary, mileage claims and expense links.</summary>
/// <param name="Id">The trip.</param>
public sealed record DeleteTripCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
