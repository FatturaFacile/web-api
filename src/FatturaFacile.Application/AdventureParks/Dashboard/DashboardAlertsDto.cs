// <copyright file="DashboardAlertsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Dashboard;

/// <summary>
/// The alert counters of the dashboard.
/// </summary>
/// <param name="ExpiredBlocked">The items blocked because their life ended.</param>
/// <param name="InspectionOverdue">The items whose inspection is overdue.</param>
/// <param name="ExpiringSoon">The items whose lifespan or inspection ends soon.</param>
/// <param name="DailyCheckDone">Whether the opening check of the day is recorded.</param>
public sealed record DashboardAlertsDto(int ExpiredBlocked, int InspectionOverdue, int ExpiringSoon, bool DailyCheckDone);
