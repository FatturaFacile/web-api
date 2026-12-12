// <copyright file="DashboardPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The period the dashboard measures.
/// </summary>
/// <param name="From">The first day ("yyyy-MM-dd").</param>
/// <param name="To">The last day, today ("yyyy-MM-dd").</param>
/// <param name="Days">The number of days.</param>
public sealed record DashboardPeriodDto(string From, string To, int Days);
