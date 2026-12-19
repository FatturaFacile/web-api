// <copyright file="CalculatePerDiemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Calculates the per-diem days of a trip from the rate table of the company, replacing the days already calculated.
/// </summary>
/// <param name="TripId">The trip.</param>
/// <param name="Days">The meals and lodging provided by day; null keeps the ones already stored.</param>
public sealed record CalculatePerDiemCommand(Guid TripId, IReadOnlyList<TravelPerDiemDayInput>? Days) : ICommand<TravelPerDiemResultDto>, ITransactionalRequest;
