// <copyright file="PpeAlertCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// The number of alerts by kind.
/// </summary>
/// <param name="LifespanExpiring">Lifespans ending soon.</param>
/// <param name="LifespanExpired">Lifespans ended.</param>
/// <param name="InspectionDueSoon">Inspections due soon.</param>
/// <param name="InspectionOverdue">Inspections overdue.</param>
public sealed record PpeAlertCountsDto(int LifespanExpiring, int LifespanExpired, int InspectionDueSoon, int InspectionOverdue);
