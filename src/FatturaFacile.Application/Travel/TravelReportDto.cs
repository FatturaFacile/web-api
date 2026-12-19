// <copyright file="TravelReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>
/// The report of a trip: the trip with its itinerary, per diem and mileage, the plan against the actual and the reconciliation.
/// Once the trip is reconciled the frozen figures are reported, before that the live ones.
/// </summary>
/// <param name="Trip">The trip with its details.</param>
/// <param name="Budget">The plan against the actual.</param>
/// <param name="Reconciliation">The reconciliation.</param>
/// <param name="Frozen">True when the figures are the ones frozen by the reconciliation.</param>
public sealed record TravelReportDto(TravelTripDto Trip, TravelBudgetDto Budget, TravelReconciliationDto Reconciliation, bool Frozen);
