// <copyright file="MarkAdvancePaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Records the day the advance of an approved or completed trip was paid to the employee.</summary>
/// <param name="Id">The trip.</param>
/// <param name="PaidAt">The day the advance was paid.</param>
public sealed record MarkAdvancePaidCommand(Guid Id, DateOnly? PaidAt) : ICommand<TravelTripDto>, ITransactionalRequest;
